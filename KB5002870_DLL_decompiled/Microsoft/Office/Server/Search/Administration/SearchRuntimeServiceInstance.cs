using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using System.Xml;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.IO;
using Microsoft.Ceres.HostController.WcfClient;
using Microsoft.Ceres.HostController.WcfTypes;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("1743C12F-E276-4C5A-97EE-044248DE8D7A")]
[ReadPerformanceCounterPrivilege]
[StartEventTraceSessionPrivilege]
public sealed class SearchRuntimeServiceInstance : SPWindowsServiceInstance
{
	private const short HostControllerBasePort = 17000;

	private const string FirewallRuleName = "SharePoint Search";

	private const short FirewallRangeStart = 16500;

	private const short FirewallRangeEnd = 16519;

	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchRuntimeService_TypeName_Text);

	internal static SearchRuntimeServiceInstance Local
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)SPServer.Local)
			{
				return null;
			}
			return ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchRuntimeServiceInstance>();
		}
	}

	public long RepositoryVersion
	{
		get
		{
			WcfHostControllerClient val = null;
			try
			{
				val = SearchTopologyUtils.ConnectHostController(((SPServiceInstance)this).Server.Address, TimeSpan.FromSeconds(2.0), TimeSpan.FromSeconds(1.0));
				return ((IRepositoryVersionManagement)val.HostController).GetRepositoryVersion();
			}
			catch (EndpointNotFoundException)
			{
				return -1L;
			}
			finally
			{
				if (val != null)
				{
					val.Dispose();
				}
			}
		}
	}

	public string HostControllerURL => $"net.tcp://{((SPServiceInstance)this).Server.Address}/ceres/hostcontroller/nettcp";

	public Guid SearchServiceInstanceId => ((SPPersistedObject)SearchServiceInstance.GetInstance(((SPPersistedObject)((SPServiceInstance)this).Server).Name)).Id;

	public bool PrimaryHostController
	{
		get
		{
			SearchRuntimeService searchRuntimeService = ((SPServiceInstance)this).Service as SearchRuntimeService;
			if (SearchRuntimeService.CompareHostControllerUrls(searchRuntimeService.PrimaryHostURL, HostControllerURL))
			{
				return true;
			}
			return false;
		}
	}

	public SearchRuntimeServiceInstance()
	{
	}

	public SearchRuntimeServiceInstance(string name, SPServer server, SearchRuntimeService service)
		: base(name, server, (SPWindowsService)(object)service)
	{
	}

	public override void Provision()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
		}
		string hostControllerURL = HostControllerURL;
		SearchRuntimeService service = ((SPServiceInstance)this).Service as SearchRuntimeService;
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null || (int)((SPPersistedObject)service).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_ServiceIsOffline));
		}
		SetPrimaryHostController(ref service, hostControllerURL);
		SPProcessIdentity searchServiceAccount = ((SPWindowsService)service).ProcessIdentity;
		if ((SPPersistedObject)(object)searchServiceAccount == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service.ProcessIdentity");
		}
		string serviceAccountUserName = GetServiceAccountName(service, searchServiceAccount);
		IdentityType serviceAccountIdentityType = SearchAdminUtils.GetIdentityType(serviceAccountUserName);
		if ((int)SPServer.LocalServerRole != 3)
		{
			if ((int)((SPWindowsService)service).ProcessIdentity.CurrentIdentityType != 3 && (int)((SPWindowsService)service).ProcessIdentity.CurrentIdentityType != 10)
			{
				SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceInstance.Provision: update the search service account to DefaultService Account.", delegate
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Invalid comparison between Unknown and I4
					//IL_005a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0061: Invalid comparison between Unknown and I4
					//IL_000f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0015: Invalid comparison between Unknown and I4
					//IL_0069: Unknown result type (might be due to invalid IL or missing references)
					//IL_0070: Invalid comparison between Unknown and I4
					if ((int)serviceAccountIdentityType == 3 && ((int)searchServiceAccount.CurrentIdentityType != 3 || !string.Equals(searchServiceAccount.Username, serviceAccountUserName, StringComparison.InvariantCultureIgnoreCase)))
					{
						searchServiceAccount.CurrentIdentityType = (IdentityType)3;
						searchServiceAccount.Username = serviceAccountUserName;
						((SPPersistedObject)searchServiceAccount).Update();
					}
					else if ((int)serviceAccountIdentityType == 10 && (int)searchServiceAccount.CurrentIdentityType != 10)
					{
						searchServiceAccount.CurrentIdentityType = (IdentityType)10;
						searchServiceAccount.Username = serviceAccountUserName;
						((SPPersistedObject)searchServiceAccount).Update();
					}
				}, delegate
				{
					ref SPProcessIdentity reference = ref searchServiceAccount;
					object obj = ((SPPersistedObject)searchServiceAccount).Clone();
					reference = (SPProcessIdentity)((obj is SPProcessIdentity) ? obj : null);
				});
			}
		}
		else
		{
			SetServerAuthenticationPolicy("Never");
		}
		if ((int)((SPPersistedObject)this).Status != 4)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)4;
			((SPPersistedObject)this).Update();
		}
		if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
		}
		((SPWindowsServiceInstance)this).Stop();
		string defaultSearchDataDirectoryLocation = SearchAdminUtils.DefaultSearchDataDirectoryLocation;
		string installationLocation = SearchAdminUtils.InstallationLocation;
		ConfigureDataDirectoryAcl(defaultSearchDataDirectoryLocation);
		string text = Path.Combine(defaultSearchDataDirectoryLocation, "Settings");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		WriteHostControllerSettings(installationLocation, defaultSearchDataDirectoryLocation, text);
		WriteNodeRunnerSettings(installationLocation, text);
		SetParserServerAcl();
		UpdateNodeConfigurationAppSettings(appSettingsKeyValue: new KeyValuePair<string, string>("RegistryProductName", "Office Server\\16.0\\Search"), configurationFilePath: Path.Combine(installationLocation, "Search\\Resources\\Templates\\queryprocessingcomponent"));
		CreateFirewallRules();
		((SPWindowsServiceInstance)this).Provision();
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)0;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Unprovision()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		SPObjectStatus status = ((SPPersistedObject)this).Status;
		try
		{
			if ((int)((SPPersistedObject)this).Status != 3)
			{
				((SPPersistedObject)this).Status = (SPObjectStatus)3;
				((SPPersistedObject)this).Update();
			}
			if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
			{
				throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
			}
			DeleteFirewallRule();
			((SPWindowsServiceInstance)this).Unprovision();
			if ((int)((SPPersistedObject)this).Status != 1)
			{
				((SPPersistedObject)this).Status = (SPObjectStatus)1;
				((SPPersistedObject)this).Update();
			}
		}
		catch
		{
			ULS.SendTraceTag(2199692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing status of SearchRuntimeServiceInstance back to '{0}'...", ((object)status).ToString());
			try
			{
				if (((SPPersistedObject)this).Status != status)
				{
					((SPPersistedObject)this).Status = status;
					((SPPersistedObject)this).Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2199693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing status of SearchRuntimeServiceInstance '{0}' failed. {1}", ((object)status).ToString(), ex.ToString());
			}
			throw;
		}
	}

	public override void Delete()
	{
		try
		{
			if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)(object)((SPServiceInstance)this).Server)
			{
				TimeSpan timeSpan = TimeSpan.FromMinutes(5.0);
				FileUtils.DeleteDirectory(SearchAdminUtils.DefaultSearchDataDirectoryLocation, (int)timeSpan.TotalMilliseconds);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2199694u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to delete the search data directory {0}: {1}", SearchAdminUtils.DefaultSearchDataDirectoryLocation, ex);
		}
		((SPPersistedObject)this).Delete();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 6 == (int)serverRole;
		}
		return true;
	}

	private string GetServiceAccountName(SearchRuntimeService service, SPProcessIdentity searchServiceAccount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between I4 and Unknown
		string text = null;
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905435u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			text = searchServiceAccount.Username;
		}
		else if ((int)((SPWindowsService)service).ProcessIdentity.CurrentIdentityType == 3 || ((int)SPServer.LocalServerRole != 3 && (int)((SPWindowsService)service).ProcessIdentity.CurrentIdentityType != 3))
		{
			bool flag = true;
			SPProcessAccount defaultServiceAccount = SPFarm.Local.DefaultServiceAccount;
			if (defaultServiceAccount != null)
			{
				text = defaultServiceAccount.LookupName();
				if (!string.IsNullOrEmpty(text))
				{
					flag = false;
				}
				if (!SearchAdminUtils.DisableVirtualAccount)
				{
					IdentityType identityType = SearchAdminUtils.GetIdentityType(text);
					if (10 == (int)identityType)
					{
						text = SearchAdminUtils.GetNTServiceVirtualAccountName(((SPPersistedObject)service).Name);
					}
				}
			}
			if (flag)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchServiceInstance_NonBuiltinAccount));
			}
		}
		else
		{
			text = searchServiceAccount.Username;
		}
		return text;
	}

	private void SetPrimaryHostController(ref SearchRuntimeService service, string localHostControllerNetTcpUrl)
	{
		short num = 0;
		while (5 > num)
		{
			if (string.IsNullOrEmpty(service.PrimaryHostURL))
			{
				try
				{
					service.PrimaryHostURL = localHostControllerNetTcpUrl;
					((SPPersistedObject)service).Update(false);
					break;
				}
				catch (SPUpdatedConcurrencyException)
				{
					if (num >= 5)
					{
						throw;
					}
					service = ((SPPersistedObject)this).Farm.GetObject(((SPPersistedObject)service).Id) as SearchRuntimeService;
				}
			}
			num++;
		}
	}

	private void WriteHostControllerSettings(string installationLocation, string dataDirectoryPath, string settingsDirectory)
	{
		string text = Path.Combine(settingsDirectory, "hostcontroller.ini");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("HostId", ((SPPersistedObject)((SPServiceInstance)this).Server).Id);
		dictionary.Add("RepositoryPath", Path.Combine(dataDirectoryPath, "Repository\\"));
		dictionary.Add("NodePath", Path.Combine(dataDirectoryPath, "Nodes\\"));
		dictionary.Add("RuntimePaths", Path.Combine(installationLocation, "Search\\Runtime\\"));
		dictionary.Add("InstalledAssembliesPaths", Path.Combine(installationLocation, "Search\\Resources\\Bundles\\"));
		dictionary.Add("TemplatePath", Path.Combine(installationLocation, "Search\\Resources\\Templates\\"));
		dictionary.Add("NativeLibraryPath", Path.Combine(installationLocation, "Search\\Native"));
		dictionary.Add("LogFile", Path.Combine(dataDirectoryPath, "Logs\\HostControllerService.log"));
		dictionary.Add("NodePortRangeStart", "17002");
		dictionary.Add("NodePortBlockSize", "20");
		dictionary.Add("AuthorizedGroups", "WSS_WPG;WSS_ADMIN_WPG");
		dictionary.Add("RegistryProductName", "Office Server\\16.0\\Search");
		IDictionary<string, object> dictionary2 = dictionary;
		Configuration config = ConfigurationManager.OpenExeConfiguration(Path.Combine(installationLocation, "Search\\HostController\\hostcontrollerservice.exe"));
		ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(config);
		if (sectionGroup != null)
		{
			foreach (ServiceElement service in sectionGroup.Services.Services)
			{
				foreach (BaseAddressElement baseAddress in service.Host.BaseAddresses)
				{
					baseAddress.BaseAddress = baseAddress.BaseAddress.Replace("localhost", ((SPServiceInstance)this).Server.Address);
				}
			}
		}
		SettingsUtils.WriteSettingsToFile(text, dictionary2);
	}

	private static void WriteNodeRunnerSettings(string installationLocation, string settingsDirectory)
	{
		string text = Path.Combine(settingsDirectory, "noderunner.ini");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("memoryLimitMegabytes", "512");
		dictionary.Add("AuthorizedUsersGroup", "WSS_WPG");
		dictionary.Add("AuthorizedAdministratorsGroup", "WSS_ADMIN_WPG");
		dictionary.Add("RegistryProductName", "Office Server\\16.0\\Search");
		dictionary.Add("ProtectionLevel", "Sign");
		IDictionary<string, object> dictionary2 = dictionary;
		SettingsUtils.WriteSettingsToFile(text, dictionary2);
	}

	private static void SetParserServerAcl()
	{
		NTAccount account = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null).Translate(typeof(NTAccount)) as NTAccount;
		SetDirectoryAcl(Path.Combine(SearchAdminUtils.InstallationLocation, "Search\\ParserServer"), account, FileSystemRights.ReadAndExecute);
	}

	private static void SetDirectoryAcl(string directoryPath, NTAccount account, FileSystemRights fileSystemRights)
	{
		if (!Directory.Exists(directoryPath))
		{
			throw new DirectoryNotFoundException(directoryPath);
		}
		DirectorySecurity accessControl = Directory.GetAccessControl(directoryPath);
		accessControl.AddAccessRule(new FileSystemAccessRule(account, fileSystemRights, InheritanceFlags.ObjectInherit, PropagationFlags.InheritOnly, AccessControlType.Allow));
		accessControl.AddAccessRule(new FileSystemAccessRule(account, fileSystemRights, InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow));
		Directory.SetAccessControl(directoryPath, accessControl);
	}

	private static void SetServerAuthenticationPolicy(string value)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
		RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search", writable: true);
		if (registryKey2 != null)
		{
			registryKey2.SetValue("ServerAuthenticationPolicy", value);
			registryKey2.Close();
		}
	}

	private static void UpdateNodeConfigurationAppSettings(string configurationFilePath, KeyValuePair<string, string> appSettingsKeyValue)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(configurationFilePath))
		{
			xmlDocument.Load(reader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/appSettings");
		if (xmlNode != null)
		{
			XmlElement xmlElement = (XmlElement)xmlNode.SelectSingleNode(string.Format("{0}[@{1}='{2}']", "add", "key", appSettingsKeyValue.Key));
			if (xmlElement != null)
			{
				xmlElement.SetAttribute("value", appSettingsKeyValue.Value);
			}
			else
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement("add");
				xmlElement2.SetAttribute("key", appSettingsKeyValue.Key);
				xmlElement2.SetAttribute("value", appSettingsKeyValue.Value);
				xmlNode.AppendChild(xmlElement2);
			}
			xmlDocument.Save(configurationFilePath);
			return;
		}
		throw new Exception($"{configurationFilePath} file doesn't contain appSettings.");
	}

	private static void ConfigureDataDirectoryAcl(string dataDirectoryPath)
	{
		if (!Directory.Exists(dataDirectoryPath))
		{
			Directory.CreateDirectory(dataDirectoryPath);
			SetDirectoryAcl(dataDirectoryPath, new NTAccount("WSS_WPG"), FileSystemRights.FullControl);
		}
	}

	internal static void CreateFirewallRules()
	{
		List<int> list = new List<int>();
		List<string> addresses = new List<string>();
		for (int i = 16500; i <= 16519; i++)
		{
			list.Add(i);
		}
		FirewallAssistant.CreateOpenTcpPortRule("SharePoint Search", addresses, list, edgeTraversal: false);
	}

	private static void DeleteFirewallRule()
	{
		FirewallAssistant.DeleteRule("SharePoint Search");
	}
}
