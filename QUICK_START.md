# 🚀 Быстрый старт проекта Eshop

## ✅ Проект успешно запущен!

### 🌐 Доступные URL:

- **API**: http://localhost:5149
- **Swagger UI**: http://localhost:5149/swagger

### 📝 Что было сделано:

1. ✅ Создана база данных `eshop` в PostgreSQL
2. ✅ Обновлена строка подключения для пользователя `mihail`
3. ✅ Проект обновлен на .NET 10.0
4. ✅ Применены все миграции базы данных (включая новую миграцию с категориями)
5. ✅ Проект запущен и работает

## 🎯 Первые шаги:

### 1. Откройте Swagger UI в браузере:
```
http://localhost:5149/swagger
```

### 2. Зарегистрируйте администратора:

**Endpoint**: `POST /api/Auth/register`

**Body**:
```json
{
  "username": "admin",
  "email": "admin@example.com",
  "password": "Admin123!",
  "role": "Admin"
}
```

### 3. Войдите в систему:

**Endpoint**: `POST /api/Auth/login`

**Body**:
```json
{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```

**Ответ** будет содержать токен:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "role": "Admin"
}
```

### 4. Авторизуйтесь в Swagger:

1. Скопируйте значение `token` из ответа
2. Нажмите кнопку **"Authorize"** в правом верхнем углу Swagger UI
3. Введите: `Bearer ВАШ_ТОКЕН` (не забудьте слово "Bearer" и пробел)
4. Нажмите **"Authorize"**

### 5. Создайте товар с категорией:

**Endpoint**: `POST /api/Admin/products`

**Body**:
```json
{
  "name": "iPhone 15 Pro",
  "description": "Новейший смартфон от Apple",
  "price": 89990,
  "quantity": 15,
  "category": 5
}
```

**Категории** (значения для поля `category`):
- `0` - Home (Дом)
- `1` - Garden (Сад)
- `2` - Clothing (Одежда)
- `3` - Footwear (Обувь)
- `4` - Food (Еда)
- `5` - Electronics (Техника)

### 6. Протестируйте поиск и фильтрацию:

**Получить все товары категории "Техника":**
```
GET /api/Products?category=5
```

**Поиск товаров с "iPhone" в названии:**
```
GET /api/Products?search=iPhone
```

**Товары в наличии в диапазоне цен 50000-100000:**
```
GET /api/Products?inStock=true&minPrice=50000&maxPrice=100000
```

**Комбинированный запрос:**
```
GET /api/Products?search=phone&category=5&inStock=true&minPrice=10000&maxPrice=100000
```

## 🛠️ Полезные команды:

### Остановить проект:
Нажмите `Ctrl+C` в терминале

### Запустить проект снова:
```bash
cd Eshop.Api
dotnet run
```

### Просмотреть логи:
Логи сохраняются в папке `Eshop.Api/Logs/`

### Подключиться к базе данных:
```bash
psql -d eshop
```

Полезные SQL команды:
```sql
-- Посмотреть все товары
SELECT * FROM "Products";

-- Посмотреть пользователей
SELECT * FROM "Users";

-- Посмотреть примененные миграции
SELECT * FROM "__EFMigrationsHistory";
```

## 📊 Структура базы данных:

После применения миграций созданы следующие таблицы:
- `Users` - пользователи
- `Products` - товары (с полем `Category`)
- `Carts` - корзины
- `CartItems` - товары в корзинах
- `Orders` - заказы
- `OrderItems` - товары в заказах
- `ProcessedFilesLog` - лог обработанных Excel файлов

## 🎉 Готово!

Ваш проект Eshop полностью настроен и работает с новыми функциями:
- ✅ Категории товаров
- ✅ Поиск по названию
- ✅ Фильтрация по категориям
- ✅ Фильтрация по наличию
- ✅ Фильтрация по диапазону цен
- ✅ Комбинированная фильтрация

Все endpoints доступны через Swagger UI для удобного тестирования!
