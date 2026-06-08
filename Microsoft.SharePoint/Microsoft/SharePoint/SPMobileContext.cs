using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001987 RID: 6535
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileContext
	{
		// Token: 0x0601086D RID: 67693 RVA: 0x00657AD6 File Offset: 0x00655CD6
		internal SPMobileContext(SPContext spcontext)
		{
			this.m_spcontext = spcontext;
		}

		// Token: 0x17005227 RID: 21031
		// (get) Token: 0x0601086E RID: 67694 RVA: 0x00657B02 File Offset: 0x00655D02
		protected SPContext ParentSPContext
		{
			get
			{
				return this.m_spcontext;
			}
		}

		// Token: 0x17005228 RID: 21032
		// (get) Token: 0x0601086F RID: 67695 RVA: 0x00657B0A File Offset: 0x00655D0A
		protected HttpContext ParentHttpContext
		{
			get
			{
				return this.ParentSPContext.HttpRequestContext;
			}
		}

		// Token: 0x17005229 RID: 21033
		// (get) Token: 0x06010870 RID: 67696 RVA: 0x00657B17 File Offset: 0x00655D17
		public virtual Guid ViewId
		{
			get
			{
				if (this.m_viewid == Guid.Empty)
				{
					this.m_viewid = SPRequestParameterUtility.TryGetValue<Guid>(this.ParentHttpContext.Request, "View");
				}
				return this.m_viewid;
			}
		}

		// Token: 0x1700522A RID: 21034
		// (get) Token: 0x06010871 RID: 67697 RVA: 0x00657B4C File Offset: 0x00655D4C
		// (set) Token: 0x06010872 RID: 67698 RVA: 0x00657BE4 File Offset: 0x00655DE4
		public virtual SPView View
		{
			get
			{
				SPList list = this.ParentSPContext.List;
				if (this.m_view == null && list != null)
				{
					if (this.ViewId != Guid.Empty)
					{
						try
						{
							this.m_view = list.Views[this.ViewId];
						}
						catch (ArgumentException)
						{
						}
					}
					if (this.m_view == null || SPMobileUtility.IsViewExcluded(this.m_view, this.ParentSPContext))
					{
						this.m_view = SPMobileUtility.GetMobileViewFromList(list, this.ParentSPContext);
					}
				}
				return this.m_view;
			}
			set
			{
				this.m_view = value;
			}
		}

		// Token: 0x1700522B RID: 21035
		// (get) Token: 0x06010873 RID: 67699 RVA: 0x00657BED File Offset: 0x00655DED
		// (set) Token: 0x06010874 RID: 67700 RVA: 0x00657BF5 File Offset: 0x00655DF5
		public virtual PAGETYPE PageType
		{
			get
			{
				return this.m_pagetype;
			}
			set
			{
				this.m_pagetype = value;
			}
		}

		// Token: 0x06010875 RID: 67701 RVA: 0x00657BFE File Offset: 0x00655DFE
		internal void RefreshCachedLists(SPWeb web)
		{
			if (web != null)
			{
				this.m_CachedListCollection = new SPListCollection(web);
				this.m_CachedListCollection.IncludeMobileDefaultViewUrl = true;
			}
		}

		// Token: 0x1700522C RID: 21036
		// (get) Token: 0x06010876 RID: 67702 RVA: 0x00657C1B File Offset: 0x00655E1B
		internal SPListCollection CachedListCollection
		{
			get
			{
				return this.m_CachedListCollection;
			}
		}

		// Token: 0x1700522D RID: 21037
		// (get) Token: 0x06010877 RID: 67703 RVA: 0x00657C23 File Offset: 0x00655E23
		// (set) Token: 0x06010878 RID: 67704 RVA: 0x00657C2B File Offset: 0x00655E2B
		public string MarkupLanguage
		{
			get
			{
				return this.m_MarkupLanguage;
			}
			set
			{
				this.m_MarkupLanguage = value;
			}
		}

		// Token: 0x1700522E RID: 21038
		// (get) Token: 0x06010879 RID: 67705 RVA: 0x00657C34 File Offset: 0x00655E34
		public SPControlMode ControlMode
		{
			get
			{
				if (this.m_controlmode == SPControlMode.Invalid)
				{
					switch (this.PageType)
					{
					case PAGETYPE.PAGE_INVALID:
					case PAGETYPE.PAGE_DEFAULTVIEW:
					case PAGETYPE.PAGE_DIALOGVIEW:
					case PAGETYPE.PAGE_VIEW:
					case PAGETYPE.PAGE_DISPLAYFORM:
						this.m_controlmode = SPControlMode.Display;
						break;
					case PAGETYPE.PAGE_EDITFORM:
					case PAGETYPE.PAGE_EDITFORMDIALOG:
						this.m_controlmode = SPControlMode.Edit;
						break;
					case PAGETYPE.PAGE_NEWFORM:
						this.m_controlmode = SPControlMode.New;
						break;
					}
				}
				return this.m_controlmode;
			}
		}

		// Token: 0x1700522F RID: 21039
		// (get) Token: 0x0601087A RID: 67706 RVA: 0x00657CA1 File Offset: 0x00655EA1
		public virtual bool IsForm
		{
			get
			{
				return this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM || this.PageType == PAGETYPE.PAGE_DISPLAYFORM;
			}
		}

		// Token: 0x17005230 RID: 21040
		// (get) Token: 0x0601087B RID: 67707 RVA: 0x00657CC1 File Offset: 0x00655EC1
		public virtual bool IsView
		{
			get
			{
				return this.PageType == PAGETYPE.PAGE_VIEW;
			}
		}

		// Token: 0x17005231 RID: 21041
		// (get) Token: 0x0601087C RID: 67708 RVA: 0x00657CCC File Offset: 0x00655ECC
		public virtual bool IsInSubFolder
		{
			get
			{
				return this.View != null && this.View.Scope != SPViewScope.Recursive && this.RootFolderUrl != this.CurrentFolderUrl;
			}
		}

		// Token: 0x17005232 RID: 21042
		// (get) Token: 0x0601087D RID: 67709 RVA: 0x00657CFA File Offset: 0x00655EFA
		public virtual string RootFolderUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_rootfolderurl) && (this.IsView || this.IsForm))
				{
					this.m_rootfolderurl = this.View.ParentList.RootFolderUrl;
				}
				return this.m_rootfolderurl;
			}
		}

		// Token: 0x17005233 RID: 21043
		// (get) Token: 0x0601087E RID: 67710 RVA: 0x00657D38 File Offset: 0x00655F38
		public virtual string CurrentFolderUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_currentfolderurl) && (this.IsView || this.IsForm) && this.ParentSPContext != null && this.ParentSPContext.FormContext != null)
				{
					string rootFolderUrl = this.ParentSPContext.FormContext.RootFolderUrl;
					if (!string.IsNullOrEmpty(rootFolderUrl))
					{
						this.m_currentfolderurl = HttpUtility.UrlDecode(rootFolderUrl);
					}
				}
				return this.m_currentfolderurl;
			}
		}

		// Token: 0x17005234 RID: 21044
		// (get) Token: 0x0601087F RID: 67711 RVA: 0x00657DA4 File Offset: 0x00655FA4
		public SPFolder CurrentFolder
		{
			get
			{
				if (this.m_folder == null && !string.IsNullOrEmpty(this.CurrentFolderUrl) && (this.IsView || this.IsForm))
				{
					this.m_folder = this.ParentSPContext.Web.GetFolder(this.CurrentFolderUrl);
				}
				return this.m_folder;
			}
		}

		// Token: 0x0400A8F8 RID: 43256
		private SPContext m_spcontext;

		// Token: 0x0400A8F9 RID: 43257
		private Guid m_viewid = Guid.Empty;

		// Token: 0x0400A8FA RID: 43258
		private SPView m_view;

		// Token: 0x0400A8FB RID: 43259
		private PAGETYPE m_pagetype = PAGETYPE.PAGE_INVALID;

		// Token: 0x0400A8FC RID: 43260
		private SPListCollection m_CachedListCollection;

		// Token: 0x0400A8FD RID: 43261
		private string m_MarkupLanguage = string.Empty;

		// Token: 0x0400A8FE RID: 43262
		private SPControlMode m_controlmode;

		// Token: 0x0400A8FF RID: 43263
		private string m_rootfolderurl;

		// Token: 0x0400A900 RID: 43264
		private string m_currentfolderurl;

		// Token: 0x0400A901 RID: 43265
		private SPFolder m_folder;
	}
}
