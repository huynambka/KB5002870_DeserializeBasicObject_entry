using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LookupTableDefinition
{
	public readonly Guid Uid;

	public readonly string Name;

	public readonly LookupTableItem[] Items;

	public LookupTableDefinition(CultureInfo currentCulture, Guid tableUid, string tableResourceId, params LookupTableItem[] lookupTableItems)
	{
		Uid = tableUid;
		Name = LocalizedString(tableResourceId, currentCulture);
		Items = lookupTableItems;
		LookupTableItem[] items = Items;
		foreach (LookupTableItem lookupTableItem in items)
		{
			lookupTableItem.Name = LocalizedString(lookupTableItem.ResourceId, currentCulture);
		}
	}

	internal static string LocalizedString(string resourceId, CultureInfo currentCulture)
	{
		string text = PSResourceManager.PSI.GetString(resourceId, currentCulture);
		if (string.IsNullOrEmpty(text))
		{
			return resourceId;
		}
		return text.Trim();
	}
}
