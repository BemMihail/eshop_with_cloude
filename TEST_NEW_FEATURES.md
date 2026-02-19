# 🧪 Тестирование новых функций Eshop

## Пошаговая инструкция по проверке категорий, поиска и фильтрации

### Шаг 1: Откройте Swagger UI

Откройте в браузере: **http://localhost:5149/swagger**

Вы увидите список всех доступных API endpoints.

---

### Шаг 2: Зарегистрируйте администратора

1. Найдите раздел **Auth** и откройте `POST /api/Auth/register`
2. Нажмите **"Try it out"**
3. Вставьте в поле Request body:

```json
{
  "username": "admin",
  "email": "admin@example.com",
  "password": "Admin123!",
  "role": "Admin"
}
```

4. Нажмите **"Execute"**
5. Вы должны увидеть ответ с кодом **200** и сообщением об успешной регистрации

---

### Шаг 3: Войдите в систему

1. Откройте `POST /api/Auth/login`
2. Нажмите **"Try it out"**
3. Вставьте:

```json
{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```

4. Нажмите **"Execute"**
5. **ВАЖНО**: Скопируйте значение `token` из ответа (длинная строка)

Пример ответа:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjEyMzQ1Njc4LTEyMzQtMTIzNC0xMjM0LTEyMzQ1Njc4OTAxMiIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6ImFkbWluQGV4YW1wbGUuY29tIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6ImFkbWluIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJleHAiOjE3MDg0NTY3ODksImlzcyI6IkVzaG9wQXBpIiwiYXVkIjoiRXNob3BDbGllbnQifQ.abcdefghijklmnopqrstuvwxyz1234567890",
  "username": "admin",
  "role": "Admin"
}
```

---

### Шаг 4: Авторизуйтесь в Swagger

1. Нажмите кнопку **"Authorize"** в правом верхнем углу страницы (иконка замка)
2. В поле **Value** введите: `Bearer ВАШ_ТОКЕН`
   
   **ВАЖНО**: Не забудьте слово `Bearer` и пробел перед токеном!
   
   Пример:
   ```
   Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjEyMzQ1Njc4LTEyMzQtMTIzNC0xMjM0LTEyMzQ1Njc4OTAxMiIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6ImFkbWluQGV4YW1wbGUuY29tIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6ImFkbWluIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJleHAiOjE3MDg0NTY3ODksImlzcyI6IkVzaG9wQXBpIiwiYXVkIjoiRXNob3BDbGllbnQifQ.abcdefghijklmnopqrstuvwxyz1234567890
   ```

3. Нажмите **"Authorize"**
4. Нажмите **"Close"**

Теперь все защищенные endpoints доступны!

---

## 🎯 Тестирование новых функций

### ✅ Функция 1: Создание товаров с категориями

1. Найдите раздел **Admin** и откройте `POST /api/Admin/products`
2. Нажмите **"Try it out"**
3. Создайте несколько товаров в разных категориях:

**Товар 1 - Техника (Electronics = 5):**
```json
{
  "name": "Телефон iPhone 15 Pro",
  "description": "Смартфон Apple с процессором A17 Pro",
  "price": 89990,
  "quantity": 10,
  "category": 5
}
```

**Товар 2 - Одежда (Clothing = 2):**
```json
{
  "name": "Футболка Nike",
  "description": "Спортивная футболка из хлопка",
  "price": 2500,
  "quantity": 50,
  "category": 2
}
```

**Товар 3 - Обувь (Footwear = 3):**
```json
{
  "name": "Кроссовки Adidas",
  "description": "Беговые кроссовки",
  "price": 7500,
  "quantity": 30,
  "category": 3
}
```

**Товар 4 - Еда (Food = 4):**
```json
{
  "name": "Шоколад Milka",
  "description": "Молочный шоколад 100г",
  "price": 150,
  "quantity": 0,
  "category": 4
}
```

**Товар 5 - Техника (Electronics = 5):**
```json
{
  "name": "Samsung Galaxy S24",
  "description": "Флагманский смартфон Samsung",
  "price": 79990,
  "quantity": 15,
  "category": 5
}
```

**Товар 6 - Дом (Home = 0):**
```json
{
  "name": "Лампа настольная",
  "description": "LED лампа для рабочего стола",
  "price": 3500,
  "quantity": 20,
  "category": 0
}
```

4. Для каждого товара нажимайте **"Execute"** и проверяйте, что ответ **201 Created**

---

### ✅ Функция 2: Поиск по названию товара

1. Найдите раздел **Products** и откройте `GET /api/Products`
2. Нажмите **"Try it out"**

**Тест 1: Поиск "phone"**
- В поле `search` введите: `phone`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Должны вернуться iPhone 15 Pro и Samsung Galaxy S24

**Тест 2: Поиск "samsung"**
- В поле `search` введите: `samsung`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Должен вернуться только Samsung Galaxy S24

**Тест 3: Поиск "шоколад"**
- В поле `search` введите: `шоколад`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Должен вернуться Шоколад Milka

---

### ✅ Функция 3: Фильтрация по категории

**Тест 1: Только техника (Electronics = 5)**
- В поле `category` выберите: `5`
- Нажмите **"Execute"**
- **Ожидаемый результат**: iPhone 15 Pro и Samsung Galaxy S24

**Тест 2: Только одежда (Clothing = 2)**
- В поле `category` выберите: `2`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Футболка Nike

**Тест 3: Только обувь (Footwear = 3)**
- В поле `category` выберите: `3`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Кроссовки Adidas

---

### ✅ Функция 4: Фильтрация по наличию

**Тест: Только товары в наличии**
- Установите `inStock` в `true`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Все товары кроме "Шоколад Milka" (у него quantity = 0)

---

### ✅ Функция 5: Фильтрация по диапазону цен

**Тест 1: Цены от 1000 до 10000**
- `minPrice`: `1000`
- `maxPrice`: `10000`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Футболка Nike, Кроссовки Adidas, Лампа настольная

**Тест 2: Цены выше 50000**
- `minPrice`: `50000`
- Нажмите **"Execute"**
- **Ожидаемый результат**: iPhone 15 Pro и Samsung Galaxy S24

**Тест 3: Цены до 500**
- `maxPrice`: `500`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Шоколад Milka

---

### ✅ Функция 6: Комбинированная фильтрация

**Тест 1: Техника в наличии дешевле 85000**
- `category`: `5`
- `inStock`: `true`
- `maxPrice`: `85000`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Только Samsung Galaxy S24

**Тест 2: Поиск "phone" в категории "Техника" в наличии**
- `search`: `phone`
- `category`: `5`
- `inStock`: `true`
- Нажмите **"Execute"**
- **Ожидаемый результат**: iPhone 15 Pro и Samsung Galaxy S24

**Тест 3: Товары от 2000 до 8000 в наличии**
- `inStock`: `true`
- `minPrice`: `2000`
- `maxPrice`: `8000`
- Нажмите **"Execute"**
- **Ожидаемый результат**: Футболка Nike, Кроссовки Adidas, Лампа настольная

---

## 📊 Проверка в базе данных

Если хотите посмотреть данные напрямую в базе:

```bash
# Подключиться к базе данных
psql -d eshop

