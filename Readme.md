# Issue: Date filter doesn't convert epoch time to desired output format

### Background
While working with Azure Logic Apps, I needed to create a Liquid template to transform JSON data. During this process, I noticed that the standard `Date` filter in DotLiquid does not correctly parse UNIX epoch timestamps and convert them to the desired output format.

I found a previous discussion about this exact problem: [GitHub Issue #322](https://github.com/dotliquid/dotliquid/issues/322), where another user reported the same behavior, but the issue was closed.

### Local Testing and Verification
To ensure this issue still exists and wasn't specific to Azure Logic Apps, I set up a minimal reproducible test locally using a C# console application and the latest version of the `DotLiquid` library.

**Input JSON (`input.json`):**
```json
{
    "time": 1717581045
}
```

**Liquid Template (`DateFilterTest.liquid`):**
```liquid
{
    "TransformedDate": "{{ content.time | Date: 'yyyy-MM-dd' }}"
}
```

**Result:**
When executing the transformation, the epoch timestamp is simply returned as an unformatted string instead of parsing it to a `DateTime`.

**Output:**
```json
{
    "TransformedDate": "1717581045"
}
```

### Why I am opening this issue
I am opening this issue to provide proof that this limitation is still present in the current release and continues to affect developers who rely on epoch time conversions in their liquid templates.

### Proposed Solution and Contribution
If I can get confirmation from the maintainers that this would be a welcome addition, **I am fully ready to contribute to this repository**. I would like to submit a Pull Request to fix this problem natively by extending the standard `Date` filter to properly detect and convert UNIX epoch timestamps into standard date formats.