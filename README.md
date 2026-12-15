# CosmeticShop — «Магазин косметики с учётом продаж товаров»

Курсовой проект по дисциплине «Разработка программных модулей».

WPF-приложение для продавца косметического магазина: каталог товаров, карточка товара, оформление продажи со списанием остатков, отчёты по остаткам и срокам годности, импорт товаров из CSV.

## Технологии

- .NET 8, C# 12
- WPF
- MVVM: CommunityToolkit.Mvvm
- Entity Framework Core 8 + SQLite
- xUnit для unit-тестов

## Возможности

- Каталог товаров с поиском и фильтрами по категории, бренду и наличию на складе.
- Добавление, редактирование и удаление товаров.
- Карточка товара: цена, остаток, срок годности, единица измерения, описание.
- Оформление продажи: выбор товаров, количества, даты и комментария; автоматическое списание остатков в транзакции.
- История продаж: фильтрация по периоду, просмотр состава и суммы каждой продажи.
- Отчёты: заканчивающиеся остатки и товары с истекающим сроком годности.
- Импорт товаров из CSV-файла с пропуском ошибочных строк.
- Валидация ввода и понятные сообщения об ошибках.
- Unit-тесты для сервисов каталога, продаж, отчётов и CSV-импорта.

## Требования

- Windows 10/11
- .NET 8 SDK
- Git

Отдельная СУБД не нужна: используется файл SQLite.

## Запуск

```bat
git clone https://github.com/Rinaaaaaaaaaaaaa/CosmeticShop.git
cd CosmeticShop
dotnet run --project CosmeticShop/CosmeticShop.csproj
```

При первом запуске база `cosmeticshop.db` создаётся автоматически в папке пользователя:

```text
%LOCALAPPDATA%\CosmeticShop\cosmeticshop.db
```

## Тесты

```bat
dotnet test CosmeticShop.sln
```

## Публикация

Обычная публикация:

```bat
dotnet publish CosmeticShop/CosmeticShop.csproj -c Release
```

Публикация под Windows x64:

```bat
dotnet publish CosmeticShop/CosmeticShop.csproj -c Release -r win-x64 --self-contained true
```

## Формат CSV для импорта

Поддерживаются заголовки на русском или английском, разделитель `;` или `,`.

```csv
Name;Category;Brand;Article;Description;Price;StockQuantity;ExpiryDate;Unit
Крем для лица;Уход за лицом;Nivea;N-100;Увлажняющий крем;450;10;31.12.2027;шт
```

Обязательные поля: название, категория, бренд, цена, остаток. Дата окончания срока годности необязательна.

## Структура проекта

```text
CosmeticShop/
  App.xaml                 запуск приложения и стили
  MainWindow.xaml          главный экран каталога
  Models/                  Product, Sale, SaleItem
  Data/                    ShopDbContext, DatabaseInitializer
  Services/                ProductService, SaleService, ReportService, CsvImportService
  ViewModels/              MVVM ViewModels
  Views/                   окна карточки товара, продажи, истории продаж и отчётов
CosmeticShop.Tests/        xUnit-тесты критической логики
legacy/                    предыдущая версия лабораторной работы, сохранена для истории
```

## Документация

- `docs/superpowers/specs/2026-12-09-cosmetic-shop-design.md` — дизайн проекта.
- `docs/superpowers/plans/2026-12-09-cosmetic-shop-implementation.md` — план реализации.
- `docs/database-schema.md` — схема базы данных.
- `docs/architecture.md` — архитектура MVVM и поток данных.
- `docs/presentation.md` — доклад на 7 минут, сценарий демонстрации и ответы на вопросы.
