# Plugin Bot „Плъги“ – AI асистент с разширения

Проектна работа по ООП в C# · XI клас · **Тема 9: AI асистент с разширения (Plugin Bot)**

Конзолен чатбот, чиито способности са отделни **умения (плъгини)**: шеги, валути, температура,
времето, час и дата, напомняния, викторина, монета/зар, помощ. Ново умение се добавя, като се
напише **само един нов клас**. Ботът го открива сам при следващото стартиране, без да се
променя нито ред от останалия код (принцип „отворен/затворен“).

```
==============================================
   Плъги – AI асистент с разширения
   Заредени умения: 10. Напиши „помощ“ или /помощ
==============================================
Ти> колко са 100 лева в евро
Плъги [Валути]> 100 BGN = 51,13 EUR
Ти> 36.6 c в f
Плъги [Температура]> 36,6 °C = 97,88 °F. Жега! Пий вода.
Ти> напомни ми след 15 секунди да поздравя публиката
Плъги [Напомняния]> Добре! Ще ти напомня в 10:15:42: поздравя публиката
  >>> НАПОМНЯНЕ: поздравя публиката <<<
```

## Стартиране

Нужен е [.NET 8 SDK](https://dotnet.microsoft.com/download) (или по-нов).

```bash
cd src/PluginBot
dotnet run
```

Тестове (xUnit, 32 теста):

```bash
dotnet test
```

Във VS Code: **File → Open Folder** → папката `PluginBot`, после **Terminal → New Terminal** и `dotnet run --project src/PluginBot`.

## Работа с Git

Кодът е в GitHub: <https://github.com/petevmiroslav5-pixel/PluginBot>

Заданието изисква **Git + GitHub и поне 5 смислени къмита**. Проектът е писан на стъпки и след
всяка завършена част има къмит, затова историята в GitHub показва как ботът расте: модели →
интерфейси → базов клас → умения → конвертори → умения с памет → бот, запис, конзола → тестове →
документация.

Правила, които са спазени:

* къмитва се само код, който се компилира (`dotnet build` без грешки);
* съобщението казва **какво** е добавено (не „update“ или „fix“);
* `bin/`, `obj/` и `data/` не се къмитват (`.gitignore` ги пропуска).

## Какво може ботът

| Умение | Пример |
|---|---|
| Поздрави | `здравей`, `как си` |
| Шеги | `разкажи виц` |
| Валути | `колко са 100 лева в евро`, `50 usd в eur` |
| Температура | `36.6 c в f`, `300 k в c` |
| Времето (симулирано) | `какво е времето в Пловдив` |
| Час и дата | `колко е часът` |
| Напомняния | `напомни ми след 10 минути да пия вода`, `напомни ми в 18:30 да се обадя`, `покажи напомнянията` |
| Викторина | `викторина` (после отговори с 1–4, `стоп` за край) |
| Монета и зар | `хвърли монета`, `хвърли зар` |
| Помощ | `помощ` |

Команди на конзолата:

| Команда | Действие |
|---|---|
| `/умения` | всички умения + клас, наследяване и интерфейси на всяко |
| `/кой <текст>` | **демо на полиморфизма**: всяко умение казва дали може да отговори |
| `/статистика` | най-използвани умения (LINQ) + въпроси без отговор (идеи за нови умения) |
| `/история [дума]` | последните съобщения или търсене |
| `/запази` | запис в `data/bot-data.json` |
| `/изход` | запазва и излиза |

## Структура

```
PluginBot/
├── PluginBot.sln
├── README.md
├── docs/
│   ├── UML.md                          ← диаграма на класовете (Mermaid)
│   ├── Описание_ООП.md                 ← как е приложен всеки принцип (1–2 стр.)
│   └── Презентация.md                  ← план и текст за 10-минутната презентация
├── src/PluginBot/
│   ├── Program.cs              ← сглобява всичко
│   ├── Interfaces/             ← ISkill, IPersistable, IInteractiveSkill, ITimedSkill
│   ├── Skills/Base/            ← BaseSkill, ConverterSkill, StatefulSkill<T> (абстрактни)
│   ├── Skills/                 ← 9 конкретни умения
│   ├── Models/                 ← SkillResult, ChatMessage, Reminder, QuizQuestion, …
│   ├── Exceptions/             ← SkillException, InvalidSkillInputException, …
│   ├── Services/               ← ChatBot, SkillRegistry, SkillLoader, StorageService, StatisticsService
│   ├── Helpers/                ← TextHelper, TypeNames
│   ├── UI/                     ← ConsoleUI
│   └── SampleData/             ← примерни данни за първо стартиране
└── tests/PluginBot.Tests/      ← xUnit тестове
```

## Покритие на изискванията от заданието

| № | Изискване | Къде |
|---|---|---|
| 1 | ≥ 8 класа в папки/namespaces | 35+ типа в 8 папки |
| 2 | Абстрактен клас с абстрактен и виртуален метод | `BaseSkill`: abstract `Handle()`, virtual `CanHandle()`, `Priority`, `GetExamples()` |
| 3 | Йерархия с ≥ 3 нива | `BaseSkill → ConverterSkill → CurrencyConverterSkill` и `BaseSkill → StatefulSkill<T> → ReminderSkill` |
| 4 | ≥ 2 интерфейса, клас с > 1 интерфейс | 4 интерфейса; `ReminderSkill`: ISkill + IPersistable + ITimedSkill; `QuizSkill`: ISkill + IPersistable + IInteractiveSkill |
| 5 | Полиморфизъм през обща колекция | `List<ISkill>` в `SkillRegistry`; `ChatBot.Process()` вика `skill.Execute()`; `/кой` вика `CanHandle()` на всички |
| 6 | Капсулация | private полета, валидация в `Reminder`, `QuizQuestion`, `QuizStats`, `ChatMessage`; `IReadOnlyList` навън |
| 7 | try/catch + собствено изключение | `SkillException` и наследниците му; `StorageException`; try/catch в `ChatBot`, `ConsoleUI`, `StorageService` |
| 8 | Запис/четене във файл | `StorageService` (JSON, System.Text.Json) |
| 9 | Колекции и LINQ | `StatisticsService`, `SkillLoader`, `ChatBot.SelectSkill()`, `ReminderSkill` |
| 10 | override `ToString()` + pattern matching | `ToString()` в 7 класа; `switch` по тип в `ConsoleUI.Describe()`, `is BaseSkill b` в `HelpSkill`, property pattern в `ChatBot.SelectSkill()` |

**Бонуси:** unit тестове (xUnit), generics (`StatefulSkill<TState>`, `GetSkillsOf<T>()`),
SOLID (Open/Closed, Single Responsibility, Interface Segregation, Dependency Inversion), reflection за автоматично зареждане на плъгини.

## Как се добавя ново умение (за 2 минути)

Създайте файл `src/PluginBot/Skills/ComplimentSkill.cs`:

```csharp
using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

public class ComplimentSkill : BaseSkill
{
    public ComplimentSkill()
        : base("Комплименти", "Казва нещо мило", "комплимент", "похвали")
    {
    }

    protected override SkillResult Handle(string input) =>
        SkillResult.Ok("Днес кодът ти се компилира от първия път!");
}
```

Стартирайте отново. Новото умение вече е в `помощ` и `/умения`.
