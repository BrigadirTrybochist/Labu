# Звіт з лабораторної роботи №6
## Робота з СУБД MongoDB та реалізація

- **ПІБ студента:** Антонюк Андрій Тарасович
- **Група:** ІПЗ-31
- **Рівень виконання:** 3 

---
## Хід роботи (Рівень 1)

### 1. Встановлення MongoDB Community Edition та MongoDB Compass.

На операційну систему Windows було встановлено СКБД MongoDB Community Server, оболонку `mongosh` та графічний клієнт MongoDB Compass.

Службу `MongoDB` запущено як системний сервіс.

Після цього виконано підключення до локального інстансу за адресою `mongodb://localhost:27017`.

<img width="489" height="381" alt="image" src="https://github.com/user-attachments/assets/ae56d67e-3209-44a5-8e62-9ff0064480c0" />

<img width="489" height="378" alt="image" src="https://github.com/user-attachments/assets/b32331da-a070-495c-ab29-3163be885805" />

<img width="509" height="352" alt="image" src="https://github.com/user-attachments/assets/3b1713a1-95f5-47cc-8141-450daae2dfb3" />

### 2. Створення бази даних та колекцій

У оболонці `mongosh` створено та обрано базу даних `library`.

У межах бази створено три колекції: `books` (з базовою схемою валідації), `authors` та `users`.

Наявність колекцій підтверджено командою `show collections`.

<img width="625" height="272" alt="image" src="https://github.com/user-attachments/assets/a153e578-d34e-4630-8a49-0a293aef0b34" />

### 3. Наповнення колекцій даними

У кожну з трьох колекцій (`books`, `authors`, `users`) додано по 10 документів.

У документах використано масиви (наприклад, жанри, теги, список взятих книг) та вкладені об'єкти.

Кількість записів перевірено командою `countDocuments()` (у кожній колекції по 10 документів).

<img width="275" height="149" alt="image" src="https://github.com/user-attachments/assets/9c5ed976-04fa-4b05-9125-71c7f977c29c" />

В приклад з кожного документа по 2 записа.

<img width="1033" height="275" alt="image" src="https://github.com/user-attachments/assets/c68642d5-b8db-4631-bba7-094d65edcf02" />

<img width="1036" height="381" alt="image" src="https://github.com/user-attachments/assets/8346a604-3ea0-430a-89c2-148533ecda30" />

<img width="1037" height="311" alt="image" src="https://github.com/user-attachments/assets/8f523cc3-d6e9-42c4-a888-b147caf32712" />

### 4. Виконання базових CRUD-операцій

Виконано вставку одного та кількох документів у колекцію `books` за допомогою `insertOne` та `insertMany`.

Реалізовано пошук документів з умовами рівності, операторів порівняння (`$gt`, `$gte`, `$lt`) і логічних операторів (`$and`, `$or`).

Виконано оновлення полів (`$set`, `$inc`) та елементів масивів (`$push`) через `updateOne` і `updateMany`.

Проведено видалення тестових документів за умовою за допомогою `deleteOne` та `deleteMany`.

**1. Вставка (Create)**

```JavaScript
db.books.insertOne({
  title: "Тимчасова книга 1",
  author: "Тестовий Автор",
  publication_year: 2020,
  pages: 150,
  genres: ["проза"],
  available: true,
  temp: true
})

db.books.insertMany([
  { title: "Тимчасова книга 2", author: "Тестовий Автор", publication_year: 2021, pages: 200, genres: ["драма"], available: false, temp: true },
  { title: "Тимчасова книга 3", author: "Тестовий Автор", publication_year: 2022, pages: 180, genres: ["поезія"], available: false, temp: true }
])
```

<img width="399" height="146" alt="image" src="https://github.com/user-attachments/assets/a8b3f83d-5504-4ddc-a837-addee53edec3" />

**2. Пошук (Read)**

