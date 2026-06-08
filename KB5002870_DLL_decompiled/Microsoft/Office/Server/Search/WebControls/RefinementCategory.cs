using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class RefinementCategory
{
	public string n;

	public string[] t;

	public string o = "and";

	public bool k;

	public Dictionary<string, string> m;

	public override string ToString()
	{
		string text = "";
		if (t == null || t.Length == 0)
		{
			return text;
		}
		if (t.Length > 0)
		{
			if (t.Length == 1)
			{
				text = n + ":" + t[0];
			}
			else
			{
				string text2 = (string.IsNullOrEmpty(o) ? "and" : o);
				if (k)
				{
					text += "(";
					for (int i = 0; i < t.Length; i++)
					{
						text = text + n + ":" + t[i];
						if (i < t.Length - 1)
						{
							text = text + " " + text2 + " ";
						}
					}
					text += ")";
				}
				else
				{
					text = text2 + "(";
					for (int j = 0; j < t.Length; j++)
					{
						text = text + n + ":" + t[j];
						if (j < t.Length - 1)
						{
							text += ",";
						}
					}
					text += ")";
				}
			}
		}
		return text;
	}
}