# Посмотреть все товары с категориями
SELECT "Id", "Name", "Price", "Quantity", "Category" FROM "Products";

# Выйти
\q
```

---

## 🎉 Результат

Если все тесты прошли успешно, значит все новые функции работают корректно:

✅ Категории товаров (6 категорий: Дом, Сад, Одежда, Обувь, Еда, Техника)  
✅ Поиск по названию (вхождение подстроки, регистронезависимый)  
✅ Фильтрация по категории  
✅ Фильтрация по наличию  
✅ Фильтрация по диапазону цен  
✅ Комбинированная фильтрация (все фильтры работают вместе)

---

## 💡 Дополнительно

### Значения категорий:
- `0` - Home (Дом)
- `1` - Garden (Сад)
- `2` - Clothing (Одежда)
- `3` - Footwear (Обувь)
- `4` - Food (Еда)
- `5` - Electronics (Техника)

### Примеры URL для прямых запросов:
```
http://localhost:5149/api/Products
http://localhost:5149/api/Products?search=phone
http://localhost:5149/api/Products?category=5
http://localhost:5149/api/Products?inStock=true
http://localhost:5149/api/Products?minPrice=1000&maxPrice=10000
http://localhost:5149/api/Products?search=phone&category=5&inStock=true&minPrice=50000&maxPrice=100000
```

Все готово для тестирования! 🚀
