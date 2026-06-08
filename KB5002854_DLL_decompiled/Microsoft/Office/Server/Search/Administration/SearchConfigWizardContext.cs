using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("6ECC0087-89D2-4ef3-96EC-09D3447E519B")]
internal class SearchConfigWizardContext : SPPersistedObject
{
	[Persisted]
	private SearchConfigWizardActionType actionType;

	[Persisted]
	private Guid newCreatedSearchAppGuid;

	[Persisted]
	private bool useSsl;

	[Persisted]
	private bool createSearchCenterSite = true;

	[Persisted]
	private int provisionerPort = -1;

	[Persisted]
	private string searchContactEmail;

	[Persisted]
	private Dictionary<int, DateTime> provisionStartingTimeDictionary;

	[Persisted]
	private Dictionary<int, TimeSpan> provisionTimeDictionary;

	[Persisted]
	private string defaultAccountUserName;

	[Persisted]
	private string applicationAccountUserName;

	[Persisted]
	private string osearchAccountUserName;

	[Persisted]
	private string topologySettingsXmlString;

	[Persisted]
	private SearchPerformanceLevel performanceLevel;

	[Persisted]
	private bool turnOnUserProfile = true;

	[Persisted]
	private string newSSAName;

	[Persisted]
	private bool newSSACloudIndex;

	[Persisted]
	private TopologyScaleSize topologyScalesize = TopologyScaleSize.TopologyScaleSize0To10Million;

	[Persisted]
	private bool hasUpdatedServiceAccounts;

	[Persisted]
	private string provisioningSSAFailureMessage;

	[Persisted]
	private Guid searchAdminWebServiceApplicationPoolId;

	[Persisted]
	private Guid searchManagerWebServiceApplicationPoolId;

	[Persisted]
	private SearchConfigurationTimerJobStatus timerJobExitStatus;

	[Persisted]
	private string timerJobFailureMessage;

	[Persisted]
	private SearchConfigWizardSSAType ssaType;

	[Persisted]
	private string collection;

	[Persisted]
	private string fastSearchQueryServiceLocation;

	[Persisted]
	private string fastSearchAdminServiceLocation;

	[Persisted]
	private string fastSearchResourceStoreLocation;

	[Persisted]
	private string fastSearchAdminServiceAuthenticationUser;

	private TopologySettings topologySettings;

	private SearchServiceApplication searchApplication;

	private static SPPersistedObject MyParent => (SPPersistedObject)(object)SearchService.Local;

	internal SearchConfigurationTimerJobStatus TimerJobExitStatus
	{
		get
		{
			return timerJobExitStatus;
		}
		set
		{
			timerJobExitStatus = value;
		}
	}

	internal string TimerJobFailureMessage
	{
		get
		{
			return timerJobFailureMessage;
		}
		set
		{
			timerJobFailureMessage = value;
		}
	}

	internal SearchConfigWizardActionType ActionType
	{
		get
		{
			return actionType;
		}
		set
		{
			actionType = value;
		}
	}

