using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("15F7F1D8-F061-4fe5-B951-38E37D5391EB")]
[LaunchOnBehalfOfPrivilege]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeService : SPWindowsService, IBackupRestoreConfiguration, IBackupRestore
{
	private sealed class SPPersistedObjectCollection : SPPersistedChildCollection<SPPersistedObject>
	{
		internal SPPersistedObjectCollection(SPPersistedObject obj)
			: base(obj)
		{
		}
	}

	internal const string SolutionHashFieldName = "SolutionHash";

	internal const string SolutionIdFieldName = "SolutionId";

	internal const string UserSolutionAllowListEnabledPropertyName = "UserSolutionAllowListEnabled";

	internal const string UserSolutionAllowListIdPropertyName = "UserSolutionAllowListId";

	internal const string UserSolutionAllowListSiteIdPropertyName = "UserSolutionAllowListSiteId";

	private const string executionHostURI = "SPUCExecutionHost";

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPUserCodeLoadBalancerProvider loadBalancer;

	private SPUserCodeExecutionTierCollection tiers;

	private SPResourceMeasureCollection resourceMeasures;

	[Persisted]
	private bool useLocalServerOnly;

	[Persisted]
	private int dataAggregationInterval = 60;

	[Persisted]
	private int resourceUsageRetentionDays = 14;

	[Persisted]
	private int workerProcessRecycleTime = 180;

	[Persisted]
	private int workerProcessExecutionTimeout = 30;

	[Persisted]
	private int servicePort = 32846;

	[Persisted]
	private string aspNetRootFolder;

	[Persisted]
	private string securityPolicyFileCore;

	private SPSolutionValidatorCollection solutionValidators;

	[Persisted]
	private string solutionValidatorsHash;

	[Persisted]
	private Dictionary<string, SPBlockedSolution> blockedSolutions = new Dictionary<string, SPBlockedSolution>();

	[Persisted]
	private bool alwaysRecycleAppDomains;

	[Persisted]
	private List<SPProxyOperationType> proxyOperationTypes = new List<SPProxyOperationType>();

	[Persisted]
	private SPUserCodeTypeDefinitionCheckLevel levelOfTypeDefinitionCheck;

	[Persisted]
	private List<SPUserCodeTypeDefinition> listOfTypeDefinitions = new List<SPUserCodeTypeDefinition>();

	public static SPUserCodeService Local => GetService(SPFarm.Local);

	public override string TypeName => SPResource.GetString("UserCodeServiceInstanceTypeName");

	public override string Description => SPResource.GetString("UserCodeServiceDescription");

	public bool IsEnabled
	{
		get
		{
			foreach (SPUserCodeServiceInstance instance in base.Instances)
			{
				if (instance.Status == SPObjectStatus.Online)
				{
					return true;
				}
			}
			return false;
		}
	}

	public SPUserCodeLoadBalancerProvider LoadBalancer
	{
		get
		{
			return loadBalancer;
		}
		set
		{
			loadBalancer = value;
		}
	}

	public SPUserCodeExecutionTierCollection Tiers
	{
		get
		{
			if (tiers == null)
			{
				tiers = new SPUserCodeExecutionTierCollection(this);
			}
			return tiers;
		}
	}

	public SPResourceMeasureCollection ResourceMeasures
	{
		get
		{
			if (resourceMeasures == null)
			{
				resourceMeasures = new SPResourceMeasureCollection(this);
			}
			return resourceMeasures;
		}
	}

	public bool UseLocalServerOnly
	{
		get
		{
			return useLocalServerOnly;
		}
		set
		{
			useLocalServerOnly = value;
		}
	}

	public int DataAggregationInterval
	{
		get
		{
			return dataAggregationInterval;
		}
		set
		{
			dataAggregationInterval = value;
		}
	}

	public int ResourceUsageRetentionDays
	{
		get
		{
			return resourceUsageRetentionDays;
		}
		set
		{
			resourceUsageRetentionDays = value;
		}
	}

	public int WorkerProcessRecycleTime
	{
		get
		{
			return workerProcessRecycleTime;
		}
		set
		{
			workerProcessRecycleTime = value;
		}
	}

	public int WorkerProcessExecutionTimeout
	{
		get
		{
			return workerProcessExecutionTimeout;
		}
		set
		{
			workerProcessExecutionTimeout = value;
		}
	}

	public int ServicePort
	{
		get
		{
			return servicePort;
		}
		set
		{
			Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_UserCode, value, "value", 1, int.MaxValue);
			SPUserCodeTracing.SendTraceTag(1668969525u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "The SPUserCodeService.ServicePort property was set to the following value: {0}", value);
			servicePort = value;
		}
	}

	internal string ExecutionHostURI => "SPUCExecutionHost";

	public SPSolutionValidatorCollection SolutionValidators
	{
		get
		{
			if (solutionValidators == null)
			{
				solutionValidators = new SPSolutionValidatorCollection(this);
			}
			return solutionValidators;
		}
	}

	internal string SolutionValidatorsHash
	{
		get
		{
			if (string.IsNullOrEmpty(solutionValidatorsHash))
			{
				solutionValidatorsHash = ((solutionValidators != null) ? solutionValidators.ComputeHash() : "".PadRight(64));
			}
			return solutionValidatorsHash;
		}
		set
		{
			solutionValidatorsHash = value;
		}
	}

	internal static string RootDirectory => Path.Combine(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, "UCCache");

	public string AspNetRootFolder
	{
		get
		{
			return aspNetRootFolder;
		}
		set
		{
			aspNetRootFolder = value;
		}
	}

	public string SecurityPolicyFileCore
	{
		get
		{
			return securityPolicyFileCore;
		}
		set
		{
			securityPolicyFileCore = value;
		}
	}

	public SPBlockedSolutionCollection BlockedSolutions => new SPBlockedSolutionCollection(this, blockedSolutions);

	public bool AlwaysRecycleAppDomains
	{
		get
		{
			return alwaysRecycleAppDomains;
		}
		set
		{
			alwaysRecycleAppDomains = value;
		}
	}

	public IList<SPProxyOperationType> ProxyOperationTypes => proxyOperationTypes;

	public SPUserCodeTypeDefinitionCheckLevel TypeDefinitionCheckLevel
	{
		get
		{
			return levelOfTypeDefinitionCheck;
		}
		set
		{
			levelOfTypeDefinitionCheck = value;
		}
	}

	public IList<SPUserCodeTypeDefinition> TypeDefinitions => listOfTypeDefinitions;

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanBackupRestoreAsConfiguration => true;

	public SPUserCodeService(SPFarm farm)
		: base(SPConstants.UserCodeServiceName, farm)
	{
	}

	public SPUserCodeService()
	{
	}

	internal static SPUserCodeService GetService(SPFarm farm)
	{
		if (farm == null)
		{
			return null;
		}
		return farm.Services.GetValue<SPUserCodeService>(SPConstants.UserCodeServiceName);
	}

	internal static void EnsureService(SPFarm farm, bool upgrading)
	{
		ULS.SendTraceTag(1635283249u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPUserCodeService.");
		SPUserCodeService sPUserCodeService = new SPUserCodeService(farm);
		ULS.SendTraceTag(1635283250u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the SPUserCodeService.");
		ULS.SendTraceTag(1635283256u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the SPUserCodeService.");
		farm.Services.Ensure(sPUserCodeService);
		ULS.SendTraceTag(1635283257u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensured SPUserCodeService.");
		try
		{
			if (upgrading)
			{
				SPCredentialManager.FallBackToV3RegKey = true;
			}
			SPProcessIdentity processIdentity = sPUserCodeService.ProcessIdentity;
			SPProcessIdentity processIdentity2 = farm.TimerService.ProcessIdentity;
			ULS.SendTraceTag(1635283251u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting identity of SPUserCodeService to: {0}.", Enum.GetName(typeof(IdentityType), processIdentity2.CurrentIdentityType));
			processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
			ULS.SendTraceTag(1635283252u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set identity of SPUserCodeService.");
			if (processIdentity.CurrentIdentityType == IdentityType.SpecificUser)
			{
				ULS.SendTraceTag(1635283253u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting identity user name of SPUserCodeService.");
				processIdentity.Username = processIdentity2.Username;
				ULS.SendTraceTag(1635283255u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set identity user name of SPUserCodeService.");
			}
			ULS.SendTraceTag(1635283504u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating userCodeIdentity.");
			processIdentity.Update();
			ULS.SendTraceTag(1635283505u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated userCodeIdentity");
			UpdateRegistryKeyPermissions();
		}
		finally
		{
			if (upgrading)
			{
				SPCredentialManager.FallBackToV3RegKey = false;
			}
		}
	}

	public static void UpdateRegistryKeyPermissions()
	{
		if (SPKernel32.GetWindowsProductType() != SPKernel32.ProductType.VER_NT_DOMAIN_CONTROLLER)
		{
			return;
		}
		ULS.SendTraceTag(1731292470u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Running on a Domain Controler. Updating permissions on reg key: {0}", "SYSTEM\\CurrentControlSet\\Control\\ComputerName");
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\ComputerName", RegistryKeyPermissionCheck.ReadWriteSubTree);
		ULS.SendTraceTag(1731292471u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opened regkey successfully");
		RegistrySecurity registrySecurity = registryKey.GetAccessControl();
		if (!registrySecurity.AreAccessRulesCanonical)
		{
			ULS.SendTraceTag(1731292472u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Access rules are NOT canonical, creating a duplicate set of Acls");
			registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
		}
		SecurityIdentifier identity = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
		registrySecurity.AddAccessRule(new RegistryAccessRule(identity, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		ULS.SendTraceTag(1731292473u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Setting permissions now");
		registryKey.SetAccessControl(registrySecurity);
		ULS.SendTraceTag(1731292513u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Permissions set successfully");
		registryKey.Close();
		ULS.SendTraceTag(1731292514u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Regkey closed successfully");
	}

	internal override void ProvisionCredentials()
	{
		if (base.ProcessIdentity.CurrentIdentityType != IdentityType.SpecificUser || !(SPWebService.ContentService != null))
		{
			return;
		}
		string username = base.ProcessIdentity.Username;
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			webApplication.GrantAccessToProcessIdentity(username);
		}
	}

	internal static void OnContentDatabaseAdd(SPContentDatabase database)
	{
		SPUserCodeService service = GetService(database.Farm);
		if (service != null && service.ProcessIdentity.CurrentIdentityType == IdentityType.SpecificUser)
		{
			SecurityIdentifier currentSecurityIdentifier = service.ProcessIdentity.CurrentSecurityIdentifier;
			database.GrantAccess(currentSecurityIdentifier, "SPDataAccess");
		}
	}

	public override void Update()
	{
		bool flag = !base.WasCreated;
		base.Update();
		if (flag)
		{
			RebuildChildren();
		}
	}

	internal bool IsUserSolutionAllowListEnabled()
	{
		SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<bool>(base.Farm, "UserSolutionAllowListEnabled", out var propertyValue);
		return propertyValue;
	}

	public static string GetSolutionSignatureFromFile(string filePath)
	{
		CheckPermission();
		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException();
		}
		using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, array.Length);
		return GetSolutionSignatureFromFile(array);
	}

	internal static string GetSolutionSignatureFromFile(byte[] contents)
	{
		CheckPermission();
		return CalculateSolutionSignatureFromBytes(contents);
	}

	internal static string CalculateSolutionSignatureFromBytes(byte[] solutionBytes)
	{
		SHA256Managed sHA256Managed = new SHA256Managed();
		sHA256Managed.TransformFinalBlock(solutionBytes, 0, solutionBytes.Length);
		return Convert.ToBase64String(sHA256Managed.Hash);
	}

	internal void RebuildChildren()
	{
		BuildTiers();
		BuildResourceMeasures();
		BuildLoadBalancer();
		BuildSolutionValidators();
		base.Update();
	}

	private void BuildLoadBalancer()
	{
		DeleteChildren<SPUserCodeLoadBalancerProvider>();
		SPUserCodeLoadBalancerProvider sPUserCodeLoadBalancerProvider = new SPUserCodePopularityLoadBalancerProvider(SPConstants.DefaultLocalObjectName, this);
		sPUserCodeLoadBalancerProvider.Update();
		LoadBalancer = sPUserCodeLoadBalancerProvider;
	}

	private void BuildResourceMeasures()
	{
		DeleteChildren<SPResourceMeasure>();
		BuildResourceMeasure(SPResourceMeasureConstants.CpuExecutionTime, 0.1, 200.0, 60.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.PercentProcessorTime, 0.0, 85.0, 100.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.IdlePercentProcessorTime, 0.0, 100.0, 10.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.ProcessVirtualBytes, 100000000.0, 1000000000.0, 4000000000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.ProcessHandleCount, 500.0, 10000.0, 5000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.ProcessThreadCount, 10.0, 10000.0, 200.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.ProcessIOBytes, 0.0, 10000000.0, 100000000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
		BuildResourceMeasure(SPResourceMeasureConstants.ProcessCPUCycles, 10000000000.0, 100000000000.0, 100000000000.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.AbnormalTerminationCount, 0.0, 1.0, 1.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.CriticalExceptionsCount, 0.0, 10.0, 3.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.UnhandledExceptionsCount, 0.0, 50.0, 3.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.UnresponsiveProcessCount, 0.0, 2.0, 1.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.InvocationCount, 0.0, 100.0, 100.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.SharePointDatabaseQueryTime, 0.1, 20.0, 60.0, new SPSolutionResourceUsageAggregatorSum());
		BuildResourceMeasure(SPResourceMeasureConstants.SharePointDatabaseQueryCount, 0.0, 400.0, 100.0, new SPSolutionResourceUsageAggregatorSum());
	}

	private void BuildResourceMeasure(string name, double minimumThreshold, double resourcesPerPoint, double resourceAbsoluteLimit, SPSolutionResourceUsageAggregator aggregator)
	{
		SPResourceMeasure sPResourceMeasure = ResourceMeasures.Add(name);
		sPResourceMeasure.MinimumThreshold = minimumThreshold;
		sPResourceMeasure.ResourcesPerPoint = resourcesPerPoint;
		sPResourceMeasure.AbsoluteLimit = resourceAbsoluteLimit;
		sPResourceMeasure.SetAggregatorType(aggregator);
		sPResourceMeasure.Update();
	}

	private void DeleteChildren<T>() where T : SPPersistedObject
	{
		SPPersistedObjectCollection sPPersistedObjectCollection = new SPPersistedObjectCollection(this);
		foreach (SPPersistedObject item in sPPersistedObjectCollection)
		{
			if (item is T)
			{
				item.Delete();
			}
		}
	}

	private void BuildTiers()
	{
		DeleteChildren<SPUserCodeExecutionTier>();
		BuildTier(SPConstants.DefaultLocalObjectName, 2147483647.0);
	}

	private void BuildTier(string name, double max)
	{
		SPUserCodeExecutionTier sPUserCodeExecutionTier = Tiers.Add(name);
		sPUserCodeExecutionTier.ResourceMaxValue = max;
		sPUserCodeExecutionTier.Update();
	}

	private void BuildSolutionValidators()
	{
		DeleteChildren<SPSolutionValidator>();
	}

	internal void UpdateValidatorsHash()
	{
		if (solutionValidators != null)
		{
			SolutionValidatorsHash = solutionValidators.ComputeHash();
			base.Update();
		}
	}

	private static void CheckPermission()
	{
		if (SPFarm.Joined && !SPFarm.Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908345u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908346u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908528u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908529u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		SPUserCodeService service = GetService(base.Farm);
		if (service != null)
		{
			PurgeDiffernce(info.Children, service.Tiers);
			PurgeDiffernce(info.Children, service.ResourceMeasures);
			PurgeDiffernce(info.Children, service.SolutionValidators);
			info.MergeSPPersistedObjectState(service);
			service.Update();
		}
		return true;
	}

	private static void PurgeDiffernce<T>(SPBackupRestoreObjectCollection minuendSet, SPPersistedChildCollection<T> subtrahendSet) where T : SPPersistedObject
	{
		foreach (T item in subtrahendSet)
		{
			T current = item;
			bool flag = false;
			foreach (SPBackupRestoreObject item2 in minuendSet)
			{
				if (item2.IBackupRestore is T && string.Compare(item2.IBackupRestore.Name, current.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				current.Delete();
			}
		}
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908530u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		SPUserCodeService service = GetService(base.Farm);
		if (service != null)
		{
			foreach (SPUserCodeServiceInstance instance in service.Instances)
			{
				if (instance.Status == SPObjectStatus.Online)
				{
					try
					{
						instance.Stop();
						instance.Start();
					}
					catch (Exception ex)
					{
						SPUserCodeTracing.SendTraceTag(1701930294u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Exception trying to restart the user code service on machine {0}\n{1}", instance.Server.Name, ex.ToString());
					}
				}
			}
		}
		info.CurrentProgress = 100;
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		Verify.ArgumentNotNullTag(1717908531u, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("UserCodeServiceInstanceDescription"));
		sPBackupRestoreObject.AddSPPersistedChildren();
	}
}
