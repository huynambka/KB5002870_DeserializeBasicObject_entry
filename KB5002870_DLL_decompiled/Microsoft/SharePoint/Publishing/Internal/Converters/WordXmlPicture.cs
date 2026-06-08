using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

internal class WordXmlPicture
{
	private const uint ExtentToPixelConversionFactor = 12700u;

	private uint width;

	private bool widthSet;

	private uint height;

	private bool heightSet;

	private string targetFrame;

	private string tooltip;

	private string hlinkRef;

	private string alt;

	private byte[] data;

	private string id;

	private string src;

	private string style;

	private string type;

	public uint Width
	{
		get
		{
			return width;
		}
		set
		{
			widthSet = true;
			width = value;
		}
	}

	public bool WidthSet => widthSet;

	public uint Height
	{
		get
		{
			return height;
		}
		set
		{
			heightSet = true;
			height = value;
		}
	}

	public bool HeightSet => heightSet;

	public string TargetFrame
	{
		get
		{
			return targetFrame;
		}
		set
		{
			targetFrame = value;
		}
	}

	public string Tooltip
	{
		get
		{
			return tooltip;
		}
		set
		{
			tooltip = value;
		}
	}

	public string HlinkReference
	{
		get
		{
			return hlinkRef;
		}
		set
		{
			hlinkRef = value;
		}
	}

	public string Alt
	{
		get
		{
			return alt;
		}
		set
		{
			alt = value;
		}
	}

	public byte[] Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public string Src
	{
		get
		{
			return src;
		}
		set
		{
			src = value;
		}
	}

	public string Style
	{
		get
		{
			return style;
		}
		set
		{
			style = value;
		}
	}

	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	internal void ReadStandardAttributes(XmlNode fromNode)
	{
		ID = DocXPageConverter.getAttributeValue(fromNode, "id");
		Type = DocXPageConverter.getAttributeValue(fromNode, "type");
		Alt = DocXPageConverter.getAttributeValue(fromNode, "alt");
		Style = DocXPageConverter.getAttributeValue(fromNode, "style");
	}

	internal void ReadLinkAttributes(XmlNode fromNode)
	{
		TargetFrame = DocXPageConverter.getAttributeValue(fromNode, "tgtFrame");
		Tooltip = DocXPageConverter.getAttributeValue(fromNode, "tooltip");
	}

	internal void ReadSizeAttributes(XmlNode fromNode)
	{
		string text = null;
		text = DocXPageConverter.getAttributeValue(fromNode, "cx");
		if (!string.IsNullOrEmpty(text))
		{
			Width = Convert.ToUInt32(text, CultureInfo.InvariantCulture) / 12700;
		}
		text = DocXPageConverter.getAttributeValue(fromNode, "cy");
		if (!string.IsNullOrEmpty(text))
		{
			Height = Convert.ToUInt32(text, CultureInfo.InvariantCulture) / 12700;
		}
	}
}
