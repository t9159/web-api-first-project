#!/usr/bin/env bash
# PreToolUse hook: ask the user before Claude creates or changes a test file.
# Covers the file-editing tools (Edit, Write, MultiEdit, NotebookEdit) and Bash
# commands that change test files. Running or reading tests does not ask.
# Reads the hook JSON from stdin; uses grep/sed only (no jq needed).

input=$(cat)

ask() {
  printf '{"hookSpecificOutput":{"hookEventName":"PreToolUse","permissionDecision":"ask","permissionDecisionReason":"%s"}}\n' "$1"
  exit 0
}

tool=$(printf '%s' "$input" \
  | grep -oE '"tool_name"[[:space:]]*:[[:space:]]*"[^"]*"' \
  | head -n 1 \
  | sed -E 's/^"tool_name"[[:space:]]*:[[:space:]]*"//; s/"$//')

# ---- Bash: ask only when the command mentions a test file AND changes files ----
if [ "$tool" = "Bash" ]; then
  cmd=$(printf '%s' "$input" \
    | grep -oE '"command"[[:space:]]*:[[:space:]]*"(\\.|[^"\\])*"' \
    | head -n 1 \
    | sed -E 's/^"command"[[:space:]]*:[[:space:]]*"//; s/"$//')

  # Could not read the command: can't be sure it's safe, so ask.
  [ -z "$cmd" ] && ask "Could not read the command; please approve it."

  # Mentions a test file or folder: a "Tests" path segment or a *Test.cs / *Tests.cs file.
  printf '%s' "$cmd" | grep -Eq '(^|[^[:alnum:]_])Tests([\\/[:space:]"'"'"']|$)|Tests?\.cs' || exit 0

  # Drop harmless redirections (2>&1, >/dev/null, >nul) before looking for '>'.
  stripped=$(printf '%s' "$cmd" | sed -E 's/[0-9]*>&[0-9]+//g; s/[0-9]*>+[[:space:]]*\/dev\/null//g; s/[0-9]*>+[[:space:]]*[Nn][Uu][Ll]([^[:alnum:]]|$)//g')

  # Commands that write, move, delete or restore files.
  writes='(^|[^[:alnum:]_-])(sed[[:space:]]+(-[[:alnum:]]*[[:space:]]+)*-[[:alnum:]]*i|sed[[:space:]].*--in-place|perl[[:space:]]+-[[:alnum:]]*i|tee|mv|cp|rm|rmdir|touch|truncate|dd|install|ln|patch|unzip|tar|git[[:space:]]+(checkout|restore|rm|mv|apply|stash|reset|revert|cherry-pick|merge|rebase|pull)|dotnet[[:space:]]+(new|format)|Set-Content|Add-Content|Out-File|New-Item|Remove-Item|Move-Item|Copy-Item|Rename-Item|writeFile|appendFile|WriteAll|open\()([[:space:]]|$|[^[:alnum:]_-])'

  if printf '%s' "$stripped" | grep -q '>' || printf '%s' "$stripped" | grep -Eq "$writes"; then
    ask "This command may change a test file and requires your approval."
  fi
  exit 0
fi

# ---- File-editing tools ----
path=$(printf '%s' "$input" \
  | grep -oE '"(file_path|notebook_path)"[[:space:]]*:[[:space:]]*"[^"]*"' \
  | head -n 1 \
  | sed -E 's/^"[a-z_]*"[[:space:]]*:[[:space:]]*"//; s/"$//')

# Could not read the file path: can't be sure it's not a test file, so ask.
[ -z "$path" ] && ask "Could not read the file path; please approve this edit."

# A "Tests" folder segment (/ or JSON-escaped \\ separators), or a *Test.cs / *Tests.cs file.
if printf '%s' "$path" | grep -Eq '(^|[\\/])Tests[\\/]|Tests?\.cs$'; then
  ask "Changing a test file requires your approval."
fi

exit 0
