using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("Value = {Value}, LocalString = {LocalString}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LookupTypeItem : IJsonSerializable, IEquatable<LookupTypeItem>
{
	public object Value { get; set; }

	public string LocalString { get; set; }

	public string ImageUrl { get; set; }

	public string StyleId { get; set; }

	public LookupTypeItem(object value, string localStr)
	{
		Value = value;
		LocalString = localStr;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return LocalString;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(LookupTypeItem other)
	{
		if (other != null)
		{
			return object.Equals(Value, other.Value);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
