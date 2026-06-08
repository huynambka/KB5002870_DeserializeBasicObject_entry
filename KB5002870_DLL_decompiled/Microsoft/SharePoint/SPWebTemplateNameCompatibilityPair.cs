using System;
using System.Globalization;

namespace Microsoft.SharePoint;

internal class SPWebTemplateNameCompatibilityPair
{
	private static char[] delimiters = new char[1] { '|' };

	public string Name { get; set; }

	public int CompatibilityLevel { get; set; }

	public SPWebTemplateNameCompatibilityPair(string name, int compatibilityLevel)
	{
		Name = ((name != null) ? name.ToUpper(CultureInfo.InvariantCulture) : string.Empty);
		CompatibilityLevel = compatibilityLevel;
	}

	public SPWebTemplateNameCompatibilityPair(SPWebTemplate template)
		: this(template.Name, template.CompatibilityLevel)
	{
	}

	public static bool TryParse(string input, out SPWebTemplateNameCompatibilityPair result)
	{
		if (input == null)
		{
			throw new ArgumentException("input");
		}
		result = null;
		string[] array = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(array[1], out result2))
		{
			return false;
		}
		result = new SPWebTemplateNameCompatibilityPair(array[0], result2);
		return true;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2] { Name, CompatibilityLevel });
	}

	public static implicit operator string(SPWebTemplateNameCompatibilityPair pair)
	{
		return pair.ToString();
	}
}
