using System.Globalization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

internal class StringGenerator
{
	private string prefix;

	private int counter;

	private int maxLength;

	internal string Next
	{
		get
		{
			counter++;
			string text = prefix + counter.ToString(CultureInfo.InvariantCulture);
			if (text.Length > maxLength)
			{
				counter = 0;
				text = (prefix = Utils.Trim(prefix.Substring(0, prefix.Length - 1)));
			}
			return text;
		}
	}

	internal StringGenerator(string prefix, int maxLength)
	{
		if (prefix.Length > maxLength)
		{
			prefix = prefix.Substring(0, maxLength);
		}
		this.prefix = prefix;
		counter = 0;
		this.maxLength = maxLength;
	}
}
