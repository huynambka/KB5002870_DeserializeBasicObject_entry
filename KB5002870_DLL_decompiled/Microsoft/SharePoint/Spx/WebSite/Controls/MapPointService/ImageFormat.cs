using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class ImageFormat
{
	private string mimeTypeField;

	private int heightField;

	private int widthField;

	[DefaultValue("image/gif")]
	public string MimeType
	{
		get
		{
			return mimeTypeField;
		}
		set
		{
			mimeTypeField = value;
		}
	}

	[DefaultValue(240)]
	public int Height
	{
		get
		{
			return heightField;
		}
		set
		{
			heightField = value;
		}
	}

	[DefaultValue(296)]
	public int Width
	{
		get
		{
			return widthField;
		}
		set
		{
			widthField = value;
		}
	}

	public ImageFormat()
	{
		mimeTypeField = "image/gif";
		heightField = 240;
		widthField = 296;
	}
}
