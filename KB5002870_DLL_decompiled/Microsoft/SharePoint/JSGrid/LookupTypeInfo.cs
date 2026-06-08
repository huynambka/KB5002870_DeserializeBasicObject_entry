using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("Id = {Id}, {Lookup}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LookupTypeInfo
{
	private IDictionary<object, string> dataToStringMap;

	public string Id { get; private set; }

	public IEnumerable<LookupTypeItem> Lookup { get; private set; }

	public bool ShowImage { get; set; }

	public bool ShowText { get; set; }

	public bool LimitToList { get; set; }

	public LookupTypeInfo(string id, IEnumerable<LookupTypeItem> items)
	{
		Id = id;
		Lookup = items;
		ShowText = true;
		LimitToList = true;
		dataToStringMap = items.Distinct(EqualityComparer<LookupTypeItem>.Default).ToDictionary((LookupTypeItem item) => item.Value, (LookupTypeItem item) => item.LocalString);
	}

	internal int ValueComparer(object x, object y, bool strict)
	{
		string value = null;
		string value2 = null;
		if (x != null)
		{
			dataToStringMap.TryGetValue(x, out value);
		}
		if (y != null)
		{
			dataToStringMap.TryGetValue(y, out value2);
		}
		return GridSerializer.DefaultCompare(value, value2, strict);
	}

	internal string ValueLocalizer(DataRow row, object value)
	{
		if (value != null)
		{
			dataToStringMap.TryGetValue(value, out var value2);
			return value2;
		}
		return null;
	}
}
