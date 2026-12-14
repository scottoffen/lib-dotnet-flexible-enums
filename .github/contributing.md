# Contributing to FlexibleEnums

We absolutely want to hear from you! **Your involvement makes FlexibleEnums better** by improving usability, quality, and adoption. Our goal is to be responsive and transparent stewards of the project. Following these guidelines will help us help you.

## How to Get Help

Many issues created on open source projects turn out to be usage questions rather than bugs or feature requests. Start with the [official documentation](https://scottoffen.github.io/lib-dotnet-flexible-enums). If it doesn't answer your question, open an issue using the **Question** template, which applies the `question` label.

To avoid confusion: **usage questions opened with the bug report or feature request templates will be closed.**

## Getting Off to a Good Start

Whether reporting a bug or asking a question, always include enough context to get meaningful help:

* Use a descriptive title and clear description.
* Provide details: OS + version, .NET version, FlexibleEnums version.
* For interoperability issues, include details about other frameworks/tools in use (logging, DI libraries, IDE, etc.).
* Share the minimum code needed to reproduce the behavior.
* Add screenshots or repo links where useful.

## Feature Requests

Got an idea? Open a feature request issue and describe the problem it solves before the solution you have in mind.

When proposing features, we want to ensure we are **focused on solving problems, not attacking symptoms**, while staying true to FlexibleEnums's guiding principles: **fast, unopinionated, minimalist**. In a word: **simple.**

Feature requests are discussed in the issue itself.

## Issue Management

Issues are for things that can be **fixed, added, resolved, or implemented**, and for usage questions that the documentation does not answer.

### Issues That Can't or Won't Be Fixed

Some reports are too vague, undefined, or out of scope. In those cases, we'll ask you to clarify what "done" looks like. If the goal remains undefined or unachievable (e.g., outside FlexibleEnums's vision), the issue will be closed.

### Abandoned Issues

If maintainers request more information, the issue will be labeled `more-information-needed`.

* If no response is received within **1 week or less**, we'll send a reminder.
* If no response after **30 days or more**, the issue will be closed.

## Coding Conventions

FlexibleEnums is written in C#. The repository includes a comprehensive [`.editorconfig`](../.editorconfig) file that defines code style, formatting, and naming conventions across the project, as well as consistent rules for indentation, naming, style preferences, and analyzer severities.

* Prefer **[readable code](https://www.amazon.com/Art-Readable-Code-Practical-Techniques/dp/0596802293) > rigid convention.**
* Follow [Microsoft's C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions).
  * We may override conventions if it improves readability.
* All changes must include or update **unit tests**.

  * We use [xUnit](https://www.nuget.org/packages/xunit), [Shouldly](https://www.nuget.org/packages/Shouldly), and [Moq](https://www.nuget.org/packages/Moq).
  * Contributions that don't follow this testing stack will be rejected.

## Pull Requests

When submitting a PR:

* Use a descriptive title.
* Clearly list what you've done.
* Reference the issue it resolves with `Closes #123`.
* Include or update tests.
* Keep commits atomic (one feature/fix per commit).

### Purely Cosmetic PRs

Cosmetic-only changes (whitespace, reformatting, etc.) generally will not be accepted due to the hidden costs:

* They require review.
* They create noise in notifications.
* They pollute git history.

If your editor reformats a file (e.g., whitespace-only changes), please revert those before submitting.

## Documentation Changes

Good documentation is critical to FlexibleEnums's success. Docs are written in [Docusaurus](https://docusaurus.io/) and live in the [docs folder](./docs/). Contributions of clear, concise, and accurate documentation are highly valued.