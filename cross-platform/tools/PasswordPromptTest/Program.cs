using System;
using RemoteStuff.Services.Terminal;

foreach (var prompt in new[]
{
    "pi@10.1.1.105's password:",
    "admin@device.example.com's password: ",
    "root@2001:db8::1's password:",
    "[sudo] password for pi:",
    "Password for snsadmin:",
    "  Password:  "
})
{
    if (!PasswordPrompt.IsAuthentication(prompt))
        throw new Exception("Authentication prompt was rejected: " + prompt);
}

foreach (var prompt in new[]
{
    "New password:",
    "Retype new password:",
    "New UNIX password:",
    "Retype new UNIX password:",
    "Current password:",
    "Old password:",
    "Confirm password:",
    "New password for snsadmin:",
    "MQTT/Redis/Node-RED password (12-72 printable ASCII characters):",
    "Confirm app-services password:",
    "[sudo] password for ",
    "[sudo] password for pi",
    "Setting the password for snsadmin:",
    "| Wait for \"New password:\", then enter it twice. |",
    "echo Password:"
})
{
    if (PasswordPrompt.IsAuthentication(prompt))
        throw new Exception("Non-authentication prompt would receive a saved password: " + prompt);
}

var terminal = new TerminalEmulator(120, 24);
var matches = 0;
var previous = "";
foreach (var output in new[]
{
    "pi@10.1.1.105's password: ",
    "\r\n[sudo] pass",
    "word for ",
    "pi: ",
    "\r\n\u001b[31mNew pass",
    "word:\u001b[0m ",
    "\r\nRetype new password: ",
    "\r\nPasswords did not match. Please enter both again.",
    "\r\nNew password: ",
    "\r\nRetype new password: ",
    "\r\nMQTT/Redis/Node-RED password (12-72 printable ASCII characters): ",
    "\r\nConfirm app-services password: "
})
{
    terminal.Feed(output.AsSpan());
    var line = terminal.CurrentLineText().Trim();
    if (PasswordPrompt.IsAuthentication(line) && line != previous)
    {
        previous = line;
        matches++;
    }
}
if (matches != 2)
    throw new Exception($"Expected only SSH and sudo auto-fill; matched {matches} prompts.");
Console.WriteLine("PASS: SSH/sudo authentication is preserved; new, confirmation, partial and banner prompts never auto-fill.");
