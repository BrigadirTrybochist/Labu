# Звіт з лабораторної роботи №5
## Керування БД, оптимізація продуктивності та автоматизація

- **ПІБ студента:** Антонюк Андрій Тарасович
- **Група:** ІПЗ-31
- **Рівень виконання:** 2 (добре)

---

## 1. Аналіз продуктивності запитів (EXPLAIN ANALYZE)

Для перевірки роботи оптимізатора базу було наповнено тестовими даними: **100 000 книг** та **500 000 замовлень**. 

Було проаналізовано 3 запити різної складності до створення індексів:
1. Пошук книг за роком видання.
2. Складний JOIN (сума витрат клієнтів за останній рік).
3. Сортування замовлень за сумою.

### Результати ДО створення індексів:
Під час аналізу оптимізатор використовував **Sequential Scan** (послідовне сканування всієї таблиці), оскільки індексів на ці поля не було.

**Запит 1 (До):**
```sql
EXPLAIN ANALYZE SELECT title, price FROM books WHERE publication_year = 2005;
```
<img width="784" height="156" alt="image" src="https://github.com/user-attachments/assets/69b4edfa-d4c0-443a-b7f5-5d8b985d7927" />


**Запит 2 (До):**
```sql
EXPLAIN ANALYZE SELECT c.customer_id, c.first_name, SUM(o.total_amount) FROM customers c JOIN orders o ON c.customer_id = o.customer_id WHERE o.order_date > NOW() - INTERVAL '1 year' GROUP BY c.customer_id;
```
<img width="1130" height="518" alt="image" src="https://github.com/user-attachments/assets/7adeebd8-4640-49f1-8edf-bd486e058881" />

**Запит 3 (До):**
```sql
EXPLAIN ANALYZE SELECT order_id, total_amount FROM orders ORDER BY total_amount DESC LIMIT 100;
```
<img width="997" height="286" alt="image" src="https://github.com/user-attachments/assets/e7cafbf3-85cd-4300-9a5a-dd3cd9f6fc6c" />

## 2. Створення індексів та оптимізація

На основі аналізу було створено 3 індекси, які відповідають умовам фільтрації, JOIN та сортування:
```sql
-- Індекс для швидкого пошуку за роком видання
CREATE INDEX idx_books_year ON books(publication_year);

-- Складений індекс для JOIN та фільтрації за датою
CREATE INDEX idx_orders_customer_date ON orders(customer_id, order_date);

-- Індекс для швидкого сортування за сумою
CREATE INDEX idx_orders_amount_desc ON orders(total_amount DESC);
```
## Результати ПІСЛЯ створення індексів:
Після створення індексів тип сканування змінився на Index Scan (або Bitmap Index Scan), а час виконання запитів значно зменшився.

**Запит 1 (Після):**

<img width="904" height="243" alt="image" src="https://github.com/user-attachments/assets/7a75da8a-61da-4abc-8231-8a0804f31321" />

**Запит 2 (Після):**

<img width="1103" height="671" alt="image" src="https://github.com/user-attachments/assets/d2fc721d-4593-4a5f-9985-b68d2d496008" />

**Запит 3 (Після):**

<img width="1039" height="300" alt="image" src="https://github.com/user-attachments/assets/f2ffda2b-542c-4ce3-b46c-69cdf71cf108" />

**Висновок:** Створення індексів дозволило зменшити час виконання складних запитів у десятки разів (з кількох мілісекунд/сотень мілісекунд до менше 1 мс).

## 3. Створення представлень (VIEW)

