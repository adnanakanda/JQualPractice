# Git Cheat Sheet: Tasks with Their Commands

Training tasks matched to the commands that solve them. Run everything in Developer PowerShell inside Visual Studio.

## 1. git log (6 questions)

| # | Question | Command |
| --- | --- | --- |
| 1 | History of last 3 commits | `git log -3` |
| 2 | Commits by author "artemgordejcik" | `git log --author="artemgordejcik"` |
| 3 | History with files changed and lines added/deleted | `git log --stat` |
| 4 | History with names of changed files | `git log --name-only` |
| 5 | One line per commit: full hash and message | `git log --pretty=format:"%H %s"` |
| 6 | Pretty format: hash, author, date | `git log --pretty=format:"%h \| %an \| %ad"` |

- `git shortlog -sne` lists all authors if the name doesn't match.
- Use `git --no-pager log` for clean screenshots.

## 2. git reset (3 questions)

| # | Question | Commands |
| --- | --- | --- |
| 1 | Soft reset to the commit from two commits ago, then status | `git reset --soft HEAD~2` then `git status` |
| 2 | `ORIG_HEAD`, then mixed reset to a hash, then status | `git reset ORIG_HEAD` then `git reset --mixed <hash>` then `git status` |
| 3 | `ORIG_HEAD`, then hard reset to a hash, then status | `git reset ORIG_HEAD` then `git reset --hard <hash>` then `git status` |

- Use `<hash>` from your own `git log` if the course hash `666f1bb...` isn't in your repo.
- Soft keeps changes staged, mixed keeps them unstaged, hard deletes them.
- After a hard reset, `git restore <folder>` brings back deleted files.

## 3. git tag (4 questions)

| # | Question | Commands |
| --- | --- | --- |
| 1 | Tags containing "pokemon" | `git fetch --tags` then `git tag -l "*pokemon*"` |
| 2 | Info about the commit tagged `added_last_pokemon` | `git show added_last_pokemon` |
| 3 | New tag on the last commit, then list tags | `git tag my_new_tag` then `git tag` |
| 4 | Delete that tag, then list tags | `git tag -d my_new_tag` then `git tag` |

### Lightweight and annotated tags

A lightweight tag is only a name on a commit. An annotated tag also stores a message, the tagger and a date, so it is the right choice for releases.

|  | Lightweight | Annotated |
| --- | --- | --- |
| Command | `git tag v1.0` | `git tag -a v1.0 -m "Release 1.0"` |
| What it stores | A name pointing at a commit | A name, message, tagger and date |
| `git show v1.0` prints | The commit only | The tag details, then the commit |
| Use it for | A temporary bookmark | Releases |

### Create and inspect an annotated tag

```powershell
git tag -a v1.0 -m "Release 1.0"
git tag -a v0.9 <hash> -m "Beta release"
git tag -n
git show v1.0
git cat-file -t v1.0
```

| Command | What it does |
| --- | --- |
| `git tag -a v1.0 -m "Release 1.0"` | Creates an annotated tag on the latest commit |
| `git tag -a v0.9 <hash> -m "Beta release"` | Creates an annotated tag on an older commit |
| `git tag -n` | Lists tags with the first line of their message |
| `git show v1.0` | Shows the tagger, date and message, then the commit |
| `git cat-file -t v1.0` | Prints `tag` for an annotated tag and `commit` for a lightweight one |

If you leave out `-m`, an editor opens for the tag message. Write it, save, and close the editor.

### Push and delete tags

```powershell
git push origin v1.0
git push origin --tags
git push --follow-tags
git tag -d v1.0
git push origin --delete v1.0
```

| Command | What it does |
| --- | --- |
| `git push origin v1.0` | Pushes one tag |
| `git push origin --tags` | Pushes all tags |
| `git push --follow-tags` | Pushes your commits and the annotated tags on them |
| `git tag -d v1.0` | Deletes the tag locally |
| `git push origin --delete v1.0` | Deletes the tag on the remote |

