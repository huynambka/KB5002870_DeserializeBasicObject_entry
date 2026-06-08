using System;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
public class RefinementCategory
{
	public string n;

	public string[] t;

	public override string ToString()
	{
		string result = "";
		if (t != null && t.Length > 0)
		{
			if (t.Length == 1)
			{
				result = n + ":" + t[0];
			}
			else
			{
				result = "or(";
				for (int i = 0; i < t.Length; i++)
				{
					result = result + n + ":" + t[i];
					if (i < t.Length - 1)
					{
						result += ",";
					}
				}
				result += ")";
			}
		}
		return result;
	}
}
