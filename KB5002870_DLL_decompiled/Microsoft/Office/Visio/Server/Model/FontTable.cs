using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class FontTable : IEnumerable<Font>, IEnumerable
{
	private readonly Dictionary<string, Font> fonts;

	public int Count => fonts.Count;

	public Font this[string name] => fonts[name];

	private FontTable()
	{
		fonts = new Dictionary<string, Font>();
	}

	public static FontTable Create()
	{
		return new FontTable();
	}

	public void Add(Font font)
	{
		fonts.Add(font.Name, font);
	}

	public IEnumerator<Font> GetEnumerator()
	{
		return fonts.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