```JavaScript
// Рівність і булеве поле
db.books.find({ available: true })
db.books.find({ author: "Іван Франко" })

// Порівняння ($gt, $gte, $lt)
db.books.find({ pages: { $gt: 150 } })
db.books.find({ publication_year: { $gte: 1900 } })

// Логічні оператори ($or, $and) та пошук по масиву
db.books.find({ $or: [{ author: "Тарас Шевченко" }, { genres: "містика" }] })
db.books.find({ $and: [{ available: true }, { pages: { $lt: 120 } }] })
```

<img width="455" height="936" alt="image" src="https://github.com/user-attachments/assets/ce10aa6a-526d-4f25-8339-46ec9c17890d" />
(і ще 2 записи нижче поза скріном)

**3. Оновлення (Update)**

```JavaScript
// Зміна поля ($set) та додавання в масив ($push)
db.books.updateOne({ title: "Кобзар" }, { $set: { available: false } })
db.books.updateOne({ title: "Лісова пісня" }, { $push: { genres: "класика" } })

// Інкремент ($inc) і масове оновлення ($set)
db.books.updateOne({ title: "Кобзар" }, { $inc: { pages: 2 } })
db.books.updateMany({ temp: true }, { $set: { reviewed: true } })
```

<img width="223" height="123" alt="image" src="https://github.com/user-attachments/assets/b3dba8bc-8a91-4e00-9f31-6dca047a57c2" />

**4. Видалення (Delete)**

```JavaScript
db.books.deleteOne({ title: "Тимчасова книга 1" })
db.books.deleteMany({ temp: true })
```
<img width="225" height="94" alt="image" src="https://github.com/user-attachments/assets/7bb76cb1-011e-41ca-a414-f0ffecf5924d" />

### 5. Створення трьох різних індексів

У колекції `books` створено три індекси різних типів: простий індекс за полем `title`, складений індекс за полями `author` та `publication_year`, а також унікальний індекс за полем `isbn`.

Список індексів перевірено командою `db.books.getIndexes()`.

```JavaScript
// 1. Простий індекс за назвою книги
db.books.createIndex({ title: 1 })

// 2. Складений індекс за автором і роком видання
db.books.createIndex({ author: 1, publication_year: -1 })

// 3. Унікальний індекс за ISBN
db.books.createIndex({ isbn: 1 }, { unique: true })

// Перевіряємо створені індекси
db.books.getIndexes()
```

<img width="490" height="198" alt="image" src="https://github.com/user-attachments/assets/ca1976c2-d39f-42f8-82ad-04b97405cea6" />

### 6. Порівняння швидкості виконання запитів з індексами та без них

За допомогою методу `explain("executionStats")` виконано аналіз запиту до та після створення індексу за полем `pages`.

Без індексу запит виконується через повне сканування колекції (`COLLSCAN`), а після створення індексу переходить на пошук через індекс (`IXSCAN`).

Порівняно метрики перевірених документів/ключів та час виконання запиту (`executionTimeMillis`).

```JavaScript
// 1. Запит БЕЗ індексу (повний перебір колекції - COLLSCAN)
db.books.find({ pages: { $gt: 150 } }).explain("executionStats")

// 2. Створюємо індекс за pages
db.books.createIndex({ pages: 1 })

// 3. Той самий запит З індексом (сканування індексу - IXSCAN)
db.books.find({ pages: { $gt: 150 } }).explain("executionStats")
```

<img width="441" height="411" alt="image" src="https://github.com/user-attachments/assets/67eb0ece-074e-49d0-9d06-26dd808715d3" />

<img width="321" height="362" alt="image" src="https://github.com/user-attachments/assets/b9967841-b30b-420b-96bd-bb31bd39c846" />

## Хід роботи (Рівень 2)

### 7. Складні запити з використанням операторів `$and`, `$or`, `$in`, `$regex`

У базі даних `library` для колекції `books` реалізовано комбіновані запити з логічними операторами `$and` та `$or`.

Це дозволило одночасно поєднувати умови за роком видання, доступністю книги та належністю до певного жанру[cite: 1].

