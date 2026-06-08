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

namespace Microsoft.SharePoint
{
	// Token: 0x0200131F RID: 4895
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPViewContext
	{
		// Token: 0x17003AAC RID: 15020
		// (get) Token: 0x0600C39D RID: 50077 RVA: 0x004F10AA File Offset: 0x004EF2AA
		internal SPContext ParentContext
		{
			get
			{
				return this.m_spContext;
			}
		}

		// Token: 0x17003AAD RID: 15021
		// (get) Token: 0x0600C39E RID: 50078 RVA: 0x004F10B2 File Offset: 0x004EF2B2
		// (set) Token: 0x0600C39F RID: 50079 RVA: 0x004F10BA File Offset: 0x004EF2BA
		public ViewType ViewType
		{
			get
			{
				return this.m_viewType;
			}
			internal set
			{
				this.m_viewType = value;
			}
		}

		// Token: 0x17003AAE RID: 15022
		// (get) Token: 0x0600C3A0 RID: 50080 RVA: 0x004F10C3 File Offset: 0x004EF2C3
		// (set) Token: 0x0600C3A1 RID: 50081 RVA: 0x004F10CB File Offset: 0x004EF2CB
		internal string Qualifier
		{
			get
			{
				return this.m_qualifier;
			}
			set
			{
				this.m_qualifier = value;
			}
		}

		// Token: 0x17003AAF RID: 15023
		// (get) Token: 0x0600C3A2 RID: 50082 RVA: 0x004F10D4 File Offset: 0x004EF2D4
		private string ShowInGrid
		{
			get
			{
				if (this.m_ShowInGrid == null)
				{
					this.m_ShowInGrid = this.GetValueFromUrlOrViewState("ShowInGrid");
				}
				return this.m_ShowInGrid;
			}
		}

		// Token: 0x17003AB0 RID: 15024
		// (get) Token: 0x0600C3A3 RID: 50083 RVA: 0x004F10F5 File Offset: 0x004EF2F5
		// (set) Token: 0x0600C3A4 RID: 50084 RVA: 0x004F1116 File Offset: 0x004EF316
		internal string RootFolder
		{
			get
			{
				if (!this.m_isRootFolderSet)
				{
					this.RootFolder = this.GetValueFromUrlOrViewState("RootFolder");
				}
				return this.m_RootFolder;
			}
			set
			{
				this.m_RootFolder = value;
				this.m_isRootFolderSet = true;
			}
		}

		// Token: 0x17003AB1 RID: 15025
		// (get) Token: 0x0600C3A5 RID: 50085 RVA: 0x004F1128 File Offset: 0x004EF328
		// (set) Token: 0x0600C3A6 RID: 50086 RVA: 0x004F11CA File Offset: 0x004EF3CA
		internal SPContentTypeId FolderContentTypeId
		{
			get
			{
				if (!this.m_isFolderContentTypeIdSet)
				{
					string valueFromUrlOrViewState = this.GetValueFromUrlOrViewState("FolderCTID");
					if (string.IsNullOrEmpty(valueFromUrlOrViewState))
					{
						if (this.ParentContext.List != null && this.RootFolder != null && this.RootFolder.StartsWith(this.ParentContext.List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
						{
							this.FolderContentTypeId = this.ParentContext.List.GetContentTypeIdByPath(SPResourcePath.FromDecodedUrlUnsafe(this.RootFolder, false));
						}
						else
						{
							this.FolderContentTypeId = SPBuiltInContentTypeId.RootOfList;
						}
					}
					else
					{
						this.FolderContentTypeId = new SPContentTypeId(valueFromUrlOrViewState);
					}
				}
				return this.m_folderCTID;
			}
			set
			{
				this.m_folderCTID = value;
				this.m_isFolderContentTypeIdSet = true;
			}
		}

		// Token: 0x17003AB2 RID: 15026
		// (get) Token: 0x0600C3A7 RID: 50087 RVA: 0x004F11DC File Offset: 0x004EF3DC
		public bool NeedToRedirect
		{
			get
			{
				return this.ParentContext.List != null && this.ParentContext.List.ContentTypesEnabled && this.View != null && !(this.View.ContentTypeId == SPBuiltInContentTypeId.System) && this.View.ContentTypeId != this.FolderContentTypeId;
			}
		}

		// Token: 0x0600C3A8 RID: 50088 RVA: 0x004F1244 File Offset: 0x004EF444
		public void RedirectIfNecessary()
		{
			if (!this.NeedToRedirect)
			{
				return;
			}
			SPContentTypeId folderContentTypeId = this.FolderContentTypeId;
			SPView defaultViewForContentType = this.ParentContext.List.GetDefaultViewForContentType(folderContentTypeId);
			if (defaultViewForContentType != null && this.View.ID != defaultViewForContentType.ID)
			{
				string text = null;
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				if (!string.IsNullOrEmpty(this.RootFolder))
				{
					stringBuilder.Append("RootFolder=");
					stringBuilder.Append(SPEncode.UrlEncode(this.RootFolder));
					stringBuilder.Append("&FolderCTID=");
					stringBuilder.Append(SPEncode.UrlEncode(this.FolderContentTypeId.ToString()));
					flag = true;
				}
				if (!string.IsNullOrEmpty(this.ShowInGrid))
				{
					if (flag)
					{
						stringBuilder.Append('&');
					}
					stringBuilder.Append("ShowInGrid");
					stringBuilder.Append('=');
					stringBuilder.Append(SPEncode.UrlEncode(this.ShowInGrid));
					stringBuilder.Append("&View=");
					stringBuilder.Append(SPEncode.UrlEncode(defaultViewForContentType.ID.ToString("B").ToUpperInvariant()));
					flag = true;
				}
				if (flag)
				{
					text = stringBuilder.ToString();
				}
				string text2 = defaultViewForContentType.ParentList.Lists.Web.Url + "/" + defaultViewForContentType.Url;
				SPUtility.Redirect(text2, SPRedirectFlags.Default, this.ParentContext.HttpRequestContext, text);
			}
		}

		// Token: 0x17003AB3 RID: 15027
		// (get) Token: 0x0600C3A9 RID: 50089 RVA: 0x004F13B8 File Offset: 0x004EF5B8
		// (set) Token: 0x0600C3AA RID: 50090 RVA: 0x004F14AA File Offset: 0x004EF6AA
		public Guid ViewId
		{
			get
			{
				if (!this.m_isViewIdSet)
				{
					this.m_viewId = SPRequestParameterUtility.TryGetValue<Guid>(this.ParentContext.HttpRequestContext.Request, "View");
					if (this.m_viewId == Guid.Empty)
					{
						this.m_viewId = SPRequestParameterUtility.TryGetValue<Guid>(this.ParentContext.HttpRequestContext.Request, "ShowWebPart");
					}
					if (this.m_viewId == Guid.Empty && this.ParentContext.ItemId == 0 && this.ParentContext.FormContext.FormMode == SPControlMode.Invalid)
					{
						SPList list = this.ParentContext.List;
						HttpRequest request = HttpContext.Current.Request;
						if (!this.getViewFromList(list, SPUtility.OriginalServerRelativeRequestUrl) && SPRequestModule.PageServerRedirectFeatureEnabled && request != null && !string.IsNullOrEmpty(request.Path))
						{
							this.getViewFromList(list, request.Path);
						}
					}
					this.m_isViewIdSet = true;
				}
				return this.m_viewId;
			}
			internal set
			{
				this.m_viewId = value;
				this.m_isViewIdSet = true;
			}
		}

		// Token: 0x17003AB4 RID: 15028
		// (get) Token: 0x0600C3AB RID: 50091 RVA: 0x004F14BC File Offset: 0x004EF6BC
		// (set) Token: 0x0600C3AC RID: 50092 RVA: 0x004F1570 File Offset: 0x004EF770
		public SPView View
		{
			get
			{
				if (this.m_view == null && this.ParentContext.List != null && this.ViewId != Guid.Empty)
				{
					if (this.m_view != null)
					{
						return this.m_view;
					}
					if (this.m_view == null)
					{
						this.m_view = this.ParentContext.List.LightweightViews.TryGetById(this.ViewId);
						if (this.m_view == null)
						{
							this.m_view = this.ParentContext.List.Views.TryGetById(this.ViewId);
						}
					}
					if (this.m_view == null)
					{
						this.ViewId = Guid.Empty;
					}
				}
				return this.m_view;
			}
			internal set
			{
				this.m_view = value;
				this.m_viewId = this.m_view.ID;
				this.m_isViewIdSet = true;
			}
		}

		// Token: 0x17003AB5 RID: 15029
		// (get) Token: 0x0600C3AD RID: 50093 RVA: 0x004F1591 File Offset: 0x004EF791
		// (set) Token: 0x0600C3AE RID: 50094 RVA: 0x004F1599 File Offset: 0x004EF799
		internal StateBag ViewState
		{
			get
			{
				return this.m_viewstate;
			}
			set
			{
				this.m_viewstate = value;
			}
		}

		// Token: 0x17003AB6 RID: 15030
		// (get) Token: 0x0600C3AF RID: 50095 RVA: 0x004F15A2 File Offset: 0x004EF7A2
		// (set) Token: 0x0600C3B0 RID: 50096 RVA: 0x004F15CC File Offset: 0x004EF7CC
		[PoundPercentUnsafe(ID = "b70129af-6e5e-4bbe-886f-8e064b6ce42a", AlternateNotImplemented = true)]
		internal string RedirectUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_strRedirectUrl))
				{
					this.m_strRedirectUrl = HttpContext.Current.Request.RawUrl;
				}
				return this.m_strRedirectUrl;
			}
			set
			{
				this.m_strRedirectUrl = value;
			}
		}

		// Token: 0x0600C3B1 RID: 50097 RVA: 0x004F15D8 File Offset: 0x004EF7D8
		private bool getViewFromList(SPList currentlist, string strListUrl)
		{
			if (currentlist != null && strListUrl != null)
			{
				foreach (object obj in currentlist.LightweightViews)
				{
					SPView spview = (SPView)obj;
					if (strListUrl.StartsWith(spview.ServerRelativeUrl))
					{
						this.View = spview;
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600C3B2 RID: 50098 RVA: 0x004F164C File Offset: 0x004EF84C
		private string GetValueFromUrlOrViewState(string name)
		{
			string text = null;
			Guid guid = SPRequestParameterUtility.TryGetValue<Guid>(this.ParentContext.HttpRequestContext.Request, "View", SPRequestParameterSource.QueryStringValues);
			if (guid == Guid.Empty || this.ViewId.Equals(guid))
			{
				text = SPRequestParameterUtility.GetValue<string>(this.ParentContext.HttpRequestContext.Request, name, SPRequestParameterSource.QueryStringValues);
			}
			else if (this.ViewState != null)
			{
				text = (string)this.ViewState[name];
			}
			return text;
		}

		// Token: 0x0600C3B3 RID: 50099 RVA: 0x004F16CA File Offset: 0x004EF8CA
		internal SPViewContext(SPContext spContext)
		{
			this.m_spContext = spContext;
		}

		// Token: 0x040072C1 RID: 29377
		private SPContext m_spContext;

		// Token: 0x040072C2 RID: 29378
		private ViewType m_viewType = ViewType.Html;

		// Token: 0x040072C3 RID: 29379
		private string m_qualifier;

		// Token: 0x040072C4 RID: 29380
		private string m_ShowInGrid;

		// Token: 0x040072C5 RID: 29381
		private bool m_isRootFolderSet;

		// Token: 0x040072C6 RID: 29382
		private string m_RootFolder;

		// Token: 0x040072C7 RID: 29383
		private bool m_isFolderContentTypeIdSet;

		// Token: 0x040072C8 RID: 29384
		private SPContentTypeId m_folderCTID = SPBuiltInContentTypeId.RootOfList;

		// Token: 0x040072C9 RID: 29385
		private bool m_isViewIdSet;

		// Token: 0x040072CA RID: 29386
		private Guid m_viewId = Guid.Empty;

		// Token: 0x040072CB RID: 29387
		private SPView m_view;

		// Token: 0x040072CC RID: 29388
		private StateBag m_viewstate;

		// Token: 0x040072CD RID: 29389
		private string m_strRedirectUrl;
	}
}
