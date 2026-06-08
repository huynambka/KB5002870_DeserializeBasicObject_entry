using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GanttBarStyle : IJsonSerializable
{
	private BarShape _shape;

	private Color _color;

	private BarPattern _pattern;

	private BarEndShape _barStartShape;

	private Color _barStartShapeColor;

	private BarShapePattern _barStartPattern;

	private BarEndShape _barEndShape;

	private Color _barEndShapeColor;

	private BarShapePattern _barEndPattern;

	private string _startFieldName;

	private string _endFieldName;

	private int _linkPriority;

	internal object ID { get; private set; }

	public GanttBarStyle(object id, BarShape shape, Color color, BarPattern pattern, BarEndShape barStartShape, Color barStartShapeColor, BarShapePattern barStartPattern, BarEndShape barEndShape, Color barEndShapeColor, BarShapePattern barEndPattern, string startFieldName, string endFieldName, int linkPriority)
	{
		ID = id;
		_shape = shape;
		_color = color;
		_pattern = pattern;
		_barStartShape = barStartShape;
		_barStartShapeColor = barStartShapeColor;
		_barStartPattern = barStartPattern;
		_barEndShape = barEndShape;
		_barEndShapeColor = barEndShapeColor;
		_barEndPattern = barEndPattern;
		_startFieldName = startFieldName;
		_endFieldName = endFieldName;
		_linkPriority = linkPriority;
	}

	private string SerializeColor(Color c)
	{
		return "#" + (c.ToArgb() & 0xFFFFFF).ToString("X6", CultureInfo.InvariantCulture);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string ToJson(Serializer s)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("startField", _startFieldName);
		dictionary.Add("endField", _endFieldName);
		dictionary.Add("linkPriority", _linkPriority);
		dictionary.Add("shape", _shape);
		dictionary.Add("color", SerializeColor(_color));
		dictionary.Add("pattern", _pattern);
		dictionary.Add("start", new Dictionary<string, object>
		{
			{ "shape", _barStartShape },
			{
				"color",
				SerializeColor(_barStartShapeColor)
			},
			{ "pattern", _barStartPattern }
		});
		dictionary.Add("end", new Dictionary<string, object>
		{
			{ "shape", _barEndShape },
			{
				"color",
				SerializeColor(_barEndShapeColor)
			},
			{ "pattern", _barEndPattern }
		});
		Dictionary<string, object> o = dictionary;
		return ((s != null) ? s : Serializer.Shared).SerializeToJson(o);
	}
}
