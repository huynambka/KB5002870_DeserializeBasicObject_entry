using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("Type = {Type}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class Update : IJsonSerializable
{
	public enum UpdateType
	{
		Insert,
		Level,
		Prop,
		Delete
	}

	public abstract UpdateType Type { get; }

	public object RecordKey { get; set; }

	protected Update(object recordKey)
	{
		RecordKey = recordKey;
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