Tags are not pushed by a normal `git push`. Do not move or reuse a tag name that is already pushed, because other people may rely on it.

## 4. git hooks (3 questions)

| # | Question | Hook file | Test |
| --- | --- | --- | --- |
| 1 | Block commit messages under 15 characters | `.git\hooks\commit-msg` | `git commit -m "short msg"` |
| 2 | Block push with uncommitted changes | `.git\hooks\pre-push` | `git add t2.txt` then `git push` |
| 3 | Server side: reject pushes with more than 1 commit | `server-repo.git\hooks\pre-receive` | make 2 commits, then `git push` |

Rules for every hook: no file extension, first line `#!/bin/sh`, LF line endings. Create each one by running the PowerShell command at the prompt, then check it with `Get-Content .git\hooks\<name>`.

- For task 2, the push must reach a remote where you have write access. A 403 from GitHub means the hook never runs.
- For task 3, the hook lives in the bare server repo, and you push to it from a clone.
- Cleanup: `del .git\hooks\commit-msg` and `del .git\hooks\pre-push`.

## 5. git alias (2 questions)

| # | Question | Commands |
| --- | --- | --- |
| 1 | Create an alias for `git log --since='7 days ago' --oneline --stat` and run it | `git config --global alias.recent "log --since='7 days ago' --oneline --stat"` then `git recent` |
| 2 | Delete the alias and call it again | `git config --global --unset alias.recent` then `git recent` (error: not a git command) |

## 6. git squash (2 questions)

| # | Question | Commands |
| --- | --- | --- |
| 1 | Squash the last 3 commits into one | `git rebase -i HEAD~3`, keep `pick` on line 1, change lines 2 and 3 to `s`, save, write one message |
| 2 | Run `git log` | `git log` |

Alternative for question 1: `git reset --soft HEAD~3` then `git commit -m "message"`. In Vim, press `i` to edit, then `Esc` and `:wq` to save.

### Squash step by step (what you see on screen)

An interactive rebase shows two editor screens: the first lists the commits, and the second, used only for `squash`, asks for the final message.

**Before you start**

```powershell
git status
git log --oneline -5
```

The working tree must be clean. If a `commit-msg` hook is still installed, use a message of at least 15 characters, or delete the hook first.

**Step 1. Open the rebase**

```powershell
git rebase -i HEAD~3
```

**Step 2. Screen 1: change the words**

The editor opens with the oldest commit on top:

```
pick 1111111 first commit
pick 2222222 second commit
pick 3333333 third commit

# Rebase 0000000..3333333 onto 0000000 (3 commands)
# (more help lines starting with #)
```

Keep `pick` on line 1 and change lines 2 and 3 to `squash`. In Vim, do this for each of those lines:

1. Move the cursor onto the line with the arrow keys.
2. Press `0` to jump to the start of the line.
3. Press `cw` (change word), type `s`, then press `Esc`.

The result:

```
pick 1111111 first commit
s 2222222 second commit
s 3333333 third commit
```

**Step 3. Save and close screen 1**

Press `Esc`, type `:wq`, then press Enter. The `:` opens a command line at the bottom left of the editor. `w` means write (save) and `q` means quit.

**Step 4. Screen 2: write one final message**

A second editor opens with all three old messages and some `#` help lines:

```
# This is a combination of 3 commits.
# This is the 1st commit message:
first commit

# This is the commit message #2:
second commit

# This is the commit message #3:
third commit
```

In Vim:

1. Press `Esc`, then type `gg` to go to the top.
2. Type `dG` to delete everything from there to the end.
3. Press `i` and type the new message, for example `Add Pokemon pages as one commit`.
4. Press `Esc`, type `:wq`, then press Enter.

Lines that start with `#` are ignored, so you may leave them in.

**Step 5. Check the result**

