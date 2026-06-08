using System;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class GlobalizationUtilities
{
	internal static void IntializeThreadCultures()
	{
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		ULS.SendTraceTag(6580239u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "GlobalizationUtilities.IntializeThreadCultures: CurrentUICulture='{0}'; CurrentCulture='{1}'. Start", currentUICulture.Name, currentCulture.Name);
		if (ContextScope.Current != null && ContextScope.Current.Application != null)
		{
			ULS.SendTraceTag(6580240u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "GlobalizationUtilities.IntializeThreadCultures: Initializing the cultures to the current app settings.");
			Application application = ContextScope.Current.Application;
			currentUICulture = application.Culture;
			currentCulture = CultureInfo.GetCultureInfo((int)application.LocaleId);
		}
		else
		{
			ULS.SendTraceTag(6580241u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "GlobalizationUtilities.IntializeThreadCultures: Initializing the cultures to the current regional settings.");
			ExcelServerRegionalSettings currentRegionalSettings = ApplicationHost.SessionHost.GetCurrentRegionalSettings();
			currentUICulture = currentRegionalSettings.UICulture;
			currentCulture = currentRegionalSettings.DataCulture;
		}
		SetThreadCultures(currentUICulture, currentCulture);
	}

	internal static void SetThreadCultures(CultureInfo uiCulture, CultureInfo dataCulture)
	{
		ULS.SendTraceTag(6580242u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "GlobalizationUtilities.SetThreadCultures. Setting to UICulture='{0}'; DataCulture='{1}'", uiCulture.Name, dataCulture.Name);
		ExcelServerRegionalSettings.CurrentUICulture = uiCulture;
		ExcelServerRegionalSettings.CurrentDataCulture = dataCulture;
	}

	internal static CultureInfo GetCurrentUserCultureInfo(Application app)
	{
		return CultureInfo.GetCultureInfo((int)app.UserLocaleId);
	}

	internal static NumberFormatInfo GetCurrentNumberFormat()
	{
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)GetCurrentUserCultureInfo(ContextScope.Current.Application).NumberFormat.Clone();
		numberFormatInfo.PercentPositivePattern = 1;
		numberFormatInfo.PercentNegativePattern = 1;
		return numberFormatInfo;
	}

	internal static DateTimeFormatInfo GetCurrentDateTimeFormat()
	{
		return ContextScope.Current.Application.GetCurrentDateTimeFormat();
	}

	internal static string FixupDateValue(string dateValue, DateTimeFormatInfo dateTimeFormatInfo)
	{
		if (dateValue != null && dateTimeFormatInfo.Calendar is HebrewCalendar)
		{
			return dateValue.Replace('״', '"').Replace('׳', '\'');
		}
		return dateValue;
	}

	internal static string GetColumnDefaultValue(Column column)
	{
		string result = string.Empty;
		if (column.DefaultValue != null && column.DefaultValue.Value != null)
		{
			DateTime? dateTime = column.DefaultValue.Value as DateTime?;
			result = ((!dateTime.HasValue) ? column.DefaultValue.Value.ToString() : FormattingUtilities.FormatDateTime(dateTime.Value, null, GetCurrentDateTimeFormat()));
		}
		return result;
	}
}
