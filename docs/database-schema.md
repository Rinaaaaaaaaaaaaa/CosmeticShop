# Схема базы данных

База данных создаётся через Entity Framework Core + SQLite. Файл БД хранится в `%LOCALAPPDATA%\CosmeticShop\cosmeticshop.db`.

## Таблицы

### Products

| Поле | Тип | Описание |
|---|---|---|
| Id | INTEGER PRIMARY KEY | Идентификатор товара |
| Name | TEXT NOT NULL | Название товара |
| Category | TEXT NOT NULL | Категория |
| Brand | TEXT NOT NULL | Бренд / производитель |
| Article | TEXT | Артикул |
| Description | TEXT | Описание |
| Price | TEXT | Цена (decimal хранится как TEXT в SQLite) |
| StockQuantity | INTEGER | Остаток на складе |
| ExpiryDate | TEXT | Дата окончания срока годности |
| Unit | TEXT | Единица измерения |
| CreatedAt | TEXT | Дата создания записи |

### Sales

| Поле | Тип | Описание |
|---|---|---|
| Id | INTEGER PRIMARY KEY | Идентификатор продажи |
| SaleDate | TEXT | Дата продажи |
| TotalAmount | TEXT | Сумма продажи |
| Comment | TEXT | Комментарий |
| CreatedAt | TEXT | Дата создания записи |

### SaleItems

| Поле | Тип | Описание |
|---|---|---|
| Id | INTEGER PRIMARY KEY | Идентификатор строки продажи |
| SaleId | INTEGER NOT NULL | Ссылка на продажу |
| ProductId | INTEGER NOT NULL | Ссылка на товар |
| ProductName | TEXT | Снимок названия товара на момент продажи |
| Quantity | INTEGER | Количество |
| UnitPrice | TEXT | Цена за единицу на момент продажи |

## ER-диаграмма

```mermaid
erDiagram
    PRODUCT ||--o{ SALE_ITEM : "входит в"
    SALE ||--o{ SALE_ITEM : "содержит"

    PRODUCT {
        int Id PK
        string Name
        string Category
        string Brand
        string Article
        string Description
        decimal Price
        int StockQuantity
        date ExpiryDate
        string Unit
        datetime CreatedAt
    }

    SALE {
        int Id PK
        date SaleDate
        decimal TotalAmount
        string Comment
        datetime CreatedAt
    }

    SALE_ITEM {
        int Id PK
        int SaleId FK
        int ProductId FK
        string ProductName
        int Quantity
        decimal UnitPrice
    }
```

## Целостность данных

- `SaleItem.SaleId` связан с `Sale.Id` через `ON DELETE CASCADE`.
- `SaleItem.ProductId` связан с `Product.Id` через `ON DELETE RESTRICT`, поэтому товар, участвовавший в продаже, нельзя удалить.
- Списание остатка выполняется в транзакции вместе с созданием продажи.
