# Task Completion Checklist

**NOTE: This is a mandatory pre-submit checklist. All applicable steps must be verified before your work is considered complete.**

---

### A. For ALL Changes (including documentation)

#### 1. Task Qualification
- [ ] **Task Readiness Verification:** Manually confirm the task conforms to the template in `[Path to Backlog File]` and meets all readiness criteria in `[Path to Project Initiation Document]` before starting work.

#### 2. Documentation — Mandatory & Verifiable
- [ ] Have all relevant documentation files, identified by consulting the `[Path to Project Registry]`, been updated to reflect the changes made?
- [ ] Have the changes been cross-referenced in the `[Path to Traceability Matrix]` or other relevant tracking documents?
- [ ] Does the commit message clearly explain the "what" and the "why"?
- [ ] **Design Documents**: Update or create design docs if implementation deviates from specs. Include clear architectural change summaries.
- [ ] **Roadmap**: Update the project roadmap if timelines, scope, or priorities change.
- [ ] **User & Operator Guides**: Update user and operator manuals for all functional changes, including API examples.
- [ ] **Changelog**: Add entries reflecting **all** functional changes.
- [ ] For traceability, all documentation changes must be included in the same commit as the code changes they relate to.

---

### B. ONLY If Code Was Modified

#### 1. Security
- [ ] Review code changes for **security risks**: injection, data leaks, improper authentication, unsafe file handling.
- [ ] Ensure any **API key handling** complies with the project's established security policies.
- [ ] Confirm **least-privilege principle** is applied for endpoints, data access, and dependencies.
- [ ] Add or update `[Path to Security Document]` with any new security considerations.
- [ ] Verify any new dependencies or third-party components are vetted for security and properly licensed.

#### 2. Privacy
- [ ] Review code changes for **privacy compliance** (e.g., GDPR, CCPA).
- [ ] Confirm sensitive data is **minimized**, **encrypted** where needed, and **never logged in plain text**.
- [ ] Update `[Path to Privacy Compliance Document]` reflecting new privacy impacts and controls.

#### 3. Code Quality
- [ ] Follow established **naming conventions**, directory structures, and coding style guides.
- [ ] Maintain strict **modularity** and separation of concerns.
- [ ] Ensure complete and correct **type hints** and **docstrings**.
- [ ] Perform **code reviews** with a focus on readability, maintainability, performance, and security.

#### 4. Tests
- [ ] Have the relevant unit or integration tests been run and confirmed to pass?
- [ ] Have new tests been added to cover the changes?
- [ ] For security- or privacy-sensitive features, write **negative tests** simulating invalid inputs or unauthorized access.

---

**Enforcement:**
No task is considered complete unless all applicable checklist items have been addressed. This file is authoritative for the project's Definition of Done.