Git prints `Successfully rebased and updated`. Then run:

```powershell
git log --oneline -5
git log
```

Three commits are now one. The new commit has a different hash from the old three.

**If something goes wrong**

| Situation | What to do |
| --- | --- |
| You want to cancel while the rebase is running | `git rebase --abort` |
| The rebase stops with a conflict | Fix the files, run `git add <file>`, then `git rebase --continue` |
| The rebase is finished but you want the old history back | `git reset --hard ORIG_HEAD` (or find the old hash in `git reflog`) |
| Vim does something strange | Press `Esc` twice and try again, or `:q!` to quit without saving |

**Squash or fixup**

With `fixup` (or `f`) instead of `squash`, Git keeps the first commit's message and skips screen 2 completely.

### Vim colon commands

Press `Esc` first, then type the colon command and press Enter.

| Command | Meaning |
| --- | --- |
| `:w` | Write (save), stay in the editor |
| `:q` | Quit; refuses if there are unsaved changes |
| `:wq` | Save and quit; the one you use most |
| `:q!` | Quit and throw away unsaved changes |
| `:cq` | Quit with an error, so Git cancels the commit or rebase |
| `ZZ` | Save and quit (no colon needed) |

### Vim keys without a colon

| Keys | Meaning |
| --- | --- |
| `i` | Start typing (insert mode); `-- INSERT --` appears at the bottom |
| `Esc` | Stop typing and return to normal mode |
| `0` | Jump to the start of the line |
| `cw` | Replace the word under the cursor (then type, then `Esc`) |
| `dd` | Delete the current line |
| `gg` | Go to the first line |
| `G` | Go to the last line |
| `dG` | Delete from the cursor to the end of the file |
| `u` | Undo |

In normal mode, typed letters are commands, not text. This is why typing in Vim seems to do nothing until you press `i`.

### Use VS Code instead of Vim

```powershell
git config --global core.editor "code --wait"
```

After this, each editor screen opens as a VS Code tab. Edit the text, save with Ctrl+S, and close the tab. Git continues once the tab is closed.

## Quick reminders

- Never reset, amend, rebase, or squash commits you've already pushed.
- `--hard` and `restore` are permanent, so run `git status` first.
- "cannot spawn ... No such file or directory" means the hook file exists but can't be run. Check its first line, its line endings, and that it contains the script and not the PowerShell command.
- Hooks are local and not shared on clone.

## 7. Shell scripts and hooks on Windows

Git runs hooks with its own bundled shell, so a hook is a `sh` script even though your terminal is PowerShell.

### Running a .sh script

| Where | Command | Note |
| --- | --- | --- |
| PowerShell | `& "C:\Program Files\Git\usr\bin\sh.exe" .\script.sh` | Uses Git's bundled shell; no Git Bash window needed |
| PowerShell | `& "C:\Program Files\Git\bin\bash.exe" .\script.sh` | Same idea, with bash |
| Git Bash | `./script.sh` | Run `chmod +x script.sh` once if it says permission denied |
| Test a hook by hand | `& "C:\Program Files\Git\usr\bin\sh.exe" .git/hooks/commit-msg .git/COMMIT_EDITMSG` | Shows the script's real error output |

### Rules for a script Git can launch

- The first line is `#!/bin/sh`.
- Line endings are LF, with no BOM at the start of the file.
- A hook file has no extension (`pre-push`, not `pre-push.sh`).
- On Linux or macOS the file also needs the execute bit: `git update-index --chmod=+x .githooks/pre-push`.
- To keep LF endings in the repo, add this line to `.gitattributes`: `*.sh text eol=lf`.

### Create a hook safely

Run this at the PowerShell prompt, not inside the hook file, then check the result:

```powershell
$lines = @(
'#!/bin/sh',
'echo "hook ran"',
'exit 0'
)
[System.IO.File]::WriteAllText("$PWD\.git\hooks\pre-commit", ($lines -join "`n") + "`n")
Get-Content .git\hooks\pre-commit
```

