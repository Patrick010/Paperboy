# Project API Endpoints Reference

## Overview

This file lists all public API endpoints for the Paperboy Plugin. It provides a high-level reference for developers, operators, and auditors.

### Notes:

-   The configuration endpoints are exposed under the path `/Paperboy/Configuration`.
-   The image proxy endpoint is exposed under `/Paperboy/Image`.
-   All configuration endpoints require Administrator-level elevation.

---

## Configuration API (`/Paperboy/Configuration`)

| Method | Path | Summary | Auth Required |
|---|---|---|---|
| GET | `/Libraries` | Fetches a list of all available media libraries (virtual folders) with their name and ID. | Yes |
| POST | `/CatchUp` | Scans all items in the monitored libraries and adds them to the scan history, effectively marking them as "seen". | Yes |
| POST | `/Test` | Sends a simple test email to the configured recipients to verify SMTP settings and the image proxy. | Yes |
| POST | `/Reset` | Deletes the plugin's entire database (`paperboy.db`), resetting all scan history. | Yes |
| POST | `/Random10` | A testing utility that adds 10 random items from monitored libraries to the pending newsletter queue. | Yes |

## Image Proxy API (`/Paperboy/Image`)

| Method | Path | Summary | Auth Required |
|---|---|---|---|
| GET | `/Image` | Serves a specific item's poster image. This endpoint is public so that email clients can access it. | No |
