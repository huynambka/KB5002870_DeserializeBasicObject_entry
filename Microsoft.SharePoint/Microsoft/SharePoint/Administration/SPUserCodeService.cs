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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3F RID: 2623
	[LaunchOnBehalfOfPrivilege]
	[Guid("15F7F1D8-F061-4fe5-B951-38E37D5391EB")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserCodeService : SPWindowsService, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06006D54 RID: 27988 RVA: 0x00334680 File Offset: 0x00332880
		public SPUserCodeService(SPFarm farm)
			: base(SPConstants.UserCodeServiceName, farm)
		{
		}

		// Token: 0x06006D55 RID: 27989 RVA: 0x003346E8 File Offset: 0x003328E8
		public SPUserCodeService()
		{
		}

		// Token: 0x17001EF6 RID: 7926
		// (get) Token: 0x06006D56 RID: 27990 RVA: 0x0033474A File Offset: 0x0033294A
		public static SPUserCodeService Local
		{
			get
			{
				return SPUserCodeService.GetService(SPFarm.Local);
			}
		}

		// Token: 0x06006D57 RID: 27991 RVA: 0x00334756 File Offset: 0x00332956
		internal static SPUserCodeService GetService(SPFarm farm)
		{
			if (farm == null)
			{
				return null;
			}
			return farm.Services.GetValue<SPUserCodeService>(SPConstants.UserCodeServiceName);
		}

		// Token: 0x06006D58 RID: 27992 RVA: 0x00334774 File Offset: 0x00332974
		internal static void EnsureService(SPFarm farm, bool upgrading)
		{
			ULS.SendTraceTag(1635283249U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPUserCodeService.");
			SPUserCodeService spuserCodeService = new SPUserCodeService(farm);
			ULS.SendTraceTag(1635283250U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the SPUserCodeService.");
			ULS.SendTraceTag(1635283256U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the SPUserCodeService.");
			farm.Services.Ensure(spuserCodeService);
			ULS.SendTraceTag(1635283257U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensured SPUserCodeService.");
			try
			{
				if (upgrading)
				{
					SPCredentialManager.FallBackToV3RegKey = true;
				}
				SPProcessIdentity processIdentity = spuserCodeService.ProcessIdentity;
				SPProcessIdentity processIdentity2 = farm.TimerService.ProcessIdentity;
				ULS.SendTraceTag(1635283251U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting identity of SPUserCodeService to: {0}.", new object[] { Enum.GetName(typeof(IdentityType), processIdentity2.CurrentIdentityType) });
				processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
				ULS.SendTraceTag(1635283252U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set identity of SPUserCodeService.");
				if (processIdentity.CurrentIdentityType == IdentityType.SpecificUser)
				{
					ULS.SendTraceTag(1635283253U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting identity user name of SPUserCodeService.");
					processIdentity.Username = processIdentity2.Username;
					ULS.SendTraceTag(1635283255U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set identity user name of SPUserCodeService.");
				}
				ULS.SendTraceTag(1635283504U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating userCodeIdentity.");
				processIdentity.Update();
				ULS.SendTraceTag(1635283505U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated userCodeIdentity");
				SPUserCodeService.UpdateRegistryKeyPermissions();
			}
			finally
			{
				if (upgrading)
				{
					SPCredentialManager.FallBackToV3RegKey = false;
				}
			}
		}

		// Token: 0x06006D59 RID: 27993 RVA: 0x003348FC File Offset: 0x00332AFC
		public static void UpdateRegistryKeyPermissions()
		{
			if (SPKernel32.GetWindowsProductType() == SPKernel32.ProductType.VER_NT_DOMAIN_CONTROLLER)
			{
				ULS.SendTraceTag(1731292470U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Running on a Domain Controler. Updating permissions on reg key: {0}", new object[] { "SYSTEM\\CurrentControlSet\\Control\\ComputerName" });
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\ComputerName", RegistryKeyPermissionCheck.ReadWriteSubTree))
				{
					ULS.SendTraceTag(1731292471U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opened regkey successfully");
					RegistrySecurity registrySecurity = registryKey.GetAccessControl();
					if (!registrySecurity.AreAccessRulesCanonical)
					{
						ULS.SendTraceTag(1731292472U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Access rules are NOT canonical, creating a duplicate set of Acls");
						registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
					}
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
					registrySecurity.AddAccessRule(new RegistryAccessRule(securityIdentifier, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					ULS.SendTraceTag(1731292473U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Setting permissions now");
					registryKey.SetAccessControl(registrySecurity);
					ULS.SendTraceTag(1731292513U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Permissions set successfully");
					registryKey.Close();
					ULS.SendTraceTag(1731292514U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Regkey closed successfully");
				}
			}
		}

		// Token: 0x06006D5A RID: 27994 RVA: 0x00334A18 File Offset: 0x00332C18
		internal override void ProvisionCredentials()
		{
			if (base.ProcessIdentity.CurrentIdentityType == IdentityType.SpecificUser && SPWebService.ContentService != null)
			{
				string username = base.ProcessIdentity.Username;
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					spwebApplication.GrantAccessToProcessIdentity(username);
				}
			}
		}

		// Token: 0x06006D5B RID: 27995 RVA: 0x00334A90 File Offset: 0x00332C90
		internal static void OnContentDatabaseAdd(SPContentDatabase database)
		{
			SPUserCodeService service = SPUserCodeService.GetService(database.Farm);
			if (service != null && service.ProcessIdentity.CurrentIdentityType == IdentityType.SpecificUser)
			{
				SecurityIdentifier currentSecurityIdentifier = service.ProcessIdentity.CurrentSecurityIdentifier;
				database.GrantAccess(currentSecurityIdentifier, "SPDataAccess");
			}
		}

		// Token: 0x17001EF7 RID: 7927
		// (get) Token: 0x06006D5C RID: 27996 RVA: 0x00334AD8 File Offset: 0x00332CD8
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("UserCodeServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001EF8 RID: 7928
		// (get) Token: 0x06006D5D RID: 27997 RVA: 0x00334AEA File Offset: 0x00332CEA
		public override string Description
		{
			get
			{
				return SPResource.GetString("UserCodeServiceDescription", new object[0]);
			}
		}

		// Token: 0x17001EF9 RID: 7929
		// (get) Token: 0x06006D5E RID: 27998 RVA: 0x00334AFC File Offset: 0x00332CFC
		public bool IsEnabled
		{
			get
			{
				foreach (SPServiceInstance spserviceInstance in base.Instances)
				{
					SPUserCodeServiceInstance spuserCodeServiceInstance = (SPUserCodeServiceInstance)spserviceInstance;
					if (spuserCodeServiceInstance.Status == SPObjectStatus.Online)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06006D5F RID: 27999 RVA: 0x00334B58 File Offset: 0x00332D58
		public override void Update()
		{
			bool flag = !base.WasCreated;
			base.Update();
			if (flag)
			{
				this.RebuildChildren();
			}
		}

		// Token: 0x17001EFA RID: 7930
		// (get) Token: 0x06006D60 RID: 28000 RVA: 0x00334B7E File Offset: 0x00332D7E
		// (set) Token: 0x06006D61 RID: 28001 RVA: 0x00334B86 File Offset: 0x00332D86
		public SPUserCodeLoadBalancerProvider LoadBalancer
		{
			get
			{
				return this.loadBalancer;
			}
			set
			{
				this.loadBalancer = value;
			}
		}

		// Token: 0x17001EFB RID: 7931
		// (get) Token: 0x06006D62 RID: 28002 RVA: 0x00334B8F File Offset: 0x00332D8F
		public SPUserCodeExecutionTierCollection Tiers
		{
			get
			{
				if (this.tiers == null)
				{
					this.tiers = new SPUserCodeExecutionTierCollection(this);
				}
				return this.tiers;
			}
		}

		// Token: 0x17001EFC RID: 7932
		// (get) Token: 0x06006D63 RID: 28003 RVA: 0x00334BAB File Offset: 0x00332DAB
		public SPResourceMeasureCollection ResourceMeasures
		{
			get
			{
				if (this.resourceMeasures == null)
				{
					this.resourceMeasures = new SPResourceMeasureCollection(this);
				}
				return this.resourceMeasures;
			}
		}

		// Token: 0x17001EFD RID: 7933
		// (get) Token: 0x06006D64 RID: 28004 RVA: 0x00334BC7 File Offset: 0x00332DC7
		// (set) Token: 0x06006D65 RID: 28005 RVA: 0x00334BCF File Offset: 0x00332DCF
		public bool UseLocalServerOnly
		{
			get
			{
				return this.useLocalServerOnly;
			}
			set
			{
				this.useLocalServerOnly = value;
			}
		}

		// Token: 0x17001EFE RID: 7934
		// (get) Token: 0x06006D66 RID: 28006 RVA: 0x00334BD8 File Offset: 0x00332DD8
		// (set) Token: 0x06006D67 RID: 28007 RVA: 0x00334BE0 File Offset: 0x00332DE0
		public int DataAggregationInterval
		{
			get
			{
				return this.dataAggregationInterval;
			}
			set
			{
				this.dataAggregationInterval = value;
			}
		}

		// Token: 0x17001EFF RID: 7935
		// (get) Token: 0x06006D68 RID: 28008 RVA: 0x00334BE9 File Offset: 0x00332DE9
		// (set) Token: 0x06006D69 RID: 28009 RVA: 0x00334BF1 File Offset: 0x00332DF1
		public int ResourceUsageRetentionDays
		{
			get
			{
				return this.resourceUsageRetentionDays;
			}
			set
			{
				this.resourceUsageRetentionDays = value;
			}
		}

		// Token: 0x17001F00 RID: 7936
		// (get) Token: 0x06006D6A RID: 28010 RVA: 0x00334BFA File Offset: 0x00332DFA
		// (set) Token: 0x06006D6B RID: 28011 RVA: 0x00334C02 File Offset: 0x00332E02
		public int WorkerProcessRecycleTime
		{
			get
			{
				return this.workerProcessRecycleTime;
			}
			set
			{
				this.workerProcessRecycleTime = value;
			}
		}

		// Token: 0x17001F01 RID: 7937
		// (get) Token: 0x06006D6C RID: 28012 RVA: 0x00334C0B File Offset: 0x00332E0B
		// (set) Token: 0x06006D6D RID: 28013 RVA: 0x00334C13 File Offset: 0x00332E13
		public int WorkerProcessExecutionTimeout
		{
			get
			{
				return this.workerProcessExecutionTimeout;
			}
			set
			{
				this.workerProcessExecutionTimeout = value;
			}
		}

		// Token: 0x17001F02 RID: 7938
		// (get) Token: 0x06006D6E RID: 28014 RVA: 0x00334C1C File Offset: 0x00332E1C
		// (set) Token: 0x06006D6F RID: 28015 RVA: 0x00334C24 File Offset: 0x00332E24
		public int ServicePort
		{
			get
			{
				return this.servicePort;
			}
			set
			{
				Verify.ArgumentWithinRangeTag<int>(0U, ULSCat.msoulscat_WSS_UserCode, value, "value", 1, int.MaxValue);
				SPUserCodeTracing.SendTraceTag(1668969525U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "The SPUserCodeService.ServicePort property was set to the following value: {0}", new object[] { value });
				this.servicePort = value;
			}
		}

		// Token: 0x17001F03 RID: 7939
		// (get) Token: 0x06006D70 RID: 28016 RVA: 0x00334C76 File Offset: 0x00332E76
		internal string ExecutionHostURI
		{
			get
			{
				return "SPUCExecutionHost";
			}
		}

		// Token: 0x17001F04 RID: 7940
		// (get) Token: 0x06006D71 RID: 28017 RVA: 0x00334C7D File Offset: 0x00332E7D
		public SPSolutionValidatorCollection SolutionValidators
		{
			get
			{
				if (this.solutionValidators == null)
				{
					this.solutionValidators = new SPSolutionValidatorCollection(this);
				}
				return this.solutionValidators;
			}
		}

		// Token: 0x17001F05 RID: 7941
		// (get) Token: 0x06006D72 RID: 28018 RVA: 0x00334C99 File Offset: 0x00332E99
		// (set) Token: 0x06006D73 RID: 28019 RVA: 0x00334CD5 File Offset: 0x00332ED5
		internal string SolutionValidatorsHash
		{
			get
			{
				if (string.IsNullOrEmpty(this.solutionValidatorsHash))
				{
					this.solutionValidatorsHash = ((this.solutionValidators != null) ? this.solutionValidators.ComputeHash() : "".PadRight(64));
				}
				return this.solutionValidatorsHash;
			}
			set
			{
				this.solutionValidatorsHash = value;
			}
		}

		// Token: 0x17001F06 RID: 7942
		// (get) Token: 0x06006D74 RID: 28020 RVA: 0x00334CDE File Offset: 0x00332EDE
		internal static string RootDirectory
		{
			get
			{
				return Path.Combine(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, "UCCache");
			}
		}

		// Token: 0x17001F07 RID: 7943
		// (get) Token: 0x06006D75 RID: 28021 RVA: 0x00334CEF File Offset: 0x00332EEF
		// (set) Token: 0x06006D76 RID: 28022 RVA: 0x00334CF7 File Offset: 0x00332EF7
		public string AspNetRootFolder
		{
			get
			{
				return this.aspNetRootFolder;
			}
			set
			{
				this.aspNetRootFolder = value;
			}
		}

		// Token: 0x17001F08 RID: 7944
		// (get) Token: 0x06006D77 RID: 28023 RVA: 0x00334D00 File Offset: 0x00332F00
		// (set) Token: 0x06006D78 RID: 28024 RVA: 0x00334D08 File Offset: 0x00332F08
		public string SecurityPolicyFileCore
		{
			get
			{
				return this.securityPolicyFileCore;
			}
			set
			{
				this.securityPolicyFileCore = value;
			}
		}

		// Token: 0x17001F09 RID: 7945
		// (get) Token: 0x06006D79 RID: 28025 RVA: 0x00334D11 File Offset: 0x00332F11
		public SPBlockedSolutionCollection BlockedSolutions
		{
			get
			{
				return new SPBlockedSolutionCollection(this, this.blockedSolutions);
			}
		}

		// Token: 0x06006D7A RID: 28026 RVA: 0x00334D20 File Offset: 0x00332F20
		internal bool IsUserSolutionAllowListEnabled()
		{
			bool flag;
			SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<bool>(base.Farm, "UserSolutionAllowListEnabled", out flag);
			return flag;
		}

		// Token: 0x17001F0A RID: 7946
		// (get) Token: 0x06006D7B RID: 28027 RVA: 0x00334D41 File Offset: 0x00332F41
		// (set) Token: 0x06006D7C RID: 28028 RVA: 0x00334D49 File Offset: 0x00332F49
		public bool AlwaysRecycleAppDomains
		{
			get
			{
				return this.alwaysRecycleAppDomains;
			}
			set
			{
				this.alwaysRecycleAppDomains = value;
			}
		}

		// Token: 0x17001F0B RID: 7947
		// (get) Token: 0x06006D7D RID: 28029 RVA: 0x00334D52 File Offset: 0x00332F52
		public IList<SPProxyOperationType> ProxyOperationTypes
		{
			get
			{
				return this.proxyOperationTypes;
			}
		}

		// Token: 0x17001F0C RID: 7948
		// (get) Token: 0x06006D7E RID: 28030 RVA: 0x00334D5A File Offset: 0x00332F5A
		// (set) Token: 0x06006D7F RID: 28031 RVA: 0x00334D62 File Offset: 0x00332F62
		public SPUserCodeTypeDefinitionCheckLevel TypeDefinitionCheckLevel
		{
			get
			{
				return this.levelOfTypeDefinitionCheck;
			}
			set
			{
				this.levelOfTypeDefinitionCheck = value;
			}
		}

		// Token: 0x17001F0D RID: 7949
		// (get) Token: 0x06006D80 RID: 28032 RVA: 0x00334D6B File Offset: 0x00332F6B
		public IList<SPUserCodeTypeDefinition> TypeDefinitions
		{
			get
			{
				return this.listOfTypeDefinitions;
			}
		}

		// Token: 0x06006D81 RID: 28033 RVA: 0x00334D74 File Offset: 0x00332F74
		public static string GetSolutionSignatureFromFile(string filePath)
		{
			SPUserCodeService.CheckPermission();
			if (!File.Exists(filePath))
			{
				throw new FileNotFoundException();
			}
			string solutionSignatureFromFile;
			using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				solutionSignatureFromFile = SPUserCodeService.GetSolutionSignatureFromFile(array);
			}
			return solutionSignatureFromFile;
		}

		// Token: 0x06006D82 RID: 28034 RVA: 0x00334DDC File Offset: 0x00332FDC
		internal static string GetSolutionSignatureFromFile(byte[] contents)
		{
			SPUserCodeService.CheckPermission();
			return SPUserCodeService.CalculateSolutionSignatureFromBytes(contents);
		}

		// Token: 0x06006D83 RID: 28035 RVA: 0x00334DEC File Offset: 0x00332FEC
		internal static string CalculateSolutionSignatureFromBytes(byte[] solutionBytes)
		{
			SHA256Managed sha256Managed = new SHA256Managed();
			sha256Managed.TransformFinalBlock(solutionBytes, 0, solutionBytes.Length);
			return Convert.ToBase64String(sha256Managed.Hash);
		}

		// Token: 0x06006D84 RID: 28036 RVA: 0x00334E16 File Offset: 0x00333016
		internal void RebuildChildren()
		{
			this.BuildTiers();
			this.BuildResourceMeasures();
			this.BuildLoadBalancer();
			this.BuildSolutionValidators();
			base.Update();
		}

		// Token: 0x06006D85 RID: 28037 RVA: 0x00334E38 File Offset: 0x00333038
		private void BuildLoadBalancer()
		{
			this.DeleteChildren<SPUserCodeLoadBalancerProvider>();
			SPUserCodeLoadBalancerProvider spuserCodeLoadBalancerProvider = new SPUserCodePopularityLoadBalancerProvider(SPConstants.DefaultLocalObjectName, this);
			spuserCodeLoadBalancerProvider.Update();
			this.LoadBalancer = spuserCodeLoadBalancerProvider;
		}

		// Token: 0x06006D86 RID: 28038 RVA: 0x00334E64 File Offset: 0x00333064
		private void BuildResourceMeasures()
		{
			this.DeleteChildren<SPResourceMeasure>();
			this.BuildResourceMeasure(SPResourceMeasureConstants.CpuExecutionTime, 0.1, 200.0, 60.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.PercentProcessorTime, 0.0, 85.0, 100.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.IdlePercentProcessorTime, 0.0, 100.0, 10.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.ProcessVirtualBytes, 100000000.0, 1000000000.0, 4000000000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.ProcessHandleCount, 500.0, 10000.0, 5000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.ProcessThreadCount, 10.0, 10000.0, 200.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.ProcessIOBytes, 0.0, 10000000.0, 100000000.0, new SPSolutionResourceUsageAggregatorTimeWeightedMean());
			this.BuildResourceMeasure(SPResourceMeasureConstants.ProcessCPUCycles, 10000000000.0, 100000000000.0, 100000000000.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.AbnormalTerminationCount, 0.0, 1.0, 1.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.CriticalExceptionsCount, 0.0, 10.0, 3.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.UnhandledExceptionsCount, 0.0, 50.0, 3.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.UnresponsiveProcessCount, 0.0, 2.0, 1.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.InvocationCount, 0.0, 100.0, 100.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.SharePointDatabaseQueryTime, 0.1, 20.0, 60.0, new SPSolutionResourceUsageAggregatorSum());
			this.BuildResourceMeasure(SPResourceMeasureConstants.SharePointDatabaseQueryCount, 0.0, 400.0, 100.0, new SPSolutionResourceUsageAggregatorSum());
		}

		// Token: 0x06006D87 RID: 28039 RVA: 0x003350FC File Offset: 0x003332FC
		private void BuildResourceMeasure(string name, double minimumThreshold, double resourcesPerPoint, double resourceAbsoluteLimit, SPSolutionResourceUsageAggregator aggregator)
		{
			SPResourceMeasure spresourceMeasure = this.ResourceMeasures.Add(name);
			spresourceMeasure.MinimumThreshold = minimumThreshold;
			spresourceMeasure.ResourcesPerPoint = resourcesPerPoint;
			spresourceMeasure.AbsoluteLimit = resourceAbsoluteLimit;
			spresourceMeasure.SetAggregatorType(aggregator);
			spresourceMeasure.Update();
		}

		// Token: 0x06006D88 RID: 28040 RVA: 0x0033513C File Offset: 0x0033333C
		private void DeleteChildren<T>() where T : SPPersistedObject
		{
			SPUserCodeService.SPPersistedObjectCollection sppersistedObjectCollection = new SPUserCodeService.SPPersistedObjectCollection(this);
			foreach (SPPersistedObject sppersistedObject in sppersistedObjectCollection)
			{
				if (sppersistedObject is T)
				{
					sppersistedObject.Delete();
				}
			}
		}

		// Token: 0x06006D89 RID: 28041 RVA: 0x00335194 File Offset: 0x00333394
		private void BuildTiers()
		{
			this.DeleteChildren<SPUserCodeExecutionTier>();
			this.BuildTier(SPConstants.DefaultLocalObjectName, 2147483647.0);
		}

		// Token: 0x06006D8A RID: 28042 RVA: 0x003351B0 File Offset: 0x003333B0
		private void BuildTier(string name, double max)
		{
			SPUserCodeExecutionTier spuserCodeExecutionTier = this.Tiers.Add(name);
			spuserCodeExecutionTier.ResourceMaxValue = max;
			spuserCodeExecutionTier.Update();
		}

		// Token: 0x06006D8B RID: 28043 RVA: 0x003351D7 File Offset: 0x003333D7
		private void BuildSolutionValidators()
		{
			this.DeleteChildren<SPSolutionValidator>();
		}

		// Token: 0x06006D8C RID: 28044 RVA: 0x003351DF File Offset: 0x003333DF
		internal void UpdateValidatorsHash()
		{
			if (this.solutionValidators != null)
			{
				this.SolutionValidatorsHash = this.solutionValidators.ComputeHash();
				base.Update();
			}
		}

		// Token: 0x06006D8D RID: 28045 RVA: 0x00335200 File Offset: 0x00333400
		private static void CheckPermission()
		{
			if (SPFarm.Joined && !SPFarm.Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x17001F0E RID: 7950
		// (get) Token: 0x06006D8E RID: 28046 RVA: 0x0033522B File Offset: 0x0033342B
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001F0F RID: 7951
		// (get) Token: 0x06006D8F RID: 28047 RVA: 0x0033522F File Offset: 0x0033342F
		// (set) Token: 0x06006D90 RID: 28048 RVA: 0x00335232 File Offset: 0x00333432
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

		// Token: 0x17001F10 RID: 7952
		// (get) Token: 0x06006D91 RID: 28049 RVA: 0x00335234 File Offset: 0x00333434
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001F11 RID: 7953
		// (get) Token: 0x06006D92 RID: 28050 RVA: 0x00335237 File Offset: 0x00333437
		// (set) Token: 0x06006D93 RID: 28051 RVA: 0x0033523A File Offset: 0x0033343A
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

		// Token: 0x06006D94 RID: 28052 RVA: 0x0033523C File Offset: 0x0033343C
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006D95 RID: 28053 RVA: 0x0033523F File Offset: 0x0033343F
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908345U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			return true;
		}

		// Token: 0x06006D96 RID: 28054 RVA: 0x00335257 File Offset: 0x00333457
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908346U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006D97 RID: 28055 RVA: 0x00335277 File Offset: 0x00333477
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908528U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006D98 RID: 28056 RVA: 0x00335297 File Offset: 0x00333497
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006D99 RID: 28057 RVA: 0x0033529C File Offset: 0x0033349C
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908529U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				SPUserCodeService.PurgeDiffernce<SPUserCodeExecutionTier>(info.Children, service.Tiers);
				SPUserCodeService.PurgeDiffernce<SPResourceMeasure>(info.Children, service.ResourceMeasures);
				SPUserCodeService.PurgeDiffernce<SPSolutionValidator>(info.Children, service.SolutionValidators);
				info.MergeSPPersistedObjectState(service);
				service.Update();
			}
			return true;
		}

		// Token: 0x06006D9A RID: 28058 RVA: 0x0033531C File Offset: 0x0033351C
		private static void PurgeDiffernce<T>(SPBackupRestoreObjectCollection minuendSet, SPPersistedChildCollection<T> subtrahendSet) where T : SPPersistedObject
		{
			foreach (T t in subtrahendSet)
			{
				bool flag = false;
				foreach (object obj in minuendSet)
				{
					SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
					if (spbackupRestoreObject.IBackupRestore is T && string.Compare(spbackupRestoreObject.IBackupRestore.Name, t.Name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					t.Delete();
				}
			}
		}

		// Token: 0x06006D9B RID: 28059 RVA: 0x003353EC File Offset: 0x003335EC
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908530U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				foreach (SPServiceInstance spserviceInstance in service.Instances)
				{
					SPUserCodeServiceInstance spuserCodeServiceInstance = (SPUserCodeServiceInstance)spserviceInstance;
					if (spuserCodeServiceInstance.Status == SPObjectStatus.Online)
					{
						try
						{
							spuserCodeServiceInstance.Stop();
							spuserCodeServiceInstance.Start();
						}
						catch (Exception ex)
						{
							SPUserCodeTracing.SendTraceTag(1701930294U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Exception trying to restart the user code service on machine {0}\n{1}", new object[]
							{
								spuserCodeServiceInstance.Server.Name,
								ex.ToString()
							});
						}
					}
				}
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006D9C RID: 28060 RVA: 0x003354CC File Offset: 0x003336CC
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			Verify.ArgumentNotNullTag(1717908531U, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("UserCodeServiceInstanceDescription", new object[0]));
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x17001F12 RID: 7954
		// (get) Token: 0x06006D9D RID: 28061 RVA: 0x0033551C File Offset: 0x0033371C
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004027 RID: 16423
		internal const string SolutionHashFieldName = "SolutionHash";

		// Token: 0x04004028 RID: 16424
		internal const string SolutionIdFieldName = "SolutionId";

		// Token: 0x04004029 RID: 16425
		internal const string UserSolutionAllowListEnabledPropertyName = "UserSolutionAllowListEnabled";

		// Token: 0x0400402A RID: 16426
		internal const string UserSolutionAllowListIdPropertyName = "UserSolutionAllowListId";

		// Token: 0x0400402B RID: 16427
		internal const string UserSolutionAllowListSiteIdPropertyName = "UserSolutionAllowListSiteId";

		// Token: 0x0400402C RID: 16428
		private const string executionHostURI = "SPUCExecutionHost";

		// Token: 0x0400402D RID: 16429
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPUserCodeLoadBalancerProvider loadBalancer;

		// Token: 0x0400402E RID: 16430
		private SPUserCodeExecutionTierCollection tiers;

		// Token: 0x0400402F RID: 16431
		private SPResourceMeasureCollection resourceMeasures;

		// Token: 0x04004030 RID: 16432
		[Persisted]
		private bool useLocalServerOnly;

		// Token: 0x04004031 RID: 16433
		[Persisted]
		private int dataAggregationInterval = 60;

		// Token: 0x04004032 RID: 16434
		[Persisted]
		private int resourceUsageRetentionDays = 14;

		// Token: 0x04004033 RID: 16435
		[Persisted]
		private int workerProcessRecycleTime = 180;

		// Token: 0x04004034 RID: 16436
		[Persisted]
		private int workerProcessExecutionTimeout = 30;

		// Token: 0x04004035 RID: 16437
		[Persisted]
		private int servicePort = 32846;

		// Token: 0x04004036 RID: 16438
		[Persisted]
		private string aspNetRootFolder;

		// Token: 0x04004037 RID: 16439
		[Persisted]
		private string securityPolicyFileCore;

		// Token: 0x04004038 RID: 16440
		private SPSolutionValidatorCollection solutionValidators;

		// Token: 0x04004039 RID: 16441
		[Persisted]
		private string solutionValidatorsHash;

		// Token: 0x0400403A RID: 16442
		[Persisted]
		private Dictionary<string, SPBlockedSolution> blockedSolutions = new Dictionary<string, SPBlockedSolution>();

		// Token: 0x0400403B RID: 16443
		[Persisted]
		private bool alwaysRecycleAppDomains;

		// Token: 0x0400403C RID: 16444
		[Persisted]
		private List<SPProxyOperationType> proxyOperationTypes = new List<SPProxyOperationType>();

		// Token: 0x0400403D RID: 16445
		[Persisted]
		private SPUserCodeTypeDefinitionCheckLevel levelOfTypeDefinitionCheck;

		// Token: 0x0400403E RID: 16446
		[Persisted]
		private List<SPUserCodeTypeDefinition> listOfTypeDefinitions = new List<SPUserCodeTypeDefinition>();

		// Token: 0x02000A40 RID: 2624
		private sealed class SPPersistedObjectCollection : SPPersistedChildCollection<SPPersistedObject>
		{
			// Token: 0x06006D9E RID: 28062 RVA: 0x0033551F File Offset: 0x0033371F
			internal SPPersistedObjectCollection(SPPersistedObject obj)
				: base(obj)
			{
			}
		}
	}
}
