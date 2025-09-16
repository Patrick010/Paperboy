# Jellyfin Paperboy Plugin
<p align='center'>
    <img src='https://github.com/Patrick010/Paperboy/blob/master/logo.png?raw=true'/><br>
</p>
This is my first end-to-end C# project, but I hope you enjoy!

# Current State

**WARNING:** This plugin is currently in an unstable state and is not recommended for production use. It is undergoing a major refactoring to address critical bugs and security vulnerabilities.

# Build

To build the plugin, you will need the .NET 8.0 SDK.

```bash
./build_and_test.sh
```

# Description
This plugin automatically scans your Jellyfin libraries for new media, generates a beautiful HTML newsletter, and sends it to you via email. It's a great way to keep up with your ever-growing collection.

<p align='center'>
    <img src='https://github.com/Patrick010/Paperboy/blob/master/NewsletterExample.png?raw=true'/><br>
</p>

# Image Hosting
The plugin uses a secure, self-hosted image proxy to serve your Jellyfin posters and artwork directly in the email. This is the only image handling method, designed for ease of use and security.

For this to work, your Jellyfin server must be accessible from the internet at the public hostname you provide in the plugin settings.

## Reverse Proxy Configuration
If you use a reverse proxy (like Nginx, Apache, or Caddy), you need to ensure that traffic to the `/Paperboy` path is allowed and forwarded to your Jellyfin instance. For most standard configurations that forward all traffic, this will work out of the box.

**Example Nginx `location` block:**
```nginx
location / {
    proxy_pass http://<your_jellyfin_ip>:<port>;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
}
```

# Workflow & Scheduled Tasks
The plugin uses a two-task system to provide flexibility. You can find these under **Dashboard > Scheduled Tasks**.

1.  **Filesystem Scraper (Run this first):** This task scans the libraries you've selected for new episodes and movies. It compares items against its history and adds anything new to a "pending newsletter" queue.
2.  **Email Paperboy (Run this second):** This task takes all the items in the "pending newsletter" queue, generates the HTML email, sends it to your specified recipients, and then clears the queue.

You can run these tasks manually or set them up on a schedule (e.g., run the scraper every hour, and run the emailer once a day).

# Configuration
All configuration is done on the plugin's settings page.

### General
*   **To Address(es):** A comma-separated list of email addresses that will receive the newsletter.
*   **From Address:** The sender address that will appear on the email.
*   **Subject:** The subject line for the newsletter email.

### Library Selection
*   **Select Libraries to Monitor:** Choose the specific libraries you want Paperboy to scan for new content. Only the libraries you check will be monitored.

### Server
*   **Jellyfin Hostname:** Your public-facing Jellyfin server address (e.g., `https://jellyfin.example.com`). This is required for images in emails to work correctly. Do not include a trailing slash (`/`) at the end of the URL.

### Utility Buttons
*   **Test:** Sends a simple test email to verify your SMTP settings are correct.
*   **Reset Database:** Completely wipes the plugin's scan history. The next scan will treat every item in your monitored libraries as new. **Use with caution.**
*   **Catch Up:** Marks all existing items in your selected libraries as "seen," so they will not be included in future newsletters. This is useful for starting with a clean slate.
*   **Random 10:** A testing tool that adds 10 random items from your selected libraries to the pending newsletter queue. You can then run the "Email Paperboy" task to immediately test your email template and delivery.

### SMTP Config
*   Configure the SMTP server, port, username, and password for your email provider.

### Paperboy HTML Format (Advanced)
*   You can customize the HTML for the email body and for each individual media entry. See the "Available HTML Data Tags" section for placeholders.

# Available HTML Data Tags
Use these placeholders in the "Paperboy HTML Format" text areas to customize your newsletter.

*   `{EntryData}`: **(Required in Body HTML)** This is where the block for each new item will be inserted.
*   `{Date}`: The date the newsletter was generated.
*   `{Title}`: The title of the movie or series.
*   `{SeriesOverview}`: The description or overview of the media.
*   `{ImageURL}`: The full, public URL for the item's poster image.
*   `{SeasonEpsInfo}`: A summary of new episodes for a series (e.g., "Season 1 - Eps. 1-2, 5").
*   `{Type}`: The item type ("Movie" or "Series").
*   `{PremiereYear}`: The year the media was released.
*   `{RunTime}`: The duration of the movie or episode in minutes.
*   `{OfficialRating}`: The official rating (e.g., TV-PG, R).
*   `{CommunityRating}`: The community rating from Jellyfin.
*   `{ItemID}`: The internal Jellyfin ID for the item.

# Issues
Please submit a ticket on the GitHub repository for any bugs or feature requests.

# Contribute
Pull requests are welcome! Please make all PRs to the `development` branch and clearly describe your changes.
