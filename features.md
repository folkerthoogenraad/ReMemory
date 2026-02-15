### Staged categories
If something is in a category, it means that the tag for it _must_ be present in the query for it to show up.
All things in the same category get collapsed to the name of the category itself, and won't show as a full result. This keeps results small. If you want to add the tag to your search, you can press enter to add the category tag to your query automatically (thereby expanding the result).

Example:

```
> docke|
  | docker start all
  | docker stop all
  | #snippets (10 results)
  | #notes (2 results)
```


```
  docke|
  | docker start all
  | docker stop all
> | #snippets (10 results)
  | #notes (2 results)
```


```
> [#snippets] docke|
  | docker snippet 1
  | docker snippet 2
  | docker snippet 3
  | ...
```

### Tags
If you don't type a tag fully, I.e. `#snippe` instead of the full snippet, you filter on a non existing tag. Then, at the bottom you do still get results for possible tags you may mean instead. This is just a search on all tags, and selecting that updates the search query instead.
