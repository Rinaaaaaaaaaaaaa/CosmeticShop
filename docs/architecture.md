# Архитектура приложения

## Общая схема

```mermaid
flowchart LR
    UI["WPF Views<br/>MainWindow, ProductEditWindow,<br/>SaleWindow, SalesHistoryWindow, ReportsWindow"]
    VM["ViewModels<br/>MainViewModel, ProductEditViewModel,<br/>SaleViewModel, SalesHistoryViewModel, ReportsViewModel"]
    SVC["Services<br/>ProductService, SaleService,<br/>ReportService, CsvImportService"]
    DB[("SQLite<br/>cosmeticshop.db")]
    EF["EF Core<br/>ShopDbContext"]

    UI --> VM
    VM --> SVC
    SVC --> EF
    EF --> DB
```

## Слои

### Views

XAML-экраны WPF. Содержат только разметку, привязки и минимальную логику открытия окон/диалогов.

- `MainWindow` — каталог товаров, фильтры, кнопки действий.
- `Views/ProductEditWindow` — добавление и редактирование товара.
- `Views/SaleWindow` — оформление продажи.
- `Views/SalesHistoryWindow` — история продаж за выбранный период и состав выбранной продажи.
- `Views/ReportsWindow` — отчёты по остаткам и срокам годности.

### ViewModels

Классы на `CommunityToolkit.Mvvm` реализуют `INotifyPropertyChanged` и `ICommand`. ViewModel не работает с SQL напрямую: он вызывает сервисы и обновляет `ObservableCollection` для UI.

### Services

Тестируемая бизнес-логика без зависимости от WPF:

- `ProductService` — CRUD товаров и фильтрация каталога.
- `SaleService` — создание продажи, проверка остатков, транзакционное списание, запросы истории и деталей продаж.
- `ReportService` — выборки для отчётов.
- `CsvImportService` — разбор CSV и импорт товаров через `ProductService`.

### Data

- `ShopDbContext` — EF Core-контекст.
- `DatabaseInitializer` — создаёт SQLite-файл, применяет схему и заполняет стартовые данные.

## Поток оформления продажи

1. Пользователь выбирает товары и количества в `SaleWindow`.
2. `SaleViewModel` формирует `SaleLineInput`.
3. `SaleService.CreateSale` в транзакции:
   - проверяет дату, наличие строк и количество;
   - проверяет существование товара и достаточность остатка;
   - уменьшает `StockQuantity`;
   - создаёт `Sale` и `SaleItem`;
   - сохраняет изменения.
4. При любой ошибке транзакция откатывается, остатки не меняются.
5. `MainWindow` обновляет каталог после закрытия окна продажи.

## Обработка ошибок

- Сервисы бросают `ArgumentException` для некорректного ввода и `InvalidOperationException` для бизнес-ошибок.
- ViewModel перехватывает исключения и показывает `StatusMessage` или `MessageBox`.
- `App.OnStartup` проверяет создание БД; при ошибке приложение не падает, а показывает сообщение.