Було створено два представлення для спрощення доступу до даних:
```sql
-- Представлення 1: Топ-книги
CREATE OR REPLACE VIEW view_top_books AS
SELECT book_id, title, price FROM books WHERE price > 800;

-- Представлення 2: Статистика клієнтів
CREATE OR REPLACE VIEW view_customer_stats AS
SELECT c.customer_id, c.first_name || ' ' || c.last_name AS customer, COUNT(o.order_id) AS total_orders, COALESCE(SUM(o.total_amount), 0) AS total_spent
FROM customers c
LEFT JOIN orders o ON c.customer_id = o.customer_id
GROUP BY c.customer_id;
```
## 4. Логування та тригери
### 4.1. Розширене логування змін 
Створено таблицю audit_log та тригер, що фіксує всі операції (INSERT, UPDATE, DELETE). Для збереження старих та нових значень використовується тип JSONB.
```sql
CREATE TABLE IF NOT EXISTS audit_log (
    log_id SERIAL PRIMARY KEY,
    table_name VARCHAR(50) NOT NULL,
    operation VARCHAR(10) NOT NULL,
    record_id INTEGER,
    old_values JSONB,
    new_values JSONB,
    changed_by VARCHAR(100),
    changed_at TIMESTAMP DEFAULT NOW()
);

CREATE OR REPLACE FUNCTION comprehensive_audit_log()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'DELETE' THEN
        INSERT INTO audit_log (table_name, operation, record_id, old_values, changed_by)
        VALUES (TG_TABLE_NAME, TG_OP, OLD.book_id, row_to_json(OLD)::jsonb, current_user);
        RETURN OLD;
    ELSIF TG_OP = 'UPDATE' THEN
        INSERT INTO audit_log (table_name, operation, record_id, old_values, new_values, changed_by)
        VALUES (TG_TABLE_NAME, TG_OP, NEW.book_id, row_to_json(OLD)::jsonb, row_to_json(NEW)::jsonb, current_user);
        RETURN NEW;
    ELSIF TG_OP = 'INSERT' THEN
        INSERT INTO audit_log (table_name, operation, record_id, new_values, changed_by)
        VALUES (TG_TABLE_NAME, TG_OP, NEW.book_id, row_to_json(NEW)::jsonb, current_user);
        RETURN NEW;
    END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_comprehensive_audit
AFTER INSERT OR UPDATE OR DELETE ON books
FOR EACH ROW EXECUTE FUNCTION comprehensive_audit_log();
```
<img width="888" height="114" alt="image" src="https://github.com/user-attachments/assets/1e4ae21f-9a59-41f9-b332-479826537872" />

### 4.2. Тригер валідації даних 
Створено тригер, який забороняє вставку некоректних даних (ціна <= 0).
```sql
CREATE OR REPLACE FUNCTION validate_book_price()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.price <= 0 THEN
        RAISE EXCEPTION 'Ціна книги не може бути менше або дорівнювати 0!';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_validate_price
BEFORE INSERT OR UPDATE ON books
FOR EACH ROW EXECUTE FUNCTION validate_book_price();
```

<img width="1014" height="68" alt="image" src="https://github.com/user-attachments/assets/f0ec3d9e-028a-4e9c-ab13-a986dd9df393" />

## 5. Керування користувачами та часткові індекси
Було створено частковий індекс для оптимізації запитів з умовою WHERE:
```sql
CREATE INDEX idx_big_orders ON orders(order_date, customer_id) WHERE total_amount > 4000;
```

Створено користувача report_viewer з обмеженими правами:
```sql
CREATE USER report_viewer WITH PASSWORD 'secure_password';
GRANT CONNECT ON DATABASE bookstore TO report_viewer;
GRANT USAGE ON SCHEMA public TO report_viewer;
GRANT SELECT ON books, customers TO report_viewer;
GRANT SELECT ON view_top_books, view_customer_stats TO report_viewer;
```

<img width="562" height="84" alt="image" src="https://github.com/user-attachments/assets/678122dc-0800-4f0d-a3b4-39ae1be67a1d" />

## 6. Оновлюване представлення через правила (RULES) 
Створено представлення та правило, що дозволяє оновлювати дані через нього:
```sql
CREATE OR REPLACE VIEW view_update_books AS
SELECT book_id, title, price FROM books WHERE price > 100;

CREATE RULE rule_update_books AS
ON UPDATE TO view_update_books
DO INSTEAD
    UPDATE books SET title = NEW.title, price = NEW.price WHERE book_id = OLD.book_id;
```

## 7. Резервне копіювання та відновлення 
Було виконано резервне копіювання бази даних за допомогою утиліти pg_dump та успішно відновлено її у тестову базу.
```sql
# Створення бекапу
docker exec -it bookstore_db pg_dump -U postgres -d bookstore -F c -f /tmp/backup.dump

# Створення тестової БД та відновлення
docker exec -it bookstore_db psql -U postgres -c "CREATE DATABASE test_restore;"
docker exec -it bookstore_db pg_restore -U postgres -d test_restore /tmp/backup.dump

# Перевірка
docker exec -it bookstore_db psql -U postgres -d test_restore -c "SELECT COUNT(*) FROM books;"
```

<img width="1164" height="213" alt="image" src="https://github.com/user-attachments/assets/86fa9206-3d07-42b7-be20-ff9ba1b58466" />

