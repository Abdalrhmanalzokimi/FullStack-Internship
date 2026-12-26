#!/usr/bin/env bash
set -e
ComSpec="$(cygpath -w "$(which sh)")" "/c/Program Files/nodejs/node.exe" ./node_modules/@angular/cli/bin/ng.js build
PORT=4200 HOST=127.0.0.1 NG_ALLOWED_HOSTS=127.0.0.1,localhost "/c/Program Files/nodejs/node.exe" ./dist/internship-hr-ui/server/server.mjs
