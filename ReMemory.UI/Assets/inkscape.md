## Inkscape commands to use for export here

```
inkscape --shell
```

```
action-list
```

```
select-all

file-open:icon_terminal.svg
export-type:svg
export-filename:test.svg
export-text-to-path
export-do

object-to-path
object-stroke-to-path
path-union
```

inkscape --actions "select-all;object-to-path;object-stroke-to-path;path-union;export-type:svg;export-filename:test.svg;export-do;"

inkscape --actions "select-all;object-to-path;object-stroke-to-path;path-union;export-type:svg;export-filename:-;export-do;" icon_terminal.svg


cat icon_terminal.svg \
    | inkscape --pipe --actions "select-all;object-to-path;object-stroke-to-path;path-union;export-type:svg;export-filename:-;export-do;" \
    | sed -n 's/.*\sd="\([^"]*\)".*/\1/p' \
    | sed -nE "s/(.*)/<StreamGeometry x:Key=\"icon_terminal\">\1<\/StreamGeometry>/p"
