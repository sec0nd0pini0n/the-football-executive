#!/bin/sh
# Stops files that must never reach this public repository. Looks at what is staged; with --all at every tracked file.
cd "$(git rev-parse --show-toplevel)" || exit 1
if [ "$1" = "--all" ]; then list=$(git ls-files); else list=$(git diff --cached --name-only --diff-filter=ACMR); fi
bad=0
say() { echo "STOP: $1"; bad=1; }
oldifs=$IFS; IFS='
'
for f in $list; do
  case "$f" in
    *.dll|*.dylib|*.so|*.exe|*.bundle|*.assets|*.fm|*.log|*.pem|*.key|.env*|*/.env*) say "$f: this kind of file is never committed"; continue;;
    *.ttf|*.otf) [ -f "$(dirname "$f")/LICENSE-$(basename "${f%.*}").txt" ] || say "$f: a font needs its licence beside it";;
  esac
  [ "$f" = "tools/check-public.sh" ] && continue
  body=$(git show ":$f" | LC_ALL=C tr -d '\000')
  size=$(git cat-file -s ":$f"); [ "$size" -gt 5000000 ] && say "$f: larger than 5 MB"
  printf '%s' "$body" | LC_ALL=C grep -Eq '/(Users|home)/[A-Za-z0-9._-]+/|[A-Z]:\\Users\\[A-Za-z0-9._-]+' && say "$f: holds a home folder path"
  # picture data has random letters that look like a short address; ca@trufo.ai belongs to the mark that says "made with AI"
  case "$f" in *.png|*.jpg|*.jpeg|*.webp) min=3; skip='noreply|^ca@trufo\.ai$';; *) min=1; skip='noreply';; esac
  printf '%s' "$body" | LC_ALL=C grep -aEo "[A-Za-z0-9._%+-]{$min,}@[A-Za-z0-9-]{$min,}\.[A-Za-z]{2,}|ca@trufo\.ai" | LC_ALL=C grep -avE "$skip" | grep -q . && say "$f: holds an email address"
  printf '%s' "$body" | LC_ALL=C grep -Eq 'gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|-----BEGIN [A-Z ]*PRIVATE KEY' && say "$f: holds a secret"
done
IFS=$oldifs
[ $bad -eq 0 ] && echo "check-public: fine"
exit $bad
