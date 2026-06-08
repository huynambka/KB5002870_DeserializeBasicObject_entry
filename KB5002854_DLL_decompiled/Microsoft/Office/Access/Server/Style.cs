using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Access.Server.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal class Style
{
	internal const string TextAlignment = "text-align";

	internal const string Padding = "padding";

	internal const string BorderWidth = "border-width";

	internal const string FontSize = "font-size";

	internal const string LineHeight = "line-height";

	private const string Background = "background-color";

	private const string BackgroundImage = "background-image";

	private const string BorderStyle = "border-style";

	private const string EffectSize = "AccessControl.EffectSize";

	private const string BorderColor = "border-color";

	private const string Transparent = "transparent";

	private const int DefaultFontSize = 11;

	private const int DefaultBorderWidth = 1;

	private const string DefaultPadding = "2,0,2,0";

	private const string DefaultCellPadding = "2,2,2,2";

	private const string DefaultBackground = "#ffffff";

	private static Style emptyStyle;

	private static Dictionary<string, string> s_lookupTable = new Dictionary<string, string>
	{
		{ "Control.Background", "background-color" },
		{ "Control.BorderThickness", "border-width" },
		{ "Control.Padding", "padding" },
		{ "Control.FontStyle", "font-style" },
		{ "Control.FontFamily", "font-family" },
		{ "Control.FontSize", "font-size" },
		{ "Control.FontWeight", "font-weight" },
		{ "Control.TextDecorations", "text-decoration" },
		{ "Control.Foreground", "color" },
		{ "AccessControl.GridlineBorderBrush", "border-color" },
		{ "AccessControl.LineHeight", "line-height" },
		{ "AccessControl.TextAlignment", "text-align" }
	};

	private static Dictionary<string, string> s_webImageLookupTable = new Dictionary<string, string>
	{
		{ "AccessControl.WebImageTop", "top" },
		{ "AccessControl.WebImageLeft", "left" }
	};

	private static string[] s_ignoreTable = new string[36]
	{
		"AccessControl.ForeShade", "AccessControl.HoverForeShade", "AccessControl.PressedForeShade", "AccessControl.ForeThemeColorIndex", "AccessControl.HoverForeThemeColorIndex", "AccessControl.PressedForeThemeColorIndex", "AccessControl.ForeTint", "AccessControl.HoverForeTint", "AccessControl.PressedForeTint", "AccessControl.ForeColor",
		"AccessControl.HoverForeColor", "AccessControl.PressedForeColor", "AccessControl.BackShade", "AccessControl.HoverShade", "AccessControl.PressedShade", "AccessControl.BackThemeColorIndex", "AccessControl.HoverThemeColorIndex", "AccessControl.PressedThemeColorIndex", "AccessControl.BackTint", "AccessControl.HoverTint",
		"AccessControl.PressedTint", "AccessControl.BackColor", "AccessControl.HoverColor", "AccessControl.PressedColor", "AccessControl.BorderColor", "AccessControl.Bevel", "AccessControl.UseTheme", "AccessControl.Shape", "AccessControl.Glow", "AccessControl.Gradient",
		"AccessControl.Preset", "AccessControl.PresetMask", "AccessControl.Shadow", "AccessControl.SoftEdge", "AccessControl.BorderThemeColorIndex", "AccessControl.BorderBrushShade"
	};

	private bool bordersFixed;

	private bool lineHeightFixed;

	private bool webImageFixed;

	internal static Style EmptyStyle
	{
		get
		{
			if (emptyStyle == null)
			{
				emptyStyle = new Style();
			}
			return emptyStyle;
		}
	}

	internal string Name { get; set; }

	internal Dictionary<string, Attribute> Attributes { get; set; }

	internal bool ClusteredBackground { get; set; }

	internal Style BaseStyle { get; private set; }

	internal bool UsesAnchor { get; set; }

	internal Style OverrideStyle { private get; set; }

	internal string OriginalPadding
	{
		get
		{
			if (Attributes.TryGetValue("padding", out var value) && !string.IsNullOrEmpty(value.RawValue))
			{
				return value.RawValue;
			}
			return null;
		}
	}

	private Attribute OffsetPadding { get; set; }

	private string BackgroundColor
	{
		get
		{
			if (Attributes.TryGetValue("background-color", out var value) && !string.IsNullOrEmpty(value.Value))
			{
				return value.Value;
			}
			return null;
		}
	}

	private Style()
	{
		Attributes = new Dictionary<string, Attribute>();
	}

	internal static Style CreateStyle(string styleName, string attributeName, string value)
	{
		Style style = new Style();
		style.Name = styleName;
		Attribute attribute = new Attribute();
		attribute.Name = attributeName;
		attribute.RawValue = value;
		style.Attributes[attribute.Name] = attribute;
		return style;
	}

	internal static Style CreateFormStyle(string name, StaticControlInfo formControlInfo, string layoutsFolderRelativeUrl)
	{
		Style style = new Style();
		style.Name = name;
		if (!string.IsNullOrEmpty(formControlInfo.Picture))
		{
			Attribute attribute = new Attribute();
			attribute.Name = "background-image";
			attribute.RawValue = "url(\"" + layoutsFolderRelativeUrl + "/accsrv/resource.aspx" + "?" + "Resource" + "=" + SPHttpUtility.UrlKeyValueEncode(formControlInfo.Picture) + "\")";
			style.Attributes[attribute.Name] = attribute;
			if (!string.IsNullOrEmpty(formControlInfo.PictureAlignment))
			{
				attribute = new Attribute();
				attribute.Name = "background-position";
				attribute.RawValue = formControlInfo.PictureAlignment;
				style.Attributes[attribute.Name] = attribute;
			}
			attribute = new Attribute();
			attribute.Name = "background-repeat";
			attribute.RawValue = ((formControlInfo.PictureTiling != null) ? formControlInfo.PictureTiling : "no-repeat");
			style.Attributes[attribute.Name] = attribute;
			if (formControlInfo.PictureSizeMode == "Zoom")
			{
				attribute = new Attribute();
				attribute.Name = "background-size";
				attribute.RawValue = "100% 100%";
				style.Attributes[attribute.Name] = attribute;
			}
		}
		return style;
	}

	internal static Style SplitStyleForEmptyCell(Style cellStyle, string styleName)
	{
		string backgroundColor = cellStyle.BackgroundColor;
		if (backgroundColor != null)
		{
			return CreateStyle(styleName, "background-color", backgroundColor);
		}
		return null;
	}

	internal static Style ProcessStyleNode(XmlNode style, XmlNamespaceManager manager, string formUniqueToken, string webImageClusterUrl)
	{
		XmlAttribute xmlAttribute = style.Attributes["Key", "http://schemas.microsoft.com/winfx/2009/04/xaml"];
		Style style2 = new Style();
		style2.Name = formUniqueToken + "_" + xmlAttribute.Value;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		int value = (dictionary["top"] = -1);
		dictionary["left"] = value;
		Attribute attribute = null;
		XmlNodeList xmlNodeList = style.SelectNodes("d:Setter", manager);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute2 = item.Attributes["Property"];
			XmlAttribute xmlAttribute3 = item.Attributes["Value"];
			if (Array.IndexOf(s_ignoreTable, xmlAttribute2.Value) >= 0)
			{
				continue;
			}
			Attribute attribute2 = new Attribute();
			if (s_lookupTable.TryGetValue(xmlAttribute2.Value, out var value2))
			{
				if (!string.IsNullOrEmpty(xmlAttribute3.Value))
				{
					attribute2.Name = value2;
					attribute2.RawValue = xmlAttribute3.Value;
					style2.Attributes[attribute2.Name] = attribute2;
				}
			}
			else if (!string.IsNullOrEmpty(webImageClusterUrl) && s_webImageLookupTable.TryGetValue(xmlAttribute2.Value, out value2))
			{
				dictionary[value2] = int.Parse(xmlAttribute3.Value, CultureInfo.InvariantCulture);
			}
			else if (xmlAttribute2.Value.Equals("AccessControl.EffectSize", StringComparison.OrdinalIgnoreCase))
			{
				attribute = new Attribute();
				attribute.Name = "padding";
				attribute.RawValue = xmlAttribute3.Value;
			}
			else
			{
				ULS.SendTraceTag(964112994u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "ProcessStyleNode - an unknown property found: {0}", xmlAttribute2.Value);
			}
		}
		Attribute attribute3 = new Attribute();
		if (dictionary["left"] >= 0 && dictionary["top"] >= 0)
		{
			style2.SplitBaseStyle();
			attribute3.Name = "background-image";
			attribute3.RawValue = webImageClusterUrl;
			style2.Attributes[attribute3.Name] = attribute3;
			attribute3 = new Attribute();
			attribute3.Name = "background-position";
			attribute3.RawValue = string.Format(CultureInfo.InvariantCulture, "{0}px {1}px", new object[2]
			{
				-dictionary["left"],
				-dictionary["top"]
			});
			style2.Attributes[attribute3.Name] = attribute3;
			if (!style2.Attributes.TryGetValue("background-color", out attribute3))
			{
				attribute3 = new Attribute();
				attribute3.Name = "background-color";
				style2.Attributes[attribute3.Name] = attribute3;
			}
			attribute3.RawValue = "transparent";
			attribute3 = new Attribute();
			attribute3.Name = "border-style";
			attribute3.RawValue = "none";
			style2.Attributes[attribute3.Name] = attribute3;
			style2.ClusteredBackground = true;
		}
		if (attribute != null)
		{
			style2.SetEffectSize(attribute);
		}
		return style2;
	}

	internal int GetBorderWidth(bool horizontal)
	{
		return GetWidth(horizontal, "border-width", 1);
	}

	internal int GetPadding(bool horizontal)
	{
		return GetWidth(horizontal, "padding", 0);
	}

	internal void FixWebImagePadding(Style parentStyle, bool fixPaddingIfAbsent, bool defaultButtonPadding, bool effectSizeIncludesBorder)
	{
		if (webImageFixed)
		{
			return;
		}
		webImageFixed = true;
		Attribute value;
		bool flag = Attributes.TryGetValue("padding", out value);
		if (!flag && !fixPaddingIfAbsent)
		{
			return;
		}
		if (!flag)
		{
			value = new Attribute();
			value.Name = "padding";
			if (defaultButtonPadding)
			{
				value.RawValue = "2,0,2,0";
			}
		}
		value.MultiValue = true;
		if (!TryGetAppliedAttribute("border-width", out var attribute))
		{
			attribute = new Attribute();
			Attribute attribute2 = attribute;
			Attribute attribute3 = attribute;
			Attribute attribute4 = attribute;
			int num = (attribute.BottomNumber = 1);
			int num3 = (attribute4.TopNumber = num);
			int leftNumber = (attribute3.RightNumber = num3);
			attribute2.LeftNumber = leftNumber;
		}
		if (effectSizeIncludesBorder)
		{
			value.LeftNumber += attribute.LeftNumber / 2;
			value.RightNumber += attribute.RightNumber / 2;
			value.TopNumber += attribute.TopNumber / 2;
			value.BottomNumber += attribute.BottomNumber / 2;
		}
		else
		{
			value.LeftNumber += attribute.LeftNumber;
			value.RightNumber += attribute.RightNumber;
			value.TopNumber += attribute.TopNumber;
			value.BottomNumber += attribute.BottomNumber;
		}
		if (parentStyle != null && parentStyle.OffsetPadding != null)
		{
			value.LeftNumber += parentStyle.OffsetPadding.LeftNumber;
			value.TopNumber += parentStyle.OffsetPadding.TopNumber;
			value.RightNumber += parentStyle.OffsetPadding.RightNumber;
			value.BottomNumber += parentStyle.OffsetPadding.BottomNumber;
		}
		Attributes["padding"] = value;
	}

	internal void FixBorders()
	{
		if (bordersFixed)
		{
			return;
		}
		bordersFixed = true;
		string backgroundColor = BackgroundColor;
		if (backgroundColor == null || string.Equals(backgroundColor, "transparent", StringComparison.OrdinalIgnoreCase) || !TryGetAppliedAttribute("border-color", out var attribute))
		{
			return;
		}
		if (attribute.MultiValue)
		{
			if (string.Equals(attribute.Left, "transparent", StringComparison.OrdinalIgnoreCase))
			{
				attribute.Left = backgroundColor;
			}
			if (string.Equals(attribute.Right, "transparent", StringComparison.OrdinalIgnoreCase))
			{
				attribute.Right = backgroundColor;
			}
			if (string.Equals(attribute.Top, "transparent", StringComparison.OrdinalIgnoreCase))
			{
				attribute.Top = backgroundColor;
			}
			if (string.Equals(attribute.Bottom, "transparent", StringComparison.OrdinalIgnoreCase))
			{
				attribute.Bottom = backgroundColor;
			}
		}
		else if (string.Equals(attribute.Value, "transparent", StringComparison.OrdinalIgnoreCase))
		{
			attribute.RawValue = backgroundColor;
		}
	}

	internal void FixLineHeight()
	{
		if (!lineHeightFixed)
		{
			lineHeightFixed = true;
			if (Attributes.TryGetValue("line-height", out var value) && !string.IsNullOrEmpty(value.RawValue))
			{
				int leftNumber = value.LeftNumber;
				leftNumber = ((!TryGetAppliedAttribute("font-size", out var attribute)) ? (leftNumber + 11) : (leftNumber + attribute.LeftNumber));
				value.RawValue = leftNumber.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private void SplitBaseStyle()
	{
		Style style = new Style();
		if (Attributes.TryGetValue("background-color", out var value))
		{
			Attributes.Remove("background-color");
		}
		else
		{
			value = new Attribute();
			value.Name = "background-color";
			value.RawValue = "#ffffff";
		}
		style.Attributes["background-color"] = value;
		if (Attributes.TryGetValue("border-width", out value))
		{
			style.Attributes["border-width"] = value.Clone();
		}
		if (Attributes.TryGetValue("padding", out value))
		{
			style.Attributes["padding"] = value.Clone();
		}
		else
		{
			value = new Attribute();
			value.Name = "padding";
			value.RawValue = "2,0,2,0";
			style.Attributes[value.Name] = value;
		}
		BaseStyle = style;
	}

	private void SetEffectSize(Attribute effectSizeOffset)
	{
		if (!Attributes.TryGetValue("padding", out var value))
		{
			value = new Attribute();
			value.Name = "padding";
			value.RawValue = "2,2,2,2";
		}
		value.MultiValue = true;
		value.LeftNumber -= effectSizeOffset.LeftNumber;
		value.TopNumber -= effectSizeOffset.TopNumber;
		value.RightNumber -= effectSizeOffset.RightNumber;
		value.BottomNumber -= effectSizeOffset.BottomNumber;
		OffsetPadding = value;
		Attributes["padding"] = effectSizeOffset;
	}

	private bool TryGetAppliedAttribute(string name, out Attribute attribute)
	{
		if (Attributes.TryGetValue(name, out attribute) || (OverrideStyle != null && OverrideStyle.Attributes.TryGetValue(name, out attribute)))
		{
			return !string.IsNullOrEmpty(attribute.RawValue);
		}
		return false;
	}

	private int GetWidth(bool horizontal, string property, int defaultValue)
	{
		if (TryGetAppliedAttribute(property, out var attribute))
		{
			if (attribute.MultiValue)
			{
				if (horizontal)
				{
					return attribute.LeftNumber + attribute.RightNumber;
				}
				return attribute.TopNumber + attribute.BottomNumber;
			}
			return 2 * attribute.LeftNumber;
		}
		return 2 * defaultValue;
	}
}
