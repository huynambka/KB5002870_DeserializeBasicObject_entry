using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class MashUpCalendarListAccessor : CalendarListAccessor
{
	private Guid m_listId;

	private Guid m_viewId;

	private string m_webUrl;

	internal static string PropertyKey_WebUrl = "WebUrl";

	internal static string PropertyKey_ListId = "ListId";

	internal static string PropertyKey_ViewId = "ViewId";

	internal static string PropertyKey_ListFormUrl = "ListFormUrl";

	public MashUpCalendarListAccessor(Guid id)
		: base(id)
	{
	}

	public override void AfterLoad()
	{
		ConsumeProperties();
		if (base.Properties.ContainsKey(PropertyKey_ListFormUrl))
		{
			base.FormUrl = base.Properties[PropertyKey_ListFormUrl];
		}
		else
		{
			ResolveFormUrl();
		}
	}

	public override void BeforeUpdate()
	{
		ConsumeProperties();
		if (string.IsNullOrEmpty(base.FormUrl))
		{
			ResolveFormUrl();
		}
		base.Properties[PropertyKey_ListFormUrl] = base.FormUrl;
	}

	private void ConsumeProperties()
	{
		m_webUrl = base.Properties[PropertyKey_WebUrl];
		m_listId = new Guid(base.Properties[PropertyKey_ListId]);
		m_viewId = new Guid(base.Properties[PropertyKey_ViewId]);
	}

	public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
	{
		using SPWeb sPWeb = OpenWeb();
		SPUser currentUser = sPWeb.CurrentUser;
		if (currentUser != null && currentUser.RegionalSettings != null)
		{
			base.Settings = currentUser.RegionalSettings;
		}
		else
		{
			base.Settings = sPWeb.RegionalSettings;
		}
		base.TargetList = sPWeb.Lists[m_listId];
		base.TargetView = base.TargetList.Views[m_viewId];
		if (!EnsureQueryType(entityInfo, currentUser))
		{
			return null;
		}
		IEnumerable<SPCalendarItem> enumerable = RetrieveFromObjectModel(scope, selectedDate, entityInfo);
		SPTimeZone timeZone = base.Settings.TimeZone;
		SPTimeZone timeZone2 = SPContext.Current.RegionalSettings.TimeZone;
		foreach (SPCalendarItem item in enumerable)
		{
			if (timeZone.ID != timeZone2.ID && !item.IsAllDayEvent)
			{
				item.StartDate = ConvertTimeZone(item.StartDate, timeZone, timeZone2);
				item.EndDate = ConvertTimeZone(item.EndDate, timeZone, timeZone2);
			}
			item.Permissions = string.Empty;
		}
		return enumerable.Cast<ISPCalendarItem>();
	}

	private bool EnsureQueryType(Dictionary<string, string> entityInfo, SPUser user)
	{
		if (!base.TargetList.EnablePeopleSelector && !base.TargetList.EnableResourceSelector)
		{
			entityInfo["EntityType"] = "0";
		}
		else
		{
			switch (entityInfo["EntityType"])
			{
			case "1":
				if (!base.TargetList.EnablePeopleSelector)
				{
					return false;
				}
				break;
			case "0":
				if (base.TargetList.EnablePeopleSelector)
				{
					if (user == null)
					{
						return false;
					}
					entityInfo["EntityType"] = "1";
					entityInfo["AccountName"] = user.LoginName;
				}
				else if (base.TargetList.EnableResourceSelector)
				{
					return false;
				}
				break;
			default:
				return false;
			}
		}
		return true;
	}

	private SPWeb OpenWeb()
	{
		return OpenWeb(m_webUrl, SPContext.Current.Site.WebApplication);
	}

	internal static SPWeb OpenWeb(string webUrl, SPWebApplication webapp)
	{
		if (webUrl.EndsWith("/", StringComparison.Ordinal))
		{
			webUrl = webUrl.Substring(0, webUrl.Length - 1);
		}
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		try
		{
			sPSite = new SPSite(webUrl);
			if (sPSite != null && webapp.Equals(sPSite.WebApplication) && (!SPContext.Current.Site.HostHeaderIsSiteName || !(sPSite.ID != SPContext.Current.Site.ID)))
			{
				sPWeb = sPSite.OpenWeb();
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (UriFormatException)
		{
		}
		catch (SPException)
		{
		}
		if (sPWeb != null && sPWeb.Exists)
		{
			return sPWeb;
		}
		throw new SPException(SPResource.GetString("CalendarAggregationWebNotFound", webUrl));
	}

	private void ResolveFormUrl()
	{
		try
		{
			using SPWeb sPWeb = OpenWeb();
			SPList sPList = sPWeb.Lists[m_listId];
			base.FormUrl = sPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1701589360u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MashUp Calendar:Failed to retrieve display form url.\n{0}.\n{1}", ex.Message, ex.StackTrace);
		}
	}

	private static DateTime ConvertTimeZone(DateTime dt, SPTimeZone from, SPTimeZone to)
	{
		DateTime date = from.LocalTimeToUTC(dt);
		return to.UTCToLocalTime(date);
	}
}
