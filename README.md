# Электронная зачётка

Решение для лабораторной работы №7: непрерывная интеграция проекта на C# с помощью GitHub Actions.

- `src/GradeBook.Library` — библиотека классов
- `src/GradeBook.App` — консольное приложение
- `tests/GradeBook.Tests` — модульные тесты
- `.github/workflows` — пайплайны

```bash
dotnet run --project src/GradeBook.App -- "Сивале Ч." 5 4 5
dotnet test
```
