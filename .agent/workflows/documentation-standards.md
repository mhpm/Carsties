# Documentation Standards

This document outlines the mandatory documentation standards for the Carsties project. All developers MUST adhere to these standards to ensure code maintainability, clarity, and consistency.

## General Principles

1. **Always Document**: Every new file, class, method, and significant logic block must be accompanied by comments explaining its purpose and functionality.
2. **Language**: All documentation, comments, and project-related text must be written in **English**.
3. **Comprehensive Explanations**: Comments should not just restate the code, but explain *why* something is being done and *how* it fits into the larger system.
4. **Comprehensive Documentation**: Every class, method, and significant logic block must be documented.
5. **Line-by-Line Documentation (Logic)**: **Every line of functional code** should have an inline comment explaining its purpose.
6. **No Braces Documentation**: Do not add comments to lines that only contain opening or closing braces (`{`, `}`) or block delimiters. These lines should remain clean.
7. **Legibility & whitespace**: Use blank lines to separate logic blocks, namespaces, and class members to ensure the code remains clean and readable. Do not sacrifice legibility to satisfy the line-by-line comment rule.
8. **Formatting**:
    - Use `///` XML comments for classes, interfaces, and methods in C#.
    - Use `//` for internal logic comments.
    - Use `<!-- -->` for XML/csproj files.
