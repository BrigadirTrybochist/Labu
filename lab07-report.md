# Звіт з лабораторної роботи №7 Повний цикл розробки NoSQL застосунку з інтеграцією
## Робота з СУБД MongoDB та реалізація

- **ПІБ студента:** Антонюк Андрій Тарасович
- **Група:** ІПЗ-31
- **Рівень виконання:** ❤️❤️❤️

---
## 🎯 Мета роботи
Застосувати знання роботи з NoSQL базами даних для створення повноцінного вебзастосунку, навчитися проєктувати документні схеми для реальних предметних областей, опанувати інтеграцію MongoDB з клієнтськими вебтехнологіями, розвинути навички аналізу та оптимізації продуктивності документо-орієнтованих систем.

---
## Хід роботи 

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

### 5. Статистика переглядів, рейтинг (лайки) та модерація коментарів

Реалізовано атомарне оновлення лічильників переглядів (`statistics.views`) і лайків (`statistics.likes`) за допомогою оператора `$inc`.

Виконано оновлення статусу коментаря у вбудованому масиві `comments` (`pending` → `approved`) із використанням позиційного оператора `$`.

```JavaScript
// 1. Інкрементація переглядів і лайків для першого поста
const post = db.posts.findOne();
db.posts.updateOne(
  { _id: post._id },
  { $inc: { "statistics.views": 1, "statistics.likes": 1 } }
);
db.posts.findOne({ _id: post._id }, { title: 1, statistics: 1, _id: 0 });

// 2. Модерація коментаря (переводимо статус "pending" -> "approved")
db.posts.updateOne(
  { _id: post._id, "comments.status": "pending" },
  { $set: { "comments.$.status": "approved" } }
);
```

<img width="424" height="124" alt="image" src="https://github.com/user-attachments/assets/8b73aed4-2115-4669-8dd0-0d154733b0d9" />

<img width="226" height="116" alt="image" src="https://github.com/user-attachments/assets/3dba0270-a7df-469a-8c19-9606f4823b8f" />

### 6. Порівняльний аналіз документної (MongoDB) та реляційної (PostgreSQL) моделей

Для блог-системи реляційна модель (PostgreSQL) вимагає нормалізації даних у кілька пов'язаних таблиць (`users`, `categories`, `posts`, `tags`, `post_tags`, `comments`) та використання `JOIN` для отримання повної інформації про статтю, її автора й коментарі.

Документна модель (MongoDB) дозволяє зберігати тісно пов'язані дані (наприклад, теги, метадані статистики та вбудовані коментарі) безпосередньо в документі колекції `posts`, що спрощує читання типових вибірок і зменшує кількість з'єднань, але вимагає продуманої стратегії оновлення дубльованих полів та валідації через `$jsonSchema`.

| Критерій | PostgreSQL (реляційна) | MongoDB (документна) |
| :--- | :--- | :--- |
| Структура даних | Таблиці, рядки, жорстка схема (`FOREIGN KEY`, `CHECK`) | Колекції, BSON-документи, гнучка схема + `$jsonSchema` |
| Зв'язки та вибірки | `JOIN` між таблицями (`posts`, `users`, `categories`, `comments`) | Вбудовані об'єкти/масиви + `$lookup` за потреби |
| Читання та агрегація | SQL-запити, `GROUP BY`, віконні функції | `find()`, індекси (зокрема складені та `text`), `aggregate()` (`$facet`, `$unwind`, `$group`) |
| Масштабування й цілісність | Строгі ACID-транзакції, вертикальне/реплікаційне масштабування | Атомарність на рівні документа, транзакції, реплікація та шардинг |

### 7. Версіонування постів з історією редагувань

У колекції `posts` реалізовано збереження історії змін документа у масиві `revisions` (фіксація попередньої версії заголовка, тексту, причини редагування та мітки часу `edited_at`) з одночасним оновленням актуального заголовка та `updated_at`.

```JavaScript
const targetPost = db.posts.findOne();

db.posts.updateOne(
  { _id: targetPost._id },
  {
    $push: {
      revisions: {
        version: 1,
        title: targetPost.title,
        content: targetPost.content,
        edited_at: new Date(),
        reason: "Збереження початкової версії перед редагуванням"
      }
    },
    $set: {
      title: `${targetPost.title} (оновлено)`,
      updated_at: new Date()
    }
  }
);

db.posts.findOne(
  { _id: targetPost._id },
  { title: 1, updated_at: 1, revisions: 1, _id: 0 }
);
```

