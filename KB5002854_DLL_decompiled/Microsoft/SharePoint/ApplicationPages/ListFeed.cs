using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListFeed : RssFeedPage, IRequiresCultureInfo
{
	private SPView m_spView;

	private bool m_viewInited;

	private bool m_needToFetchItems = true;

	private bool m_needToFetchItemsInited;

	private Guid m_listGuid = Guid.Empty;

	private Guid m_viewGuid = Guid.Empty;

	private SPChangeCollection m_listItemChanges;

	protected Guid ListGuid
	{
		get
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (m_listGuid == Guid.Empty)
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
				if (!guid.HasValue)
				{
					string text = "MissingRequiredQueryString";
					string text2 = SPResource.GetString(text, new object[1] { "List" });
					throw new SPException(text2);
				}
				m_listGuid = guid.Value;
			}
			return m_listGuid;
		}
		set
		{
			m_listGuid = value;
		}
	}

	protected Guid ViewGuid
	{
		get
		{
			return m_viewGuid;
		}
		set
		{
			m_viewGuid = value;
		}
	}

	protected int MeetingInstanceId
	{
		get
		{
			if (m_meetingInstanceId == -3)
			{
				m_meetingInstanceId = -1;
				int? value = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "InstanceID", (SPRequestParameterSource)2);
				if (value.HasValue)
				{
					m_meetingInstanceId = value.Value;
				}
			}
			return m_meetingInstanceId;
		}
	}

	protected SPView View
	{
		get
		{
			if (!m_viewInited)
			{
				m_viewInited = true;
				string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)(object)this).Request, "View");
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						ViewGuid = new Guid(text);
						m_spView = List.Views[ViewGuid];
					}
					catch (Exception)
					{
						m_spView = null;
					}
				}
			}
			return m_spView;
		}
	}

	protected override SPList List
	{
		get
		{
			if (m_spList == null)
			{
				try
				{
					if (((UnsecuredLayoutsPageBase)this).Web != null)
					{
						m_spList = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(ListGuid, true, true);
					}
				}
				catch
				{
				}
				if (m_spList == null)
				{
					SPUtilityInternal.Send404(((Control)(object)this).Context);
				}
				else
				{
					((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_spList;
					((LayoutsPageBase)this).CheckRights();
				}
			}
			return m_spList;
		}
	}

	public override RequestResources RequestResources => (RequestResources)(((UnsecuredLayoutsPageBase)this).RequestResources & -33);

	bool IRequiresCultureInfo.RequiresCultureInfo => false;

	protected override bool AllowNullWeb => true;

	protected override bool AllowAnonymousAccess => true;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected bool NeedToFetchItems
	{
		get
		{
			//IL_00a6: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			if (!m_needToFetchItemsInited)
			{
				m_needToFetchItemsInited = true;
				string text = ((Page)(object)this).Request.Headers["If-None-Match"];
				bool flag = true;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						SPSite val = SPControl.SPSiteFromContextNoCache();
						try
						{
							SPChangeQuery val2 = new SPChangeQuery(false, true);
							val2.Item = true;
							val2.List = true;
							val2.ChangeTokenStart = new SPChangeToken(text);
							m_listItemChanges = new SPChangeCollection(val, ListGuid, val2);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
						if (((SPBaseCollection)m_listItemChanges).Count == 0)
						{
							((Page)(object)this).Response.StatusCode = 304;
							m_needToFetchItems = false;
							flag = false;
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						if (ex2.ErrorCode != -2130575172)
						{
							throw;
						}
						flag = true;
					}
				}
				if (flag && DateTime.TryParse(((Page)(object)this).Request.Headers["If-Modified-Since"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) && (result.ToUniversalTime() > List.ParentWeb.Site.LastContentModifiedDate || result.ToUniversalTime() > List.LastItemModifiedDate))
				{
					((Page)(object)this).Response.StatusCode = 304;
					m_needToFetchItems = false;
				}
			}
			return m_needToFetchItems;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		SPContext.SetShouldInitThreadCultureWhenContextWebIsInited(HttpContext.Current);
		if (NeedToFetchItems)
		{
			_ = List;
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).RequiresMasterInfo = false;
		}
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
		ListPageBase.ThrowIfNoListQueryString();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (NeedToFetchItems)
		{
			if (!List.AllowRssFeeds)
			{
				throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "listfeed_exception_rssdisabled"));
			}
			((Page)(object)this).Response.AppendHeader("ETag", ((object)List.CurrentChangeToken).ToString());
			((Page)(object)this).Response.AppendHeader("Last-Modified", List.LastItemModifiedDate.ToString("r", CultureInfo.InvariantCulture));
			((Page)(object)this).Response.ContentType = "text/xml; charset=utf-8";
			List.WriteRssFeed(((Page)(object)this).Response.OutputStream, MeetingInstanceId, View);
		}
	}
}
