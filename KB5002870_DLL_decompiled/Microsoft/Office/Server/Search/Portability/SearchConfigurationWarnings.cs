using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Portability;

internal sealed class SearchConfigurationWarnings
{
	private readonly List<string> warnings;

	public int Count => warnings.Count;

	internal SearchConfigurationWarnings()
	{
		warnings = new List<string>();
	}

	public List<string> GetWarnings()
	{
		return warnings;
	}

	public void AddWarning(string message)
	{
		warnings.Add(message);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string warning in warnings)
		{
			if (!flag)
			{
				stringBuilder.Append("\n");
			}
			else
			{
				flag = false;
			}
			stringBuilder.Append(warning);
		}
		return stringBuilder.ToString();
	}
}
