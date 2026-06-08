using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("543DD7B9-6E48-438d-86D8-000000000000")]
public sealed class FormsService : SPService, IBackupRestoreConfiguration, IBackupRestore
{
	internal enum KnownListName
	{
		FormTemplateLibrary,
		ConvertedFiles
	}

	public const string ServiceId = "543DD7B9-6E48-438d-86D8-000000000000";

	public const string ServiceName = "";

	private const int DefaultDataConnectionTimeoutValue = 10000;

	private const int MaxDataConnectionTimeoutValue = 20000;

	private const int DefaultMemoryCacheSize = 250;

	private const int DefaultMaxDataConnectionResponseSize = 1500;

	internal const int SessionStateSizeLoggingThreshold = 4096;

	internal const int PostbacksPerSessionLoggingThreshold = 75;

	internal const int ActionsPerPostbackLoggingThreshold = 200;

	internal const int DefaultActiveSessionsTimeout = 1440;

	internal const int DefaultMaxDataConnectionRoundTrip = 20000;

	internal const int DefaultMaxFormLoadTime = 40000;

	private const string FormsServiceProxyEnableProperty = "FormsServiceProxyEnable";

	private const string FormsServiceProxyEnableForIWProperty = "FormsServiceProxyForIWEnable";

	private const string FormsServiceProxyDelegateManagementProperty = "FormsServiceProxyDelegateManegment";

	private const string FormsServiceAllowXmlEventPropagation = "AllowEventPropagation";

	private const string FormsServiceCalculationTimeoutMs = "CalculationTimeoutMs";

	private const string IgnoreExpirationFailureProperty = "IgnoreExpirationFailure";

	private const int DefaultMaxViewStateSize = 40960;

	private FormTemplateCollection _formTemplates;

	[Persisted]
	private int _defaultDataConnectionTimeout;

	[Persisted]
	private int _memoryCacheSize = 250;

	[Persisted]
	private int _maxDataConnectionTimeout;

	[Persisted]
	private int _maxDataConnectionResponseSize;

	[Persisted]
	private bool _dataRequireSsl;

	[Persisted]
	private bool _dataAllowEmbeddedSql;

	[Persisted]
	private bool _dataAllowUdcAuth;

	[Persisted]
	private bool _dataAllowIWCrossDomain;

	[Persisted]
	private bool _blockUserSolutionActivation;

	[Persisted]
	private bool _blockUserSolutionRendering;

	[Persisted]
	private bool _disableServer;

	[Persisted]
	private int _sessionStateSize;

	[Persisted]
	private int _postbacksPerSessionThreshold;

	[Persisted]
	private int _actionsPerPostback;

	[Persisted]
	private int _activeSessionsTimeout;

	[Persisted]
	private bool _allowViewState;

	[Persisted]
	private int _maxViewStateSize;

	[Persisted]
	private bool _showProgressRolesManager;

	[Persisted]
	private bool _ignoreRevocationFailure;

	[Persisted]
	private List<string> _disabledCertificates = new List<string>();

	[Persisted]
	private string _enabledRevocationUnknownCertificate;

	[Persisted]
	private int _cachedBrowserStreams;

	[Persisted]
	private long _maxDataConnectionRoundTrip;

	[Persisted]
	private long _maxDataFormLoadTime;

	private Dictionary<string, string> _digitalSignatureActiveXVersions;

	private DataConnectionFileCollection _connectoids;

	private ExemptUserAgentCollection _exemptUserAgents;

