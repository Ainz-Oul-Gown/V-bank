# V-bank («Влад - банк»)

Десктопное приложение на **C# / WPF (.NET Framework 4.7.2)** и **MS SQL Server** для ведения учёта клиентов, займов и финансовых операций.

Изначально создавалось как фановый проект, но использовалось на практике для реального учёта займов и платежей.

## Функциональность
- **Клиенты (`ClientsPage`):** добавление/управление клиентами, отметка VIP-статуса.
- **Займы (`ZaemPage`):**
  - Для **VIP-клиентов** — расчёт сложного процента (`20%` годовых) по интервалам дней между реальными платежами.
  - Для **обычных клиентов** — расчёт простого процента на остаток и вычет сумм операций.
  - Автоматическое закрытие займа при уходе остатка в ноль.
- **Операции и архив (`OperationsPage`, `ArchiveOperationsPage`):** учёт поступлений и перенос закрытых операций в архив.

## Настройка базы данных
Строка подключения вынесена в `V-bank/App.config` (`connectionStrings` → `V_bankDB`):
```xml
<add name="V_bankDB"
     connectionString="server=localhost\SQLEXPRESS;Trusted_Connection=Yes;Database=V_bankDB;"
     providerName="System.Data.SqlClient" />
```
Укажите свой экземпляр MS SQL Server, создайте таблицы `Clients`, `Zaem`, `Operations`, `ArchiveOperations` и соберите решение `V-bank.sln` в Visual Studio / MSBuild.
