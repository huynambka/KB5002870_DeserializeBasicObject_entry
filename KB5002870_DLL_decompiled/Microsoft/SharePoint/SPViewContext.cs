using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPViewContext
{
	private SPContext m_spContext;

	private ViewType m_viewType = ViewType.Html;

	private string m_qualifier;

	private string m_ShowInGrid;

	private bool m_isRootFolderSet;

	private string m_RootFolder;

	private bool m_isFolderContentTypeIdSet;

	private SPContentTypeId m_folderCTID = SPBuiltInContentTypeId.RootOfList;

	private bool m_isViewIdSet;

	private Guid m_viewId = Guid.Empty;

	private SPView m_view;

	private StateBag m_viewstate;

	private string m_strRedirectUrl;

	internal SPContext ParentContext => m_spContext;

	public ViewType ViewType
	{
		get
		{
			return m_viewType;
		}
		internal set
		{
			m_viewType = value;
		}
	}

	internal string Qualifier
	{
		get
		{
			return m_qualifier;
		}
		set
		{
			m_qualifier = value;
		}
	}

	private string ShowInGrid
	{
		get
		{
			if (m_ShowInGrid == null)
			{
				m_ShowInGrid = GetValueFromUrlOrViewState("ShowInGrid");
			}
			return m_ShowInGrid;
		}
	}

	internal string RootFolder
	{
		get
		{
			if (!m_isRootFolderSet)
			{
				RootFolder = GetValueFromUrlOrViewState("RootFolder");
			}
			return m_RootFolder;
		}
		set
		{
			m_RootFolder = value;
			m_isRootFolderSet = true;
		}
	}

	internal SPContentTypeId FolderContentTypeId
	{
		get
		{
			if (!m_isFolderContentTypeIdSet)
			{
				string valueFromUrlOrViewState = GetValueFromUrlOrViewState("FolderCTID");
				if (string.IsNullOrEmpty(valueFromUrlOrViewState))
				{
					if (ParentContext.List != null && RootFolder != null && RootFolder.StartsWith(ParentContext.List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
					{
						FolderContentTypeId = ParentContext.List.GetContentTypeIdByPath(SPResourcePath.FromDecodedUrlUnsafe(RootFolder));
					}
					else
					{
						FolderContentTypeId = SPBuiltInContentTypeId.RootOfList;
					}
				}
				else
				{
					FolderContentTypeId = new SPContentTypeId(valueFromUrlOrViewState);
				}
			}
			return m_folderCTID;
		}
		set
		{
			m_folderCTID = value;
			m_isFolderContentTypeIdSet = true;
		}
	}

	public bool NeedToRedirect
	{
		get
		{
			if (ParentContext.List == null || !ParentContext.List.ContentTypesEnabled)
			{
				return false;
			}
			if (View == null || View.ContentTypeId == SPBuiltInContentTypeId.System)
			{
				return false;
			}
			return View.ContentTypeId != FolderContentTypeId;
		}
	}

	public Guid ViewId
	{
		get
		{
			if (!m_isViewIdSet)
			{
				m_viewId = SPRequestParameterUtility.TryGetValue<Guid>(ParentContext.HttpRequestContext.Request, "View");
				if (m_viewId == Guid.Empty)
				{
					m_viewId = SPRequestParameterUtility.TryGetValue<Guid>(ParentContext.HttpRequestContext.Request, "ShowWebPart");
				}
				if (m_viewId == Guid.Empty && ParentContext.ItemId == 0 && ParentContext.FormContext.FormMode == SPControlMode.Invalid)
				{
					SPList list = ParentContext.List;
					HttpRequest request = HttpContext.Current.Request;
					if (!getViewFromList(list, SPUtility.OriginalServerRelativeRequestUrl) && SPRequestModule.PageServerRedirectFeatureEnabled && request != null && !string.IsNullOrEmpty(request.Path))
					{
						getViewFromList(list, request.Path);
					}
				}
				m_isViewIdSet = true;
			}
			return m_viewId;
		}
		internal set
		{
			m_viewId = value;
			m_isViewIdSet = true;
		}
	}

	public SPView View
	{
		get
		{
			if (m_view == null && ParentContext.List != null && ViewId != Guid.Empty)
			{
				if (m_view != null)
				{
					return m_view;
				}
				if (m_view == null)
				{
					m_view = ParentContext.List.LightweightViews.TryGetById(ViewId);
					if (m_view == null)
					{
						m_view = ParentContext.List.Views.TryGetById(ViewId);
					}
				}
				if (m_view == null)
				{
					ViewId = Guid.Empty;
				}
			}
			return m_view;
		}
		internal set
		{
			m_view = value;
			m_viewId = m_view.ID;
			m_isViewIdSet = true;
		}
	}

	internal StateBag ViewState
	{
		get
		{
			return m_viewstate;
		}
		set
		{
			m_viewstate = value;
		}
	}

	[PoundPercentUnsafe(ID = "b70129af-6e5e-4bbe-886f-8e064b6ce42a", AlternateNotImplemented = true)]
	internal string RedirectUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_strRedirectUrl))
			{
				m_strRedirectUrl = HttpContext.Current.Request.RawUrl;
			}
			return m_strRedirectUrl;
		}
		set
		{
			m_strRedirectUrl = value;
		}
	}

	public void RedirectIfNecessary()
	{
		if (!NeedToRedirect)
		{
			return;
		}
		SPContentTypeId folderContentTypeId = FolderContentTypeId;
		SPView defaultViewForContentType = ParentContext.List.GetDefaultViewForContentType(folderContentTypeId);
		if (defaultViewForContentType == null || !(View.ID != defaultViewForContentType.ID))
		{
			return;
		}
		string queryString = null;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!string.IsNullOrEmpty(RootFolder))
		{
			stringBuilder.Append("RootFolder=");
			stringBuilder.Append(SPEncode.UrlEncode(RootFolder));
			stringBuilder.Append("&FolderCTID=");
			stringBuilder.Append(SPEncode.UrlEncode(FolderContentTypeId.ToString()));
			flag = true;
		}
		if (!string.IsNullOrEmpty(ShowInGrid))
		{
			if (flag)
			{
				stringBuilder.Append('&');
			}
			stringBuilder.Append("ShowInGrid");
			stringBuilder.Append('=');
			stringBuilder.Append(SPEncode.UrlEncode(ShowInGrid));
			stringBuilder.Append("&View=");
			stringBuilder.Append(SPEncode.UrlEncode(defaultViewForContentType.ID.ToString("B").ToUpperInvariant()));
			flag = true;
		}
		if (flag)
		{
			queryString = stringBuilder.ToString();
		}
		string url = defaultViewForContentType.ParentList.Lists.Web.Url + "/" + defaultViewForContentType.Url;
		SPUtility.Redirect(url, SPRedirectFlags.Default, ParentContext.HttpRequestContext, queryString);
	}

	private bool getViewFromList(SPList currentlist, string strListUrl)
	{
		if (currentlist != null && strListUrl != null)
		{
			foreach (SPView lightweightView in currentlist.LightweightViews)
			{
				if (strListUrl.StartsWith(lightweightView.ServerRelativeUrl))
				{
					View = lightweightView;
					return true;
				}
			}
		}
		return false;
	}

	private string GetValueFromUrlOrViewState(string name)
	{
		string result = null;
		Guid guid = SPRequestParameterUtility.TryGetValue<Guid>(ParentContext.HttpRequestContext.Request, "View", SPRequestParameterSource.QueryStringValues);
		if (guid == Guid.Empty || ViewId.Equals(guid))
		{
			result = SPRequestParameterUtility.GetValue<string>(ParentContext.HttpRequestContext.Request, name, SPRequestParameterSource.QueryStringValues);
		}
		else if (ViewState != null)
		{
			result = (string)ViewState[name];
		}
		return result;
	}

	internal SPViewContext(SPContext spContext)
	{
		m_spContext = spContext;
	}
}
