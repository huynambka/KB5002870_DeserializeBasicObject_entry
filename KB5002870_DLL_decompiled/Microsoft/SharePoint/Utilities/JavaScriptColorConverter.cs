using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Utilities;

internal class JavaScriptColorConverter : JavaScriptConverter
{
	private bool rgbaOnly;

	public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(Color) };

	public JavaScriptColorConverter(bool rgbaOnly = false)
	{
		this.rgbaOnly = rgbaOnly;
	}

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		Color color = ((obj == null) ? Color.Empty : ((Color)obj));
		Dictionary<string, object> dictionary = new Dictionary<string, object>(5);
		if (color != Color.Empty)
		{
			dictionary["A"] = color.A;
			dictionary["R"] = color.R;
			dictionary["G"] = color.G;
			dictionary["B"] = color.B;
			if (!rgbaOnly)
			{
				dictionary["HtmlColor"] = ColorTranslator.ToHtml(color);
				dictionary["ScreenName"] = ThemeColor.GetScreenNameForColor(color, CultureInfo.CurrentUICulture);
			}
		}
		return dictionary;
	}

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		object result = null;
		if (type == typeof(Color))
		{
			result = Color.FromArgb((int)dictionary["A"], (int)dictionary["R"], (int)dictionary["G"], (int)dictionary["B"]);
		}
		return result;
	}
}
