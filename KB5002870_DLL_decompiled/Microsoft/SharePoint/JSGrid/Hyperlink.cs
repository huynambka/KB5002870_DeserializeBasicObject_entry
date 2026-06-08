using System;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Hyperlink : IComparable, IJsonSerializable
{
	public string Display { get; set; }

	public string Address { get; set; }

	public int CompareTo(object obj)
	{
		return StringComparer.CurrentCultureIgnoreCase.Compare(Display, (obj as Hyperlink)?.Display);
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
