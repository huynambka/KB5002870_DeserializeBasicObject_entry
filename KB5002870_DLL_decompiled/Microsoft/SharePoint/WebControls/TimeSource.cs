using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls;

internal class TimeSource
{
	public IEnumerable<string> Hours
	{
		get
		{
			for (int i = 0; i < 24; i++)
			{
				string prefix = string.Empty;
				if (i < 10)
				{
					prefix = "0";
				}
				yield return prefix + Convert.ToString(i, CultureInfo.InvariantCulture);
			}
		}
	}

	public IEnumerable<string> Minutes
	{
		get
		{
			for (int i = 0; i < 12; i++)
			{
				string prefix = string.Empty;
				if (i * 5 < 10)
				{
					prefix = "0";
				}
				yield return prefix + Convert.ToString(i * 5, CultureInfo.InvariantCulture);
			}
		}
	}
}
