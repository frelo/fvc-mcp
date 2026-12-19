# Fast Video Cataloger

Ask Claude for footage from your own video library. Fast Video Cataloger keeps a searchable catalog
of your video files on Windows: scene thumbnails, keywords, transcripts and faces. This plugin lets
Claude search that catalog, look at the shots, and tag videos or gather them into bins for you.

## What you can ask

- Which of my videos have someone saying "budget" out loud?
- Find footage of a dog on a beach.
- Look at a few scenes from the harbour interview and tell me what they show.
- Put the good ones in a bin called Trailer.
- Play the part where she talks about the budget.

## What you need

- Windows 10 or 11 (x64).
- [Fast Video Cataloger](https://videocataloger.com/download/?utm_source=claude-directory&utm_medium=referral&utm_campaign=fvc-mcp)
  10.7 or later, installed in its standard folder, `C:\Program Files\FastVideoCataloger`. It is
  commercial software with a free 30-day trial.
- Claude Code, or a Cowork session that runs on your own computer. Chat on the web and on mobile
  cannot start a program on your computer, so the plugin does nothing there.

Start Fast Video Cataloger and open your catalog, then ask Claude *"How many videos are in my Fast
Video Cataloger catalog?"* There is no account to connect and no key to enter.

## What it runs and what it sends

The plugin contains no program. It starts `fvc-mcp.exe`, which Fast Video Cataloger installed and
which is code-signed by VideoStorm Sweden AB. Its source is in this repository under
`src/FvcMcpServer`. It talks to the running program on your own computer.

No video is uploaded. Claude receives what it asks for to answer you: video titles and details,
transcript lines, names in the cast, and the scene images it looks at. The plugin sends nothing to
VideoStorm.

Claude can change the catalog when you ask it to: keywords, bins, video details, cast and people.
Deleting a keyword or a person cannot be undone. It cannot delete a video or a bin.

## Help

[Setup guide](https://videocataloger.com/docs/user-guide/how-to/connect-an-ai-assistant/?utm_source=claude-directory&utm_medium=referral&utm_campaign=fvc-mcp) ·
[Report a problem](https://github.com/frelo/fvc-mcp/issues) ·
[Privacy policy](https://videocataloger.com/privacy-policy/)
