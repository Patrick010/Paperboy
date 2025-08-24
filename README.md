# Jellyfin Paperboy Plugin
<p align='center'>
    <img src='https://github.com/Patrick010/Paperboy/blob/master/logo.png?raw=true'/><br>
</p>
This is my first end-to-end C# project, but I hope you enjoy!

# Description
This plugin automacially scans a users library (default every 4 hours), populates a list of *recently added (not previously scanned)* media, converts that data into HTML format, and sends out emails to a provided list of recipients.

<p align='center'>
    <img src='https://github.com/Patrick010/Paperboy/blob/master/NewsletterExample.png?raw=true'/><br>
</p>

# Image Hosting
This plugin requires images to be accessible from the internet to be displayed in emails. There are three options for handling images:

1.  **Paperboy Proxy (Default & Recommended):** This is the easiest and most secure method. The plugin exposes a secure, self-hosted proxy endpoint that serves your Jellyfin images to email clients without requiring any external services or API keys. For this to work, your Jellyfin server needs to be accessible from the internet. See the "Reverse Proxy Configuration" section below for more details.
2.  **Imgur:** You can choose to upload your images to Imgur. This requires an Imgur API key (Client ID) and is subject to Imgur's rate limits.
3.  **Local JF Hosting:** This option generates a direct link to your Jellyfin server's images. However, these links require authentication and will not work in most email clients. This option is only recommended for advanced use cases where you have a way to handle the authentication.

# File Structure
To ensure proper images are being pulled from Jellyfin's database, ensure you follow the standard Organization Scheme for naming and organizing your files. https://jellyfin.org/docs/general/server/media/books

If this format isn't followed properly, Jellyfin may have issue correctly saving the item's data in the proper database (the database that this plugin uses).

```
Shows
├── Series (2010)
│   ├── Season 00
│   │   ├── Some Special.mkv
│   │   ├── Episode S00E01.mkv
│   │   └── Episode S00E02.mkv
│   ├── Season 01
│   │   ├── Episode S01E01-E02.mkv
│   │   ├── Episode S01E03.mkv
│   │   └── Episode S01E04.mkv
│   └── Season 02
│       ├── Episode S02E01.mkv
│       ├── Episode S02E02.mkv
│       ├── Episode S02E03 Part 1.mkv
│       └── Episode S02E03 Part 2.mkv
└── Series (2018)
    ├── Episode S01E01.mkv
    ├── Episode S01E02.mkv
    ├── Episode S02E01-E02.mkv
    └── Episode S02E03.mkv

Movies
├── Film (1990).mp4
├── Film (1994).mp4
├── Film (2008)
│   └── Film.mkv
└── Film (2010)
    ├── Film-cd1.avi
    └── Film-cd2.avi
```

# Testing/Run Frequency

Testing and Frequency can be managed through your Dashboard > Scheduled Tasks

- There are 2 scheduled tasks:
    - Email Paperboy: Which generates and sends out the Paperboy via email from the data scanned from the task below
    - Filesystem Scraper:  Which scans your library, parses the data, and gets it ready for the email

# Installation

Manifest is up an running! You can now import the manifest in Jellyfin and this plugin will appear in the Catalog!
- Go to "Plugins" on your "Dashboard"
- Go to the "Repositories" tab
- Click the '+' to add a new Repository
    - Give it a name (i.e. Paperboy)
    - In "Repository URL," put "https://raw.githubusercontent.com/Patrick010/Paperboy/master/manifest.json"
    - Click "Save"
- You should now see Jellyfin Paperboy in Catalog under the Category "Paperboy"
- Once installed, restart Jellyfin to activate the plugin and configure your settings for the plugin

## Reverse Proxy Configuration

The new "Paperboy Proxy" feature works by exposing a new endpoint at `/Paperboy/Image` on your Jellyfin server. If you are using a reverse proxy (which is common), you need to ensure that this path is accessible from the internet.

For most standard reverse proxy configurations that forward all traffic to Jellyfin, this will work out of the box. However, if you have a more restrictive configuration, you may need to add a rule to allow traffic to the `/Paperboy` path.

Here are some examples for popular reverse proxies:

### Nginx

If you are using Nginx, your `location` block should look something like this. The key is the `location /` which forwards all traffic.

```nginx
location / {
    proxy_pass http://<your_jellyfin_ip>:<port>;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_set_header X-Forwarded-Host $host;
    proxy_set_header X-Forwarded-Server $host;
}
```

If you have a more specific configuration, make sure you add a location block for `/Paperboy`:
```nginx
location /Paperboy {
    proxy_pass http://<your_jellyfin_ip>:<port>;
    ...
}
```

### Apache

