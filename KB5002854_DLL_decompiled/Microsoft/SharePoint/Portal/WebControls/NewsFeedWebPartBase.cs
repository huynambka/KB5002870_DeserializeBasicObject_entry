using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.ActivityFeed;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class NewsFeedWebPartBase : WebPartLoc, IDesignTimeHtmlProvider
{
	private enum EventInterval
	{
		NotSet,
		Today,
		Yesterday,
		Earlier
	}

	private int m_maxItemsToDisplay = 40;

	private EventInterval m_currentInterval;

	private DateTime m_dtToday = DateTime.MinValue;

	protected ActivityEventsCollection m_EventsCollection;

	private ActivityManager m_ActivityManager;

	private bool m_fShowPicture;

	[DefaultValue(40)]
	[Resources("QueryResults_MaxItem_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_MaxItem_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual int MaxItemsToDisplay
	{
		get
		{
			return m_maxItemsToDisplay;
		}
		set
		{
			if (value < 0)
			{
				m_maxItemsToDisplay = 0;
			}
			else if (value > 100)
			{
				m_maxItemsToDisplay = 100;
			}
			else
			{
				m_maxItemsToDisplay = value;
			}
		}
	}

	private DateTime Today
	{
		get
		{
			if (m_dtToday == DateTime.MinValue)
			{
				m_dtToday = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.Now.ToUniversalTime());
			}
			return m_dtToday;
		}
	}

	protected ActivityManager ActivityManager
	{
		get
		{
			if (m_ActivityManager == null)
			{
				m_ActivityManager = new ActivityManager(ProfileLoader.GetProfileLoader().GetUserProfile());
			}
			return m_ActivityManager;
		}
	}

	protected bool ShowUserPicture
	{
		get
		{
			return m_fShowPicture;
		}
		set
		{
			m_fShowPicture = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private EventInterval GetDateInterval(DateTime localTime)
	{
		if (localTime.Date == Today.Date)
		{
			return EventInterval.Today;
		}
		if (localTime.Date == Today.Date.AddDays(-1.0))
		{
			return EventInterval.Yesterday;
		}
		return EventInterval.Earlier;
	}

	private string GetEventTimeText(DateTime localTime, DateTime utcTime, EventInterval interval)
	{
		switch (interval)
		{
		case EventInterval.Today:
		{
			int minutes = Today.Subtract(localTime).Minutes;
			int hours = Today.Subtract(localTime).Hours;
			if (minutes == 0 && hours == 0)
			{
				return StringResourceManager.GetString((LocStringId)8057);
			}
			string text = StringResourceManager.GetString((LocStringId)555);
			string format = StringResourceManager.GetString((LocStringId)554);
			string text2 = StringResourceManager.GetString((LocStringId)552);
			string format2 = StringResourceManager.GetString((LocStringId)553);
			string format3 = StringResourceManager.GetString((LocStringId)8056);
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (hours > 0)
			{
				text3 = ((hours == 1) ? text : string.Format(CultureInfo.CurrentCulture, format, new object[1] { hours.ToString(CultureInfo.InvariantCulture) }));
			}
			if (minutes > 0)
			{
				text4 = ((minutes == 1) ? text2 : string.Format(CultureInfo.CurrentCulture, format2, new object[1] { minutes.ToString(CultureInfo.InvariantCulture) }));
			}
			return string.Format(CultureInfo.CurrentCulture, format3, new object[2] { text3, text4 });
		}
		case EventInterval.Yesterday:
			return SPUtility.FormatDate(SPContext.Current.Web, utcTime, (SPDateFormat)2);
		default:
			return SPUtility.FormatDate(SPContext.Current.Web, utcTime, (SPDateFormat)1);
		}
	}

	private static string GetEventIntervalString(EventInterval interval)
	{
		string text;
		string text2;
		switch (interval)
		{
		case EventInterval.Today:
			text = StringResourceManager.GetString((LocStringId)7651);
			text2 = SPUtility.FormatDate(SPContext.Current.Web, DateTime.Now.ToUniversalTime(), (SPDateFormat)4);
			break;
		case EventInterval.Yesterday:
			text = StringResourceManager.GetString((LocStringId)7652);
			text2 = SPUtility.FormatDate(SPContext.Current.Web, DateTime.Now.AddDays(-1.0).ToUniversalTime(), (SPDateFormat)4);
			break;
		default:
			text = StringResourceManager.GetString((LocStringId)7653);
			text2 = string.Empty;
			break;
		}
		return "<span>" + SPHttpUtility.HtmlEncode(text) + " </span>" + SPHttpUtility.HtmlEncode(text2);
	}

	private void RenderEvent(HtmlTextWriter writer, string format, ActivityEvent item)
	{
		List<SimpleTemplateFormat> list = null;
		try
		{
			list = item.SimpleApplyTemplate(format, ContentType.Html, allowCustomFormat: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701591138u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error while applying template: ", ex.ToString());
			return;
		}
		DateTime lastUpdateTime = item.LastUpdateTime;
		DateTime localTime = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(lastUpdateTime);
		EventInterval dateInterval = GetDateInterval(localTime);
		if (m_currentInterval != dateInterval && (m_currentInterval != EventInterval.NotSet || dateInterval != EventInterval.Earlier))
		{
			m_currentInterval = dateInterval;
			writer.Write("<div class=\"ms-newsfeedheaderrow\">");
			writer.Write(GetEventIntervalString(m_currentInterval));
			writer.Write("</div>");
		}
		writer.Write("<div class=\"ms-newsfeedeventrow\">");
		if (ShowUserPicture)
		{
			string picture = item.ATV.Publisher.Picture;
			picture = (string.IsNullOrEmpty(picture) ? ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL) : UserProfileGlobal.GetSmallThumbnailUrl(picture));
			writer.Write("<div class=\"ms-newsfeedeventimage\">");
			string text = "<div class=\"ms-profilepicture ms-smallthumbnailimage\">";
			text = text + "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(item.ATV.Publisher.Href)) + "\">";
			text += "<img src='";
			text += SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(picture));
			text += "' alt=''>";
			text += "</img> </a>";
			text += "</div>";
			writer.Write(text);
			writer.Write("</div>");
		}
		string text2 = "<span class=\"ms-newsfeedeventtime\">" + GetEventTimeText(localTime, lastUpdateTime, m_currentInterval) + "</span>";
		string text3 = "<div class='ms-newsfeedeventspacer'></div>";
		writer.Write("<div class=\"ms-newsfeedeventtext\">");
		foreach (SimpleTemplateFormat item2 in list)
		{
			bool flag = true;
			if (item2.Literal == null)
			{
				continue;
			}
			if (item2.Literal.Contains("<br/>"))
			{
				string newValue = text3;
				if (flag)
				{
					newValue = text2 + text3;
					flag = false;
				}
				item2.Literal = item2.Literal.Replace("<br/>", newValue);
			}
			writer.Write(item2.Literal);
		}
		writer.Write("</div>");
		writer.Write("</div>");
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		CssRegistration.Register("Themable/portal.css");
		base.OnInit(sender, e);
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_EventsCollection == null || m_EventsCollection.Count <= 0)
		{
			return;
		}
		foreach (ActivityEvent item in m_EventsCollection)
		{
			try
			{
				ActivityType activityType = ActivityManager.ActivityTypes[item.ActivityTypeId];
				ActivityTemplate activityTemplate = activityType.ActivityTemplates[ActivityTemplatesCollection.CreateKey(item.IsRolledUp)];
				if (!string.IsNullOrEmpty(activityTemplate.TitleDisplayFormat) && item.ATV != null && item.ATV.Publisher != null)
				{
					RenderEvent(writer, activityTemplate.TitleDisplayFormat, item);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701591139u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "profileUI: Error rendering event: " + ex.ToString());
			}
		}
	}
}
