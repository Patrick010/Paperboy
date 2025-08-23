# Project API Endpoints Reference

## Overview

This file lists all public API endpoints for the JellyNews Plugin. It provides a high-level reference for developers, operators, and auditors.

### Notes:

-   This plugin exposes its endpoints under the path `/Smtp`.
-   All endpoints require Administrator-level elevation, enforced by the `[Authorize(Policy = Policies.RequiresElevation)]` attribute in the controller.

---

## JellyNews Plugin API Endpoints

### `Smtp`
| Method | Path | Summary | Auth Required |
|---|---|---|---|
| POST | `/Smtp/SendTestMail` | Sends a plain-text test email to the configured recipients to verify SMTP settings. | Yes |
| POST | `/Smtp/SendSmtp` | Triggers the generation and sending of the JellyNews email. This is the same action performed by the scheduled task. | Yes |

---