	internal SPIisWebServiceApplicationPool SearchAdminWebServiceApplicationPool
	{
		get
		{
			if (searchAdminWebServiceApplicationPoolId == Guid.Empty)
			{
				return null;
			}
			SPPersistedObject obj = ((SPPersistedObject)this).Farm.GetObject(searchAdminWebServiceApplicationPoolId);
			return (SPIisWebServiceApplicationPool)(object)((obj is SPIisWebServiceApplicationPool) ? obj : null);
		}
		set
		{
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				searchAdminWebServiceApplicationPoolId = Guid.Empty;
			}
			else
			{
				searchAdminWebServiceApplicationPoolId = ((SPPersistedObject)value).Id;
			}
		}
	}

	internal SPIisWebServiceApplicationPool SearchManagerWebServiceApplicationPool
	{
		get
		{
			if (searchManagerWebServiceApplicationPoolId == Guid.Empty)
			{
				return null;
			}
			SPPersistedObject obj = ((SPPersistedObject)this).Farm.GetObject(searchManagerWebServiceApplicationPoolId);
			return (SPIisWebServiceApplicationPool)(object)((obj is SPIisWebServiceApplicationPool) ? obj : null);
		}
		set
		{
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				searchManagerWebServiceApplicationPoolId = Guid.Empty;
			}
			else
			{
				searchManagerWebServiceApplicationPoolId = ((SPPersistedObject)value).Id;
			}
		}
	}

	internal bool UpdatedServiceAccounts
	{
		get
		{
			return hasUpdatedServiceAccounts;
		}
		set
		{
			hasUpdatedServiceAccounts = value;
		}
	}

	internal string ProvisioningSSAFailureMessage
	{
		get
		{
			return provisioningSSAFailureMessage;
		}
		set
		{
			provisioningSSAFailureMessage = value;
		}
	}

	internal TopologyScaleSize TopologyScale
	{
		get
		{
			return topologyScalesize;
		}
		set
		{
			topologyScalesize = value;
		}
	}

	internal string NewSSAName
	{
		get
		{
			return newSSAName;
		}
		set
		{
			newSSAName = value;
		}
	}

	internal bool NewSSACloudIndex
	{
		get
		{
			return newSSACloudIndex;
		}
		set
		{
			newSSACloudIndex = value;
		}
	}

	internal SearchConfigWizardSSAType SSAType
	{
		get
		{
			return ssaType;
		}
		set
		{
			ssaType = value;
		}
	}

	internal string CollectionName
	{
		get
		{
			return collection;
		}
		set
		{
			collection = value;
		}
	}

	internal string SearchQueryServiceLocations
	{
		get
		{
			return fastSearchQueryServiceLocation;
		}
		set
		{
			fastSearchQueryServiceLocation = value;
		}
	}

	internal string SearchAdminServiceLocation
	{
		get
		{
			return fastSearchAdminServiceLocation;
		}
		set
		{
			fastSearchAdminServiceLocation = value;
		}
	}

	internal string SearchResourceStoreLocation
	{
		get
		{
			return fastSearchResourceStoreLocation;
		}
		set
		{
			fastSearchResourceStoreLocation = value;
		}
	}

	internal string SearchAdminServiceAuthentication
	{
		get
		{
			return fastSearchAdminServiceAuthenticationUser;
		}
		set
		{
			fastSearchAdminServiceAuthenticationUser = value;
		}
	}

	internal SearchPerformanceLevel PerformanceLevel
	{
		get
		{
			return performanceLevel;
		}
		set
		{
			performanceLevel = value;
		}
	}

	internal bool TurnOnUserProfile
	{
		get
		{
			return turnOnUserProfile;
		}
		set
		{
			turnOnUserProfile = value;
		}
	}

	internal bool IsCreatingNewSSA => SearchAppGuid == Guid.Empty;

	internal SearchServiceApplication SearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				Interlocked.CompareExchange(ref searchApplication, SearchApplication, null);
			}
			return searchApplication;
		}
		set
		{
			searchApplication = value;
		}
	}

	internal Guid SearchAppGuid => new Guid(((SPPersistedObject)this).Name);

	internal Guid NewCreatedSearchAppGuid
	{
		get
		{
			return newCreatedSearchAppGuid;
		}
		set
		{
			newCreatedSearchAppGuid = value;
		}
	}

	internal TopologySettings TopologySettings
	{
		get
		{
			if (topologySettings == null)
			{
				Interlocked.CompareExchange(ref topologySettings, LoadTopologySettingsFromPersistedXml(), null);
			}
			return topologySettings;
		}
		set
		{
			topologySettings = value;
		}
	}

	internal int ProvisionerPort
	{
		get
		{
			return provisionerPort;
		}
		set
		{
			provisionerPort = value;
			((SPPersistedObject)this).Update(true);
		}
	}

	internal bool UseSsl
	{
		get
		{
			return useSsl;
		}
		set
		{
			useSsl = value;
		}
	}

	internal bool CreateSearchCenterSite
	{
		get
		{
			return createSearchCenterSite;
		}
		set
		{
			createSearchCenterSite = value;
		}
	}

	internal string SearchContactEmail
	{
		get
		{
			return searchContactEmail;
		}
		set
		{
			searchContactEmail = value;
		}
	}

	internal string DefaultAccountUsername
	{
		get
		{
			return defaultAccountUserName;
		}
		set
		{
			defaultAccountUserName = value;
		}
	}

	internal string OSearchAccountUsername
	{
		get
		{
			return osearchAccountUserName;
		}
		set
		{
			osearchAccountUserName = value;
		}
	}

	internal string ApplicationAccountUsername
	{
		get
		{
			if (SearchAdminUtils.IsNullOrEmptyString(applicationAccountUserName))
			{
				return DefaultAccountUsername;
			}
			return applicationAccountUserName;
		}
		set
		{
			applicationAccountUserName = value;
		}
	}

	private Dictionary<int, DateTime> ProvisionStartingTimeDictionary
	{
		get
		{
			if (provisionStartingTimeDictionary == null)
			{
				Interlocked.CompareExchange(ref provisionStartingTimeDictionary, new Dictionary<int, DateTime>(), null);
			}
			return provisionStartingTimeDictionary;
		}
		set
		{
			provisionStartingTimeDictionary = value;
		}
	}

	private Dictionary<int, TimeSpan> ProvisionTimeDictionary
	{
		get
		{
			if (provisionTimeDictionary == null)
			{
				Interlocked.CompareExchange(ref provisionTimeDictionary, new Dictionary<int, TimeSpan>(), null);
			}
			return provisionTimeDictionary;
		}
		set
		{
			provisionTimeDictionary = value;
		}
	}

	public SearchConfigWizardContext()
	{
	}

	private SearchConfigWizardContext(Guid searchAppGuid, SPPersistedObject parent)
		: base(searchAppGuid.ToString(), parent)
	{
	}

	internal static void Create(Guid searchAppGuid)
	{
		SPWeb val = null;
		if (HttpContext.Current != null)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		if (val == null)
		{
			CreateContext(searchAppGuid);
			return;
		}
		bool allowUnsafeUpdates = val.AllowUnsafeUpdates;
		try
		{
			if (!val.AllowUnsafeUpdates)
			{
				val.AllowUnsafeUpdates = true;
			}
			CreateContext(searchAppGuid);
		}
		finally
		{
			if (allowUnsafeUpdates != val.AllowUnsafeUpdates)
			{
				val.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	private static void CreateContext(Guid searchAppGuid)
	{
		SearchConfigWizardContext searchConfigWizardContext = new SearchConfigWizardContext(searchAppGuid, MyParent);
		((SPPersistedObject)searchConfigWizardContext).Update(true);
	}

	internal static SearchConfigWizardContext GetInstance(Guid searchAppGuid)
	{
		return MyParent.GetChild<SearchConfigWizardContext>(searchAppGuid.ToString());
	}

	internal static void DeleteInstance(Guid searchAppId)
	{
		SearchConfigWizardContext instance = GetInstance(searchAppId);
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			((SPPersistedObject)instance).Delete();
		}
	}

	public override void Update()
	{
		UpdateTopologySettingsXml();
		((SPPersistedObject)this).Update();
	}

	internal void SetProvisionTime(SearchConfigWizardFinishStageId id, TimeSpan provisionTime)
	{
		CheckSearchConfigWizardFinishStageId(id);
		ProvisionTimeDictionary[(int)id] = provisionTime;
	}

	internal void SetProvisionStartingTime(SearchConfigWizardFinishStageId id, DateTime provisionStartingTime)
	{
		CheckSearchConfigWizardFinishStageId(id);
		ProvisionStartingTimeDictionary[(int)id] = provisionStartingTime;
	}

	internal bool ContainsProvisionStartingTime(SearchConfigWizardFinishStageId id)
	{
		CheckSearchConfigWizardFinishStageId(id);
		return ProvisionStartingTimeDictionary.ContainsKey((int)id);
	}

	internal bool ContainsProvisionTime(SearchConfigWizardFinishStageId id)
	{
		CheckSearchConfigWizardFinishStageId(id);
		return ProvisionTimeDictionary.ContainsKey((int)id);
	}

	internal DateTime GetProvisionStartingTime(SearchConfigWizardFinishStageId id)
	{
		CheckSearchConfigWizardFinishStageId(id);
		return ProvisionStartingTimeDictionary[(int)id];
	}

	internal TimeSpan GetProvisionTime(SearchConfigWizardFinishStageId id)
	{
		CheckSearchConfigWizardFinishStageId(id);
		return ProvisionTimeDictionary[(int)id];
	}

	internal static void CheckSearchConfigWizardFinishStageId(SearchConfigWizardFinishStageId id)
	{
		if (!Enum.IsDefined(typeof(SearchConfigWizardFinishStageId), id))
		{
			ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("id", id, "CheckSearchConfigWizardFinishStageId failed.");
			ULS.SendExceptionTag(1684746863u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
	}

	private TopologySettings LoadTopologySettingsFromPersistedXml()
	{
		TopologySettings topologySettings = null;
		try
		{
			if (!SearchAdminUtils.IsNullOrEmptyString(topologySettingsXmlString))
			{
				topologySettings = new TopologySettings(topologySettingsXmlString);
			}
			if (topologySettings == null || SearchAdminUtils.IsNullOrEmptyString(topologySettings.AdminTopology.AdminComponentServer))
			{
				if (SearchAppGuid == Guid.Empty)
				{
					topologySettings = new TopologySettings();
				}
				else
				{
					try
					{
						topologySettings = new TopologySettings(((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(SearchAppGuid));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1684746864u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ignore the new TopologySettings(ssa) threw exception:{0}.", ex.ToString());
						topologySettings = new TopologySettings();
					}
				}
			}
		}
		catch (FormatException ex2)
		{
			ULS.SendTraceTag(1684746865u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.LoadTopologySettingsFromPersistedXml failed with exception: {0}.", ex2.ToString());
			throw;
		}
		catch (ArgumentNullException ex3)
		{
			ULS.SendTraceTag(1684746866u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.LoadTopologySettingsFromPersistedXml failed with exception: {0}.", ex3.ToString());
			throw;
		}
		catch (XmlException ex4)
		{
			ULS.SendTraceTag(1684746867u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.LoadTopologySettingsFromPersistedXml failed with exception: {0}.", ex4.ToString());
			throw;
		}
		return topologySettings;
	}

	private void UpdateTopologySettingsXml()
	{
		try
		{
			topologySettingsXmlString = TopologySettings.ToXml(TopologySettingsXmlOptions.WriteForTopolgyUI);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1684746868u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.UpdateTopologySettingsXml failed with exception: {0}.", ex.ToString());
			throw;
		}
		catch (ArgumentNullException ex2)
		{
			ULS.SendTraceTag(1684746869u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.UpdateTopologySettingsXml failed with exception: {0}.", ex2.ToString());
			throw;
		}
		catch (XmlException ex3)
		{
			ULS.SendTraceTag(1684746870u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizardContext.UpdateTopologySettingsXml failed with exception: {0}.", ex3.ToString());
			throw;
		}
	}

	internal void ClearTopologySettingsXml()
	{
		topologySettings = null;
	}

	internal void ClearTopologySettings()
	{
		topologySettingsXmlString = null;
		((SPPersistedObject)this).Update();
		topologySettings = null;
	}
}
