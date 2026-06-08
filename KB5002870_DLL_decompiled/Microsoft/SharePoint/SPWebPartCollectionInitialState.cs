using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class SPWebPartCollectionInitialState
{
	private SPWeb m_web;

	private Uri m_pageUrl;

	private string m_serverRelativeUrl;

	private PageView m_pageView;

	private int m_count;

	private bool m_includeHidden;

	private bool m_forRender;

	private WebPartDataOrigin m_dataOrigin;

	private HttpContext m_context;

	private bool _canCustomizePages;

	private bool _canPersonalizeWebParts;

	private bool _canAddDeleteWebParts;

	private UserMode _initialUserMode;

	private SPWebPartManager m_webPartManager;

	private object[,] m_scoopedWebPartData;

	private object[,] m_scoopedConnectionData;

	private IServerDocumentDesigner m_documentDesigner;

	private IntPtr m_pWebPartUpdater;

	private object[,] m_resultSet;

	private static readonly Guid UsePathKillSwitch = new Guid("84A7080B-A6DA-4B8F-A3BF-8F3A346CD19D");

	internal SPWeb Web => m_web;

	internal Uri PageUrl => m_pageUrl;

	internal string ServerRelativeUrl => m_serverRelativeUrl;

	internal PageView PageView => m_pageView;

	internal bool CanCustomizePages => _canCustomizePages;

	internal bool CanPersonalizeWebParts => _canPersonalizeWebParts;

	internal bool CanAddDeleteWebParts => _canAddDeleteWebParts;

	internal UserMode InitialUserMode => _initialUserMode;

	internal int Count => m_count;

	internal bool IncludeHidden => m_includeHidden;

	internal bool ForRender => m_forRender;

	internal WebPartDataOrigin DataOrigin => m_dataOrigin;

	internal HttpContext Context => m_context;

	internal SPWebPartManager WebPartManager
	{
		get
		{
			return m_webPartManager;
		}
		set
		{
			m_webPartManager = value;
		}
	}

	internal object[,] ResultSet => m_resultSet;

	internal object[,] WebPartDataList => m_scoopedWebPartData;

	internal object[,] ConnectionDataList => m_scoopedConnectionData;

	internal IServerDocumentDesigner DocumentDesigner => m_documentDesigner;

	internal IntPtr WebPartUpdater => m_pWebPartUpdater;

	internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView pageView, object[,] webPartData, object[,] connectionData, IServerDocumentDesigner documentDesigner, IntPtr pWebPartUpdater, bool forRender, HttpContext context)
	{
		m_scoopedWebPartData = webPartData;
		m_scoopedConnectionData = connectionData;
		m_documentDesigner = documentDesigner;
		m_pWebPartUpdater = pWebPartUpdater;
		SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromMarkup, web, pageUrl, null, pageView, UserMode.None, includeHidden: false, forRender, canCustomizePages: false, canPersonalizeWebParts: false, canAddDeleteWebParts: false, context);
	}

	internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView pageView, int count, object[,] resultSet, bool includeHidden, bool forRender, HttpContext context)
	{
		m_count = count;
		m_resultSet = resultSet;
		SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromDataBase, web, pageUrl, null, pageView, UserMode.None, includeHidden, forRender, canCustomizePages: false, canPersonalizeWebParts: false, canAddDeleteWebParts: false, context);
	}

	internal SPWebPartCollectionInitialState(SPWeb web, Uri pageUrl, PageView requestedView, DefaultViewOptions defaultView, bool canCustomizePages, bool canPersonalizeWebParts, bool canAddDeleteWebParts, int count, object[,] resultSet, bool includeHidden, bool forRender, HttpContext context)
	{
		if (requestedView == PageView.Default)
		{
			requestedView = SPWeb.PageViewFromUri(pageUrl, context);
		}
		UserMode userMode = ((canCustomizePages && requestedView == PageView.Default && defaultView == DefaultViewOptions.Shared) ? UserMode.Customization : ((requestedView != PageView.Personal && (requestedView != PageView.Default || !canPersonalizeWebParts)) ? UserMode.Customization : UserMode.Personalization));
		PageView pageView = ((userMode != UserMode.Customization) ? PageView.Personal : PageView.Shared);
		ULS.SendTraceTag(963078194u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Usage: Rights and Roles: GetWebPartPage: {0}", SPUtility.ToString(pageView));
		m_count = count;
		m_resultSet = resultSet;
		SPWebPartCollectionInitialStateCore(WebPartDataOrigin.FromDataBase, web, pageUrl, null, pageView, userMode, includeHidden, forRender, canCustomizePages, canPersonalizeWebParts, canAddDeleteWebParts, context);
	}

	internal void SPWebPartCollectionInitialStateCore(WebPartDataOrigin dataOrigin, SPWeb web, Uri pageUrl, string serverRelativeUrl, PageView pageView, UserMode initialUserMode, bool includeHidden, bool forRender, bool canCustomizePages, bool canPersonalizeWebParts, bool canAddDeleteWebParts, HttpContext context)
	{
		m_dataOrigin = dataOrigin;
		m_web = web;
		m_pageUrl = pageUrl;
		if (serverRelativeUrl == null)
		{
			if (!SPKillSwitch.IsActivated(UsePathKillSwitch, "11/08/2016", "Use decoded Url") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
			{
				m_serverRelativeUrl = web.GetServerRelativeUrlFromUrl(SPResourcePath.FromUriToString(m_pageUrl), includeQueryString: true, canonicalizeUrl: false).DecodedUrl;
			}
			else
			{
				m_serverRelativeUrl = web.GetServerRelativeUrlFromUrl(m_pageUrl, includeQueryString: false);
			}
		}
		else
		{
			m_serverRelativeUrl = serverRelativeUrl;
		}
		m_pageView = pageView;
		_initialUserMode = initialUserMode;
		m_includeHidden = includeHidden;
		m_forRender = forRender;
		_canCustomizePages = canCustomizePages;
		_canPersonalizeWebParts = canPersonalizeWebParts;
		_canAddDeleteWebParts = canAddDeleteWebParts;
		m_context = context;
	}
}