For Apache, your `ProxyPass` directive should be configured to forward the root path:
```apache
<Location />
    ProxyPass http://<your_jellyfin_ip>:<port>/
    ProxyPassReverse http://<your_jellyfin_ip>:<port>/
</Location>
```

### Caddy

For Caddy, you can use the `reverse_proxy` directive:
```caddy
your_domain.com {
    reverse_proxy <your_jellyfin_ip>:<port>
}
```
This will forward all traffic, including the `/Paperboy` path.

# Configuration

## General Config

### To Addresses:
- Recipients of the Paperboy. Add add as many emails as you'd like, separated by commas.
    - All emails will be sent out via BCC

### From Address
- The address recipients will see on emails as the sender
    - Defaults to JellyfinPaperboy@donotreply.com

### Subject
- The subject of the email

### Library Selection
- Select the item types you want to scan
    - NOTE: this is Item types, not libraries

## Paperboy HTML Format
Allows for use of custom HTML formatting for emails! Defaults to original formatting, but can be modified now!

For defaults, see `Jellyfin.Plugin.Paperboy/Templates/`

### Body HTML
- The main body of your email

### EntryData HTML
- The formatting for each individual entry/series/movie that was found and will be sent out

## Scraper/Scanner Config

### Poster Hosting Type
- The type of poster hosting you want to use.
    - **Paperboy Proxy (Default):** The recommended method. Uses a secure, self-hosted proxy to serve images from your Jellyfin server. Requires your Jellyfin server to be accessible from the internet and the "Hostname" field to be set.
    - **Imgur:** Uploads images to Imgur. Requires an Imgur API Key.
    - **Local JF Hosting:** Generates direct links to your Jellyfin images. Not recommended as it requires special authentication handling to work in email clients.

### Imgur API Key
- Your Imgur API key (Client ID). Only needed if you select "Imgur" as your poster hosting type.

### Hostname
- Your public-facing Jellyfin server address (and port, if applicable).
- This is required for the "Paperboy Proxy" and "Local JF Hosting" options.
- Example: `https://mydomain.com:8096`
- **NOTE:** Do not include a trailing `/` at the end of the URL.

## SMTP Config

### Smtp Server Address
- The email server address you want to use. 
    - Defaults to smtp.gmail.com

### Smtp Port
- The port number used by the email server above
    - Defaults to gmail's port (587)

### Smtp Username
- Your username/email to authenticate to the SMTP server above

### Smtp Password
- Your password to authenticate to the SMTP server above
    - I'm not sure about other email servers, but google requires a Dev password to be created.
        - For gmail specific instructions, you can visit https://support.google.com/mail/answer/185833?hl=en for details

# Issues
Please leave a ticket in the Issues on this GitHub page and I will get to it as soon as I can. 
Please be patient with me, since I did this on the side of my normal job. But I will try to fix any issues that come up to the best of my ability and as fast as I can!

# Available HTML Data Tags
Some of these may not interest that average user (if anyone), but I figured I would have any element in the Paperboy.db be available for use! <br>
**NOTE:** *Examples of most tags can be found in the default Templates (template_modern_body.html AND template_modern_entry.html)*

## Required Tags
```
- {EntryData} - Needs to be inside of the 'Body' html
```
## Recommended Tags
```
- {Date} - Auto-generated date of Paperboy email generation
- {SeasonEpsInfo} - This tag is the Plugin-generated Season/Episode data
- {Title} - Title of Movie/Series
- {SeriesOverview} - Movie/Series overview
- {ImageURL} - Poster image for the Movie/Series
- {Type} - Item type (Movie or Series)
- {PremiereYear} - Year Movie/Series was Premiered
- {RunTime} - Movie/Episode Duration (for Series, gives first found duration. Will fix for only single episode or average in future update) 
- {OfficialRating} - TV-PG, TV-13, TV-14, etc.
- {CommunityRating} - Numerical rating stored in Jellyfin's metadata
```
## Non-Recommended Tags
These tags are ***available*** but not recommended to use. Untested behavior using these.
```
- {Filename} - File path of the Movie/Episode (NOT RECOMMENDED TO USE)
- {Season} - Season number of Episode (NOT RECOMMENDED TO USE)
- {Episode} - Episode number (NOT RECOMMENDED TO USE)
- {ItemID} - Jellyfin's assigned ItemID (NOT RECOMMENDED TO USE)
- {PosterPath} - Jellyfin's assigned Poster Path (NOT RECOMMENDED TO USE)
```
## Known Issues
See 'issues' tab in GitHub with the lable 'bug'

# Contribute
If you would like to collaborate/contribute, feel free! Make all PR's to the 'development' branch and please note clearly what was added/fixed, thanks!
