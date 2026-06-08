using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Analytics.UI;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class RdlConstants
{
	public static string AvgDailyRequestsPerMonth => GetString((LocStringId)8393);

	public static string AvgDailyUniqueUsersPerMonth => GetString((LocStringId)8394);

	public static string AvgHitsPerDay => GetString((LocStringId)8395);

	public static string ClickthroughDestination => GetString((LocStringId)8396);

	public static string Clickthroughs => GetString((LocStringId)8397);

	public static string Metric => GetString((LocStringId)8399);

	public static string NoReportData => GetString((LocStringId)8400);

	public static string Page => GetString((LocStringId)8401);

	public static string ReferringHost => GetString((LocStringId)8403);

	public static string ReferringPage => GetString((LocStringId)8402);

	public static string Requests => GetString((LocStringId)8404);

	public static string SearchQuery => GetString((LocStringId)8406);

	public static string SearchResultClickthroughs => GetString((LocStringId)8407);

	public static StringCollection SummaryMeasureCaptions
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add(GetString((LocStringId)8391));
			stringCollection.Add(GetString((LocStringId)8392));
			stringCollection.Add(GetString((LocStringId)8398));
			stringCollection.Add(GetString((LocStringId)8405));
			stringCollection.Add(GetString((LocStringId)8551));
			stringCollection.Add(GetString((LocStringId)8550));
			return stringCollection;
		}
	}

	public static string UniqueUsers => GetString((LocStringId)8408);

	public static string User => GetString((LocStringId)8409);

	public static string Value => GetString((LocStringId)8410);

	public static string Web => GetString((LocStringId)8411);

	public static string Query => GetString((LocStringId)8552);

	public static string Scope => GetString((LocStringId)8553);

	public static string Occurrences => GetString((LocStringId)8545);

	public static string Month => GetString((LocStringId)8544);

	public static string Date => GetString((LocStringId)8543);

	public static string Queries => GetString((LocStringId)8549);

	public static string ClickthroughPercent => GetString((LocStringId)8542);

	public static string BestBet => GetString((LocStringId)8540);

	public static string Clicks => GetString((LocStringId)8541);

	public static string PageAddress => GetString((LocStringId)8547);

	public static string Other => GetString((LocStringId)8546);

	public static string Percent => GetString((LocStringId)8548);

	public static string SiteCollection => GetString((LocStringId)8554);

	public static string CalendarFormat
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected I4, but got Unknown
			SPCalendarType val = (SPCalendarType)SPContext.Current.Web.RegionalSettings.CalendarType;
			SPCalendarType val2 = val;
			return (val2 - 3) switch
			{
				5 => "Hebrew", 
				3 => "Hijri", 
				0 => "Japanese", 
				2 => "Korea", 
				1 => "Taiwan", 
				4 => "Thai", 
				_ => "Gregorian", 
			};
		}
	}

	public static string LanguageFormat
	{
		get
		{
			int culture = checked((int)SPContext.Current.Web.RegionalSettings.LocaleId);
			return new CultureInfo(culture, useUserOverride: false).Name;
		}
	}

	public static string TextDirectionFormat
	{
		get
		{
			if (!SPContext.Current.Web.RegionalSettings.IsUIRightToLeft)
			{
				return "LTR";
			}
			return "RTL";
		}
	}

	private static string GetString(LocStringId id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return StringResourceManager.GetString(id);
	}
}