	public override string TypeName => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMFormsServiceName);

	public override string Description => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMFormsServiceDescription);

	public override bool Hidden => true;

	internal static bool HasTimeBombDetonated => Licensing.HasExpired;

	internal static InfoPathResourceManager.Ids TimeBombDetonationMessage => InfoPathResourceManager.Ids.TimeBombDetonationMessage;

	public FormTemplateCollection FormTemplates
	{
		get
		{
			FormTemplateCollection formTemplateCollection = _formTemplates;
			if (formTemplateCollection == null)
			{
				formTemplateCollection = (_formTemplates = new FormTemplateCollection(((SPPersistedObject)this).Farm));
			}
			return formTemplateCollection;
		}
	}

	public int DefaultDataConnectionTimeout
	{
		get
		{
			return _defaultDataConnectionTimeout;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetDefaultDataConnectionTimeout);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value > _maxDataConnectionTimeout || value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			_defaultDataConnectionTimeout = value;
		}
	}

	public int MemoryCacheSize
	{
		get
		{
			return _memoryCacheSize;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetMemoryCacheSize);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw OMExceptionManager.CreateOMArgumentException("MemoryCacheSize");
			}
			_memoryCacheSize = value;
		}
	}

	public int MaxDataConnectionTimeout
	{
		get
		{
			return _maxDataConnectionTimeout;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetMaxDataConnectionTimeout);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < _defaultDataConnectionTimeout || value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			_maxDataConnectionTimeout = value;
		}
	}

	public int MaxDataConnectionResponseSize
	{
		get
		{
			return _maxDataConnectionResponseSize;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetMaxDataConnectionResponseSize);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionResponseSizeValue));
			}
			_maxDataConnectionResponseSize = value;
		}
	}

	public long MaxDataConnectionRoundTrip
	{
		get
		{
			return _maxDataConnectionRoundTrip;
		}
		set
		{
			_maxDataConnectionRoundTrip = value;
		}
	}

	public long MaxFormLoadTime
	{
		get
		{
			return _maxDataFormLoadTime;
		}
		set
		{
			_maxDataFormLoadTime = value;
		}
	}

	public bool RequireSslForDataConnections
	{
		get
		{
			return _dataRequireSsl;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetRequireSslForDataConnections);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_dataRequireSsl = value;
		}
	}

	public bool AllowEmbeddedSqlForDataConnections
	{
		get
		{
			return _dataAllowEmbeddedSql;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetAllowEmbeddedSqlForDataConnections);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_dataAllowEmbeddedSql = value;
		}
	}

	public bool AllowUdcAuthenticationForDataConnections
	{
		get
		{
			return _dataAllowUdcAuth;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetAllowUdcAuthenticationForDataConnections);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_dataAllowUdcAuth = value;
		}
	}

	public bool AllowUserFormCrossDomainDataConnections
	{
		get
		{
			return _dataAllowIWCrossDomain;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetAllowUserFormCrossDomainDataConnections);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_dataAllowIWCrossDomain = value;
		}
	}

	public bool AllowUserFormBrowserEnabling
	{
		get
		{
			return !_blockUserSolutionActivation;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetAllowUserFormBrowserEnabling);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (!_blockUserSolutionActivation && !value)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSIWDISABLEFORMDEPLOYMENT);
			}
			_blockUserSolutionActivation = !value;
		}
	}

	internal FormsServiceHelper.PreferredBrowser CachedBrowserStreams
	{
		get
		{
			return (FormsServiceHelper.PreferredBrowser)_cachedBrowserStreams;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			ULS.SendTraceTag(1832005739u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Report Admin OM: method=CachedBrowserStreams");
			_cachedBrowserStreams = (int)value;
		}
	}

	[Obsolete("Use MaxSizeOfUserFormState")]
	public int MaxSizeOfFormSessionState
	{
		get
		{
			return MaxSizeOfUserFormState;
		}
		set
		{
			MaxSizeOfUserFormState = value;
		}
	}

	public int MaxSizeOfUserFormState
	{
		get
		{
			return _sessionStateSize;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidMaxSizeOfUserFormStateValue));
			}
			_sessionStateSize = value;
			InfoPathSqm.SetValue(SQMDP.DATAID_IPFSMAXSIZEOFFORMSESSIONSTATECONFIGUREDTHRESHOLD, (uint)value);
		}
	}

	public int MaxPostbacksPerSession
	{
		get
		{
			return _postbacksPerSessionThreshold;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			InfoPathSqm.SetValue(SQMDP.DATAID_IPFSMAXNUMBEROFPOSTBACKSPERFORMSESSIONSTATECONFIGUREDTHRESHOLD, (uint)value);
			_postbacksPerSessionThreshold = value;
		}
	}

	public int MaxUserActionsPerPostback
	{
		get
		{
			return _actionsPerPostback;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			_actionsPerPostback = value;
			InfoPathSqm.SetValue(SQMDP.DATAID_IPFSMAXNUMBEROFUSERACTIONSPERPOSTBACKCONFIGUREDTHRESHOLD, (uint)value);
		}
	}

	public int ActiveSessionsTimeout
	{
		get
		{
			return _activeSessionsTimeout;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			_activeSessionsTimeout = value;
			InfoPathSqm.SetValue(SQMDP.DATAID_IPFSACTIVESESSIONCONFIGUREDTIMEOUT, (uint)value);
		}
	}

	internal bool Enabled
	{
		get
		{
			return !_disableServer;
		}
		set
		{
			_disableServer = !value;
		}
	}

	internal bool ShowProgressRolesManager
	{
		get
		{
			return _showProgressRolesManager;
		}
		set
		{
			_showProgressRolesManager = value;
		}
	}

	public bool AllowUserFormBrowserRendering
	{
		get
		{
			return !_blockUserSolutionRendering;
		}
		set
		{
			AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceSetAllowUserFormBrowserRendering);
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (!_blockUserSolutionRendering && !value)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSIWDISABLEFORMRENDERING);
			}
			_blockUserSolutionRendering = !value;
		}
	}

	public bool AllowViewState
	{
		get
		{
			return _allowViewState;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_allowViewState = value;
		}
	}

	public int ViewStateThreshold
	{
		get
		{
			if (_maxViewStateSize <= 0)
			{
				return 40960;
			}
			return _maxViewStateSize;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (value < 0)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidDataConnectionTimeoutValue));
			}
			_maxViewStateSize = value;
		}
	}

	public DataConnectionFileCollection DataConnectionFiles
	{
		get
		{
			if (_connectoids == null)
			{
				_connectoids = new DataConnectionFileCollection(((SPPersistedObject)this).Farm);
			}
			return _connectoids;
		}
	}

	public ExemptUserAgentCollection ExemptUserAgents
	{
		get
		{
			if (_exemptUserAgents == null)
			{
				_exemptUserAgents = new ExemptUserAgentCollection(((SPPersistedObject)this).Farm);
			}
			return _exemptUserAgents;
		}
	}

	internal bool IgnoreRevocationFailure
	{
		get
		{
			return _ignoreRevocationFailure;
		}
		set
		{
			if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			_ignoreRevocationFailure = value;
		}
	}

	internal bool AllowXmlEventPropagation
	{
		get
		{
			object obj = ((SPPersistedObject)this).Properties["AllowEventPropagation"];
			bool result = true;
			if (obj != null)
			{
				result = (bool)obj;
			}
			return result;
		}
		set
		{
			((SPPersistedObject)this).Properties["AllowEventPropagation"] = value;
		}
	}

	internal int CalculationTimeoutMs
	{
		get
		{
			object obj = ((SPPersistedObject)this).Properties["CalculationTimeoutMs"];
			int result = 60000;
			if (obj != null)
			{
				result = (int)obj;
			}
			return result;
		}
		set
		{
			((SPPersistedObject)this).Properties["CalculationTimeoutMs"] = value;
		}
	}

	internal bool IgnoreExpirationFailure
	{
		get
		{
			object obj = ((SPPersistedObject)this).Properties["IgnoreExpirationFailure"];
			bool result = false;
			if (obj != null)
			{
				result = (bool)obj;
			}
			return result;
		}
		set
		{
			((SPPersistedObject)this).Properties["IgnoreExpirationFailure"] = value;
		}
	}

	internal Dictionary<string, string> DigitalSignatureActiveXVersions
	{
		get
		{
			if (_digitalSignatureActiveXVersions == null)
			{
				_digitalSignatureActiveXVersions = GetDSigAXCabVersion();
			}
			return _digitalSignatureActiveXVersions;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormsServiceName);
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public FormsService()
	{
		FormServer.InitializeStaticObjects(initalizeUls: true);
		_defaultDataConnectionTimeout = 10000;
		_maxDataConnectionTimeout = 20000;
		_maxDataConnectionResponseSize = 1500;
		_dataRequireSsl = true;
		_sessionStateSize = 4194304;
		_postbacksPerSessionThreshold = 75;
		_actionsPerPostback = 200;
		_activeSessionsTimeout = 1440;
		_showProgressRolesManager = true;
		_maxDataConnectionRoundTrip = 20000L;
		_maxDataFormLoadTime = 40000L;
	}

	public override void Provision()
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceProvision);
		ULS.SendTraceTag(1832005733u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Provisioning FormsService ID={0}, SPPersistedObjectVersion={1}", ((SPPersistedObject)this).Id.ToString(), ((SPPersistedObject)this).Version);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		ULS.ShipAssertTag(1832005734u, ULSCat.msoulscat_formservices_deployment, (SPPersistedObject)(object)TryGetLocal() != (SPPersistedObject)null);
	}

	public override void Unprovision()
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceUnprovision);
		ULS.SendTraceTag(1832005735u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Unprovisioning FormsService ID={0}, SPPersistedObjectVersion={1}", ((SPPersistedObject)this).Id.ToString(), ((SPPersistedObject)this).Version);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
	}

	public sealed override void Update()
	{
		//IL_0096: Expected O, but got Unknown
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceUpdate);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832005736u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Updating FormsService ID={0}, SPPersistedObjectVersion={1}", ((SPPersistedObject)this).Id.ToString(), ((SPPersistedObject)this).Version);
			}
			((SPPersistedObject)this).Validate();
			((SPPersistedObject)this).Update();
			HealthAnalyzerRegistration.RegisterHealthRules();
			RequestUsageProvider.Register();
		}
		catch (SPConcurrencyException ex)
		{
			SPConcurrencyException ex2 = ex;
			ULS.ShipAssertTag(1832005737u, ULSCat.msoulscat_formservices_deployment, false, "Concurency exception happened during update of FormsService. ID={0}, SPPersistedObjectVersion={1}, Message={2}", ((SPPersistedObject)this).Id.ToString(), ((SPPersistedObject)this).Version, ((object)ex2).ToString());
			throw;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832005738u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Done updating FormTemplateCollection ID={0}, SPPersistedObjectVersion={1}", ((SPPersistedObject)this).Id.ToString(), ((SPPersistedObject)this).Version);
		}
	}

	protected override void OnPreCreate()
	{
		((SPPersistedObject)this).OnPreCreate();
		ULS.SendTraceTag(4489433u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsService: OnPreCreate() Setting flags");
		AllowUserFormCrossDomainDataConnections = true;
		AllowUdcAuthenticationForDataConnections = false;
		if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("TenantXP_IsCNHosted"))
		{
			ULS.SendTraceTag(4489434u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsService: OnPreCreate() Setting extra flags for Gallatin");
			AllowUserFormBrowserRendering = false;
			AllowUserFormBrowserEnabling = false;
		}
	}

	public FormsService(string serviceName, SPFarm farm)
		: base(serviceName, farm)
	{
		_defaultDataConnectionTimeout = 10000;
		_maxDataConnectionTimeout = 20000;
		_maxDataConnectionResponseSize = 1500;
		_dataRequireSsl = true;
		_sessionStateSize = 4194304;
		_postbacksPerSessionThreshold = 75;
		_actionsPerPostback = 200;
		_activeSessionsTimeout = 1440;
		_maxDataConnectionRoundTrip = 20000L;
		_maxDataFormLoadTime = 40000L;
		ExemptUserAgents.PopulateDefaultValues();
		((SPService)this).AutoProvision = true;
	}

	internal bool IsUserFormBrowserEnablingAllowed(SPServiceContext serviceContext, SPSiteSubscription siteSubscription)
	{
		if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS)) || SiteSubscriptionUtils.HasFormServerConfigDelegated(siteSubscription))
		{
			if (AllowUserFormBrowserEnabling)
			{
				return SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", serviceContext);
			}
			return false;
		}
		return AllowUserFormBrowserEnabling;
	}

	internal bool IsUserFormBrowserRenderingAllowed(SPServiceContext serviceContext, SPSiteSubscription siteSubscription)
	{
		if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS)) || SiteSubscriptionUtils.HasFormServerConfigDelegated(siteSubscription))
		{
			if (AllowUserFormBrowserRendering)
			{
				return SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", serviceContext);
			}
			return false;
		}
		return AllowUserFormBrowserRendering;
	}

	internal void AllowWebServiceProxy(string webApplicationUrl, bool enable)
	{
		Uri webApplicationUri = CreateUriForWebAppString(webApplicationUrl);
		AllowWebServiceProxy(webApplicationUri, enable);
	}

	public void AllowWebServiceProxy(Uri webApplicationUri, bool enable)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceAllowWebServiceProxy);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		SPWebApplication webAppWithUrl = GetWebAppWithUrl(webApplicationUri);
		AllowWebServiceProxy(webAppWithUrl, enable);
	}

	internal static void AllowWebServiceProxy(SPWebApplication webApp, bool enable)
	{
		if (!((SPPersistedObject)webApp).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (enable)
		{
			((SPPersistedObject)webApp).Properties["FormsServiceProxyEnable"] = enable;
		}
		else
		{
			((SPPersistedObject)webApp).Properties.Remove("FormsServiceProxyEnable");
		}
		((SPPersistedObject)webApp).Update();
	}

	public void SetCertificateDisabled(string thumbprint, bool value)
	{
		if (string.IsNullOrEmpty(thumbprint))
		{
			throw new ArgumentException("ThumbPrint");
		}
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		string text = thumbprint.ToUpperInvariant();
		bool disabledCertificateById = GetDisabledCertificateById(text);
		if (value)
		{
			if (!disabledCertificateById)
			{
				_disabledCertificates.Add(text);
			}
		}
		else if (disabledCertificateById)
		{
			_enabledRevocationUnknownCertificate = thumbprint;
			_disabledCertificates.Remove(text);
		}
	}

	public string GetCertificate(bool disabled)
	{
		if (disabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string disabledCertificate in _disabledCertificates)
			{
				stringBuilder.AppendFormat("{0},", disabledCertificate);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}
		return _enabledRevocationUnknownCertificate;
	}

	public bool GetDisabledCertificateById(string keyCert)
	{
		bool result = false;
		if (_disabledCertificates.Contains(keyCert))
		{
			result = true;
		}
		return result;
	}

	private Dictionary<string, string> GetDSigAXCabVersion()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string format = "{0},{1},{2},{3}";
		string value = 16.ToString(CultureInfo.InvariantCulture) + ",0,0,0";
		FileVersionInfo versionFromDsigAXCab = GetVersionFromDsigAXCab("dsigctrl.cab", "dsigctrl.dll", isResource: false);
		if (versionFromDsigAXCab != null)
		{
			string value2 = string.Format(CultureInfo.InvariantCulture, format, versionFromDsigAXCab.FileMajorPart, versionFromDsigAXCab.FileMinorPart, versionFromDsigAXCab.FileBuildPart, versionFromDsigAXCab.FilePrivatePart);
			dictionary.Add("dsigctrl.dll", value2);
		}
		else
		{
			dictionary.Add("dsigctrl.dll", value);
		}
		FileVersionInfo versionFromDsigAXCab2 = GetVersionFromDsigAXCab("dsigres.cab", "dsigres.dll", isResource: true);
		if (versionFromDsigAXCab2 != null)
		{
			string value3 = string.Format(CultureInfo.InvariantCulture, format, versionFromDsigAXCab2.FileMajorPart, versionFromDsigAXCab2.FileMinorPart, versionFromDsigAXCab2.FileBuildPart, versionFromDsigAXCab2.FilePrivatePart);
			dictionary.Add("dsigres.dll", value3);
		}
		else
		{
			dictionary.Add("dsigres.dll", value);
		}
		return dictionary;
	}

	private FileVersionInfo GetVersionFromDsigAXCab(string strCabName, string strDllName, bool isResource)
	{
		FileVersionInfo verInfo = null;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\IPFS.x86", 15);
			string text;
			if (isResource)
			{
				string path = Path.Combine(versionedGenericSetupPath, CultureInfo.CurrentCulture.LCID.ToString());
				text = Path.Combine(path, strCabName);
				if (!File.Exists(text))
				{
					text = Path.Combine(versionedGenericSetupPath, strCabName);
				}
			}
			else
			{
				text = Path.Combine(versionedGenericSetupPath, strCabName);
			}
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				ICabinetExtractStreamContext streamContext = new CabinetFileStreamContext(text, temporaryFolder.Location, null);
				cabinetExtractor.Extract(streamContext, chain: false, null);
			}
			string fileName = Path.Combine(temporaryFolder.Location, strDllName);
			verInfo = FileVersionInfo.GetVersionInfo(fileName);
		});
		return verInfo;
	}

	internal static bool IsFormsServiceProxyEnabled(SPWebApplication webApp)
	{
		object obj = ((SPPersistedObject)webApp).Properties["FormsServiceProxyEnable"];
		if (obj != null)
		{
			return (bool)obj;
		}
		return false;
	}

	internal void AllowUserFormWebServiceProxy(string webApplicationUrl, bool enable)
	{
		Uri webApplicationUri = CreateUriForWebAppString(webApplicationUrl);
		AllowUserFormWebServiceProxy(webApplicationUri, enable);
	}

	public void AllowUserFormWebServiceProxy(Uri webApplicationUri, bool enable)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormsServiceAllowUserFormWebServiceProxy);
		SPWebApplication webAppWithUrl = GetWebAppWithUrl(webApplicationUri);
		AllowUserFormWebServiceProxy(webAppWithUrl, enable);
	}

	internal static void AllowUserFormWebServiceProxy(SPWebApplication webApp, bool enable)
	{
		if (!((SPPersistedObject)webApp).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (enable)
		{
			if (!IsFormsServiceProxyEnabled(webApp))
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AllowForUserFormsCannotBeSet));
			}
			((SPPersistedObject)webApp).Properties["FormsServiceProxyForIWEnable"] = enable;
		}
		else
		{
			((SPPersistedObject)webApp).Properties.Remove("FormsServiceProxyForIWEnable");
		}
		((SPPersistedObject)webApp).Update();
	}

	internal static bool IsFormsServiceProxyForIWEnabled(SPWebApplication webApp)
	{
		object obj = ((SPPersistedObject)webApp).Properties["FormsServiceProxyForIWEnable"];
		if (obj != null)
		{
			return (bool)obj;
		}
		return false;
	}

	internal static bool IsFormsServiceProxyForIWEnabled(SPWebApplication webApp, SPServiceContext serviceContext, SPSiteSubscription siteSubscription)
	{
		if (SiteSubscriptionUtils.HasWebProxyConfigDelegated(siteSubscription))
		{
			return SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowWebService_Proxy", serviceContext);
		}
		return IsFormsServiceProxyForIWEnabled(webApp);
	}

	internal static void DelegateWebProxyManagement(SPWebApplication webApp, bool enable)
	{
		if (!((SPPersistedObject)webApp).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (enable)
		{
			((SPPersistedObject)webApp).Properties["FormsServiceProxyDelegateManegment"] = enable;
		}
		else
		{
			((SPPersistedObject)webApp).Properties.Remove("FormsServiceProxyDelegateManegment");
		}
		((SPPersistedObject)webApp).Update();
	}

	internal static bool IsFormsServiceProxyManagementDelegated(SPWebApplication webApp)
	{
		object obj = ((SPPersistedObject)webApp).Properties["FormsServiceProxyDelegateManegment"];
		if (obj != null)
		{
			return (bool)obj;
		}
		return false;
	}

	public ConverterMessageCollection BrowserEnableUserFormTemplate(SPFile solutionFile)
	{
		if (solutionFile == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorLocationInvalid);
		}
		if (!solutionFile.Exists || solutionFile.ParentFolder == null || solutionFile.ParentFolder.ParentWeb == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorLocationInvalid);
		}
		NonAdminSolution.Activate(ConversionContext.NonAdminConversionContext(), this, solutionFile.ParentFolder.ParentWeb.Site, solutionFile, NonAdminSolution.ActivationFlags.Normal, out var conversionLog);
		return new ConverterMessageCollection(conversionLog, filterForDesignChecker: false);
	}

	public bool IsUserFormTemplateBrowserEnabled(SPFile file)
	{
		if (file == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("file");
		}
		if (file.ParentFolder == null || file.ParentFolder.ParentWeb == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("file");
		}
		return NonAdminSolution.IsActivated(file.ParentFolder.ParentWeb.Site, file);
	}

	private static Uri CreateUriForWebAppString(string webApplicationUrl)
	{
		Uri uri = null;
		try
		{
			return new Uri(webApplicationUrl);
		}
		catch (UriFormatException)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServiceProxyWebAppNotFound);
		}
	}

	private static SPWebApplication GetWebAppWithUrl(Uri webApplicationUri)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			SPVirtualServer val2 = val.OpenVirtualServer(webApplicationUri);
			if (val2 != null)
			{
				SPWebApplication webApplication = val2.WebApplication;
				if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
				{
					return webApplication;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServiceProxyWebAppNotFound);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServiceProxyWebAppNotFound);
	}

	internal static FormsService TryGetLocal()
	{
		return TryGetService(SPFarm.Local);
	}

	internal static FormsService TryGetService(SPFarm farm)
	{
		FormsService result = null;
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null)
		{
			result = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<FormsService>("");
		}
		return result;
	}

	internal static FormsService GetLocal()
	{
		return GetService(SPFarm.Local);
	}

	internal static FormsService GetService(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = TryGetService(farm);
		if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormServerNotEnabled);
		}
		return formsService;
	}

	internal static SPList GetWellKnownList(SPSite site, KnownListName listName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		string value = ((listName == KnownListName.ConvertedFiles) ? "IWConvertedForms" : "FormServerTemplates");
		SPWeb rootWeb = site.RootWeb;
		SPList result = null;
		foreach (SPList item in (SPBaseCollection)rootWeb.Lists)
		{
			SPList val = item;
			if (val.RootFolder.Url.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	internal void CopyPersistedPropertiesForO14Upgrade(FormsService sourceService, SPLog log)
	{
		if (log != null)
		{
			log.Info("Now copying over SPPersisted Properties.");
		}
		_defaultDataConnectionTimeout = sourceService._defaultDataConnectionTimeout;
		_maxDataConnectionTimeout = sourceService._maxDataConnectionTimeout;
		_maxDataConnectionResponseSize = sourceService._maxDataConnectionResponseSize;
		_dataRequireSsl = sourceService._dataRequireSsl;
		_dataAllowEmbeddedSql = sourceService._dataAllowEmbeddedSql;
		_dataAllowUdcAuth = sourceService._dataAllowUdcAuth;
		_dataAllowIWCrossDomain = sourceService._dataAllowIWCrossDomain;
		_blockUserSolutionActivation = sourceService._blockUserSolutionActivation;
		_blockUserSolutionRendering = sourceService._blockUserSolutionRendering;
		_disableServer = sourceService._disableServer;
		_sessionStateSize = sourceService._sessionStateSize;
		_postbacksPerSessionThreshold = sourceService._postbacksPerSessionThreshold;
		_actionsPerPostback = sourceService._actionsPerPostback;
		_activeSessionsTimeout = sourceService._activeSessionsTimeout;
		_allowViewState = sourceService._allowViewState;
		_maxViewStateSize = sourceService._maxViewStateSize;
		_showProgressRolesManager = true;
		foreach (string key in ((SPPersistedObject)sourceService).Properties.Keys)
		{
			if (log != null)
			{
				log.Info("Copying property bag prop {0} with value: {1}", new object[2]
				{
					key,
					((SPPersistedObject)sourceService).Properties[key].ToString()
				});
			}
			((SPPersistedObject)this).Properties[key] = ((SPPersistedObject)sourceService).Properties[key];
		}
		((SPPersistedObject)this).Update();
	}

	internal void SerializeForPTCWrapper(EnhancedBinaryWriter writer)
	{
		writer.Write(DefaultDataConnectionTimeout);
		writer.Write(MaxDataConnectionTimeout);
		writer.Write(MaxDataConnectionResponseSize);
		writer.Write(RequireSslForDataConnections);
		writer.Write(AllowEmbeddedSqlForDataConnections);
		writer.Write(AllowUdcAuthenticationForDataConnections);
		writer.Write(AllowUserFormCrossDomainDataConnections);
		writer.Write(MaxSizeOfUserFormState);
		writer.Write(MaxPostbacksPerSession);
		writer.Write(MaxUserActionsPerPostback);
		writer.Write(ActiveSessionsTimeout);
		writer.Write(AllowViewState);
		writer.Write(ViewStateThreshold);
		writer.Write((int)CachedBrowserStreams);
		writer.Write(MaxDataConnectionRoundTrip);
		writer.Write(MaxFormLoadTime);
		writer.WriteMap(DigitalSignatureActiveXVersions);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (((object)parent.IBackupRestore).GetType() == typeof(FormsServiceBackup))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormsServiceType));
			val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormsServiceType));
		}
		else
		{
			((IBackupRestore)new FormsServiceBackup()).AddBackupObjects(parent);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		args.ChangePersistedObjectParentId(((SPPersistedObject)SPFarm.Local).Id);
		FormsService formsService = ((SPBackupRestoreInformation)args).Self.IBackupRestore as FormsService;
		FormsService formsService2 = SPFarm.Local.GetObject(((SPPersistedObject)formsService).Id) as FormsService;
		if ((SPPersistedObject)(object)formsService2 == (SPPersistedObject)null)
		{
			formsService2 = SPFarm.Local.GetObject(((SPPersistedObject)formsService).Name, ((SPPersistedObject)SPFarm.Local).Id, typeof(FormsService)) as FormsService;
		}
		if ((SPPersistedObject)(object)formsService2 != (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredLive));
			ULS.SendTraceTag(1832005744u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "Merging backed up FormsService object with live object ID {0}", ((SPPersistedObject)formsService2).Id);
			args.MergeSPPersistedObjectState((SPPersistedObject)(object)formsService2);
			((SPPersistedObject)formsService2).Update();
		}
		else
		{
			ULS.SendTraceTag(1832005745u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "No live FormsService found; committing backed up FormsService object ID {0}", ((SPPersistedObject)formsService).Id);
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreLogItemRestoredNoLive));
			((SPPersistedObject)formsService).Update();
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
