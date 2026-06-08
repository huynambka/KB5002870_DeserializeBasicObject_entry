using System.Globalization;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class PiiScrubberAdapterBase : IPiiScrubberAdapter
{
	public virtual string Scrub(string piiFormattedString, params object[] formatItems)
	{
		return string.Format(CultureInfo.InvariantCulture, piiFormattedString, formatItems);
	}
}
