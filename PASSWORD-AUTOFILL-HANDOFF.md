# Password auto-fill fix: build and publish handoff

Prepared 2026-12-02 as the release checklist for the password auto-fill fix.
The application version for this release is 1.9.146.

## Cause and scope

The cross-platform terminal matched any prompt ending in `password:`.
Consequently, `New password:` received the saved SSH password automatically.
The three-send limit explained why SSH, sudo, and the first new-password entry
could consume the allowance, leaving the installer retry to work normally.

The fix accepts standard authentication prompt forms only. New/current password
and confirmation prompts require manual entry. A delayed auto-fill is discarded
if the session, saved credential, or displayed prompt changes before it sends.

This affects the .NET/Avalonia app under `cross-platform/`, not the original
Swift app. The S2L_Edge installer retry protection is already published in
1.9.165.44 and should remain; this release is for the terminal app.

## Files to include

- [Authentication-prompt matcher](cross-platform/src/RemoteStuff/Services/Terminal/PasswordPrompt.cs) (new).
- [Terminal auto-fill integration](cross-platform/src/RemoteStuff/Views/Controls/TerminalControl.cs).
- [Regression-test project](cross-platform/tools/PasswordPromptTest/PasswordPromptTest.csproj) (new).
- [Regression cases](cross-platform/tools/PasswordPromptTest/Program.cs) (new).
- [Cross-platform README](cross-platform/README.md).
- This handoff.

Include the new files, not just tracked-file diffs. The test runner uses linked
production sources and requires no additional test-framework packages.

## Validate and release

Run commands from this repository's root in PowerShell.

1. Choose the next unused patch version, higher than the published desktop
   version, and update `<Version>` in
   [RemoteStuff.csproj](cross-platform/src/RemoteStuff/RemoteStuff.csproj).
2. Run the focused regression checks and build:

   ```powershell
   dotnet run --project .\cross-platform\tools\PasswordPromptTest\PasswordPromptTest.csproj
   dotnet build .\cross-platform\src\RemoteStuff\RemoteStuff.csproj --no-restore
   ```

   Both passed during this handoff; the app build reported zero warnings and
   zero errors. Tests cover SSH/sudo authentication, new/current/confirmation
   prompts, partial output, colored output, and the SSH-to-installer sequence.
3. Review, commit, and push the fix, new files, documentation, and version bump.
4. Run **Desktop release (Velopack)** in GitHub Actions on that pushed branch.
   Leave its version input blank to use the updated project version. The
   [workflow](.github/workflows/desktop-release.yml) builds Windows, Linux, and
   both macOS architectures and publishes to the `desktop-updates` release.
   Alternatively, push a `desktop-v<version>` tag using the same project version.
5. Verify every release job succeeds and that the Windows installer and
   `win-x64` update feed are present. Follow the
   [existing publishing documentation](cross-platform/README.md#auto-updates-windows--macos--linux)
   for signing or local packaging details.

## Verify the installed terminal

Install/relaunch the updated terminal; the currently installed app does not
change merely because the source was rebuilt.

- Confirm saved-password SSH and sudo authentication still work.
- In an SSH session, run this harmless probe on a host with Python 3:

  ```bash
  python3 -c 'import getpass; a = getpass.getpass("New password: "); b = getpass.getpass("Retype new password: "); print("Match:", a == b)'
  ```

- Wait at the first prompt without typing: it must not advance automatically.
  Enter a throwaway test value at each prompt and verify `Match: True`.
  The probe does not print, save, or change any account password.
- If doing another fresh-device install, verify the first Linux password entry
  waits for user input, with no unsolicited saved-password injection.
