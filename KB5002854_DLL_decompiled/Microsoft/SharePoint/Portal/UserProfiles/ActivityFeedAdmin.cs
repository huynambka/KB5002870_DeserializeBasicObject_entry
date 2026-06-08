using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel.Syndication;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.ActivityFeed;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ActivityFeedAdmin : Page, IRequiresCultureInfo
{
	internal const string QueryString_Feed = "feedtype";

	internal const string QueryString_Feed_RSS = "RSS2.0";

	internal const string QueryString_Feed_ATOM = "ATOM1.0";

	internal const string QueryString_Publisher = "publisher";

	internal const string QueryString_Consolidated = "consolidated";

	internal const string QueryString_MaxItems = "maxitems";

	internal const string QueryString_Culture = "culture";

	internal const string QueryString_Earliest = "earliest";

	internal const string QueryString_BackwardsCompatible = "BackwardsCompatible";

	private ActivityManager m_am;

	private bool m_isAtom = true;

	bool IRequiresCultureInfo.RequiresCultureInfo => false;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		m_am = new ActivityManager();
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "feedtype");
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "publisher");
		string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "consolidated");
		int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "maxitems");
		string value4 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "culture");
		string value5 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "earliest");
		string value6 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "BackwardsCompatible");
		DateTime dateTime = m_am.MinEventTime;
		if (value4 != null)
		{
			try
			{
				m_am.CultureName = value4;
			}
			catch (Exception e2)
			{
				string body = "BAD CULTURE: " + value4 + ". " + ExceptionAndOneLevelInnerToString(e2);
				WriteHtmlResponse(body, 404);
				return;
			}
		}
		if (value != null)
		{
			if (string.Compare(value, "ATOM1.0", StringComparison.OrdinalIgnoreCase) == 0)
			{
				m_isAtom = true;
			}
			else
			{
				if (string.Compare(value, "RSS2.0", StringComparison.OrdinalIgnoreCase) != 0)
				{
					WriteHtmlResponse("BAD FEED TYPE " + value, 400);
					return;
				}
				m_isAtom = false;
			}
		}
		if (num.HasValue && num.Value < 200)
		{
			m_am.MaxBatchSizeRead = num.Value;
		}
		if (value5 != null)
		{
			try
			{
				dateTime = Convert.ToDateTime(value5, CultureInfo.InvariantCulture.DateTimeFormat);
				m_am.MinEventTime = dateTime;
			}
			catch (Exception)
			{
				dateTime = m_am.MinEventTime;
			}
		}
		if (!m_am.TenantSiteHostCompatibilityLevel15OrGreater)
		{
			m_am.FeedToGet = FeedType.ActivityFeed;
		}
		else if (value6 == null || string.Compare(value6, "true", StringComparison.OrdinalIgnoreCase) != 0)
		{
			m_am.FeedToGet = FeedType.Microfeed;
		}
		if (value3 != null && string.Compare(value3, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			GetActivitiesForMe(dateTime);
		}
		else if (value2 != null)
		{
			GetActivitiesByUser(value2, dateTime);
		}
		else
		{
			GetActivitiesByMe(dateTime);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	private char[] FeedToRSSXml(SyndicationFeed feed)
	{
		MemoryStream memoryStream = new MemoryStream(65536);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, m_am.Encoding);
		feed.SaveAsRss20(xmlTextWriter);
		xmlTextWriter.Flush();
		return MemStreamToString(memoryStream);
	}

	private char[] FeedToATOMXml(SyndicationFeed feed)
	{
		MemoryStream memoryStream = new MemoryStream(65536);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, m_am.Encoding);
		feed.SaveAsAtom10(xmlTextWriter);
		xmlTextWriter.Flush();
		return MemStreamToString(memoryStream);
	}

	private char[] MemStreamToString(MemoryStream memStream)
	{
		memStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[memStream.Length];
		int num = 0;
		while (num < memStream.Length)
		{
			array[checked(num++)] = Convert.ToByte(memStream.ReadByte());
		}
		char[] array2 = new char[m_am.Encoding.GetCharCount(array, 0, num)];
		m_am.Encoding.GetDecoder().GetChars(array, 0, num, array2, 0);
		return array2;
	}

	private static string ExceptionAndOneLevelInnerToString(Exception e)
	{
		return string.Empty;
	}

	private void GetActivitiesByUser(string publisher, DateTime earliestEventTime)
	{
		try
		{
			ActivityEventsCollection activitiesByUser = m_am.GetActivitiesByUser(publisher, earliestEventTime);
			SyndicationFeed feed = activitiesByUser.CreateAndFillFeed(m_am.ActivityTypes, Microsoft.Office.Server.ActivityFeed.ContentType.Html);
			WriteFeedResponse(feed);
		}
		catch (UserNotFoundException e)
		{
			string body = "BAD PUBLISHER: " + publisher + ". " + ExceptionAndOneLevelInnerToString(e);
			WriteHtmlResponse(body, 400);
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(1698183522u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ActivityFeedAdmin.GetActivitiesByUser: {0}.", ex);
				WriteHtmlResponse(ExceptionAndOneLevelInnerToString(ex), 500);
			}
		}
	}

	private void GetActivitiesByMe(DateTime earliestEventTime)
	{
		try
		{
			ActivityEventsCollection activitiesByMe = m_am.GetActivitiesByMe(earliestEventTime);
			SyndicationFeed feed = activitiesByMe.CreateAndFillFeed(m_am.ActivityTypes, Microsoft.Office.Server.ActivityFeed.ContentType.Html);
			WriteFeedResponse(feed);
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(1718433584u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ActivityFeedAdmin.GetActivitiesByUser: {0}.", ex);
				WriteHtmlResponse(ExceptionAndOneLevelInnerToString(ex), 500);
			}
		}
	}

	private void GetActivitiesForMe(DateTime earliestEventTime)
	{
		try
		{
			ActivityEventsCollection activitiesForMe = m_am.GetActivitiesForMe(earliestEventTime);
			SyndicationFeed feed = activitiesForMe.CreateAndFillFeed(m_am.ActivityTypes, Microsoft.Office.Server.ActivityFeed.ContentType.Html);
			WriteFeedResponse(feed);
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(1698183523u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ActivityFeedAdmin.GetActivitiesForMe: {0}.", ex);
				WriteHtmlResponse(ExceptionAndOneLevelInnerToString(ex), 500);
			}
		}
	}

	private void WriteHtmlResponse(string body, int code)
	{
		if (body == null)
		{
			body = string.Empty;
		}
		base.Response.Clear();
		base.Response.StatusCode = code;
		base.Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1.0));
		base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		base.Response.Cache.SetNoStore();
		base.Response.Write("<html><head></head><body>");
		base.Response.Write(SPHttpUtility.HtmlEncode(body));
		base.Response.Write("</body></html>");
		base.Response.Flush();
	}

	private void WriteFeedResponse(SyndicationFeed feed)
	{
		char[] value = ((!m_isAtom) ? FeedToRSSXml(feed) : FeedToATOMXml(feed));
		string s = new string(value);
		base.Response.Clear();
		base.Response.StatusCode = 200;
		base.Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1.0));
		base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		base.Response.Cache.SetNoStore();
		if (m_isAtom)
		{
			base.Response.ContentType = "application/atom+xml";
		}
		else
		{
			base.Response.ContentType = "application/rss+xml";
		}
		base.Response.Write(s);
		base.Response.Flush();
	}
}
