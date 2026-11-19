#!/usr/bin/env bash
# Build and publish the web app over ssh.
# Usage: MBE_HOST=user@host ./publish.sh <site>   (e.g. demo -> /var/www/mbe-demo)
set -euo pipefail

TARGET="${1:?usage: MBE_HOST=user@host $0 <site>}"
HOST="${MBE_HOST:?set MBE_HOST to the ssh destination, e.g. user@host}"
DEST="/var/www/mbe-$TARGET/"
ROOT="$(cd "$(dirname "$0")" && pwd)"
PRJDIR="$ROOT/Web"

cd "$ROOT"
REV="$(git rev-parse HEAD)"
if [ -n "$(git status --porcelain)" ]; then
	REV="$REV-dirty"
fi
echo "Publishing $(git rev-parse --abbrev-ref HEAD) @ $REV to $HOST:$DEST"

msbuild

rsync -aze ssh --exclude=".*" --exclude="*.psd" --exclude="*.svg" --exclude="logo.png" --exclude="welcome.png" "$PRJDIR/Content" "$HOST:$DEST"
rsync -avze ssh --exclude=".*" "$PRJDIR/Scripts" "$PRJDIR/Views" "$HOST:$DEST"
rsync -aze ssh --exclude="Microsoft.Web.Infrastructure.dll" --exclude=".*" --exclude="*.xml" --exclude="*.config" --exclude="*.pdb" --exclude="*/*/" "$PRJDIR/bin" "$HOST:$DEST"

# Record what was deployed, so the server can answer "which commit is this?"
echo "$REV $(date '+%Y-%m-%d %H:%M:%S %z')" | ssh "$HOST" "cat > $DEST/REVISION"
