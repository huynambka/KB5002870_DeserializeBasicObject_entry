using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("ColumnName = {ColumnName}, IsDescending = {IsDescending}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FieldOrder : IJsonSerializable
{
	public string FieldKey { get; private set; }

	public bool IsDescending { get; private set; }

	public FieldOrder(string fieldKey, bool isDescending)
	{
		FieldKey = fieldKey;
		IsDescending = isDescending;
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
