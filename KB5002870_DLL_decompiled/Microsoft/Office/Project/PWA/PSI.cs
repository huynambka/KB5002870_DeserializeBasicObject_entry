using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.WebServiceProxy;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PSI : IDisposable
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class ProxyContainer
	{
		internal Microsoft.Office.Project.Server.WebServiceProxy.Admin AdminWebService;

		internal Archive ArchiveWebService;

		internal Calendar CalendarWebService;

		internal CubeAdmin CubeAdminWebService;

		internal CustomFields CustomFieldsWebService;

		internal Driver DriverWebService;

		internal Engagement EngagementWebService;

		internal Events EventsWebService;

		internal LookupTable LookupTableWebService;

		internal Notifications NotificationsWebService;

		internal ObjectLinkProvider ObjectLinkProviderWebService;

		internal PortfolioAnalyses PortfolioAnalysesWebService;

		internal Microsoft.Office.Project.Server.WebServiceProxy.PWA PWAWebService;

		internal QueueSystem QueueSystemWebService;

		internal Microsoft.Office.Project.Server.WebServiceProxy.Resource ResourceWebService;

		internal Microsoft.Office.Project.Server.WebServiceProxy.ResourcePlan ResourcePlanWebService;

		internal Microsoft.Office.Project.Server.WebServiceProxy.Security SecurityWebService;

		internal Statusing StatusingWebService;

		internal TimeSheet TimeSheetWebService;

		internal View ViewWebService;

		internal Microsoft.Office.Project.Server.WebServiceProxy.Workflow WorkflowWebService;

		internal WssInterop WssInteropWebService;
	}

	private Lazy<IPlatformContext> _lazyContext;

	private ProxyContainer _proxyContainer;

	internal IPlatformContext Context => _lazyContext.Value;

	public Microsoft.Office.Project.Server.WebServiceProxy.Admin AdminWebService
	{
		get
		{
			if (_proxyContainer.AdminWebService == null)
			{
				_proxyContainer.AdminWebService = new Microsoft.Office.Project.Server.WebServiceProxy.Admin(Context);
			}
			return _proxyContainer.AdminWebService;
		}
	}

	public Archive ArchiveWebService
	{
		get
		{
			if (_proxyContainer.ArchiveWebService == null)
			{
				_proxyContainer.ArchiveWebService = new Archive(Context);
			}
			return _proxyContainer.ArchiveWebService;
		}
	}

	public Calendar CalendarWebService
	{
		get
		{
			if (_proxyContainer.CalendarWebService == null)
			{
				_proxyContainer.CalendarWebService = new Calendar(Context);
			}
			return _proxyContainer.CalendarWebService;
		}
	}

	public CubeAdmin CubeAdminWebService
	{
		get
		{
			if (_proxyContainer.CubeAdminWebService == null)
			{
				_proxyContainer.CubeAdminWebService = new CubeAdmin(Context);
			}
			return _proxyContainer.CubeAdminWebService;
		}
	}

	public CustomFields CustomFieldsWebService
	{
		get
		{
			if (_proxyContainer.CustomFieldsWebService == null)
			{
				_proxyContainer.CustomFieldsWebService = new CustomFields(Context);
			}
			return _proxyContainer.CustomFieldsWebService;
		}
	}

	public Driver DriverWebService
	{
		get
		{
			if (_proxyContainer.DriverWebService == null)
			{
				_proxyContainer.DriverWebService = new Driver(Context);
			}
			return _proxyContainer.DriverWebService;
		}
	}

	public Engagement EngagementWebService
	{
		get
		{
			if (_proxyContainer.EngagementWebService == null)
			{
				_proxyContainer.EngagementWebService = new Engagement(Context);
			}
			return _proxyContainer.EngagementWebService;
		}
	}

	public Events EventsWebService
	{
		get
		{
			if (_proxyContainer.EventsWebService == null)
			{
				_proxyContainer.EventsWebService = new Events(Context);
			}
			return _proxyContainer.EventsWebService;
		}
	}

	public LookupTable LookupTableWebService
	{
		get
		{
			if (_proxyContainer.LookupTableWebService == null)
			{
				_proxyContainer.LookupTableWebService = new LookupTable(Context);
			}
			return _proxyContainer.LookupTableWebService;
		}
	}

	public Notifications NotificationsWebService
	{
		get
		{
			if (_proxyContainer.NotificationsWebService == null)
			{
				_proxyContainer.NotificationsWebService = new Notifications(Context);
			}
			return _proxyContainer.NotificationsWebService;
		}
	}

	public ObjectLinkProvider ObjectLinkProviderWebService
	{
		get
		{
			if (_proxyContainer.ObjectLinkProviderWebService == null)
			{
				_proxyContainer.ObjectLinkProviderWebService = new ObjectLinkProvider(Context);
			}
			return _proxyContainer.ObjectLinkProviderWebService;
		}
	}

	public PortfolioAnalyses PortfolioAnalysesWebService
	{
		get
		{
			if (_proxyContainer.PortfolioAnalysesWebService == null)
			{
				_proxyContainer.PortfolioAnalysesWebService = new PortfolioAnalyses(Context);
			}
			return _proxyContainer.PortfolioAnalysesWebService;
		}
	}

	internal Microsoft.Office.Project.Server.WebServiceProxy.PWA PWAWebService
	{
		get
		{
			if (_proxyContainer.PWAWebService == null)
			{
				_proxyContainer.PWAWebService = new Microsoft.Office.Project.Server.WebServiceProxy.PWA(Context);
			}
			return _proxyContainer.PWAWebService;
		}
	}

	public QueueSystem QueueSystemWebService
	{
		get
		{
			if (_proxyContainer.QueueSystemWebService == null)
			{
				_proxyContainer.QueueSystemWebService = new QueueSystem(Context);
			}
			return _proxyContainer.QueueSystemWebService;
		}
	}

	public Microsoft.Office.Project.Server.WebServiceProxy.Resource ResourceWebService
	{
		get
		{
			if (_proxyContainer.ResourceWebService == null)
			{
				_proxyContainer.ResourceWebService = new Microsoft.Office.Project.Server.WebServiceProxy.Resource(Context);
			}
			return _proxyContainer.ResourceWebService;
		}
	}

	public Microsoft.Office.Project.Server.WebServiceProxy.ResourcePlan ResourcePlanWebService
	{
		get
		{
			if (_proxyContainer.ResourcePlanWebService == null)
			{
				_proxyContainer.ResourcePlanWebService = new Microsoft.Office.Project.Server.WebServiceProxy.ResourcePlan(Context);
			}
			return _proxyContainer.ResourcePlanWebService;
		}
	}

	public Microsoft.Office.Project.Server.WebServiceProxy.Security SecurityWebService
	{
		get
		{
			if (_proxyContainer.SecurityWebService == null)
			{
				_proxyContainer.SecurityWebService = new Microsoft.Office.Project.Server.WebServiceProxy.Security(Context);
			}
			return _proxyContainer.SecurityWebService;
		}
	}

	public Statusing StatusingWebService
	{
		get
		{
			if (_proxyContainer.StatusingWebService == null)
			{
				_proxyContainer.StatusingWebService = new Statusing(Context);
			}
			return _proxyContainer.StatusingWebService;
		}
	}

	public TimeSheet TimeSheetWebService
	{
		get
		{
			if (_proxyContainer.TimeSheetWebService == null)
			{
				_proxyContainer.TimeSheetWebService = new TimeSheet(Context);
			}
			return _proxyContainer.TimeSheetWebService;
		}
	}

	public View ViewWebService
	{
		get
		{
			if (_proxyContainer.ViewWebService == null)
			{
				_proxyContainer.ViewWebService = new View(Context);
			}
			return _proxyContainer.ViewWebService;
		}
	}

	public Microsoft.Office.Project.Server.WebServiceProxy.Workflow WorkflowWebService
	{
		get
		{
			if (_proxyContainer.WorkflowWebService == null)
			{
				_proxyContainer.WorkflowWebService = new Microsoft.Office.Project.Server.WebServiceProxy.Workflow(Context);
			}
			return _proxyContainer.WorkflowWebService;
		}
	}

	public WssInterop WssInteropWebService
	{
		get
		{
			if (_proxyContainer.WssInteropWebService == null)
			{
				_proxyContainer.WssInteropWebService = new WssInterop(Context);
			}
			return _proxyContainer.WssInteropWebService;
		}
	}

	internal PSI(ContextInfoHeader contextInfoHeader, ImpersonationHeader impersonationHeader)
		: this()
	{
		if (impersonationHeader != null)
		{
			_lazyContext = new Lazy<IPlatformContext>(() => ContextFactory.CreatePlatformContextForImpersonation(contextInfoHeader, impersonationHeader));
		}
		else
		{
			_lazyContext = new Lazy<IPlatformContext>(() => ContextFactory.CreatePlatformContextForCurrentIdentity(contextInfoHeader));
		}
	}

	[Obsolete("This constructor has been deprecated in o15")]
	public PSI(string ctxString)
	{
		PSContextInfo pSContextInfo = PSContextInfo.DeserializeFromString(ctxString);
		ContextInfoHeader contextInfoHeader = new ContextInfoHeader(pSContextInfo.SiteGuid, (SPUrlZone)pSContextInfo.UrlZone, Guid.Empty, Guid.Empty, Guid.Empty, pSContextInfo.TrackingGuid, pSContextInfo.UlsCorrelationUid, pSContextInfo.LanguageCulture, pSContextInfo.LocaleCulture);
		_lazyContext = new Lazy<IPlatformContext>(() => ContextFactory.CreatePlatformContextForCurrentIdentity(contextInfoHeader));
	}

	public void Dispose()
	{
		if (_lazyContext != null && _lazyContext.IsValueCreated)
		{
			_lazyContext.Value.Dispose();
			_lazyContext = null;
		}
	}

	public PSI()
	{
		_proxyContainer = new ProxyContainer();
	}
}
