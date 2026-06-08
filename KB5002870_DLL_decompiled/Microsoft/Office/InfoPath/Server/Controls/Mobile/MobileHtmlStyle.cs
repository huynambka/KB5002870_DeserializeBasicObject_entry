using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class MobileHtmlStyle
{
	private Dictionary<string, string> _htmlStyle;

	internal void EnsureStyle(string name, string value)
	{
		EnsureDictionary();
		if (!_htmlStyle.ContainsKey(name))
		{
			_htmlStyle.Add(name, value);
		}
		else
		{
			_htmlStyle[name] = value;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_htmlStyle != null)
		{
			foreach (string key in _htmlStyle.Keys)
			{
				stringBuilder.Append(key);
				stringBuilder.Append(":");
				stringBuilder.Append(_htmlStyle[key]);
				stringBuilder.Append(";");
			}
		}
		return stringBuilder.ToString();
	}

	private void EnsureDictionary()
	{
		if (_htmlStyle == null)
		{
			_htmlStyle = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
	}
}
