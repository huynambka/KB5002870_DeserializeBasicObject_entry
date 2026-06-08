using System.Drawing;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Design;

public class AccessThemeColor
{
	[XmlAttribute]
	public string ColorName { get; set; }

	[XmlAttribute]
	public int Red { get; set; }

	[XmlAttribute]
	public int Green { get; set; }

	[XmlAttribute]
	public int Blue { get; set; }

	[XmlAttribute]
	public int Alpha { get; set; }

	internal AccessThemeColor()
	{
	}

	internal AccessThemeColor(string name, Color color)
	{
		ColorName = name;
		Red = color.R;
		Green = color.G;
		Blue = color.B;
		Alpha = color.A;
	}
}