Також застосовано оператор `$in` для пошуку документів, у масиві жанрів яких зустрічається хоча б одне значення із заданого списку[cite: 1].

Окремо виконано пошук за шаблоном за допомогою оператора `$regex`, що дає змогу знаходити книги за фрагментом назви, зокрема з урахуванням або без урахування регістру символів[cite: 1].

```JavaScript
// $and + $or: книги після 1870 року, які або доступні, або містять жанр "поезія"
db.books.find({
  $and: [
    { publication_year: { $gte: 1870 } },
    { $or: [{ available: true }, { genres: "поезія" }] }
  ]
})

// $in: пошук книг за списком жанрів
db.books.find({
  genres: { $in: ["містика", "драма", "новела"] }
})

// $regex: пошук за шаблоном (без урахування регістру)
db.books.find({
  title: { $regex: /пісня|хрест/i }
})
```

<img width="479" height="720" alt="image" src="https://github.com/user-attachments/assets/fc7d5a66-6a9b-4aa6-9787-3c477b42412d" />

### 8. Агрегаційні запити з використанням pipeline

Для аналітики даних у базі `library` реалізовано агрегаційні запити з послідовністю етапів (`$unwind`, `$project`, `$group`, `$sort`, `$limit`).

Виконано підрахунок кількості книг за кожним жанром після розгортання масиву `genres` із подальшим сортуванням за спаданням.

Обчислено середню кількість сторінок для кожного автора за допомогою оператора `$avg`, а також сформовано рейтинг користувачів за кількістю взятих книг через `$size`.

```JavaScript
// 1. Підрахунок книг за жанрами (розгортаємо масив genres + групуємо + сортуємо)
db.books.aggregate([
  { $unwind: "$genres" },
  { $group: { _id: "$genres", count: { $sum: 1 } } },
  { $sort: { count: -1 } }
])

// 2. Середня кількість сторінок за автором
db.books.aggregate([
  {
    $group: {
      _id: "$author",
      avg_pages: { $avg: "$pages" },
      total_books: { $sum: 1 }
    }
  },
  { $sort: { avg_pages: -1 } }
])

// 3. Топ користувачів за кількістю взятих книг
db.users.aggregate([
  {
    $project: {
      username: 1,
      borrowed_count: { $size: "$borrowed_books" }
    }
  },
  { $sort: { borrowed_count: -1 } },
  { $limit: 5 }
])
```

<img width="424" height="557" alt="image" src="https://github.com/user-attachments/assets/4b15d2c2-f88c-4034-b416-1624fae91a9e" />

### 9. Створення складених індексів для оптимізації складних запитів

У колекції `books` створено складені (compound) індекси, що охоплюють одразу кілька полів фільтрації та сортування (зокрема `available`, `genres`, `publication_year`, а також `author` і `pages`).

За допомогою `explain("executionStats")` перевірено, що запити з комбінованими умовами та сортуванням використовують складений індекс для швидшого відбору документів.

```JavaScript
// Складений індекс за доступністю, жанром і роком видання
db.books.createIndex({ available: 1, genres: 1, publication_year: -1 })

// Складений індекс за автором і кількістю сторінок
db.books.createIndex({ author: 1, pages: -1 })

// Перевірка використання складеного індексу
db.books.find({
  available: true,
  genres: "романтизм",
  publication_year: { $gte: 1840 }
}).sort({ publication_year: -1 }).explain("executionStats")
```

<img width="574" height="567" alt="image" src="https://github.com/user-attachments/assets/fa84555d-8804-4762-9f71-9ec2347237e1" />

<img width="497" height="580" alt="image" src="https://github.com/user-attachments/assets/a8d7a56e-bd62-4c6e-83c1-89491a6ef0a9" />

### 10. Текстовий пошук з індексом типу `text`

У колекції `books` створено текстовий індекс (`text`) за полями `title` та `description` з параметром `default_language: "none"`, щоб уникнути некоректного морфологічного аналізу українських слів іншими мовними словниками.

Виконано повнотекстовий пошук документів за ключовими словами за допомогою оператора `$text` та `$search`.