<img width="1240" height="244" alt="image" src="https://github.com/user-attachments/assets/5646d2c0-83f4-45de-944f-9ef4c83c87c2" />

### 8. Вкладені коментарі (відповіді на коментарі)

Реалізовано підтримку відповідей на коментарі безпосередньо в документі статті через вкладений масив `replies` усередині елемента `comments` із використанням позиційного оператора `$` та `$push`.

```JavaScript
const postWithComments = db.posts.findOne({ "comments.0": { $exists: true } });
const targetCommentId = postWithComments.comments[0].comment_id;

db.posts.updateOne(
  { _id: postWithComments._id, "comments.comment_id": targetCommentId },
  {
    $push: {
      "comments.$.replies": {
        reply_id: new ObjectId(),
        author: "user2",
        text: "Підтримую думку, чудово розібрано!",
        created_at: new Date()
      }
    }
  }
);

db.posts.findOne(
  { _id: postWithComments._id },
  { title: 1, comments: { $slice: 1 }, _id: 0 }
);
```

<img width="643" height="458" alt="image" src="https://github.com/user-attachments/assets/f44f0c4e-81a9-4af2-a80b-e59250932aab" />

### 9. Геолокація постів та геопросторовий пошук

Додано геопросторове поле `location` у форматі GeoJSON (`Point`), створено індекс `2dsphere` та реалізовано пошук публікацій поблизу заданих координат через агрегаційний етап `$geoNear` із розрахунком відстані.

<img width="528" height="118" alt="image" src="https://github.com/user-attachments/assets/6ed1ce5f-fc10-4bca-998f-c7efa3009ceb" />

```JavaScript
db.posts.createIndex({ location: "2dsphere" });

const geoPost = db.posts.findOne();
db.posts.updateOne(
  { _id: geoPost._id },
  {
    $set: {
      location: {
        type: "Point",
        coordinates: [25.3254, 50.7472]
      }
    }
  }
);

db.posts.aggregate([
  {
    $geoNear: {
      near: { type: "Point", coordinates: [25.3254, 50.7472] },
      distanceField: "distance_m",
      maxDistance: 5000,
      spherical: true
    }
  },
  {
    $project: {
      _id: 0,
      title: 1,
      distance_m: { $round: ["$distance_m", 1] },
      location: 1
    }
  }
]).toArray();
```

### 10. Система сповіщень авторів про нові коментарі

Реалізовано окрему колекцію `notifications` для зберігання сповіщень авторам статей про появу нових коментарів із фіксацією отримувача, ідентифікаторів поста й коментаря, тексту повідомлення, статусу прочитання (`is_read`) та дати створення.

<img width="929" height="141" alt="image" src="https://github.com/user-attachments/assets/221a12b6-0550-46f2-8e45-472da9044d9e" />

```JavaScript
const commentedPost = db.posts.findOne({ "comments.0": { $exists: true } });
const lastComment = commentedPost.comments[commentedPost.comments.length - 1];

db.notifications.insertOne({
  recipient_user_id: commentedPost.author.user_id,
  recipient_username: commentedPost.author.username,
  type: "new_comment",
  post_id: commentedPost._id,
  post_title: commentedPost.title,
  comment_id: lastComment.comment_id,
  from_username: lastComment.author.username,
  message: `Користувач ${lastComment.author.username} залишив новий коментар до статті "${commentedPost.title}"`,
  is_read: false,
  created_at: new Date()
});

db.notifications.find(
  { recipient_username: commentedPost.author.username },
  { _id: 0, recipient_username: 1, type: 1, message: 1, is_read: 1 }
).toArray();
```

### 11. Кешування популярних запитів та TTL-індекс

Реалізовано кешування результатів популярних запитів (топ публікацій за переглядами) в окремій колекції `query_cache` через `updateOne` з `upsert: true` та налаштовано TTL-індекс по полю `expires_at` для автоматичного очищення прострочених записів.

<img width="475" height="1090" alt="image" src="https://github.com/user-attachments/assets/d10e06e3-203e-4d67-ae8e-e187096432e4" />


