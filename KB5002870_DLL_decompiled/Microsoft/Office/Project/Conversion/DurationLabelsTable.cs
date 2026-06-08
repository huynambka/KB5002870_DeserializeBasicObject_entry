using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Conversion;

public class DurationLabelsTable
{
	private ResourceCache rc;

	private Dictionary<CultureInfo, DurationLabels> durationLabelsList;

	private TextConverter textConv;

	public DurationLabelsTable(TextConverter textConv, ResourceCache resourceCache)
	{
		rc = resourceCache;
		this.textConv = textConv;
		durationLabelsList = new Dictionary<CultureInfo, DurationLabels>(2);
	}

	public void Clear()
	{
		durationLabelsList.Clear();
	}

	public DurationLabels Find(bool initializeIfNotFound)
	{
		if (!durationLabelsList.TryGetValue(textConv.LanguageCulture, out var value) && initializeIfNotFound)
		{
			value = (durationLabelsList[textConv.LanguageCulture] = new DurationLabels(textConv, rc));
		}
		return value;
	}
}
