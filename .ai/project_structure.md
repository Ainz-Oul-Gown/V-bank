# Структура проекта `V-bank`

```
V-bank/
├── V-bank.sln
├── V-bank/
│   ├── App.config                  # Строка подключения V_bankDB
│   ├── App.xaml / App.xaml.cs
│   ├── MainWindow.xaml(.cs)        # Навигация и DB_V_bank (SqlClient + расчёт процентов)
│   ├── Clients/                    # Страница и окно добавления клиентов
│   ├── OperationsPage.xaml(.cs)    # Операции по займам
│   ├── ZaemPage.xaml(.cs)          # Займы
│   └── Archive/Operations/         # Архив закрытых операций
├── README.md
├── .gitignore
└── .ai/project_structure.md
```