```JavaScript
db.query_cache.createIndex({ expires_at: 1 }, { expireAfterSeconds: 0 });

const popularPosts = db.posts
  .find({ status: "published" }, { _id: 1, title: 1, "statistics.views": 1, "statistics.likes": 1 })
  .sort({ "statistics.views": -1 })
  .limit(5)
  .toArray();

db.query_cache.updateOne(
  { cache_key: "top_posts_by_views" },
  {
    $set: {
      cache_key: "top_posts_by_views",
      data: popularPosts,
      cached_at: new Date(),
      expires_at: new Date(Date.now() + 15 * 60 * 1000)
    }
  },
  { upsert: true }
);

db.query_cache.findOne({ cache_key: "top_posts_by_views" }, { _id: 0, cache_key: 1, cached_at: 1, expires_at: 1, data: 1 });
```

### 12. Аналітична збірка метрик для панелі статистики

Реалізовано багатогілковий агрегаційний запит через `$facet` для одночасного розрахунку показників за статусами статей, популярністю категорій і розподілом коментарів за статусами модерації (`pending`, `approved`, `rejected`).

<img width="511" height="367" alt="image" src="https://github.com/user-attachments/assets/6bb70666-81f2-4e61-9524-190bf3109b00" />


```JavaScript
db.posts.aggregate([
  {
    $facet: {
      by_status: [
        { $group: { _id: "$status", count: { $sum: 1 }, views: { $sum: "$statistics.views" } } },
        { $sort: { count: -1 } }
      ],
      by_category: [
        { $group: { _id: "$category.name", posts: { $sum: 1 }, likes: { $sum: "$statistics.likes" } } },
        { $sort: { posts: -1 } },
        { $limit: 5 }
      ],
      comments_moderation: [
        { $unwind: "$comments" },
        { $group: { _id: "$comments.status", total: { $sum: 1 } } },
        { $sort: { total: -1 } }
      ]
    }
  }
]).toArray();
```

### 13. Аналіз продуктивності запитів (`explain`) та масове оновлення документів

За допомогою методу `explain("executionStats")` перевірено план виконання запиту та ефективність використання індексів, а також виконано масове оновлення документів через `updateMany` з подальшим підрахунком через `countDocuments`.

<img width="451" height="915" alt="image" src="https://github.com/user-attachments/assets/97b60a5c-cd19-46da-94fc-b37950943df2" />

<img width="750" height="192" alt="image" src="https://github.com/user-attachments/assets/bc74e267-dfba-49a3-9f09-ef592249dee8" />

```JavaScript
// 1. Перевірка використання індексу та статистики виконання запиту
db.posts.find({ status: "published" }).sort({ created_at: -1 }).limit(10).explain("executionStats");

// 2. Масове оновлення: позначаємо старі чернетки або додаємо мітку перевірки модерації
db.posts.updateMany(
  { "comments.status": "pending" },
  { $set: { moderation_checked: true } }
);

db.posts.countDocuments({ moderation_checked: true });
```

### 14. Зв'язування даних між колекціями за допомогою `$lookup`

Реалізовано об'єднання документів колекції `posts` із колекцією `users` через агрегаційний оператор `$lookup` для отримання розширеної інформації про автора публікації без дублювання зайвих полів.

```JavaScript
db.posts.aggregate([
  { $limit: 3 },
  {
    $lookup: {
      from: "users",
      localField: "author.user_id",
      foreignField: "_id",
      as: "author_profile"
    }
  },
  {
    $project: {
      _id: 0,
      title: 1,
      author_username: "$author.username",
      author_profile: { $arrayElemAt: ["$author_profile", 0] }
    }
  }
]).toArray();
```

F1
<img width="651" height="483" alt="image" src="https://github.com/user-attachments/assets/206f089c-f094-4ccd-8b25-93ea2f2fa419" />

F2
<img width="649" height="508" alt="image" src="https://github.com/user-attachments/assets/65b11f6c-d3ec-4c3c-8a48-18a05a560111" />

F3
<img width="663" height="504" alt="image" src="https://github.com/user-attachments/assets/ac0eb7eb-ae80-4288-9847-9268b4bef5ff" />

### 15. Огляд реалізованих завдань за рівнями складності

У межах лабораторної роботи №7 у середовищі `mongosh` реалізовано завдання всіх трьох рівнів складності для бази даних `blog_system`:

