using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class PixelRectangle
{
	private int bottomField;

	private int leftField;

	private int rightField;

	private int topField;

	public int Bottom
	{
		get
		{
			return bottomField;
		}
		set
		{
			bottomField = value;
		}
	}

	public int Left
	{
		get
		{
			return leftField;
		}
		set
		{
			leftField = value;
		}
	}

	public int Right
	{
		get
		{
			return rightField;
		}
		set
		{
			rightField = value;
		}
	}

	public int Top
	{
		get
		{
			return topField;
		}
		set
		{
			topField = value;
		}
	}
}
