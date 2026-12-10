# CookBook API

REST API кулінарної книги на ASP.NET Core (.NET 10), побудований за принципами Clean Architecture.
Дозволяє вести категорії, інгредієнти та рецепти, прив'язувати рецепти до кількох категорій, додавати до рецептів інгредієнти з кількістю, зберігати деталі приготування і завантажувати фото страв.

## Тема і ролі

Тема: **кулінарна книга**.

| Роль | Сутність | Таблиця | Опис |
| --- | --- | --- | --- |
| Main | `Recipe` | `recipes` | Рецепт: назва (унікальна), опис, дати створення та оновлення |
| Group | `Category` | `categories` | Категорія: «Сніданок», «Десерт», «Українська кухня» тощо |
| Link | `RecipeCategory` | `recipe_categories` | Зв'язок many-to-many рецепт ↔ категорія (складений ключ) |
| Attachment | `RecipePhoto` | `recipe_photos` | Фото страви, належить одному рецепту |
| Attributes | `RecipeDetails` | колонка `details` (jsonb) у `recipes` | Час приготування, кількість порцій, калорії (усі необов'язкові) |
| Reference | `Ingredient` | `ingredients` | Довідник інгредієнтів: «Картопля», «Буряк» тощо |
| Link with data | `RecipeIngredient` | `recipe_ingredients` | Зв'язок many-to-many рецепт ↔ інгредієнт з власними даними: кількість і одиниця виміру |

## Ендпоінти

| Метод | Маршрут | Опис |
| --- | --- | --- |
| POST | `/categories` | Створити категорію |
| GET | `/categories/{id}` | Отримати категорію за id |
| GET | `/recipes` | Список рецептів разом з категоріями |
| POST | `/recipes` | Створити рецепт з категоріями та деталями (після створення надсилається сповіщення) |
| PUT | `/recipes` | Оновити рецепт і пересинхронізувати категорії (в одній транзакції) |
| DELETE | `/recipes/{id}` | Видалити рецепт (зв'язки та фото видаляються каскадно) |
| POST | `/recipes/{id}/images` | Завантажити фото страви (`multipart/form-data`) |
| POST | `/ingredients` | Створити інгредієнт |
| GET | `/ingredients` | Список інгредієнтів |
| POST | `/recipes/{id}/ingredients` | Додати інгредієнт до рецепта з кількістю та одиницею (`Gram`, `Kilogram`, `Milliliter`, `Liter`, `Piece`, `Teaspoon`, `Tablespoon`) |

## Технології

- .NET 10, ASP.NET Core (контролери)
- MediatR, FluentValidation, LanguageExt (`Option`, `Either`)
- EF Core + PostgreSQL (Npgsql), code-first міграції, snake_case
- Swagger UI (Swashbuckle)
- Тести: xUnit, WebApplicationFactory, Testcontainers.PostgreSql, FluentAssertions

## Структура

```
src/
  Domain/           сутності, типізовані id, value object
  Application/      команди, обробники, валідатори, pipeline, інтерфейси, помилки
  Infrastructure/   DbContext, конфігурації, міграції, репозиторії, сервіси
  Api/              контролери, DTO, фільтри, мапінг помилок на HTTP
tests/
  Api.Tests.Integration/   інтеграційні тести
  Tests.Common/            фабрика застосунку, базовий клас тесту, тестові заглушки
  Tests.Data/              тестові дані
```

## Запуск локально

Потрібно: .NET 10 SDK і Docker.

1. Клонувати репозиторій:
   ```bash
   git clone https://github.com/khrystyna-saveliuk/CookBookProject.git
   cd CookBookProject
   ```
2. Запустити PostgreSQL у Docker:
   ```bash
   docker run --name cookbook-postgres -p 5432:5432 -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=4321 -e POSTGRES_DB=cookbook-db -d postgres
   ```
   Параметри підключення збігаються з `src/Api/appsettings.Development.json`.
3. Запустити API:
   ```bash
   dotnet run --project src/Api
   ```
   Міграції застосовуються автоматично під час старту.
4. Відкрити Swagger: http://localhost:5271/swagger

## Запуск тестів

```bash
dotnet test
```

Потрібен лише запущений Docker. Локальна база не потрібна: Testcontainers сам піднімає окремий PostgreSQL для тестів і видаляє його після завершення.

Тести (23) покривають категорії, рецепти (створення, оновлення з пересинхронізацією категорій, видалення з каскадом), завантаження фото та інгредієнти. Кожен тестовий клас готує свої дані в `InitializeAsync` і прибирає їх у `DisposeAsync`, тому тести не залежать один від одного.
