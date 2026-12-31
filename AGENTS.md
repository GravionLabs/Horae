# AGENTS.md

## Commands

- `dotnet restore Horae.slnx`
- `dotnet build Horae.slnx -c Debug`
- `dotnet test Horae.slnx -c Debug`

## Rules

- Use US English in code, tests, docs, XML comments and identifiers.
- Add or update tests in `test/Horae.Tests` when behavior changes. Test methods are named `Method_ShouldDoThing[_Condition]`, and every fixture carries `[Category("UnitTest")]`.
- For a time zone feature, cover daylight saving changes in the tests and keep time zone IDs portable between Linux and Windows.
- Prefer file-scoped namespaces and expression-bodied members. Place `using` directives outside the namespace, leave out an unnecessary `this.`, and check for null with `is null` and `is not null`.
- Keep the XML docs of the public API up to date.
- No decorative separator comments (`// ---`, `// ===`, `// ──`) and no "Arrange/Act/Assert" comments in tests.