## Висновки

Під час виконання лабораторної роботи було набуто практичних навичок з оптимізації продуктивності бази даних PostgreSQL. 

Зокрема, аналіз `EXPLAIN ANALYZE` дозволив виявити повільні місця (Sequential Scan), а створення відповідних індексів (B-tree та часткових) значно прискорило виконання запитів. 

Було реалізовано складну систему логування та валідації даних за допомогою тригерів, а також налаштовано права доступу для користувачів. 

Окремо відпрацьовано процес резервного копіювання та відновлення бази даних через `pg_dump` та `pg_restore`.


### Відповіді на контрольні питання
1. Поясніть різницю між EXPLAIN та EXPLAIN ANALYZE. Коли краще використовувати кожну з цих команд?
EXPLAIN лише показує план виконання запиту (без його реального виконання) та оціночну вартість.
EXPLAIN ANALYZE реально виконує запит і показує фактичний час виконання та кількість оброблених рядків.
ANALYZE використовують для пошуку вузьких місць, EXPLAIN — коли запит змінює дані (INSERT/UPDATE) і його небезпечно виконувати.

3. Які типи індексів підтримує PostgreSQL? Опишіть ситуації, коли доцільно використовувати кожен тип.
B-tree (стандартний, для порівнянь та сортування), Hash (для рівності =),
GIN (для масивів, JSONB, повнотекстового пошуку), GiST (для геометричних даних),
BRIN (для великих таблиць з природним порядком, наприклад, дат).

4. Що таке часткові індекси та в яких випадках їх використання дає найбільший виграш у продуктивності?
Це індекси, що створюються лише для підмножини рядків (наприклад, WHERE status = 'active').
Вони дають найбільший виграш, коли запит часто фільтрує дані за цією умовою,
а сама умова відсіює велику частину таблиці (наприклад, індекс для неоплачених замовлень).

5. Яка різниця між звичайним представленням (VIEW) та матеріалізованим представленням (MATERIALIZED VIEW)? Наведіть приклади використання.
Звичайне VIEW виконує запит щоразу при зверненні. Матеріалізоване зберігає результат фізично на диску і потребує періодичного оновлення (REFRESH).
MATERIALIZED VIEW доцільно використовувати для важких агрегацій (наприклад, звіт продажів за місяць), які не потрібно оновлювати щосекунди.

6. Опишіть життєвий цикл тригера. Яка різниця між BEFORE, AFTER та INSTEAD OF тригерами?
BEFORE виконується до операції (може змінити дані або скасувати операцію).
AFTER виконується після успішної операції (використовується для логування).
INSTEAD OF замінює операцію (використовується для оновлюваних VIEW).

8. Чому важливо обмежувати права доступу користувачів до бази даних? Які рівні гранулярності підтримує PostgreSQL?
Це забезпечує безпеку даних (принцип найменших привілеїв).
PostgreSQL дозволяє обмежувати права на рівні бази, схеми, таблиці, стовпця та окремих рядків (через Row Level Security).

10. Поясніть різницю між логічним та фізичним резервним копіюванням. Які переваги та недоліки кожного підходу?
Логічне (pg_dump) зберігає SQL-команди, дозволяє відновити на іншій версії СУБД, але повільніше.
Фізичне (pg_basebackup) копіює файли БД (швидше, для великих систем), але підходить лише для тієї ж версії та архітектури.

12. Що таке каскадні тригери? Наведіть приклад ситуації, коли вони необхідні.
Тригери, які викликають зміни в інших таблицях. 
Наприклад, при видаленні клієнта автоматично видаляються або архівуються всі його замовлення
(хоча в PostgreSQL для цього частіше використовують ON DELETE CASCADE).

14. Як індекси впливають на продуктивність операцій INSERT, UPDATE та DELETE? Чому надмірна індексація може бути шкідливою?
Індекси сповільнюють ці операції, оскільки при кожній зміні даних PostgreSQL повинен оновлювати і сам індекс.
Надмірна індексація займає багато місця на диску та сповільнює запис.

16. Опишіть стратегію point-in-time recovery. Які компоненти PostgreSQL необхідні для її реалізації?
Це відновлення бази на конкретний момент часу. Потребує базової фізичної копії (pg_basebackup),
безперервного архівування WAL-журналів (Write-Ahead Log) та налаштування restore_command і recovery_target_time.




