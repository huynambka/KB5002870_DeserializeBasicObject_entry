using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class PublishedNewsFeedWebPart : NewsFeedWebPartBase
{
	private const int maxItemsDefaultValue = 10;

	private int m_maxItemsToDisplay = 10;

	private UserProfile m_pageProfile;

	[DefaultValue(10)]
	[Resources("QueryResults_MaxItem_PropertyName", "Webpart__Custome_Property_Text", "QueryResults_MaxItem_PropertyDescription")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public override int MaxItemsToDisplay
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

	protected override void OnPreRender(object sender, EventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		base.ShowUserPicture = false;
		m_pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		SPMonitoredScope val = new SPMonitoredScope("PublishedNewsFeedWebPart.OnPreRender");
		try
		{
			if (m_pageProfile != null)
			{
				if (m_pageProfile.IsSelf)
				{
					Privacy effectivePrivacy = AsSeenBy.GetEffectivePrivacy(((Control)(object)this).Page);
					m_EventsCollection = base.ActivityManager.GetActivitiesByMe(effectivePrivacy, MaxItemsToDisplay);
				}
				else
				{
					m_EventsCollection = base.ActivityManager.GetActivitiesByUser(m_pageProfile, MaxItemsToDisplay);
				}
			}
			((WebPart)this).OnPreRender(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_EventsCollection == null || m_EventsCollection.Count <= 0)
		{
			string format = StringResourceManager.GetString((LocStringId)8087);
			format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { (string)m_pageProfile["PreferredName"].Value });
			writer.Write("<div style=\"padding: 5px 0px\">" + SPHttpUtility.HtmlEncode(format) + "</div>");
		}
		else
		{
			base.RenderWebPart(writer);
		}
	}
}
