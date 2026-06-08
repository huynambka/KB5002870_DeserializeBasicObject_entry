using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileContext
{
	private SPContext m_spcontext;

	private Guid m_viewid = Guid.Empty;

	private SPView m_view;

	private PAGETYPE m_pagetype = PAGETYPE.PAGE_INVALID;

	private SPListCollection m_CachedListCollection;

	private string m_MarkupLanguage = string.Empty;

	private SPControlMode m_controlmode;

	private string m_rootfolderurl;

	private string m_currentfolderurl;

	private SPFolder m_folder;

	protected SPContext ParentSPContext => m_spcontext;

	protected HttpContext ParentHttpContext => ParentSPContext.HttpRequestContext;

	public virtual Guid ViewId
	{
		get
		{
			if (m_viewid == Guid.Empty)
			{
				m_viewid = SPRequestParameterUtility.TryGetValue<Guid>(ParentHttpContext.Request, "View");
			}
			return m_viewid;
		}
	}

	public virtual SPView View
	{
		get
		{
			SPList list = ParentSPContext.List;
			if (m_view == null && list != null)
			{
				if (ViewId != Guid.Empty)
				{
					try
					{
						m_view = list.Views[ViewId];
					}
					catch (ArgumentException)
					{
					}
				}
				if (m_view == null || SPMobileUtility.IsViewExcluded(m_view, ParentSPContext))
				{
					m_view = SPMobileUtility.GetMobileViewFromList(list, ParentSPContext);
				}
			}
			return m_view;
		}
		set
		{
			m_view = value;
		}
	}

	public virtual PAGETYPE PageType
	{
		get
		{
			return m_pagetype;
		}
		set
		{
			m_pagetype = value;
		}
	}

	internal SPListCollection CachedListCollection => m_CachedListCollection;

	public string MarkupLanguage
	{
		get
		{
			return m_MarkupLanguage;
		}
		set
		{
			m_MarkupLanguage = value;
		}
	}

	public SPControlMode ControlMode
	{
		get
		{
			if (m_controlmode == SPControlMode.Invalid)
			{
				switch (PageType)
				{
				case PAGETYPE.PAGE_NEWFORM:
					m_controlmode = SPControlMode.New;
					break;
				case PAGETYPE.PAGE_EDITFORM:
				case PAGETYPE.PAGE_EDITFORMDIALOG:
					m_controlmode = SPControlMode.Edit;
					break;
				case PAGETYPE.PAGE_INVALID:
				case PAGETYPE.PAGE_DEFAULTVIEW:
				case PAGETYPE.PAGE_DIALOGVIEW:
				case PAGETYPE.PAGE_VIEW:
				case PAGETYPE.PAGE_DISPLAYFORM:
					m_controlmode = SPControlMode.Display;
					break;
				}
			}
			return m_controlmode;
		}
	}

	public virtual bool IsForm
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM || PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				return true;
			}
			return false;
		}
	}

	public virtual bool IsView => PageType == PAGETYPE.PAGE_VIEW;

	public virtual bool IsInSubFolder
	{
		get
		{
			if (View != null && View.Scope != SPViewScope.Recursive && RootFolderUrl != CurrentFolderUrl)
			{
				return true;
			}
			return false;
		}
	}

	public virtual string RootFolderUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_rootfolderurl) && (IsView || IsForm))
			{
				m_rootfolderurl = View.ParentList.RootFolderUrl;
			}
			return m_rootfolderurl;
		}
	}

	public virtual string CurrentFolderUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_currentfolderurl) && (IsView || IsForm) && ParentSPContext != null && ParentSPContext.FormContext != null)
			{
				string rootFolderUrl = ParentSPContext.FormContext.RootFolderUrl;
				if (!string.IsNullOrEmpty(rootFolderUrl))
				{
					m_currentfolderurl = HttpUtility.UrlDecode(rootFolderUrl);
				}
			}
			return m_currentfolderurl;
		}
	}

	public SPFolder CurrentFolder
	{
		get
		{
			if (m_folder == null && !string.IsNullOrEmpty(CurrentFolderUrl) && (IsView || IsForm))
			{
				m_folder = ParentSPContext.Web.GetFolder(CurrentFolderUrl);
			}
			return m_folder;
		}
	}

	internal SPMobileContext(SPContext spcontext)
	{
		m_spcontext = spcontext;
	}

	internal void RefreshCachedLists(SPWeb web)
	{
		if (web != null)
		{
			m_CachedListCollection = new SPListCollection(web);
			m_CachedListCollection.IncludeMobileDefaultViewUrl = true;
		}
	}
}
