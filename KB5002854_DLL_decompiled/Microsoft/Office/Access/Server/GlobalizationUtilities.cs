using System.Globalization;
using System.Security;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal sealed class GlobalizationUtilities
{
	internal static void IntializeCulturesFromFrontEnd()
	{
		string name = Thread.CurrentThread.CurrentUICulture.Name;
		string name2 = Thread.CurrentThread.CurrentCulture.Name;
		if (SPContext.Current != null)
		{
			try
			{
				AccessServicesHost accessServicesHost = new AccessServicesHost();
				ExcelServerRegionalSettings currentRegionalSettings = accessServicesHost.GetCurrentRegionalSettings();
				name = currentRegionalSettings.UICulture.Name;
				name2 = currentRegionalSettings.DataCulture.Name;
			}
			catch (SecurityException)
			{
				ULS.SendTraceTag(5277088u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "GlobalizationUtilities.IntializeCulturesFromFrontEnd: Unable to retrieve WSS culture information");
			}
		}
		else
		{
			ULS.SendTraceTag(5277089u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "GlobalizationUtilities.IntializeCulturesFromFrontEnd: SPContext.Current is null, are we in design mode? Setting the cultures to the current thread settings.");
		}
		ExcelServerRegionalSettings.SafeSetCurrentCulturesFromFrontEnd(name, name2);
	}

	internal static void SetThreadCultures(SPWeb web)
	{
		string name = web.UICulture.Name;
		string name2 = CultureInfo.GetCultureInfo((int)web.RegionalSettings.LocaleId).Name;
		ExcelServerRegionalSettings.SafeSetCurrentCulturesFromFrontEnd(name, name2);
		ULS.SendTraceTag(5277090u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "GlobalizationUtilities.SetThreadCulturesFromFrontEnd: Thread UI culture is set to '{0}'. Thread data culture is set to '{1}'.", name, name2);
	}

	internal static void RestoreThreadCultures(string uiCultureName, string dataCultureName)
	{
		ExcelServerRegionalSettings.SafeSetCurrentCulturesFromFrontEnd(uiCultureName, dataCultureName);
		ULS.SendTraceTag(5277091u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "GlobalizationUtilities.RestoreThreadCulturesFromFrontEnd: Thread UI culture is set back to '{0}'. Thread data culture is set back to '{1}'.", uiCultureName, dataCultureName);
	}

	internal static CultureInfo GetCurrentUserCultureInfo(SPWeb web)
	{
		SPContext context = SPContext.GetContext(web);
		SPRegionalSettings regionalSettings = context.RegionalSettings;
		return CultureInfo.GetCultureInfo((int)regionalSettings.LocaleId);
	}

	internal static NumberFormatInfo GetCurrentNumberFormat()
	{
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)CultureInfo.GetCultureInfo((int)SPContext.Current.RegionalSettings.LocaleId).NumberFormat.Clone();
		numberFormatInfo.PercentPositivePattern = 1;
		numberFormatInfo.PercentNegativePattern = 1;
		return numberFormatInfo;
	}

	internal static DateTimeFormatInfo GetCurrentDateTimeFormat()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		DateOptions val = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)regionalSettings.CalendarType, (string)null, (string)null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString(), (string)null);
		val.DateTimeFormat.ShortDatePattern = val.ShortDatePattern;
		return val.DateTimeFormat;
	}

	internal static SPTimeZone GetCurrentTimeZone()
	{
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		return regionalSettings.TimeZone;
	}
}
