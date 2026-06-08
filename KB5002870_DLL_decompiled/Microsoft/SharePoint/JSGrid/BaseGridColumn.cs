using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseGridColumn : IJsonSerializable
{
	public string ColumnKey { get; set; }

	public abstract IEnumerable<string> FieldKeys { get; set; }

	public string Name { get; set; }

	public string ImgSrc { get; set; }

	public string ImgRawSrc { get; set; }

	public int Width { get; set; }

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
