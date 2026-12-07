# Add a standalone region (a parent object with no relation)

Use this guide when you want a merge region whose data is not linked to the
`Case` → `Parties` relation. The sample includes `CurrentUser` (the signed-in
user's details) and `Dates` (today and dates 5 to 365 days from today).

A standalone region is merged in its own pass, before the Case/Parties pass.
It needs no relation key.

## What you change

| Step | File | What to do |
| --- | --- | --- |
| 1 | `Server-Side/src/Models/FieldSchema.cs` | Add the region name and its fields to `MergeFieldConfig`. |
| 2 | `Server-Side/src/Models/CaseModels.cs` | Add the data class and a property that holds the data. |
| 3 | `Server-Side/src/Data/CaseRepository.cs` | Fill that property when you load the case. |
| 4 | `Server-Side/src/Services/DocumentMergeService.cs` | Add a `Build…Table` method and a `Has…` check for your region name, and merge it in its own pass. |
| 5 | Template | Insert the region in the editor: `BeginGroup:<Region>` … `EndGroup:<Region>` with merge fields inside. |

The sample already has `CurrentUser` and `Dates`. The date fields are `Today`,
`TodayCapitals`, and `Day5`, `Day10`, `Day15`, `Day20`, `Day30`, `Day40`,
`Day45`, `Day50`, `Day60`, `Day90`, `Day180`, and `Day365`. All date fields use
`MM/dd/yyyy` format; `TodayCapitals` matches `Today` because the format is numeric.

## Step 1: schema

Add one entry per field. The dictionary key must match the merge field name in the template.

```csharp
public const string CurrentUserRegionName = "CurrentUser";

[CurrentUserRegionName] = new Dictionary<string, FieldSchemaEntry>
{
    ["FirstName"] = new FieldSchemaEntry { Type = FieldTypes.String, Label = "First Name", FromData = true },
    ["LastName"]  = new FieldSchemaEntry { Type = FieldTypes.String, Label = "Last Name",  FromData = true },
    ["Email"]     = new FieldSchemaEntry { Type = FieldTypes.String, Label = "Email Address", FromData = true }
}
```

- `FromData = true` means the value comes from your data object.
- `FromData = false` (the default) means the user is asked for the value when it is missing.

## Step 2 and 3: data

Add a property to `CaseData` (or pass the value in another way) and fill it when the case loads.
The sample stores the signed-in user on each case. For a real application, read the user from your
authentication context instead.

```csharp
public class CaseData
{
    // ...existing properties...
    public CurrentUserData CurrentUser { get; set; }
}
```

## Step 4: merge it in its own pass

Build a data set with one row per standalone table. The sample has two: `CurrentUser` and `Dates`. They are related by `CurrentUserId`, the same way Case and Parties are related:

```csharp
public static DataSet BuildCurrentUserDataSet(List<CaseData> cases)
{
    var ds = new DataSet();

    var userFields = MergeFieldConfig.DataFields(CurrentUserRegionName);
    var userTable = new DataTable(CurrentUserRegionName);
    userTable.Columns.Add(CurrentUserRelationKey);
    foreach (var f in userFields) { userTable.Columns.Add(f); }
    userTable.Rows.Add(RowValues("1", cases.FirstOrDefault()?.CurrentUser, userFields));
    ds.Tables.Add(userTable);

    var datesFields = MergeFieldConfig.DataFields(DatesRegionName);
    var datesTable = new DataTable(DatesRegionName);
    datesTable.Columns.Add(CurrentUserRelationKey);
    foreach (var f in datesFields) { datesTable.Columns.Add(f); }
    datesTable.Rows.Add(RowValues("1", cases.FirstOrDefault()?.Dates, datesFields));
    ds.Tables.Add(datesTable);

    return ds;
}
```

Then, in `RunMergeOnDocument`, merge the standalone data before the Case/Parties merge:

```csharp
if (hasCurrentUserRegion)
{
    standaloneGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { CurrentUserRegionName, DatesRegionName };
    doc.MailMerge.ExecuteNestedGroup(BuildCurrentUserDataSet(cases), BuildCurrentUserCommands(hasDatesRegion));
}
standaloneGroups = null;
```

Why the extra code is needed:

- `standaloneGroups` tells the handlers which groups belong to the pass that is running. Each handler skips groups from other passes, so one region does not clear another or the Case/Parties data.
- Standalone regions run first. Once a region is merged, it is gone from the document, so the Case/Parties pass never sees it.

**A region nested inside another standalone region** (such as `Dates` inside `CurrentUser`) needs a relation, as shown above. Without it, DocIO has no rows for the inner fields, and the user is prompted for them. In the sample, `Dates` works both inside and outside `CurrentUser`. Inside, it is merged with `CurrentUser` through the relation. Outside, it is merged on its own with `ExecuteGroup`. A new region with no link to `CurrentUser` can use its own `ExecuteGroup` call.

To add another standalone region, copy this pattern: a constant, schema entry, data model, builder, a region check, and its place in the standalone pass.

## Step 5: template

In the editor, insert a region with the Merge Fields panel's custom region option, or insert fields like these:

```
«BeginGroup:CurrentUser»
From: «CurrentUser:FirstName» «CurrentUser:LastName» («CurrentUser:Email»)
«EndGroup:CurrentUser»

«BeginGroup:Dates»
Date: «Dates:Today»
«EndGroup:Dates»
```

Fields inside the region appear in the Merge Fields panel automatically, because the panel reads the schema.

## Checking the result

1. Run the sample (backend and client).
2. Build a template with the region.
3. Click **Preview**. The region should show the user's values once.
4. If a value is blank, the prompt dialog asks for it. Check the field is spelled the same in the schema and the template.

## Common mistakes

- Using the same table name for two regions. Each `DataTable` name must be unique in the `DataSet`.
- Forgetting the standalone-region guard. Another merge pass may then clear the region before it is merged.