#### Рівень 1 (основна функціональність)
- **Проєктування схеми та валідація `$jsonSchema` (п. 1):** створено колекції `users`, `posts` та `categories` із правилами перевірки обов'язкових полів, типів даних і допустимих значень (`role`, `status`).
- **Наповнення бази тестовими даними (п. 2):** згенеровано реалістичний набір даних — 20 користувачів, 10 категорій, 80 постів і 553 вбудовані коментарі.
- **Агрегаційні запити (п. 3):** через `aggregate()` визначено топ-10 авторів за кількістю статей та переглядів, рейтинг категорій і статистику коментарів.
- **Індексація для оптимізації пошуку (п. 1, 4, 13):** створено унікальні (`username`, `email`, `slug`), складені (`author.user_id + created_at`, `category.category_id + status`), масивний (`tags`) та повнотекстовий індекси, а також перевірено плани виконання через `explain("executionStats")`.

#### Рівень 2 (додаткова функціональність)
- **Пошук за тегами (п. 4):** реалізовано фільтрацію публікацій за множинними тегами за допомогою оператора `$in`.
- **Повнотекстовий пошук (п. 4):** додано пошук за заголовком, коротким описом і вмістом статей через `$text` із сортуванням за оцінкою релевантності `textScore`.
- **Пагінація через агрегаційний pipeline (п. 4):** реалізовано посторінкове виведення статей із підрахунком загальної кількості записів в одному конвеєрі `$facet` (`$skip`, `$limit`, `$count`).
- **Статистика переглядів і рейтингів (п. 5):** налаштовано атомарне збільшення лічильників переглядів (`statistics.views`) і лайків (`statistics.likes`) оператором `$inc`.
- **Система модерації коментарів (п. 2, 5, 13):** реалізовано статуси коментарів (`pending`, `approved`, `rejected`), переведення коментаря у статус `approved` позиційним оператором `$` та масову перевірку через `updateMany`.

#### Рівень 3 (творче розширення)
- **Порівняльний аналіз моделей даних (п. 6):** зіставлено реляційну схему (PostgreSQL) та документну модель (MongoDB) за структурою зберігання, зв'язками, агрегацією та масштабуванням.
- **Версіонування постів з історією редагувань (п. 7):** організовано збереження попередніх версій заголовка та тексту статті у масиві `revisions` із фіксацією часу та причини зміни.
- **Вкладені коментарі (п. 8):** додано підтримку відповідей на коментарі через вкладений масив `replies` усередині елементів `comments` із використанням позиційного оператора `$`.
- **Геолокація та геопросторовий пошук (п. 9):** додано координати публікацій у форматі GeoJSON (`Point`), побудовано індекс `2dsphere` та виконано пошук найближчих постів через `$geoNear`.
- **Система сповіщень авторів (п. 10):** створено колекцію `notifications` для фіксації повідомлень авторам статей про нові коментарі зі статусом прочитання.
- **Кешування популярних запитів із TTL (п. 11):** реалізовано збереження результатів топ-запитів у колекції `query_cache` та налаштовано TTL-індекс за полем `expires_at` для автоматичного очищення застарілого кешу.
- **Аналітична збірка метрик (п. 12):** побудовано багатогілковий конвеєр `$facet` для зведення статистики за статусами постів, категоріями та модерацією коментарів.
- **Зв'язування колекцій через `$lookup` (п. 14):** реалізовано об'єднання документів `posts` із профілями авторів із колекції `users`.

## Висновки

У ході виконання лабораторної роботи №7 спроєктовано та реалізовано документо-орієнтовану базу даних `blog_system` у СУБД MongoDB (`users`, `posts`, `categories`) із валідацією структури документів через `$jsonSchema` та наповнено її тестовими даними (20 користувачів, 10 категорій, 80 публікацій і 553 коментарі).

Опрацьовано основні та розширені можливості MongoDB: побудовано індекси (унікальні, складені, масивні, повнотекстовий, геопросторовий `2dsphere` і TTL), реалізовано аналітичні агрегаційні конвеєри (`aggregate`, `$facet`, `$lookup`), пошук за тегами та текстом, пагінацію, оновлення лічильників і модерацію коментарів, а також версіонування постів, вкладені коментарі, сповіщення авторів, кешування популярних запитів і порівняльний аналіз із реляційною моделлю PostgreSQL.