Реалізовано вибірку з обчисленням оцінки релевантності (`textScore`) і сортуванням результатів за спаданням відповідності запиту.

```JavaScript
// 1. Створюємо текстовий індекс для title та description
db.books.createIndex(
  { title: "text", description: "text" },
  { default_language: "none" }
)

// 2. Пошук за ключовими словами
db.books.find({ $text: { $search: "кохання повість" } })

// 3. Пошук з оцінкою та сортуванням за релевантністю (score)
db.books.find(
  { $text: { $search: "романтизм поезія" } },
  { title: 1, author: 1, score: { $meta: "textScore" } }
).sort({ score: { $meta: "textScore" } })
```

<img width="1371" height="393" alt="image" src="https://github.com/user-attachments/assets/aed31e8b-b3e0-48aa-902d-987bf64f2e27" />

### 11. Об'єднання даних із кількох колекцій за допомогою `$lookup`

Для зв'язування документів між різними колекціями в агрегаційному конвеєрі застосовано етап `$lookup`.

Виконано об'єднання колекцій `books` та `authors` за полями `author` і `name`, що дозволило додати до опису кожної книги детальну інформацію про її автора.

Додатково реалізовано зв'язування колекцій `users` та `books` за масивом назв взятих книг (`borrowed_books`), отримавши повні відомості про книги для активних читачів.

```JavaScript
// 1. Об'єднання books + authors (підтягуємо дані про автора до кожної книги)
db.books.aggregate([
  {
    $lookup: {
      from: "authors",
      localField: "author",
      foreignField: "name",
      as: "author_details"
    }
  },
  {
    $project: {
      _id: 0,
      title: 1,
      author: 1,
      "author_details.birth_year": 1,
      "author_details.tags": 1
    }
  },
  { $limit: 5 }
])

// 2. Об'єднання users + books (підтягуємо повну інформацію про взяті користувачем книги)
db.users.aggregate([
  { $match: { borrowed_books: { $ne: [] } } },
  {
    $lookup: {
      from: "books",
      localField: "borrowed_books",
      foreignField: "title",
      as: "borrowed_books_info"
    }
  },
  {
    $project: {
      _id: 0,
      username: 1,
      "profile.city": 1,
      "borrowed_books_info.title": 1,
      "borrowed_books_info.author": 1
    }
  }
])
```

<img width="506" height="887" alt="image" src="https://github.com/user-attachments/assets/fbd0f8f0-39f9-4db2-9e5e-188fa08081ff" />

## Хід роботи (Рівень 3)

### 12. Валідація схеми даних за допомогою JSON Schema

Для забезпечення цілісності структури даних у колекції `books` застосовано механізм валідації через команду `collMod` та оператор `$jsonSchema`.

Визначено обов'язкові поля (`title`, `author`, `publication_year`, `available`) та перевірку типів даних (`string`, `int`, `bool`, `array`) і допустимих обмежень значень.

Перевірено поведінку валідатора на тестовому документі з невідповідним типом поля `pages`, після чого тестовий запис видалено.

```JavaScript
use library

// 1. Додаємо JSON Schema валідацію до колекції books
db.runCommand({
  collMod: "books",
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["title", "author", "publication_year", "available"],
      properties: {
        title: {
          bsonType: "string",
          description: "Назва книги має бути рядком"
        },
        author: {
          bsonType: "string",
          description: "Автор має бути рядком"
        },
        publication_year: {
          bsonType: "int",
          minimum: 1000,
          maximum: 2026,
          description: "Рік видання має бути цілим числом"
        },
        pages: {
          bsonType: "int",
          minimum: 1
        },
        genres: {
          bsonType: "array",
          items: { bsonType: "string" }
        },
        available: {
          bsonType: "bool"
        }
      }
    }
  },
  validationLevel: "moderate",
  validationAction: "warn"
})

// 2. Перевіряємо роботу валідації (наприклад, передаємо невалідний тип у pages або пропускаємо обов'язкове поле)
db.books.insertOne({
  title: "Тест валідації",
  author: "Тестовий Автор",
  publication_year: 2025,
  pages: "не число",
  available: true
})

// Прибираємо тестовий документ
db.books.deleteOne({ title: "Тест валідації" })
```

