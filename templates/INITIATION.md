# Project Documentation Initiation Guide

## 1. Purpose
This document outlines the standard process for initiating the documentation for a new project using this template repository. Following this process ensures that all new projects start with a consistent, robust, and traceable documentation structure.

## 2. The Golden Rule: Use the Templates
The `templates/` directory is the single source of truth for all standard project documents. **Do not create documentation from scratch.** Always start by copying from the `templates/` directory.

## 3. Initiation Process

### Step 1: Copy Templates to the `project/` Directory
Your first step is to populate the `project/` directory with a full set of documentation.

1.  Review the full list of available templates in `templates/`.
2.  Copy all relevant templates into the `project/` directory, maintaining the subdirectory structure (e.g., `templates/logs/` -> `project/logs/`).
    *   **Note:** Not all templates may be applicable to every project. For example, if your project does not have a complex audit requirement, you may not need the files from `templates/audit/`. Use your judgment.

### Step 2: Populate the Placeholders
Once the files are copied, you must populate the placeholder values.

1.  Perform a project-wide search for the placeholder `<PROJECT_NAME>`.
2.  Replace all instances of `<PROJECT_NAME>` with the official name of your new project.
3.  Review each document for other placeholders (e.g., `<DATE>`, `<TEAM_MEMBER>`, `<STAKEHOLDER_ROLE>`) and fill them in with the correct information for your project.

### Step 3: Update the Project Registry
The `project/PROJECT_REGISTRY.md` is the master index for your documentation.

1.  Review the `project/PROJECT_REGISTRY.md` file.
2.  Ensure that all the documents you have created in the `project/` directory are correctly listed.
3.  If you have chosen not to include certain documents (e.g., the audit files), you may remove their entries from the registry to reflect the actual state of your project's documentation.

## 4. Next Steps
Once your documentation is initiated, the `project/ONBOARDING.md` file becomes the primary entry point for any new developer joining the project. It will guide them through the structure you have just created.
---
