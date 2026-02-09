---
description: Standards for code documentation in the Carsties project
---

# Documentation Standards

All code in the **Carsties** project must follow these documentation rules:

1. **Always Document**: Every new file, class, method, and significant logic block must be accompanied by comments explaining its purpose and functionality.
2. **Language**: All documentation, comments, and project-related text must be written in **English**.
3. **Comprehensive Explanations**: Comments should not just restate the code, but explain *why* something is being done and *how* it fits into the larger system.
4. **Line-by-Line Documentation (CRITICAL)**: **Every single line of code** must have an inline comment explaining its meaning and purpose. This is a mandatory requirement for all files.
5. **Formatting**:
    - Use `///` XML comments for classes, interfaces, and methods in C#.
    - Use `//` for internal logic comments (every line).
    - Use `<!-- -->` for XML/csproj files (every line).
