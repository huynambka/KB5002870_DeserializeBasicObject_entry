using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class FontScheme
{
	private string name;

	private string latinFontName;

	private Dictionary<ScriptTag, string> SchemeNonLatinFont;

	public string Name => name;

	public string LatinFontName
	{
		get
		{
			return latinFontName;
		}
		set
		{
			latinFontName = value;
		}
	}

	public FontScheme(string name)
	{
		this.name = name;
		latinFontName = string.Empty;
		SchemeNonLatinFont = new Dictionary<ScriptTag, string>();
	}

	public FontScheme(string name, string latinFontName)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(null, "name");
		}
		if (string.IsNullOrEmpty(latinFontName))
		{
			throw new ArgumentException(null, "latinFontName");
		}
		this.name = name;
		this.latinFontName = latinFontName;
	}

	public void AddSchemeNonLatinFont(ScriptTag tag, string fontName)
	{
		if (!SchemeNonLatinFont.ContainsKey(tag))
		{
			SchemeNonLatinFont.Add(tag, fontName);
		}
	}

	public bool TryGetFontNameFromScriptTag(ScriptTag tag, out string fontName)
	{
		if (SchemeNonLatinFont.TryGetValue(tag, out fontName))
		{
			return true;
		}
		return false;
	}
}
