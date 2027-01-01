# Fast Video Cataloger MCP server

Search, view and tag your local video library from an AI assistant.

[Fast Video Cataloger](https://videocataloger.com/?utm_source=github&utm_medium=referral&utm_campaign=fvc-mcp)
keeps a searchable catalog of your own video files on Windows: scene thumbnails, keywords,
transcripts and faces. This MCP server lets an assistant such as Claude work with that catalog.
You ask for footage in your own words; the assistant searches, looks at the actual shots and does
the filing for you.

- Find videos and moments by what was said, with timecodes
- Find scenes by describing the picture ("a drone shot over a city at night"), nothing tagged first
- Fetch scene thumbnails so the assistant can see and judge a shot
- Play a video in Fast Video Cataloger from the moment you found
- Add or remove keywords, build bins, edit video details and cast, manage keywords, keyword groups
  and people, index new videos

It works on the catalog open in Fast Video Cataloger, with nothing to set up, or on a catalog
shared through the Fast Video Cataloger server. Everything runs on your own computer. No video is
uploaded; the assistant receives the titles, transcript lines and scene images it asks for.

More: [MCP server for your video library](https://videocataloger.com/mcp-server-video-library/?utm_source=github&utm_medium=referral&utm_campaign=fvc-mcp)

## Requirements

- Windows 10 or 11 (x64)
- [Fast Video Cataloger](https://videocataloger.com/download/?utm_source=github&utm_medium=referral&utm_campaign=fvc-mcp)
  10.7 or later for the catalog open in the program; 10.4 or later with the server. The free
  30-day trial works. `fvc-mcp.exe` is installed with the program, together with the .NET 10
  runtime it needs.

Nothing else for the catalog open in the program: start Fast Video Cataloger and open your
catalog, and the assistant sees the same catalog you do. The program has to be running; only
programs on your own computer can connect, with a key the connector reads by itself.

## Install

### Claude Desktop: extension

Download `fvc-mcp-<version>.mcpb` from [Releases](https://github.com/frelo/fvc-mcp/releases). In
Claude Desktop, go to **Settings > Desktop app**, click **Manage** next to Extensions, and
drag the file to that page. Then click **Install**. Leave the server address and API key empty to use the catalog open in the program.

### Claude Desktop: config file

Use the copy installed with Fast Video Cataloger. In `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "fast-video-cataloger": {
      "command": "C:\\Program Files\\FastVideoCataloger\\fvc-mcp.exe"
    }
  }
}
```

Restart Claude Desktop afterwards. In Claude Desktop, a video search shows its results as a grid
of pictures, with a Play button that plays the video in Fast Video Cataloger.

### Claude Code

```powershell
claude mcp add fast-video-cataloger "--" "C:\Program Files\FastVideoCataloger\fvc-mcp.exe"
```

Keep the quotes around `"--"` in PowerShell.

### Gemini CLI

```powershell
gemini mcp add fast-video-cataloger "C:\Program Files\FastVideoCataloger\fvc-mcp.exe" -s user
```

Check it: ask *"How many videos are in my Fast Video Cataloger catalog?"* and compare the answer
with your own window.

Full setup and troubleshooting:
[How to Connect an AI Assistant](https://videocataloger.com/docs/user-guide/how-to/connect-an-ai-assistant/?utm_source=github&utm_medium=referral&utm_campaign=fvc-mcp).

### A shared catalog instead

To work while the program is closed, or from another computer, share the catalog through the
Fast Video Cataloger server: in the program, open the start page's **Server** section and click
**Setup**. Create an API key with **Manage Users** in the same section: `Viewer` to search and
read, `Editor` to also tag, build bins and edit the catalog. Then give the connector the address
and the key; while `FVC_SERVER_URL` is set it uses the server and not the program:

```json
{
  "mcpServers": {
    "fast-video-cataloger": {
      "command": "C:\\Program Files\\FastVideoCataloger\\fvc-mcp.exe",
      "env": {
        "FVC_SERVER_URL": "http://localhost:8754",
        "FVC_API_KEY": "fvc_your_key_here"
      }
    }
  }
}
```

In the one-click install, fill in the server address and the API key. Server setup:
[Connect an AI Assistant to the server](https://videocataloger.com/docs/server/serving-media/mcp-server/?utm_source=github&utm_medium=referral&utm_campaign=fvc-mcp).

## Configuration

| Variable | Meaning |
|---|---|
| `FVC_SERVER_URL` | Address of a catalog server. Not set: the catalog open in Fast Video Cataloger on this computer. |
| `FVC_API_KEY` | The API key, only with `FVC_SERVER_URL`. |
| `FVC_MCP_LOG_LEVEL` | `Warning` by default; `Information` or `Debug` when a connection will not come up. Logs go to stderr. |

## Tools (41)

With the catalog open in the program every tool works. On a shared catalog server, the tools marked Editor key need an `Editor` key.

| Tool | What it does |
|---|---|
| `search_videos` | Find videos by free text or by keyword. |
| `search_scenes` | Find individual scenes, with their timecodes. |
| `search_scenes_semantic` | Find scenes by describing the picture, or scenes that look like a given one. Needs the visual search index and, for descriptions, the Visual search model on the server. |
| `search_transcripts` | Find spoken words, with their video and timecode. |
| `search_actors` | Find people by name or tag. |
| `list_keywords` | Every keyword in the catalog, so the assistant knows what it can search for. |
| `get_video` | One catalog entry in full. |
| `get_video_scenes` | A video's scene thumbnails in timecode order. |
| `get_video_transcript` | The transcript as timed lines. |
| `get_video_tags`, `get_video_actors` | Keywords and cast. |
| `get_scene_image` | The thumbnail image itself, so the assistant can see the shot. |
| `play_video` | Play a video in Fast Video Cataloger's own player, from the start or from a given time. Only with the catalog open in the program. |
| `catalog_stats`, `list_bins`, `get_bin_videos` | Catalog size, the build serving it, and existing bins. |
| `tag_video`, `tag_scene` | Add keywords to a video or a single scene. Editor key. |
| `untag_video`, `untag_scene` | Remove named keywords again. Editor key. |
| `create_bin`, `add_video_to_bin`, `remove_video_from_bin` | Build a collection, or take a video out of one. Editor key. |
| `update_video` | Change a video's title, description, link or rating. Editor key. |
| `add_actor_to_video`, `remove_actor_from_video` | Put a person in a video's cast, or take them out. Editor key. |
| `create_actor`, `update_actor`, `delete_actor` | Add a person to the catalog, change their name, bio or link, or delete them. Editor key. |
| `keyword_usage` | How many videos and scenes carry a keyword. |
| `rename_keyword`, `delete_keyword` | Rename or delete a keyword everywhere it is used. Cannot be undone. Editor key. |
| `list_keyword_groups` | The keyword groups, such as Places or Clients, with their keywords. |
| `create_keyword_group`, `rename_keyword_group`, `delete_keyword_group`, `add_keyword_to_group`, `remove_keyword_from_group` | Sort keywords into groups. Editor key. |
| `set_video_path` | Point a catalog entry at a video file that was moved or renamed. Editor key. |
| `index_video`, `list_videos_needing_indexing` | Index catalog entries that have no thumbnails yet. Editor key. |

It cannot delete videos or bins. On a shared catalog server it cannot play video.

## Source

`src/FvcMcpServer` is the source of the `fvc-mcp.exe` shipped with Fast Video Cataloger, copied
from each release. It is a thin client over the REST API of the running program or the Fast Video Cataloger
server: it holds no state and every tool is one or two REST calls. Build with the .NET 10 SDK:

```powershell
dotnet publish src/FvcMcpServer -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

Released builds are code-signed by VideoStorm Sweden AB. Issues and pull requests are welcome; the
code here follows the version in Fast Video Cataloger, so accepted changes ship with the next
release.

## License

MIT for the source in this repository, see [LICENSE](LICENSE). Bundled packages:
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Fast Video Cataloger itself is commercial
software with a free 30-day trial.
