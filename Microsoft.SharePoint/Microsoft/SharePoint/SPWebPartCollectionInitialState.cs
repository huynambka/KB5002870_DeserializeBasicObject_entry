using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x02001720 RID: 5920
	internal class SPWebPartCollectionInitialState
	{
		// Token: 0x0600F4DC RID: 62684 RVA: 0x005FBF28 File Offset: 0x005FA128
		internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView pageView, object[,] webPartData, object[,] connectionData, IServerDocumentDesigner documentDesigner, IntPtr pWebPartUpdater, bool forRender, HttpContext context)
		{
			this.m_scoopedWebPartData = webPartData;
			this.m_scoopedConnectionData = connectionData;
			this.m_documentDesigner = documentDesigner;
			this.m_pWebPartUpdater = pWebPartUpdater;
			this.SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromMarkup, web, pageUrl, null, pageView, UserMode.None, false, forRender, false, false, false, context);
		}

		// Token: 0x0600F4DD RID: 62685 RVA: 0x005FBF70 File Offset: 0x005FA170
		internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView pageView, int count, object[,] resultSet, bool includeHidden, bool forRender, HttpContext context)
		{
			this.m_count = count;
			this.m_resultSet = resultSet;
			this.SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromDataBase, web, pageUrl, null, pageView, UserMode.None, includeHidden, forRender, false, false, false, context);
		}

		// Token: 0x0600F4DE RID: 62686 RVA: 0x005FBFA8 File Offset: 0x005FA1A8
		internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView requestedView, DefaultViewOptions defaultView, bool canCustomizePages, bool canPersonalizeWebParts, bool canAddDeleteWebParts, int count, object[,] resultSet, bool includeHidden, bool forRender, HttpContext context)
		{
			if (requestedView == PageView.Default)
			{
				requestedView = SPWeb.PageViewFromUri(pageUrl, context);
			}
			UserMode userMode;
			if (canCustomizePages && requestedView == PageView.Default && defaultView == DefaultViewOptions.Shared)
			{
				userMode = UserMode.Customization;
			}
			else if (requestedView == PageView.Personal || (requestedView == PageView.Default && canPersonalizeWebParts))
			{
				userMode = UserMode.Personalization;
			}
			else
			{
				userMode = UserMode.Customization;
			}
			PageView pageView = ((userMode == UserMode.Customization) ? PageView.Shared : PageView.Personal);
			ULS.SendTraceTag(963078194U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Usage: Rights and Roles: GetWebPartPage: {0}", new object[] { SPUtility.ToString(pageView) });
			this.m_count = count;
			this.m_resultSet = resultSet;
			this.SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromDataBase, web, pageUrl, null, pageView, userMode, includeHidden, forRender, canCustomizePages, canPersonalizeWebParts, canAddDeleteWebParts, context);
		}

		// Token: 0x0600F4DF RID: 62687 RVA: 0x005FC044 File Offset: 0x005FA244
		internal void SPWebPartCollectionInitialStateCore(WebPartDataOrigin dataOrigin, SPWeb web, Uri pageUrl, string serverRelativeUrl, PageView pageView, UserMode initialUserMode, bool includeHidden, bool forRender, bool canCustomizePages, bool canPersonalizeWebParts, bool canAddDeleteWebParts, HttpContext context)
		{
			this.m_dataOrigin = dataOrigin;
			this.m_web = web;
			this.m_pageUrl = pageUrl;
			if (serverRelativeUrl == null)
			{
				if (!SPKillSwitch.IsActivated(SPWebPartCollectionInitialState.UsePathKillSwitch, "11/08/2016", "Use decoded Url") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
				{
					this.m_serverRelativeUrl = web.GetServerRelativeUrlFromUrl(SPResourcePath.FromUriToString(this.m_pageUrl), true, false).DecodedUrl;
				}
				else
				{
					this.m_serverRelativeUrl = web.GetServerRelativeUrlFromUrl(this.m_pageUrl, false);
				}
			}
			else
			{
				this.m_serverRelativeUrl = serverRelativeUrl;
			}
			this.m_pageView = pageView;
			this._initialUserMode = initialUserMode;
			this.m_includeHidden = includeHidden;
			this.m_forRender = forRender;
			this._canCustomizePages = canCustomizePages;
			this._canPersonalizeWebParts = canPersonalizeWebParts;
			this._canAddDeleteWebParts = canAddDeleteWebParts;
			this.m_context = context;
		}

		// Token: 0x17004B79 RID: 19321
		// (get) Token: 0x0600F4E0 RID: 62688 RVA: 0x005FC112 File Offset: 0x005FA312
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17004B7A RID: 19322
		// (get) Token: 0x0600F4E1 RID: 62689 RVA: 0x005FC11A File Offset: 0x005FA31A
		internal Uri PageUrl
		{
			get
			{
				return this.m_pageUrl;
			}
		}

		// Token: 0x17004B7B RID: 19323
		// (get) Token: 0x0600F4E2 RID: 62690 RVA: 0x005FC122 File Offset: 0x005FA322
		internal string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17004B7C RID: 19324
		// (get) Token: 0x0600F4E3 RID: 62691 RVA: 0x005FC12A File Offset: 0x005FA32A
		internal PageView PageView
		{
			get
			{
				return this.m_pageView;
			}
		}

		// Token: 0x17004B7D RID: 19325
		// (get) Token: 0x0600F4E4 RID: 62692 RVA: 0x005FC132 File Offset: 0x005FA332
		internal bool CanCustomizePages
		{
			get
			{
				return this._canCustomizePages;
			}
		}

		// Token: 0x17004B7E RID: 19326
		// (get) Token: 0x0600F4E5 RID: 62693 RVA: 0x005FC13A File Offset: 0x005FA33A
		internal bool CanPersonalizeWebParts
		{
			get
			{
				return this._canPersonalizeWebParts;
			}
		}

		// Token: 0x17004B7F RID: 19327
		// (get) Token: 0x0600F4E6 RID: 62694 RVA: 0x005FC142 File Offset: 0x005FA342
		internal bool CanAddDeleteWebParts
		{
			get
			{
				return this._canAddDeleteWebParts;
			}
		}

		// Token: 0x17004B80 RID: 19328
		// (get) Token: 0x0600F4E7 RID: 62695 RVA: 0x005FC14A File Offset: 0x005FA34A
		internal UserMode InitialUserMode
		{
			get
			{
				return this._initialUserMode;
			}
		}

		// Token: 0x17004B81 RID: 19329
		// (get) Token: 0x0600F4E8 RID: 62696 RVA: 0x005FC152 File Offset: 0x005FA352
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17004B82 RID: 19330
		// (get) Token: 0x0600F4E9 RID: 62697 RVA: 0x005FC15A File Offset: 0x005FA35A
		internal bool IncludeHidden
		{
			get
			{
				return this.m_includeHidden;
			}
		}

		// Token: 0x17004B83 RID: 19331
		// (get) Token: 0x0600F4EA RID: 62698 RVA: 0x005FC162 File Offset: 0x005FA362
		internal bool ForRender
		{
			get
			{
				return this.m_forRender;
			}
		}

		// Token: 0x17004B84 RID: 19332
		// (get) Token: 0x0600F4EB RID: 62699 RVA: 0x005FC16A File Offset: 0x005FA36A
		internal WebPartDataOrigin DataOrigin
		{
			get
			{
				return this.m_dataOrigin;
			}
		}

		// Token: 0x17004B85 RID: 19333
		// (get) Token: 0x0600F4EC RID: 62700 RVA: 0x005FC172 File Offset: 0x005FA372
		internal HttpContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x17004B86 RID: 19334
		// (get) Token: 0x0600F4ED RID: 62701 RVA: 0x005FC17A File Offset: 0x005FA37A
		// (set) Token: 0x0600F4EE RID: 62702 RVA: 0x005FC182 File Offset: 0x005FA382
		internal SPWebPartManager WebPartManager
		{
			get
			{
				return this.m_webPartManager;
			}
			set
			{
				this.m_webPartManager = value;
			}
		}

		// Token: 0x17004B87 RID: 19335
		// (get) Token: 0x0600F4EF RID: 62703 RVA: 0x005FC18B File Offset: 0x005FA38B
		internal object[,] ResultSet
		{
			get
			{
				return this.m_resultSet;
			}
		}

		// Token: 0x17004B88 RID: 19336
		// (get) Token: 0x0600F4F0 RID: 62704 RVA: 0x005FC193 File Offset: 0x005FA393
		internal object[,] WebPartDataList
		{
			get
			{
				return this.m_scoopedWebPartData;
			}
		}

		// Token: 0x17004B89 RID: 19337
		// (get) Token: 0x0600F4F1 RID: 62705 RVA: 0x005FC19B File Offset: 0x005FA39B
		internal object[,] ConnectionDataList
		{
			get
			{
				return this.m_scoopedConnectionData;
			}
		}

		// Token: 0x17004B8A RID: 19338
		// (get) Token: 0x0600F4F2 RID: 62706 RVA: 0x005FC1A3 File Offset: 0x005FA3A3
		internal IServerDocumentDesigner DocumentDesigner
		{
			get
			{
				return this.m_documentDesigner;
			}
		}

		// Token: 0x17004B8B RID: 19339
		// (get) Token: 0x0600F4F3 RID: 62707 RVA: 0x005FC1AB File Offset: 0x005FA3AB
		internal IntPtr WebPartUpdater
		{
			get
			{
				return this.m_pWebPartUpdater;
			}
		}

		// Token: 0x0400980D RID: 38925
		private SPWeb m_web;

		// Token: 0x0400980E RID: 38926
		private Uri m_pageUrl;

		// Token: 0x0400980F RID: 38927
		private string m_serverRelativeUrl;

		// Token: 0x04009810 RID: 38928
		private PageView m_pageView;

		// Token: 0x04009811 RID: 38929
		private int m_count;

		// Token: 0x04009812 RID: 38930
		private bool m_includeHidden;

		// Token: 0x04009813 RID: 38931
		private bool m_forRender;

		// Token: 0x04009814 RID: 38932
		private WebPartDataOrigin m_dataOrigin;

		// Token: 0x04009815 RID: 38933
		private HttpContext m_context;

		// Token: 0x04009816 RID: 38934
		private bool _canCustomizePages;

		// Token: 0x04009817 RID: 38935
		private bool _canPersonalizeWebParts;

		// Token: 0x04009818 RID: 38936
		private bool _canAddDeleteWebParts;

		// Token: 0x04009819 RID: 38937
		private UserMode _initialUserMode;

		// Token: 0x0400981A RID: 38938
		private SPWebPartManager m_webPartManager;

		// Token: 0x0400981B RID: 38939
		private object[,] m_scoopedWebPartData;

		// Token: 0x0400981C RID: 38940
		private object[,] m_scoopedConnectionData;

		// Token: 0x0400981D RID: 38941
		private IServerDocumentDesigner m_documentDesigner;

		// Token: 0x0400981E RID: 38942
		private IntPtr m_pWebPartUpdater;

		// Token: 0x0400981F RID: 38943
		private object[,] m_resultSet;

		// Token: 0x04009820 RID: 38944
		private static readonly Guid UsePathKillSwitch = new Guid("84A7080B-A6DA-4B8F-A3BF-8F3A346CD19D");
	}
}
