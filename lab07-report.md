<img width="461" height="532" alt="image" src="https://github.com/user-attachments/assets/a2a12da5-0326-436c-860c-750cb95eeb07" /># Звіт з лабораторної роботи №7 Повний цикл розробки NoSQL застосунку з інтеграцією
## Робота з СУБД MongoDB та реалізація

- **ПІБ студента:** Антонюк Андрій Тарасович
- **Група:** ІПЗ-31
- **Рівень виконання:** 3 

---
## 🎯 Мета роботи
Застосувати знання роботи з NoSQL базами даних для створення повноцінного вебзастосунку, навчитися проєктувати документні схеми для реальних предметних областей, опанувати інтеграцію MongoDB з клієнтськими вебтехнологіями, розвинути навички аналізу та оптимізації продуктивності документо-орієнтованих систем.

---
## Хід роботи (Рівень 1)

### 1. Проєктування та створення колекцій з валідацією схеми і індексами

Спроєктовано документну схему блог-системи в базі даних `blog_system` з трьома колекціями: `users`, `posts` та `categories`.

Для забезпечення цілісності даних під час створення колекцій застосовано валідацію через `$jsonSchema` (обов'язкові поля, обмеження ролей, статусів і типів даних).

Створено унікальні, складені та повнотекстовий (`default_language: "none"`) індекси для оптимізації пошуку за автором, категорією, тегами та текстом статей.

```JavaScript
use blog_system

db.createCollection("users", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["username", "email", "password_hash", "role", "created_at"],
      properties: {
        username: { bsonType: "string", minLength: 3, maxLength: 30 },
        email: { bsonType: "string" },
        password_hash: { bsonType: "string", minLength: 60 },
        role: { enum: ["admin", "author", "reader"] },
        status: { enum: ["active", "suspended", "deleted"] },
        created_at: { bsonType: "date" }
      }
    }
  }
})

db.createCollection("posts", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["title", "content", "author", "created_at", "status"],
      properties: {
        title: { bsonType: "string", minLength: 3, maxLength: 200 },
        slug: { bsonType: "string" },
        content: { bsonType: "string", minLength: 20 },
        author: {
          bsonType: "object",
          required: ["user_id", "username"],
          properties: {
            user_id: { bsonType: "objectId" },
            username: { bsonType: "string" }
          }
        },
        status: { enum: ["draft", "published", "archived"] },
        created_at: { bsonType: "date" }
      }
    }
  }
})

db.createCollection("categories", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["name", "slug", "created_at"],
      properties: {
        name: { bsonType: "string", minLength: 2, maxLength: 50 },
        slug: { bsonType: "string" },
        created_at: { bsonType: "date" }
      }
    }
  }
})

db.users.createIndex({ username: 1 }, { unique: true })
db.users.createIndex({ email: 1 }, { unique: true })
db.categories.createIndex({ slug: 1 }, { unique: true })
db.posts.createIndex({ slug: 1 }, { unique: true })
db.posts.createIndex({ "author.user_id": 1, created_at: -1 })
db.posts.createIndex({ "category.category_id": 1, status: 1 })
db.posts.createIndex({ tags: 1 })
db.posts.createIndex({ title: "text", content: "text", excerpt: "text" }, { default_language: "none" })

show collections
```

<img width="181" height="121" alt="image" src="https://github.com/user-attachments/assets/ec648e94-b441-410e-9f2f-8244f13befd0" />

### 2. Наповнення колекцій тестовими даними

За допомогою скриптів у `mongosh` згенеровано та додано до бази даних `blog_system` 20 користувачів (`admin`, `author`, `reader`), 10 категорій та 50 опублікованих статей із тегами й метаданими.

До кожного поста додано вбудовані коментарі (по 5–9 на статтю, сумарно понад 250 коментарів) зі статусами модерації (`approved`, `pending`, `rejected`).

Кількість документів у колекціях перевірено через `countDocuments()` та агрегаційний підрахунок коментарів.

<img width="187" height="95" alt="image" src="https://github.com/user-attachments/assets/c05391af-6179-4f99-aaf2-0f9fc7157435" />

<img width="1464" height="232" alt="image" src="https://github.com/user-attachments/assets/afde5806-7478-4f08-965a-787d3cb2d6a9" />

### 3. Агрегаційні запити для аналізу статистики блог-системи

За допомогою агрегаційного конвеєра (`aggregate`) у базі даних `blog_system` реалізовано три аналітичні запити для оцінки активності та контенту:

- визначено топ-10 авторів за кількістю опублікованих статей із виведенням сумарних переглядів;
- сформовано рейтинг популярності категорій за кількістю постів із сортуванням за спаданням;
- обчислено загальну кількість коментарів у системі та середню кількість коментарів на один пост.

```JavaScript
// 1. Топ 10 авторів за кількістю постів
db.posts.aggregate([
  { $match: { status: "published" } },
  {
    $group: {
      _id: "$author.user_id",
      username: { $first: "$author.username" },
      posts_count: { $sum: 1 },
      total_views: { $sum: "$statistics.views" }
    }
  },
  { $sort: { posts_count: -1 } },
  { $limit: 10 },
  {
    $project: {
      _id: 0,
      username: 1,
      posts_count: 1,
      total_views: 1
    }
  }
]);

// 2. Популярні категорії за кількістю постів
db.posts.aggregate([
  { $match: { status: "published" } },
  {
    $group: {
      _id: "$category.category_id",
      category_name: { $first: "$category.name" },
      posts_count: { $sum: 1 }
    }
  },
  { $sort: { posts_count: -1 } },
  {
    $project: {
      _id: 0,
      category_name: 1,
      posts_count: 1
    }
  }
]);

// 3. Статистика коментарів (загальна та середня на пост)
db.posts.aggregate([
  {
    $group: {
      _id: null,
      total_posts: { $sum: 1 },
      total_comments: { $sum: "$statistics.comments_count" },
      avg_comments_per_post: { $avg: "$statistics.comments_count" }
    }
  },
  {
    $project: {
      _id: 0,
      total_posts: 1,
      total_comments: 1,
      avg_comments_per_post: { $round: ["$avg_comments_per_post", 2] }
    }
  }
]);
```

№1
<img width="282" height="834" alt="image" src="https://github.com/user-attachments/assets/0358f016-f1b2-4849-bb7d-b166ea1b9275" />

№2
<img width="406" height="985" alt="image" src="https://github.com/user-attachments/assets/69826fad-1ee0-46b6-b775-6370477ffe3d" />

№3
<img width="257" height="125" alt="image" src="https://github.com/user-attachments/assets/6217f92f-c834-498e-b92e-ef95ad5585bc" />


### 4. Індексація, пошук за тегами, повнотекстовий пошук та пагінація

Створено та перевірено через `getIndexes()` індекси колекції `posts` (унікальний `slug`, складені за автором, категорією та датою, індекс масиву `tags` і повнотекстовий `text` з `default_language: "none"`).

Реалізовано пошук постів за тегами (`$in`), повнотекстовий пошук за ключовими словами (`$text` із `textScore`) та пагінацію вибірки через агрегаційний етап `$facet` (`$skip`, `$limit`, `$count`).

```JavaScript
// 1. Створюємо індекси для колекції posts і перевіряємо список
db.posts.createIndex({ slug: 1 }, { unique: true });
db.posts.createIndex({ "author.user_id": 1, created_at: -1 });
db.posts.createIndex({ "category.category_id": 1, status: 1 });
db.posts.createIndex({ tags: 1 });
db.posts.createIndex({ title: "text", content: "text", excerpt: "text" }, { default_language: "none" });
db.posts.getIndexes();

// 2. Пошук постів за тегами ($in — хоча б один із тегів)
db.posts.find(
  { tags: { $in: ["mongodb", "javascript"] } },
  { title: 1, tags: 1, "author.username": 1, _id: 0 }
).limit(5).toArray();

// 3. Повнотекстовий пошук з релевантністю ($text)
db.posts.find(
  { $text: { $search: "Стаття програмування" } },
  { title: 1, score: { $meta: "textScore" }, _id: 0 }
).sort({ score: { $meta: "textScore" } }).limit(5).toArray();

// 4. Пагінація через агрегаційний pipeline ($facet)
db.posts.aggregate([
  { $match: { status: "published" } },
  { $sort: { created_at: -1, _id: -1 } },
  {
    $facet: {
      items: [
        { $skip: 5 },
        { $limit: 5 },
        { $project: { _id: 0, title: 1, "author.username": 1, "category.name": 1 } }
      ],
      total: [{ $count: "count" }]
    }
  }
]).toArray();
```

№1
<img width="496" height="571" alt="image" src="https://github.com/user-attachments/assets/3c784b2c-a1d8-409f-81ae-30164e3abca8" />

№2
<img width="462" height="645" alt="image" src="https://github.com/user-attachments/assets/6947b9c4-0738-4678-b4a7-c3849f62bad5" />

№3
<img width="461" height="532" alt="image" src="https://github.com/user-attachments/assets/4850095e-b6cd-4c09-88d7-2072ad7e16e8" />

№4
<img width="497" height="772" alt="image" src="https://github.com/user-attachments/assets/db901b0f-a96b-4914-aac6-b5708567f84d" />

тут поки кінець завтра буде наступне




