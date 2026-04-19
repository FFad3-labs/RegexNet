# RegexNet

Custom regex engine implemented using an NFA (Non-deterministic Finite Automaton).

This project is a learning-focused implementation of a regex engine, supporting core regex features such as matching, alternation, grouping, and different matching strategies.

---

## 🚀 Features

* NFA-based matching engine
* Support for:

   * concatenation
   * alternation (`|`)
   * grouping `(...)`
   * repetition (`*`, `+`)
* Greedy and lazy matching strategies
* Overlapping / non-overlapping match modes
* Capture groups

---

## 📦 Project Structure

* `src/RegexNet.Core` – core regex engine implementation
* `tests/` – unit and integration tests
* `samples/` – example usage

---

## 🧪 Example

```csharp
var regex = RegexEngine.Compile("(aa|bb)+");

var matches = regex.Matches("aabbbabbaaabbb");

foreach (var match in matches)
{
    Console.WriteLine(match.Value);
}
```

---

## 🛠️ Getting Started

### Build

```bash
dotnet build
```

### Run tests

```bash
dotnet test
```

---

## 📌 Notes

This is a custom implementation created for learning and experimentation.
It is **not a full replacement** for `System.Text.RegularExpressions`.

---

## 📄 License

MIT (or your choice)