`Get-Content` must show only the shell script. If it shows `$lines = @(`, the command was saved into the file instead of being run.

### Share hooks with the team

The `.git\hooks` folder is not part of the repository. Keep hooks in a tracked folder and point Git at it:

```powershell
mkdir .githooks
git config core.hooksPath .githooks
```

Each teammate runs the `git config` line once after cloning.

### Which hooks can block an action

| Hook | Runs | Blocks on error? |
| --- | --- | --- |
| `pre-commit` | before the commit message is asked for | Yes |
| `commit-msg` | after you write the message | Yes |
| `pre-push` | before a push sends anything | Yes |
| `pre-rebase` | before a rebase starts | Yes |
| `post-commit`, `post-merge` | after the action | No |
| `pre-receive`, `update` | on the server, when a push arrives | Yes |
| `post-receive` | on the server, after a push is accepted | No |

Client hooks can be skipped with `--no-verify`. Server hooks cannot.

## 8. Commands that open an editor

Some Git commands stop and wait for you in a text editor, which is why they seem to hang in the terminal.

| Command | What opens | What to do |
| --- | --- | --- |
| `git commit` (no `-m`) | The commit message file | Write the message, save, close |
| `git commit --amend` | The last commit's message | Edit it, save, close |
| `git rebase -i HEAD~3` | The todo list of commits, then a message editor if you used `squash` or `reword` | Change the words, save, close |
| `git merge <branch>` | The merge message | Save and close to accept the default |
| `git revert <hash>` | The revert message | Save and close to accept the default |
| `git tag -a name` (no `-m`) | The tag message | Write it, save, close |
| `git config --global -e` | Your `.gitconfig` file | Edit, save, close |

### Words in the rebase todo list

The oldest commit is on the first line. Change only the first word of a line.

| Word | Short | Effect |
| --- | --- | --- |
| `pick` | `p` | Keep the commit as it is |
| `reword` | `r` | Keep the changes, edit the message |
| `edit` | `e` | Stop so you can change the commit |
| `squash` | `s` | Merge into the commit above, then edit the combined message |
| `fixup` | `f` | Merge into the commit above, keep the upper message |
| `drop` | `d` | Delete the commit |

### Vim keys (the default editor in Git for Windows)

| Keys | Effect |
| --- | --- |
| `i` | Start typing (insert mode) |
| `Esc` | Stop typing |
| `:wq` then Enter | Save and quit |
| `:q!` then Enter | Quit without saving |
| `dd` | Delete the current line |
| `u` | Undo |

To abort a rebase from the todo list, run `git rebase --abort` afterwards. An empty commit message also cancels a commit.

### Choose a different editor

```powershell
git config --global core.editor "code --wait"
git config --global core.editor notepad
git config --get core.editor
```

The first line uses VS Code, and `--wait` makes Git wait until you close the file. The second line uses Notepad.

### Skip the editor

```powershell
git commit -m "message"
git commit --amend --no-edit
git merge --no-edit <branch>
git revert --no-edit <hash>
git tag -a name -m "message"
```

For a squash with no editor, use `git reset --soft HEAD~3` and then `git commit -m "message"`.

### Squash with fixup and autosquash

```powershell
git commit --fixup <hash>
git rebase -i --autosquash <hash>~1
```

Git pre-fills the todo list with `fixup` lines, so you only save and close. To skip even that, set `$env:GIT_SEQUENCE_EDITOR = "true"` before the rebase and run `Remove-Item Env:GIT_SEQUENCE_EDITOR` afterwards. This relies on Git's bundled shell; if it errors, use the editor instead.

## 9. How Git works (theory)

Git stores snapshots of your project, and branches, tags and `HEAD` are only labels pointing at those snapshots.

### The four places your work lives

