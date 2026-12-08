# CosmeticShop Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Реализовать курсовой WPF-проект «Магазин косметики» по ТЗ с SQLite, MVVM, CRUD, продажами, отчётами, CSV-импортом и unit-тестами.

**Architecture:** WPF-приложение с MVVM через CommunityToolkit.Mvvm; бизнес-логика вынесена в сервисы над EF Core SQLite; UI обращается к сервисам через ViewModel.

**Tech Stack:** .NET 8, C# 12, WPF, CommunityToolkit.Mvvm, Entity Framework Core 8 SQLite, xUnit.

**Spec:** `docs/superpowers/specs/2026-12-09-cosmetic-shop-design.md`

## Global Constraints

- Target framework: `net8.0-windows`.
- WPF: `<UseWPF>true</UseWPF>`.
- MVVM: CommunityToolkit.Mvvm.
- DB: SQLite через EF Core; файл БД создаётся автоматически.
- Все суммы и количества неотрицательные; скидка/цена валидируются до записи.
- Продажа и списание остатка выполняются в одной транзакции.
- UI не падает при ошибках БД/валидации; показывает сообщение.

## Review Focus

- Пустые обязательные поля товара и продажи должны отклоняться с понятной ошибкой.
- Отрицательные цена, количество, скидка должны отклоняться.
- Продажа не должна уходить в минус по остатку.
- CSV с битыми строками не должен ломать весь импорт.
- Ошибка SQLite/файла БД должна превращаться в MessageBox, а не в crash.

---

### Task 1: Solution and project skeleton

**Files:**
- Create: `D:\CosmeticShop\CosmeticShop.sln`
- Create: `D:\CosmeticShop\CosmeticShop\CosmeticShop.csproj`
- Create: `D:\CosmeticShop\CosmeticShop.Tests\CosmeticShop.Tests.csproj`

**Interfaces:**
- Produces solution `CosmeticShop.sln` with projects `CosmeticShop` and `CosmeticShop.Tests`.

- [ ] Create WPF project and test project under `D:\CosmeticShop`.
- [ ] Set app project to `net8.0-windows`, `UseWPF`, `CommunityToolkit.Mvvm`, `Microsoft.EntityFrameworkCore.Sqlite`.
- [ ] Set test project to `net8.0`, `xunit`, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`, project reference to app.
- [ ] Run `dotnet restore` and `dotnet build`.

### Task 2: Domain models and DbContext

**Files:**
- Create: `CosmeticShop/Models/Product.cs`
- Create: `CosmeticShop/Models/Sale.cs`
- Create: `CosmeticShop/Models/SaleItem.cs`
- Create: `CosmeticShop/Data/ShopDbContext.cs`
- Create: `CosmeticShop/Data/DatabaseInitializer.cs`

**Interfaces:**
- Produces `ShopDbContext` with `DbSet<Product> Products`, `DbSet<Sale> Sales`, `DbSet<SaleItem> SaleItems`.
- Produces `DatabaseInitializer.Initialize(ShopDbContext)` for `EnsureCreated` and seed data.

- [ ] Write tests first for product creation and sale stock reduction using SQLite in-memory.
- [ ] Implement entities and context.
- [ ] Implement initializer with sample cosmetics data.
- [ ] Run tests and build.

### Task 3: Services

**Files:**
- Create: `CosmeticShop/Services/ProductService.cs`
- Create: `CosmeticShop/Services/SaleService.cs`
- Create: `CosmeticShop/Services/ReportService.cs`
- Create: `CosmeticShop/Services/CsvImportService.cs`
- Test: `CosmeticShop.Tests/ProductServiceTests.cs`
- Test: `CosmeticShop.Tests/SaleServiceTests.cs`
- Test: `CosmeticShop.Tests/CsvImportServiceTests.cs`
- Test: `CosmeticShop.Tests/ReportServiceTests.cs`

**Interfaces:**
- `ProductService.GetProductsAsync(filter)`, `CreateAsync(product)`, `UpdateAsync(product)`, `DeleteAsync(id)`.
- `SaleService.CreateSaleAsync(saleDate, items)` returns sale id/total; throws validation exception on insufficient stock.
- `ReportService.GetLowStockAsync(threshold)`, `GetExpiringSoonAsync(days)`.
- `CsvImportService.ImportAsync(path)` returns imported/skipped counts.

- [ ] Write failing tests for CRUD validation, sale transaction, reports, CSV import.
- [ ] Implement services minimally to pass tests.
- [ ] Run `dotnet test`.

### Task 4: MVVM UI

**Files:**
- Create: `CosmeticShop/ViewModels/MainViewModel.cs`
- Create: `CosmeticShop/ViewModels/ProductEditViewModel.cs`
- Create: `CosmeticShop/ViewModels/SaleViewModel.cs`
- Create: `CosmeticShop/Views/ProductEditWindow.xaml`
- Create: `CosmeticShop/Views/SaleWindow.xaml`
- Create: `CosmeticShop/Views/ReportsWindow.xaml`
- Modify: `CosmeticShop/App.xaml`, `CosmeticShop/App.xaml.cs`, `CosmeticShop/MainWindow.xaml`, `CosmeticShop/MainWindow.xaml.cs`

**Interfaces:**
- `MainViewModel` exposes `ObservableCollection<Product> Products`, filters, commands `AddCommand`, `EditCommand`, `DeleteCommand`, `ImportCsvCommand`, `SellCommand`, `ReportsCommand`, `RefreshCommand`.
- Windows use services through ViewModels; no DB calls directly in code-behind except wiring.

- [ ] Implement main catalog screen with search/filter controls and product grid.
- [ ] Implement product edit window.
- [ ] Implement sale window with selected products/quantity/date.
- [ ] Implement reports window.
- [ ] Add basic styling and Russian labels.

### Task 5: Documentation and verification

**Files:**
- Create/Modify: `README.md`
- Create: `docs/database-schema.md`
- Modify: `CosmeticShop.sln`

- [ ] Write README with requirements, run instructions, tests, publish.
- [ ] Run `dotnet build`, `dotnet test`, `dotnet publish`.
- [ ] Fix all warnings/errors.
- [ ] Make logical local commits for repository history.