<img width="197" height="51" alt="image" src="https://github.com/user-attachments/assets/19c6d16c-dd63-485e-94f8-35862fa4baef" />

### 13. Резервне копіювання та відновлення бази даних

Для забезпечення збереження даних встановлено пакет утиліт MongoDB Database Tools (`C:\Program Files\MongoDB\Tools\100\bin`) та підключено директорію з утилітами в командному рядку.

Виконано резервне копіювання бази даних `library` у каталог `C:\mongodb_backup` за допомогою `mongodump`.

Перевірено відновлення даних у базу `library_restored` за допомогою `mongorestore`.

<img width="964" height="764" alt="image" src="https://github.com/user-attachments/assets/9004f110-e6ad-487b-8d5a-ffab4cb1acfa" />

### 14. Експорт та імпорт даних у формати JSON і CSV

За допомогою утиліти `mongoexport` виконано вивантаження документів колекції `books` бази `library` у формати JSON (`books.json`) та CSV (`books.csv`) із вибіркою ключових полів.

За допомогою утиліти `mongoimport` виконано зворотне завантаження даних із JSON-файлу у колекцію `books_imported` бази `library_restored`.

```DOS
mongoexport --db library --collection books --out C:\mongodb_backup\books.json --jsonArray
mongoexport --db library --collection books --type=csv --fields title,author,publication_year,pages,available --out C:\mongodb_backup\books.csv
mongoimport --db library_restored --collection books_imported --file C:\mongodb_backup\books.json --jsonArray
```
<img width="955" height="241" alt="image" src="https://github.com/user-attachments/assets/67db7dca-f9aa-41a7-9adf-9f07f1a1e5f6" />

### 15. Керування правами доступу та ролями користувачів

Для розмежування прав доступу до даних у базі `library` створено облікові записи з різними вбудованими ролями безпеки за допомогою методу `db.createUser()`.

Користувачу `library_reader` призначено роль `read` для безпечного перегляду документів без можливості їх зміни, а користувачу `library_admin` — ролі `readWrite` та `dbAdmin` для повного керування даними та індексами.

Список створених облікових записів та їхніх привілеїв перевірено командою `db.getUsers()`.

```JavaScript
use library

// 1. Створюємо користувача з правами лише на читання (read) для бази library
db.createUser({
  user: "library_reader",
  pwd: "ReaderPass2026!",
  roles: [
    { role: "read", db: "library" }
  ]
})

// 2. Створюємо адміністратора/редактора бази library з правами readWrite та dbAdmin
db.createUser({
  user: "library_admin",
  pwd: "AdminPass2026!",
  roles: [
    { role: "readWrite", db: "library" },
    { role: "dbAdmin", db: "library" }
  ]
})

// 3. Перевіряємо створених користувачів та їхні ролі
db.getUsers()
```

<img width="496" height="527" alt="image" src="https://github.com/user-attachments/assets/b2941899-04b1-45be-9965-dbd7b56748c1" />


## Висновки

У ході виконання лабораторної роботи набуто практичних навичок проєктування, адміністрування та оптимізації документоорієнтованої бази даних MongoDB на прикладі предметної області бібліотеки (`library`).

Опановано базові та складні CRUD-операції, роботу з вкладеними об'єктами й масивами, фільтрацію з логічними та регулярними операторами, а також побудову агрегаційних конвеєрів (`aggregate`) і об'єднання колекцій через `$lookup`.

Налаштовано однопольні, унікальні, складені (`compound`) та повнотекстові (`text`) індекси, перевірено плани виконання запитів через `explain("executionStats")`, реалізовано валідацію структури документів за допомогою `$jsonSchema`, 
а також виконано резервне копіювання, відновлення, експорт/імпорт даних і розмежування прав доступу.






