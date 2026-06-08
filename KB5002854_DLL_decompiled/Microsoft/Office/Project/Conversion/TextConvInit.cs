using System.Data;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Conversion;

public static class TextConvInit
{
	internal static void ConfigureTextConverterFromProjectDataRow(TextConverter textConv, DataRow projectDataRow)
	{
		if (projectDataRow == null)
		{
			ULS.SendTraceTag(7166171u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure text converter since the project data row send is null. Reverting to the default values of text converter.");
			return;
		}
		int? num = projectDataRow.Field<int?>("PROJ_OPT_MINUTES_PER_DAY");
		if (num.HasValue && TextConverter.IsMinutesPerDayValid(num.Value))
		{
			textConv.MinutesPerDay = num.Value;
		}
		else if (!num.HasValue)
		{
			ULS.SendTraceTag(7166172u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure MinutesPerDay for text converter since the value in project data row is null. Reverting to the default values of text converter for Minutes Per Day.");
		}
		else
		{
			ULS.SendTraceTag(7166173u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure MinutesPerDay for text converter since the value {0} in project data row is invalid. Reverting to the default values of text converter for Minutes Per Day.", num.Value);
		}
		num = projectDataRow.Field<int?>("PROJ_OPT_MINUTES_PER_WEEK");
		if (num.HasValue && TextConverter.IsMinutesPerWeekValid(num.Value))
		{
			textConv.MinutesPerWeek = num.Value;
		}
		else if (!num.HasValue)
		{
			ULS.SendTraceTag(7166174u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure MinutesPerWeek for text converter since the value in project data row is null. Reverting to the default values of text converter for Minutes Per Week.");
		}
		else
		{
			ULS.SendTraceTag(7166175u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure MinutesPerWeek for text converter since the value {0} in project data row is invalid. Reverting to the default values of text converter for Minutes Per Week.", num.Value);
		}
		num = projectDataRow.Field<short?>("PROJ_OPT_DAYS_PER_MONTH");
		if (num.HasValue && TextConverter.IsDaysPerMonthValid(num.Value))
		{
			textConv.DaysPerMonth = num.Value;
		}
		else if (!num.HasValue)
		{
			ULS.SendTraceTag(7166176u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure DaysPerMonth for text converter since the value in project data row is null. Reverting to the default values of text converter for Days Per Month.");
		}
		else
		{
			ULS.SendTraceTag(7166177u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure DaysPerMonth for text converter since the value {0} in project data row is invalid. Reverting to the default values of text converter for Days Per Month.", num.Value);
		}
		string text = projectDataRow.Field<string>("PROJ_OPT_CURRENCY_CODE");
		if (text != null && textConv.IsCurrencyCodeValid(text))
		{
			textConv.SetCurrency(text);
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(7166178u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure Currency Code for text converter since the value in project data row is null or empty. Reverting to the default values of text converter for Currency Code.");
			return;
		}
		ULS.SendTraceTag(7166179u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not configure Currency Code for text converter since the value {0} in project data row is invalid. Reverting to the default values of text converter for Currency Code.", text);
	}
}
