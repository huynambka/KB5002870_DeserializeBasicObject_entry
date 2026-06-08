using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CellStyle : IJsonSerializable
{
	public string Font { get; set; }

	public string FontSize { get; set; }

	public string FontWeight { get; set; }

	public string FontStyle { get; set; }

	public string TextColor { get; set; }

	public string BackgroundColor { get; set; }

	public string TextAlign { get; set; }

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
