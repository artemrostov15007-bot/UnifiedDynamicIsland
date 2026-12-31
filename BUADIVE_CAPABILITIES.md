# Buadive capability map

Buadive already contains Windows UI Automation and cursor-control code in `Buadive/crates/buadive-uia` and `Buadive/crates/buadive-cursor`. The unified app currently exposes the IPC boundary and displays incoming events. The next required native client is responsible for executing approved Buadive actions and sending progress/permission events to the pipe. No computer-control action is executed without an approval event.
