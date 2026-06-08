using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class HotArea
{
	private PixelRectangle iconRectangleField;

	private PixelRectangle labelRectangleField;

	private string pinIDField;

	public PixelRectangle IconRectangle
	{
		get
		{
			return iconRectangleField;
		}
		set
		{
			iconRectangleField = value;
		}
	}

	public PixelRectangle LabelRectangle
	{
		get
		{
			return labelRectangleField;
		}
		set
		{
			labelRectangleField = value;
		}
	}

	public string PinID
	{
		get
		{
			return pinIDField;
		}
		set
		{
			pinIDField = value;
		}
	}
}