| Place | What it holds | Moves data with |
| --- | --- | --- |
| Working folder | The files you see and edit | `git restore`, `git switch` |
| Staging area (index) | What will go into the next commit | `git add`, `git restore --staged` |
| Local repository (`.git`) | All commits, branches and tags | `git commit`, `git reset` |
| Remote repository | A shared copy, usually named `origin` | `git push`, `git fetch`, `git pull` |

### Key terms

| Term | Meaning |
| --- | --- |
| Commit | A snapshot with a message, an author, a date and a pointer to its parent commit |
| Hash | The 40-character ID of a commit; the short form (7 characters) is usually enough |
| Branch | A movable label on a commit; it moves forward when you commit |
| Tag | A fixed label on a commit, usually used for releases |
| `HEAD` | The commit or branch you are on right now |
| `HEAD~2` | The commit two steps before `HEAD` |
| `ORIG_HEAD` | Where `HEAD` was before a risky command such as reset, merge or rebase |
| Upstream | The remote branch your local branch is linked to by `git push -u` |
| Detached `HEAD` | `HEAD` points at a commit, not a branch; save the work with `git switch -c new-branch` |
| Reflog | A local log of every place `HEAD` has been; `git reflog` shows it, and it expires after a set time (90 days by default) |

### Merge versus rebase

A merge joins two branches and keeps both histories, adding a merge commit unless it is a fast-forward. A rebase replays your commits on top of another branch, which gives a straight history but new hashes.

### Which commands rewrite history

`git commit --amend`, `git reset`, `git rebase` and squashing all create new commits and abandon the old ones. This is safe for commits only you have, and risky for commits already pushed. For pushed commits, use `git revert`, which adds a new commit that undoes the old one.

## 10. .gitignore

A `.gitignore` file is a plain text file that lists the files and folders Git should not track.

### Create it

For a .NET project, one command creates a complete file:

```powershell
dotnet new gitignore
```

Or create `.gitignore` in the repo root by hand. A starter for C# and Selenium projects:

```
bin/
obj/
.vs/
*.user
TestResults/
allure-results/
allure-report/
```

### Five rules to know

| Line | Meaning |
| --- | --- |
| `bin/` | Ignore any folder named bin |
| `*.log` | Ignore every file ending in .log |
| `/build` | Ignore `build` only in the repo root |
| `!keep.log` | Do not ignore this file, even if an earlier line matched it |
| `# text` | A comment |

### Where ignore rules can live

| File | Shared with the team? | Use it for |
| --- | --- | --- |
| `.gitignore` in the repo | Yes | Build output, IDE folders, logs |
| `.git/info/exclude` | No | Your own files in one repo |
| Global file (`git config --global core.excludesFile <path>`) | No | Your OS and editor files in every repo |

### A file is still tracked after you ignore it

`.gitignore` only affects files Git is not tracking yet. To stop tracking a file you already committed, keep it on disk and remove it from Git:

```powershell
git rm -r --cached bin obj
git commit -m "Stop tracking build output"
```

### Check why a file is ignored

```powershell
git check-ignore -v bin\Debug\app.dll
```

It prints the file and line of the rule that ignores the file.

## 11. Local server for a server-side hook

A server-side hook runs inside a bare repository, so you build a local bare repo as your "server" and push to it from a working clone.

| Piece | Folder | Role |
| --- | --- | --- |
| Server repo | `D:\Practice\server-repo.git` | Bare repo that holds the server hooks |
| Working clone | `D:\Practice\hook-demo` | Where you commit and push from |

### Step 1. Create the server repo

```powershell
cd D:\Practice
git init --bare --initial-branch=master server-repo.git
```

`--bare` means no working files, only history, like a real server. Git creates a `hooks` folder inside it.

### Step 2. Look at the hooks folder

```powershell
dir D:\Practice\server-repo.git\hooks
```

Files ending in `.sample` are ignored. A real hook has the exact hook name and no extension.

