using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class LineDriveMapOptions
{
	private ImageFormat formatField;

	private MapReturnType returnTypeField;

	private MapFontSize fontSizeField;

	private PaletteType paletteTypeField;

	private string destinationIconDataSourceField;

	private string destinationIconNameField;

	public ImageFormat Format
	{
		get
		{
			return formatField;
		}
		set
		{
			formatField = value;
		}
	}

	[DefaultValue(MapReturnType.ReturnImage)]
	public MapReturnType ReturnType
	{
		get
		{
			return returnTypeField;
		}
		set
		{
			returnTypeField = value;
		}
	}

	[DefaultValue(MapFontSize.Smaller)]
	public MapFontSize FontSize
	{
		get
		{
			return fontSizeField;
		}
		set
		{
			fontSizeField = value;
		}
	}

	public PaletteType PaletteType
	{
		get
		{
			return paletteTypeField;
		}
		set
		{
			paletteTypeField = value;
		}
	}

	public string DestinationIconDataSource
	{
		get
		{
			return destinationIconDataSourceField;
		}
		set
		{
			destinationIconDataSourceField = value;
		}
	}

	public string DestinationIconName
	{
		get
		{
			return destinationIconNameField;
		}
		set
		{
			destinationIconNameField = value;
		}
	}

	public LineDriveMapOptions()
	{
		returnTypeField = MapReturnType.ReturnImage;
		fontSizeField = MapFontSize.Smaller;
	}
}
