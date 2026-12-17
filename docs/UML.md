# UML диаграма на класовете – Plugin Bot

> GitHub рисува диаграмата автоматично. За картинка за слайд: копирайте кода между ```` ```mermaid ```` и ```` ``` ```` в https://mermaid.live и натиснете **Actions → PNG**.

```mermaid
classDiagram
    direction TB

    class ISkill {
        <<interface>>
        +string Name
        +string Description
        +int Priority
        +CanHandle(string input) bool
        +Execute(string input) SkillResult
    }
    class IPersistable {
        <<interface>>
        +string StorageKey
        +SaveState() string
        +LoadState(string json)
    }
    class IInteractiveSkill {
        <<interface>>
        +bool IsInConversation
        +CancelConversation()
    }
    class ITimedSkill {
        <<interface>>
        +CheckDue(DateTime now) IEnumerable~string~
    }

    class BaseSkill {
        <<abstract>>
        -string[] _keywords
        -int _usageCount
        +int UsageCount
        +virtual int Priority
        +virtual CanHandle(string) bool
        +Execute(string) SkillResult
        #abstract Handle(string) SkillResult
        +virtual GetExamples() IEnumerable~string~
        +override ToString() string
    }
    class ConverterSkill {
        <<abstract>>
        +override CanHandle(string) bool
        #override Handle(string) SkillResult
        #abstract NormalizeUnit(string) string
        #abstract Convert(double, string, string) double
        #virtual FormatResult(...) string
    }
    class StatefulSkill~TState~ {
        <<abstract>>
        #TState State
        +SaveState() string
        +LoadState(string json)
        #virtual OnStateLoaded()
    }

    class CurrencyConverterSkill
    class TemperatureConverterSkill {
        #override FormatResult(...) string
    }
    class ReminderSkill {
        +CheckDue(DateTime) IEnumerable~string~
    }
    class QuizSkill {
        +bool IsInConversation
    }
    class JokeSkill
    class WeatherSkill
    class TimeSkill
    class GreetingSkill
    class HelpSkill
    class CoinFlipSkill

    ISkill <|.. BaseSkill
    ISkill <|.. CoinFlipSkill
    IPersistable <|.. StatefulSkill
    BaseSkill <|-- ConverterSkill
    BaseSkill <|-- StatefulSkill
    BaseSkill <|-- JokeSkill
    BaseSkill <|-- WeatherSkill
    BaseSkill <|-- TimeSkill
    BaseSkill <|-- GreetingSkill
    BaseSkill <|-- HelpSkill
    ConverterSkill <|-- CurrencyConverterSkill
    ConverterSkill <|-- TemperatureConverterSkill
    StatefulSkill <|-- ReminderSkill
    StatefulSkill <|-- QuizSkill
    ITimedSkill <|.. ReminderSkill
    IInteractiveSkill <|.. QuizSkill

    class SkillRegistry {
        -List~ISkill~ _skills
        +Register(ISkill)
        +GetSkillsOf~T~() IEnumerable~T~
        +Search(string) IEnumerable~ISkill~
    }
    class SkillLoader {
        <<static>>
        +DiscoverSkills(Assembly) IReadOnlyList~ISkill~
    }
    class ChatBot {
        -List~ChatMessage~ _history
        +Process(string) BotReply
        +SelectSkill(string) ISkill
        +CheckTimedSkills(DateTime) IReadOnlyList~string~
        +CreateSnapshot() BotData
        +Restore(BotData) IReadOnlyList~string~
    }
    class StorageService {
        +Save(BotData)
        +Load() BotData
    }
    class StatisticsService {
        +GetTopSkills(...) IReadOnlyList~SkillUsage~
        +GetUnansweredQuestions(...) IReadOnlyList~string~
    }
    class ConsoleUI {
        +Run()
    }

    SkillRegistry o-- ISkill : съдържа много
    HelpSkill --> SkillRegistry
    SkillLoader ..> ISkill : открива
    ChatBot --> SkillRegistry
    ChatBot ..> BotData
    ConsoleUI --> ChatBot
    ConsoleUI --> StorageService
    ConsoleUI --> StatisticsService
    StorageService ..> BotData

    class SkillException
    class InvalidSkillInputException
    class DuplicateSkillException
    class StorageException
    Exception <|-- SkillException
    SkillException <|-- InvalidSkillInputException
    SkillException <|-- DuplicateSkillException
    Exception <|-- StorageException
```

## Как се чете диаграмата

| Стрелка | Значение | Пример |
|---|---|---|
| плътна линия с празен триъгълник (`<\|--`) | **наследяване** (клас от клас) | `ConverterSkill` наследява `BaseSkill` |
| пунктир с празен триъгълник (`<\|..`) | **реализация** на интерфейс | `QuizSkill` реализира `IInteractiveSkill` |
| ромб (`o--`) | **агрегация** („съдържа“) | `SkillRegistry` съдържа много `ISkill` |
| плътна стрелка (`-->`) | **асоциация** („пази като поле“) | `ChatBot` има поле `SkillRegistry` |
| пунктирна стрелка (`..>`) | **зависимост** („използва за малко“) | `SkillLoader` създава `ISkill` |

Знаци пред членовете: `+` public, `-` private, `#` protected.

Двете йерархии с по 3 нива:

* `BaseSkill → ConverterSkill → CurrencyConverterSkill / TemperatureConverterSkill`
* `BaseSkill → StatefulSkill<TState> → ReminderSkill / QuizSkill`
