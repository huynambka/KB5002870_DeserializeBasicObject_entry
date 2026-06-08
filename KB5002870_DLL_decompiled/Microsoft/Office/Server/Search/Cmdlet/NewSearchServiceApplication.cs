using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchServiceApplication", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewSearchServiceApplication : SPNewCmdletBase<SearchServiceApplication>
{
	private const string DefaultParameterSetName = "DefaultParameterSet";

	private const string DatabasePlacementSetName = "DatabasePlacement";

	private const string ApplicationPoolNameKey = "SharedServiceApplicationPoolName";

	private ISearchDatabaseParameters adminDatabaseParameters;

	private ISearchDatabaseParameters searchSettingsDatabaseParameters;

	private IEnumerable<ISearchDatabaseParameters> crawlStoreDatabasessParameters;

	private IEnumerable<ISearchDatabaseParameters> analyticsReportingStoreDatabasesParameters;

	private IEnumerable<ISearchDatabaseParameters> linksStoreDatabasesParameters;

	private SPPartitionOptions partitionOptions;

	private SPFarm farm;

	private SPIisWebServiceApplicationPool applicationPool;

	private SPIisWebServiceApplicationPool adminApplicationPool;

	private static readonly Guid SearchDBSqlAzureKillSwitch = new Guid("752161e5-d747-4ac4-bda1-ae5f4db2f460");

	[Parameter(Mandatory = false, ValueFromPipeline = false, Position = 0, ParameterSetName = "DatabasePlacement")]
	[Parameter(Mandatory = false, ValueFromPipeline = false, Position = 0, ParameterSetName = "DefaultParameterSet")]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false, ParameterSetName = "DefaultParameterSet")]
	public string DatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseServer"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public string DatabaseName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseName"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseName"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DatabasePlacement")]
	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public string DatabaseUsername { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DatabasePlacement")]
	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public SecureString DatabasePassword { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public string FailoverDatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["FailoverDatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["FailoverDatabaseServer"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DatabasePlacement")]
	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public SwitchParameter Partitioned
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ((SPCmdlet)this).Fields["Partitioned"];
			if (obj == null)
			{
				return new SwitchParameter(false);
			}
			return (SwitchParameter)obj;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).Fields["Partitioned"] = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "DefaultParameterSet")]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPIisWebServiceApplicationPoolPipeBind)((SPCmdlet)this).Fields["ApplicationPool"];
		}
		set
		{
			((SPCmdlet)this).Fields["ApplicationPool"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public SPIisWebServiceApplicationPoolPipeBind AdminApplicationPool
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPIisWebServiceApplicationPoolPipeBind)((SPCmdlet)this).Fields["AdminApplicationPool"];
		}
		set
		{
			((SPCmdlet)this).Fields["AdminApplicationPool"] = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = false, ParameterSetName = "DatabasePlacement")]
	public Hashtable ParametersForDatabases
	{
		get
		{
			return (Hashtable)((SPCmdlet)this).Fields["ParametersForDatabases"];
		}
		set
		{
			((SPCmdlet)this).Fields["ParametersForDatabases"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DatabasePlacement")]
	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public bool CloudIndex
	{
		get
		{
			object obj = ((SPCmdlet)this).Fields["CloudIndex"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((SPCmdlet)this).Fields["CloudIndex"] = value;
		}
	}

	private bool IsSearchCrawlDbSqlAuth
	{
		get
		{
			bool flag = false;
			try
			{
				SPFarm local = SPFarm.Local;
				return local.InitializationSettings.GetValue<string>("GridNetworkDataCenter").Equals("DevBox", StringComparison.InvariantCultureIgnoreCase) || local.InitializationSettings.GetValue<string>("DeploymentEnvironmentTest").Equals("DevBox", StringComparison.InvariantCultureIgnoreCase);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36512211u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ex.ToString());
				return false;
			}
		}
	}

	protected override void InternalValidate()
	{
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		if (SearchAdminUtils.IsSPFSKU())
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2104));
		}
		farm = DataUtility.ResolveFarm();
		if (string.IsNullOrEmpty(Name))
		{
			Name = SearchAdminUtils.SuggestNewSSAName();
		}
		if (((PSCmdlet)this).ParameterSetName == "DefaultParameterSet")
		{
			applicationPool = ApplicationPool.Read();
			adminApplicationPool = ((AdminApplicationPool != null) ? AdminApplicationPool.Read() : applicationPool);
			if ((DatabaseUsername != null && DatabasePassword == null) || (DatabaseUsername == null && DatabasePassword != null))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)2129));
			}
			string text = DatabaseName;
			if (string.IsNullOrEmpty(text))
			{
				text = SearchAdminUtils.CleanupDatabaseName(Name);
			}
			adminDatabaseParameters = CreateSearchDatabaseParameters(text);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady) && SearchAdminUtils.IsSpo())
			{
				crawlStoreDatabasessParameters = Enumerable.Empty<ISearchDatabaseParameters>();
			}
			else
			{
				crawlStoreDatabasessParameters = (IEnumerable<ISearchDatabaseParameters>)(object)new ISearchDatabaseParameters[1] { CreateSearchDatabaseParameters(text + "_CrawlStore") };
			}
			analyticsReportingStoreDatabasesParameters = (IEnumerable<ISearchDatabaseParameters>)(object)new ISearchDatabaseParameters[1] { CreateSearchDatabaseParameters(text + "_AnalyticsReportingStore") };
			linksStoreDatabasesParameters = (IEnumerable<ISearchDatabaseParameters>)(object)new ISearchDatabaseParameters[1] { CreateSearchDatabaseParameters(text + "_LinksStore") };
			searchSettingsDatabaseParameters = (SearchAdminUtils.IsSpo() ? (searchSettingsDatabaseParameters = CreateSearchDatabaseParameters(text + "_SearchSettingsStore")) : null);
			SwitchParameter partitioned = Partitioned;
			partitionOptions = (((SwitchParameter)(ref partitioned)).IsPresent ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
			return;
		}
		if (!string.IsNullOrEmpty(DatabaseUsername) && DatabasePassword != null && !SPKillSwitch.IsActivated(SearchDBSqlAzureKillSwitch, "11/9/2017", "FAST-SearchDBSqlAzure"))
		{
			ULS.SendTraceTag(36275016u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Executing Search Database Deployment with SQL Authentication");
			Dictionary<string, Dictionary<string, string>> dictionary = VerifyAndConvertDatabaseParameters(ParametersForDatabases);
			adminDatabaseParameters = SelectParametersForDatabaseRole("Search", dictionary, DatabaseInstance.SingleInstance).Single();
			searchSettingsDatabaseParameters = SelectParametersForDatabaseRole("SearchSettings", dictionary, DatabaseInstance.SingleInstance).Single();
			analyticsReportingStoreDatabasesParameters = SelectParametersForDatabaseRole("AnalyticsReport", dictionary, DatabaseInstance.MultipleInstances);
			linksStoreDatabasesParameters = SelectParametersForDatabaseRole("LinkStore", dictionary, DatabaseInstance.MultipleInstances);
			if (IsSearchCrawlDbSqlAuth)
			{
				ULS.SendTraceTag(36512209u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Starting SearchCrawl Database Deployment w/SQL Authentication");
				crawlStoreDatabasessParameters = SelectParametersForDatabaseRole("SearchCrawl", dictionary, DatabaseInstance.MultipleInstances);
			}
			else
			{
				ULS.SendTraceTag(36512210u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Starting SearchCrawl Database Deployment w/WINDOWS Authentication");
				crawlStoreDatabasessParameters = DatabaseParameterExtractor.GetDatabasesParameters("SearchCrawl", dictionary);
			}
		}
		else
		{
			ULS.SendTraceTag(36275017u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Executing Search Database Deployment with Windows Authentication");
			if (SPKillSwitch.IsActivated(SearchDBSqlAzureKillSwitch, "11/9/2017", "FAST-SearchDBSqlAzure"))
			{
				ULS.SendTraceTag(36275018u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"Kill Switch {SearchDBSqlAzureKillSwitch} is activated");
			}
			if (string.IsNullOrEmpty(DatabaseUsername))
			{
				ULS.SendTraceTag(36275019u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The database username is empty and would block database deployment with SQL Authentication. This may be expected");
			}
			if (DatabasePassword == null)
			{
				ULS.SendTraceTag(36275020u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The database password is empty and would block database deployment with SQL Authentication. This may be expected");
			}
			Dictionary<string, Dictionary<string, string>> dictionary2 = VerifyAndConvertDatabaseParameters(ParametersForDatabases);
			adminDatabaseParameters = DatabaseParameterExtractor.GetSingleDatabaseParameters("Search", dictionary2);
			searchSettingsDatabaseParameters = DatabaseParameterExtractor.GetSingleDatabaseParameters("SearchSettings", dictionary2);
			crawlStoreDatabasessParameters = DatabaseParameterExtractor.GetDatabasesParameters("SearchCrawl", dictionary2);
			analyticsReportingStoreDatabasesParameters = DatabaseParameterExtractor.GetDatabasesParameters("AnalyticsReport", dictionary2);
			linksStoreDatabasesParameters = DatabaseParameterExtractor.GetDatabasesParameters("LinkStore", dictionary2);
		}
		string value = farm.InitializationSettings.GetValue<string>("SharedServiceApplicationPoolName");
		SPIisWebServiceApplicationPoolPipeBind val = new SPIisWebServiceApplicationPoolPipeBind(value);
		applicationPool = val.Read();
		adminApplicationPool = applicationPool;
		partitionOptions = SPPartitionOptions.UniquePartitionPerSubscription;
	}

	private static Dictionary<string, Dictionary<string, string>> VerifyAndConvertDatabaseParameters(Hashtable intputParametersForDatabases)
	{
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		foreach (object key in intputParametersForDatabases.Keys)
		{
			Hashtable hashtable = (Hashtable)intputParametersForDatabases[key];
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (object key2 in hashtable.Keys)
			{
				object obj = hashtable[key2];
				dictionary2.Add((string)key2, (string)obj);
			}
			dictionary.Add((string)key, dictionary2);
		}
		return dictionary;
	}

	private IEnumerable<ISearchDatabaseParameters> SelectParametersForDatabaseRole(string databaseRole, Dictionary<string, Dictionary<string, string>> parametersForDatabasesAzure, DatabaseInstance databaseInstance)
	{
		IEnumerable<ISearchDatabaseParameters> databasesParameters;
		try
		{
			databasesParameters = DatabaseParameterExtractor.GetDatabasesParameters(databaseRole, parametersForDatabasesAzure, DatabaseUsername, DatabasePassword);
		}
		catch (KeyNotFoundException)
		{
			string text = $"{databaseRole} database parameters not found for Azure deployment";
			ULS.SendTraceTag(25715789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
		if (databaseInstance == DatabaseInstance.SingleInstance && databasesParameters.Count() != 1)
		{
			string text2 = $"Expected only one DB with role {databaseRole}";
			ULS.SendTraceTag(25715792u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text2);
			throw new InvalidOperationException(text2);
		}
		return databasesParameters;
	}

	protected override SearchServiceApplication CreateDataObject()
	{
		SearchService service = SearchService.GetService(farm);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		SearchServiceApplication val;
		try
		{
			val = service.CreateApplication(Name, adminDatabaseParameters, searchSettingsDatabaseParameters, crawlStoreDatabasessParameters, analyticsReportingStoreDatabasesParameters, linksStoreDatabasesParameters, applicationPool, adminApplicationPool, partitionOptions, CloudIndex);
			((SPPersistedObject)val).Provision();
			if (((PSCmdlet)this).ParameterSetName == "DefaultParameterSet")
			{
				SearchApi.StartAdminComponent(((SPPersistedObject)SPServer.Local).Name, val.AdminComponent);
			}
		}
		catch (SqlException ex)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2187), new object[1] { ex.Message });
			throw new ApplicationException(message, ex);
		}
		return val;
	}

	private ISearchDatabaseParameters CreateSearchDatabaseParameters(string databaseName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		return (ISearchDatabaseParameters)new SearchDatabaseParameters(SPDatabaseParameters.CreateParameters(databaseName, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0));
	}
}
