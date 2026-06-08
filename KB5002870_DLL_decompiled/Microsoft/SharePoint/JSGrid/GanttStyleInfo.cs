using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GanttStyleInfo : IJsonSerializable
{
	public IEnumerable<string> FieldKeyRedrawFilter { get; set; }

	private IDictionary<object, GanttBarStyle> BarStyles { get; set; }

	public GanttStyleInfo()
	{
		BarStyles = new Dictionary<object, GanttBarStyle>();
	}

	public void AddBarStyle(GanttBarStyle barStyle)
	{
		BarStyles[barStyle.ID] = barStyle;
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
