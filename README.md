# .NET CI with GitHub Actions

![.NET Build and Test](https://github.com/LikaMart/DotNet-CI-Actions/actions/workflows/dotnet.yml/badge.svg)

დავალება: შექმენით რეპოზიტორი და დაამატეთ YML ფაილი, რომელიც ავტომატურად შეამოწმებს,
იბილდება თუ არა .NET პროექტი, და გაუშვებს ტესტებს.

## სტრუქტურა
```
CiDemo.sln
src/CiDemo/                  კლასების ბიბლიოთეკა (Calculator, GradeService)
tests/CiDemo.Tests/          xUnit ტესტები (17 ტესტი)
.github/workflows/dotnet.yml GitHub Actions workflow
```

## როგორ მუშაობს workflow
`dotnet.yml` ეშვება ყოველ `push`-ზე და `pull request`-ზე `main` branch-ში (ან ხელით, Actions ტაბიდან).

| ნაბიჯი | ბრძანება | რას ამოწმებს |
|--------|----------|--------------|
| Checkout | `actions/checkout@v4` | კოდის ჩამოტვირთვა |
| Setup .NET | `actions/setup-dotnet@v4` | .NET 8 SDK |
| Restore | `dotnet restore` | NuGet პაკეტები |
| Build | `dotnet build -c Release` | კომპილირდება თუ არა პროექტი |
| Test | `dotnet test` | გადის თუ არა ყველა ტესტი |
| Upload | `actions/upload-artifact@v4` | ტესტების შედეგის ფაილი (.trx) |

თუ ბილდი ან რომელიმე ტესტი ჩავარდება, workflow წითლდება ❌, თუ ყველაფერი კარგადაა, მწვანდება ✅.

## ლოკალურად გაშვება
```bash
dotnet build
dotnet test
```
