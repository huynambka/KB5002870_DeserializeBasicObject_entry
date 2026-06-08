using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class StyleSheet
{
	private Hashtable styles = new Hashtable();

	public Hashtable Styles => styles;

	public StyleSheet()
	{
	}

	public StyleSheet(string css)
	{
		Regex regex = new Regex("([a-zA-Z0-9\\.# -_:@]+)\\s*\\{([^\\}]*)}");
		Match match = regex.Match(css);
		while (match.Success)
		{
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			AddProperties(value, value2);
			match = match.NextMatch();
		}
	}

	public void AddProperty(string selector, string property, string value)
	{
		if (!StringHelper.IsEmpty(selector, property, value))
		{
			selector = selector.Trim();
			property = property.Trim();
			value = value.Trim();
			Hashtable hashtable = (Hashtable)styles[selector];
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				styles[selector] = hashtable;
			}
			hashtable[property] = value;
		}
	}

	public void AddFontProperties(string selector, FontInfo font)
	{
		if (selector != null && font != null)
		{
			if (!string.IsNullOrEmpty(font.Name))
			{
				AddProperty(selector, "font-family", font.Name);
			}
			if (!font.Size.IsEmpty)
			{
				AddProperty(selector, "font-size", font.Size.ToString());
			}
			if (font.Italic)
			{
				AddProperty(selector, "font-style", "italic");
			}
			if (font.Bold)
			{
				AddProperty(selector, "font-weight", "bold");
			}
			if (font.Underline)
			{
				AddProperty(selector, "text-decoration", "underline");
			}
		}
	}

	public void AddProperties(string selector, string properties)
	{
		if (selector == null || properties == null)
		{
			return;
		}
		string[] array = properties.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new char[1] { ':' }, 2);
			if (array3.Length == 2)
			{
				AddProperty(selector, array3[0], array3[1]);
			}
		}
	}

	public void PrefixSelectors(string selectorPrefix, params string[] selectors)
	{
		Verify.ArgumentNotEmpty(selectorPrefix, "selectorPrefix", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(selectors, "selectors", 0u, ULSCat.msoulscat_mosschart);
		foreach (string text in selectors)
		{
			styles[selectorPrefix + text] = styles[text];
			styles[text] = null;
		}
	}

	public string GetStyleProperties(string selector)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		Hashtable hashtable = (Hashtable)styles[selector];
		if (hashtable != null && hashtable.Count > 0)
		{
			foreach (string key in hashtable.Keys)
			{
				stringWriter.Write("{0}:{1};", key, hashtable[key]);
			}
		}
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		foreach (string key in styles.Keys)
		{
			Hashtable hashtable = (Hashtable)styles[key];
			if (hashtable == null || hashtable.Count <= 0)
			{
				continue;
			}
			stringWriter.Write("{0} {{", key);
			foreach (string key2 in hashtable.Keys)
			{
				stringWriter.Write("{0}:{1};", key2, hashtable[key2]);
			}
			stringWriter.Write("()}");
		}
		return stringWriter.ToString().Trim();
	}
}
