using System;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.InProc;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class InProc : IDisposable
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class ProxyContainer
	{
		internal Admin Admin;

		internal Archive Archive;

		internal Calendar Calendar;

		internal CubeAdmin CubeAdmin;

		internal CustomFields CustomFields;

		internal Driver Driver;

		internal Engagement Engagement;

		internal Events Events;

		internal LookupTable LookupTable;

		internal Notifications Notifications;

		internal ObjectLinkProvider ObjectLinkProvider;

		internal PortfolioAnalyses PortfolioAnalyses;

		internal PWA PWA;

		internal QueueSystem QueueSystem;

		internal Resource Resource;

		internal ResourcePlan ResourcePlan;

		internal Security Security;

		internal Statusing Statusing;

		internal TimeSheet TimeSheet;

		internal UserData UserData;

		internal View View;

		internal Workflow Workflow;

		internal WssInterop WssInterop;
	}

	private ProxyContainer _proxyContainer;

	private string _siteUrl;

	private IIdentity _explicitIdentity;

	public Admin Admin
	{
		get
		{
			if (_proxyContainer.Admin == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Admin = new Admin(_siteUrl);
				}
				else
				{
					_proxyContainer.Admin = new Admin(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Admin;
		}
	}

	public Archive Archive
	{
		get
		{
			if (_proxyContainer.Archive == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Archive = new Archive(_siteUrl);
				}
				else
				{
					_proxyContainer.Archive = new Archive(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Archive;
		}
	}

	public Calendar Calendar
	{
		get
		{
			if (_proxyContainer.Calendar == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Calendar = new Calendar(_siteUrl);
				}
				else
				{
					_proxyContainer.Calendar = new Calendar(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Calendar;
		}
	}

	public CubeAdmin CubeAdmin
	{
		get
		{
			if (_proxyContainer.CubeAdmin == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.CubeAdmin = new CubeAdmin(_siteUrl);
				}
				else
				{
					_proxyContainer.CubeAdmin = new CubeAdmin(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.CubeAdmin;
		}
	}

	public CustomFields CustomFields
	{
		get
		{
			if (_proxyContainer.CustomFields == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.CustomFields = new CustomFields(_siteUrl);
				}
				else
				{
					_proxyContainer.CustomFields = new CustomFields(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.CustomFields;
		}
	}

	public Driver Driver
	{
		get
		{
			if (_proxyContainer.Driver == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Driver = new Driver(_siteUrl);
				}
				else
				{
					_proxyContainer.Driver = new Driver(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Driver;
		}
	}

	public Engagement Engagement
	{
		get
		{
			if (_proxyContainer.Engagement == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Engagement = new Engagement(_siteUrl);
				}
				else
				{
					_proxyContainer.Engagement = new Engagement(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Engagement;
		}
	}

	public Events Events
	{
		get
		{
			if (_proxyContainer.Events == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Events = new Events(_siteUrl);
				}
				else
				{
					_proxyContainer.Events = new Events(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Events;
		}
	}

	public LookupTable LookupTable
	{
		get
		{
			if (_proxyContainer.LookupTable == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.LookupTable = new LookupTable(_siteUrl);
				}
				else
				{
					_proxyContainer.LookupTable = new LookupTable(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.LookupTable;
		}
	}

	public Notifications Notifications
	{
		get
		{
			if (_proxyContainer.Notifications == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Notifications = new Notifications(_siteUrl);
				}
				else
				{
					_proxyContainer.Notifications = new Notifications(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Notifications;
		}
	}

	public ObjectLinkProvider ObjectLinkProvider
	{
		get
		{
			if (_proxyContainer.ObjectLinkProvider == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.ObjectLinkProvider = new ObjectLinkProvider(_siteUrl);
				}
				else
				{
					_proxyContainer.ObjectLinkProvider = new ObjectLinkProvider(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.ObjectLinkProvider;
		}
	}

	public PortfolioAnalyses PortfolioAnalyses
	{
		get
		{
			if (_proxyContainer.PortfolioAnalyses == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.PortfolioAnalyses = new PortfolioAnalyses(_siteUrl);
				}
				else
				{
					_proxyContainer.PortfolioAnalyses = new PortfolioAnalyses(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.PortfolioAnalyses;
		}
	}

	internal PWA PWA
	{
		get
		{
			if (_proxyContainer.PWA == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.PWA = new PWA(_siteUrl);
				}
				else
				{
					_proxyContainer.PWA = new PWA(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.PWA;
		}
	}

	public QueueSystem QueueSystem
	{
		get
		{
			if (_proxyContainer.QueueSystem == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.QueueSystem = new QueueSystem(_siteUrl);
				}
				else
				{
					_proxyContainer.QueueSystem = new QueueSystem(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.QueueSystem;
		}
	}

	public Resource Resource
	{
		get
		{
			if (_proxyContainer.Resource == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Resource = new Resource(_siteUrl);
				}
				else
				{
					_proxyContainer.Resource = new Resource(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Resource;
		}
	}

	public ResourcePlan ResourcePlan
	{
		get
		{
			if (_proxyContainer.ResourcePlan == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.ResourcePlan = new ResourcePlan(_siteUrl);
				}
				else
				{
					_proxyContainer.ResourcePlan = new ResourcePlan(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.ResourcePlan;
		}
	}

	public Security Security
	{
		get
		{
			if (_proxyContainer.Security == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Security = new Security(_siteUrl);
				}
				else
				{
					_proxyContainer.Security = new Security(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Security;
		}
	}

	public Statusing Statusing
	{
		get
		{
			if (_proxyContainer.Statusing == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Statusing = new Statusing(_siteUrl);
				}
				else
				{
					_proxyContainer.Statusing = new Statusing(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Statusing;
		}
	}

	public TimeSheet TimeSheet
	{
		get
		{
			if (_proxyContainer.TimeSheet == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.TimeSheet = new TimeSheet(_siteUrl);
				}
				else
				{
					_proxyContainer.TimeSheet = new TimeSheet(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.TimeSheet;
		}
	}

	internal UserData UserData
	{
		get
		{
			if (_proxyContainer.UserData == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.UserData = new UserData(_siteUrl);
				}
				else
				{
					_proxyContainer.UserData = new UserData(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.UserData;
		}
	}

	public View View
	{
		get
		{
			if (_proxyContainer.View == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.View = new View(_siteUrl);
				}
				else
				{
					_proxyContainer.View = new View(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.View;
		}
	}

	public Workflow Workflow
	{
		get
		{
			if (_proxyContainer.Workflow == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.Workflow = new Workflow(_siteUrl);
				}
				else
				{
					_proxyContainer.Workflow = new Workflow(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.Workflow;
		}
	}

	public WssInterop WssInterop
	{
		get
		{
			if (_proxyContainer.WssInterop == null)
			{
				if (_explicitIdentity == null)
				{
					_proxyContainer.WssInterop = new WssInterop(_siteUrl);
				}
				else
				{
					_proxyContainer.WssInterop = new WssInterop(_siteUrl, _explicitIdentity);
				}
			}
			return _proxyContainer.WssInterop;
		}
	}

	public InProc(string siteUrl)
	{
		_siteUrl = siteUrl;
		_proxyContainer = new ProxyContainer();
	}

	public InProc(string siteUrl, IIdentity explicitIdentity)
	{
		_siteUrl = siteUrl;
		_explicitIdentity = explicitIdentity;
		_proxyContainer = new ProxyContainer();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_proxyContainer.Admin != null)
		{
			((IDisposable)_proxyContainer.Admin).Dispose();
			_proxyContainer.Admin = null;
		}
		if (_proxyContainer.Archive != null)
		{
			((IDisposable)_proxyContainer.Archive).Dispose();
			_proxyContainer.Archive = null;
		}
		if (_proxyContainer.Calendar != null)
		{
			((IDisposable)_proxyContainer.Calendar).Dispose();
			_proxyContainer.Calendar = null;
		}
		if (_proxyContainer.CubeAdmin != null)
		{
			((IDisposable)_proxyContainer.CubeAdmin).Dispose();
			_proxyContainer.CubeAdmin = null;
		}
		if (_proxyContainer.CustomFields != null)
		{
			((IDisposable)_proxyContainer.CustomFields).Dispose();
			_proxyContainer.CustomFields = null;
		}
		if (_proxyContainer.Driver != null)
		{
			((IDisposable)_proxyContainer.Driver).Dispose();
			_proxyContainer.Driver = null;
		}
		if (_proxyContainer.Engagement != null)
		{
			((IDisposable)_proxyContainer.Engagement).Dispose();
			_proxyContainer.Engagement = null;
		}
		if (_proxyContainer.Events != null)
		{
			((IDisposable)_proxyContainer.Events).Dispose();
			_proxyContainer.Events = null;
		}
		if (_proxyContainer.LookupTable != null)
		{
			((IDisposable)_proxyContainer.LookupTable).Dispose();
			_proxyContainer.LookupTable = null;
		}
		if (_proxyContainer.Notifications != null)
		{
			((IDisposable)_proxyContainer.Notifications).Dispose();
			_proxyContainer.Notifications = null;
		}
		if (_proxyContainer.ObjectLinkProvider != null)
		{
			((IDisposable)_proxyContainer.ObjectLinkProvider).Dispose();
			_proxyContainer.ObjectLinkProvider = null;
		}
		if (_proxyContainer.PortfolioAnalyses != null)
		{
			((IDisposable)_proxyContainer.PortfolioAnalyses).Dispose();
			_proxyContainer.PortfolioAnalyses = null;
		}
		if (_proxyContainer.PWA != null)
		{
			((IDisposable)_proxyContainer.PWA).Dispose();
			_proxyContainer.PWA = null;
		}
		if (_proxyContainer.QueueSystem != null)
		{
			((IDisposable)_proxyContainer.QueueSystem).Dispose();
			_proxyContainer.QueueSystem = null;
		}
		if (_proxyContainer.Resource != null)
		{
			((IDisposable)_proxyContainer.Resource).Dispose();
			_proxyContainer.Resource = null;
		}
		if (_proxyContainer.ResourcePlan != null)
		{
			((IDisposable)_proxyContainer.ResourcePlan).Dispose();
			_proxyContainer.ResourcePlan = null;
		}
		if (_proxyContainer.Security != null)
		{
			((IDisposable)_proxyContainer.Security).Dispose();
			_proxyContainer.Security = null;
		}
		if (_proxyContainer.Statusing != null)
		{
			((IDisposable)_proxyContainer.Statusing).Dispose();
			_proxyContainer.Statusing = null;
		}
		if (_proxyContainer.TimeSheet != null)
		{
			((IDisposable)_proxyContainer.TimeSheet).Dispose();
			_proxyContainer.TimeSheet = null;
		}
		if (_proxyContainer.UserData != null)
		{
			((IDisposable)_proxyContainer.UserData).Dispose();
			_proxyContainer.UserData = null;
		}
		if (_proxyContainer.View != null)
		{
			((IDisposable)_proxyContainer.View).Dispose();
			_proxyContainer.View = null;
		}
		if (_proxyContainer.Workflow != null)
		{
			((IDisposable)_proxyContainer.Workflow).Dispose();
			_proxyContainer.Workflow = null;
		}
		if (_proxyContainer.WssInterop != null)
		{
			((IDisposable)_proxyContainer.WssInterop).Dispose();
			_proxyContainer.WssInterop = null;
		}
	}
}
