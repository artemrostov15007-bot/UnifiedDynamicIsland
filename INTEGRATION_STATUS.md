# Integration status

Implemented first integration boundary: Atoll now owns a single named-pipe endpoint `UnifiedDynamicIsland.Buadive`. Buadive can emit newline-delimited JSON events with `Type`, `Title`, `Message`, `RequestId`, and `Payload`. The WPF process remains the only island process.

Next implementation step is wiring these events to the existing Toast/Claude/Codex views and adding a Rust Windows client in Buadive.