| Server hook | Runs | Can reject the push? |
| --- | --- | --- |
| `pre-receive` | Once, before anything is accepted | Yes |
| `update` | Once per branch being updated | Yes |
| `post-receive` | After the push is accepted | No |

### Step 3. Add a first hook and see it run

Run this at the PowerShell prompt, then check the file:

```powershell
$lines = @(
'#!/bin/sh',
'echo "Server hook: push received"'
)
[System.IO.File]::WriteAllText("D:\Practice\server-repo.git\hooks\post-receive", ($lines -join "`n") + "`n")
Get-Content D:\Practice\server-repo.git\hooks\post-receive
```

`Get-Content` must show only the two shell lines, not the `$lines = @(` command.

### Step 4. Make a working clone

```powershell
cd D:\Practice
git clone server-repo.git hook-demo
cd hook-demo
```

Git warns that you cloned an empty repository. That is expected.

### Step 5. Push and watch the hook run

```powershell
echo "first" > first.txt
git add first.txt
git commit -m "Add first file"
git push -u origin HEAD
```

Lines that start with `remote:` come from the server. You should see `remote: Server hook: push received`.

### Step 6. Add a rule: reject a push with more than one commit

Run this at the prompt. It creates a `pre-receive` hook in the server repo:

```powershell
$lines = @(
'#!/bin/sh',
'zero="0000000000000000000000000000000000000000"',
'while read old new ref; do',
'  if [ "$old" = "$zero" ]; then',
'    count=$(git rev-list "$new" --not --all | wc -l | tr -d " ")',
'  else',
'    count=$(git rev-list "$old..$new" | wc -l | tr -d " ")',
'  fi',
'  if [ "$count" -gt 1 ]; then',
'    echo "ERROR: Push rejected. You pushed $count commits."',
'    echo "Only 1 commit per push is allowed."',
'    exit 1',
'  fi',
'done',
'exit 0'
)
[System.IO.File]::WriteAllText("D:\Practice\server-repo.git\hooks\pre-receive", ($lines -join "`n") + "`n")
Get-Content D:\Practice\server-repo.git\hooks\pre-receive
```

The hook receives one line per branch (old position, new position, branch name). It counts the new commits and exits with an error if there is more than one.

### Step 7. Test the rule

```powershell
echo "second" > second.txt
git add second.txt
git commit -m "Add second file"
echo "third" > third.txt
git add third.txt
git commit -m "Add third file"
git log --oneline -3
git push
```

Expected output:

```
remote: ERROR: Push rejected. You pushed 2 commits.
remote: Only 1 commit per push is allowed.
 ! [remote rejected] master -> master (pre-receive hook declined)
```

### Step 8. Push one commit at a time

```powershell
git push origin HEAD~1:master
git push
```

The first command pushes only the older commit, and the second pushes the newest. Each push has one commit, so both are accepted.

### Step 9. Change, disable or remove a hook

| Goal | Command |
| --- | --- |
| Change it | Run the creation command again with the new lines |
| Disable it | `ren D:\Practice\server-repo.git\hooks\pre-receive pre-receive.off` |
| Remove it | `del D:\Practice\server-repo.git\hooks\pre-receive` |

A change applies to the very next push. No restart is needed.

### Troubleshooting

- `cannot spawn` or a hook that does not run: check with `Get-Content` that the file starts with `#!/bin/sh`, and that it holds the script, not the PowerShell command.
- The hook has no extension, and it sits in the server repo's `hooks` folder, not in the clone's `.git\hooks`.
- `git push --no-verify` does not skip a server hook.
- GitHub.com does not let you add your own server-side hooks. Use branch protection rules, rulesets and GitHub Actions for the same job. GitHub Enterprise Server supports `pre-receive` hooks.

### Clean up

```powershell
cd D:\Practice
Remove-Item -Recurse -Force hook-demo, server-repo.git
```

This deletes both folders permanently.
