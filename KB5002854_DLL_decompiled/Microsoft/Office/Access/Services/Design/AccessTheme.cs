using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Design;

public class AccessTheme
{
	[XmlAttribute]
	public string ServerRelativeUrl { get; set; }

	[XmlAttribute]
	public string ThemeName { get; set; }

	[XmlElement(ElementName = "ThemeColor")]
	public List<AccessThemeColor> ThemeColors { get; set; }

	internal AccessTheme()
	{
	}

	internal AccessTheme(string url, string name)
	{
		ThemeName = name;
		ServerRelativeUrl = url;
		ThemeColors = new List<AccessThemeColor>();
	}
}
