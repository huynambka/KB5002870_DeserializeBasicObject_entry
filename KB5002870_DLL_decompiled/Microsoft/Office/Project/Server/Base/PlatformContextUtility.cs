using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.Base;

internal static class PlatformContextUtility
{
	public const int SqlCommandTimeoutDefault = 30;

	internal static PsiServiceApplication GetSharedApplication(SPSite site)
	{
		PsiServiceApplication psiServiceApplication = null;
		if ((SPPersistedObject)(object)SPIisWebServiceApplication.Current != (SPPersistedObject)null)
		{
			psiServiceApplication = SPIisWebServiceApplication.Current as PsiServiceApplication;
		}
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null)
		{
			psiServiceApplication = PsiServiceApplication.GetServiceAppByWebApp(site.WebApplication);
		}
		return psiServiceApplication;
	}

	internal static DateTime GetTodaysDate(IPlatformContext context)
	{
		return GetCurrentDateTime(context).Date;
	}

	private static bool TimezoneFlightEnabled(IPJContext context)
	{
		return Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_UserRegionalSettings);
	}

	private static SPTimeZone GetTimeZoneFromContext(SPContext context)
	{
		if (context.Web == null || context.Web.CurrentUser == null)
		{
			return context.RegionalSettings.TimeZone;
		}
		return context.Web.CurrentUser.RegionalSettings.TimeZone;
	}

	internal static DateTime GetCurrentDateTime(IPlatformContext context)
	{
		if (TimezoneFlightEnabled(context))
		{
			return ConvertDateTimeBasedOnPlatformContext(DateTime.UtcNow, context, (SPContext spContext, DateTime utcDate) => GetTimeZoneFromContext(spContext).UTCToLocalTime(utcDate), (DateTime utcDate) => DateTime.Now);
		}
		return ConvertDateTimeBasedOnPlatformContext(DateTime.UtcNow, context, (SPContext spContext, DateTime utcDate) => spContext.RegionalSettings.TimeZone.UTCToLocalTime(utcDate), (DateTime utcDate) => DateTime.Now);
	}

	internal static DateTime UTCToLocalTime(DateTime utcDateTime, IPlatformContext context)
	{
		if (TimezoneFlightEnabled(context))
		{
			if (!(utcDateTime > DateTime.MinValue) || !(utcDateTime < DateTime.MaxValue))
			{
				return utcDateTime;
			}
			return ConvertDateTimeBasedOnPlatformContext(utcDateTime, context, (SPContext spContext, DateTime utcDate) => GetTimeZoneFromContext(spContext).UTCToLocalTime(utcDate), (DateTime utcDate) => utcDate.ToLocalTime());
		}
		if (!(utcDateTime > DateTime.MinValue) || !(utcDateTime < DateTime.MaxValue))
		{
			return utcDateTime;
		}
		return ConvertDateTimeBasedOnPlatformContext(utcDateTime, context, (SPContext spContext, DateTime utcDate) => spContext.RegionalSettings.TimeZone.UTCToLocalTime(utcDate), (DateTime utcDate) => utcDate.ToLocalTime());
	}

	internal static DateTime LocalTimeToUTC(DateTime localDateTime, IPlatformContext context)
	{
		if (TimezoneFlightEnabled(context))
		{
			if (!(localDateTime > DateTime.MinValue) || !(localDateTime < DateTime.MaxValue))
			{
				return localDateTime;
			}
			return ConvertDateTimeBasedOnPlatformContext(localDateTime, context, (SPContext spContext, DateTime localDate) => GetTimeZoneFromContext(spContext).LocalTimeToUTC(localDate), (DateTime localDate) => localDate.ToUniversalTime());
		}
		if (!(localDateTime > DateTime.MinValue) || !(localDateTime < DateTime.MaxValue))
		{
			return localDateTime;
		}
		return ConvertDateTimeBasedOnPlatformContext(localDateTime, context, (SPContext spContext, DateTime localDate) => spContext.RegionalSettings.TimeZone.LocalTimeToUTC(localDate), (DateTime localDate) => localDate.ToUniversalTime());
	}

	private static DateTime ConvertDateTimeBasedOnPlatformContext(DateTime dateTime, IPlatformContext context, Func<SPContext, DateTime, DateTime> defaultAction, Func<DateTime, DateTime> fallbackAction)
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			ULS.SendTraceTag(34936735u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SPContext Regional Settings :: SPContext.Current = [{0}] SPContext.Web = [{1}] SPContext.Web.CurrentUser = [{2}]", current.RegionalSettings.TimeZone.Description, (current.Web != null) ? "null" : current.Web.RegionalSettings.TimeZone.Description, (current.Web != null && current.Web.CurrentUser != null) ? "null" : current.Web.CurrentUser.RegionalSettings.TimeZone.Description);
		}
		if (current == null && context != null && context.ContextInfo.RequestWebId != Guid.Empty)
		{
			return ConvertDateTimeBasedOnSpContext(dateTime, SPContext.GetContext(context.RequestWeb), defaultAction, fallbackAction);
		}
		return ConvertDateTimeBasedOnSpContext(dateTime, current, defaultAction, fallbackAction);
	}

	private static DateTime ConvertDateTimeBasedOnSpContext(DateTime dateTime, SPContext spContext, Func<SPContext, DateTime, DateTime> defaultAction, Func<DateTime, DateTime> fallbackAction)
	{
		try
		{
			ULS.SendTraceTag(2188751u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "SPContext == null is {0} in ConvertDateTimeBasedOnSpContext.", spContext == null);
			return (spContext != null) ? defaultAction(spContext, dateTime) : fallbackAction(dateTime);
		}
		catch (Exception ex)
		{
			ULS.ShipAssertTag(2188752u, ULSCat.msoulscat_PS_ProjectOperations, false, "Exception in ConvertDateTimeBasedOnSpContext. Falling back to fallbackAction. Exception was {0}", ex);
			return fallbackAction(dateTime);
		}
	}
}
