using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

public class ResourceNamesConverter
{
	private const string ASSN_CH_BEGINNOTATION = "[";

	private const string ASSN_CH_ENDNOTATION = "]";

	private readonly TextConverter textConverter;

	internal ResourceNamesConverter(TextConverter textConv)
	{
		textConverter = textConv;
	}

	internal string PrintResourceName(ResourceNameInfo rscNameInfo, bool fSkipPrintLabel = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(rscNameInfo.Name);
		if (fSkipPrintLabel)
		{
			return stringBuilder.ToString();
		}
		if (rscNameInfo.Type == Resource.CoreType.Cost)
		{
			if (rscNameInfo.Cost <= 0.0)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append("[");
			stringBuilder.Append(textConverter.Cost.ToString(rscNameInfo.Cost));
		}
		else if (rscNameInfo.Type != Resource.CoreType.Material || rscNameInfo.IsBudget)
		{
			if (rscNameInfo.Units > 9950.0 && rscNameInfo.Units < 10050.0)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append("[");
			stringBuilder.Append(textConverter.Units.ToString(rscNameInfo.Units));
		}
		else
		{
			stringBuilder.Append("[");
			string value = string.Format(CultureInfo.InvariantCulture, textConverter.UnitsFormat, new object[2]
			{
				textConverter.Units.ToString(rscNameInfo.Units, DurationFormatType.Material),
				rscNameInfo.MatLabel
			});
			stringBuilder.Append(value);
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	internal string PrintResourceNamesList(IEnumerable<ResourceNameInfo> rscNameInfoList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ResourceNameInfo rscNameInfo in rscNameInfoList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.AppendFormat("{0}", textConverter.LocaleCulture.TextInfo.ListSeparator);
			}
			stringBuilder.Append(PrintResourceName(rscNameInfo));
		}
		return stringBuilder.ToString();
	}
}
