using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Backup;

internal static class SPVssHelper
{
	internal const string applicationRegKeyPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}";

	internal const string applicationIdentifierName = "Application Identifier";

	internal const string useSameVssContextName = "UseSameVssContext";

	private static void AddRegistryKeys()
	{
		RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}");
		if (registryKey.GetValue("Application Identifier") == null)
		{
			registryKey.SetValue("Application Identifier", "Microsoft SharePoint Foundation");
		}
		if (registryKey.GetValue("UseSameVssContext") == null)
		{
			registryKey.SetValue("UseSameVssContext", 1, RegistryValueKind.DWord);
		}
		registryKey.Close();
	}

	private static void RemoveRegistryKeys()
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}", writable: true);
		if (registryKey != null)
		{
			Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}");
			registryKey.Close();
		}
	}

	public static void CreateWssWriterServiceInConfigDB()
	{
		SPFarm local = SPFarm.Local;
		SPWriterServiceInstance.LogWssWriterEvents("Entering CreateWssWriterServiceInConfigDB", 0);
		if (local.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName) == null)
		{
			SPWriterService sPWriterService = new SPWriterService(SPConstants.VssWriterServiceName, local);
			SPApplicationPool applicationPool = SPAdministrationWebApplication.Local.ApplicationPool;
			SPProcessIdentity processIdentity = sPWriterService.ProcessIdentity;
			processIdentity.Username = applicationPool.Username;
			processIdentity.CurrentIdentityType = applicationPool.CurrentIdentityType;
			sPWriterService.ProcessIdentity.IsCredentialUpdateEnabled = false;
			sPWriterService.ProcessIdentity.IsCredentialDeploymentEnabled = false;
			sPWriterService.Update();
		}
		SPWriterServiceInstance.LogWssWriterEvents("Leaving CreateWssWriterServiceInConfigDB", 0);
	}

	public static void EnsureWssWriterServiceInstanceOnLocalServer()
	{
		SPWriterServiceInstance.LogWssWriterEvents("Entering EnsureWssWriterServiceInstanceOnLocalServer", 0);
		SPFarm local = SPFarm.Local;
		SPServer local2 = SPServer.Local;
		SPWriterService value = local.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName);
		if (value != null && SPWriterServiceInstance.Local == null)
		{
			SPWriterServiceInstance newObj = new SPWriterServiceInstance(string.Empty, local2, value);
			local2.ServiceInstances.Ensure(newObj);
			SPWindowsServiceInstance.Enable(SPConstants.VssWriterServiceName, autoStart: true);
		}
		SPWriterServiceInstance.LogWssWriterEvents("Leaving EnsureWssWriterServiceInstanceOnLocalServer", 0);
	}

	public static bool StartWssWriter()
	{
		AddRegistryKeys();
		CreateWssWriterServiceInConfigDB();
		EnsureWssWriterServiceInstanceOnLocalServer();
		SPWriterServiceInstance.Local.Provision();
		return true;
	}

	public static bool StopWssWriter()
	{
		RemoveRegistryKeys();
		EnsureWssWriterServiceInstanceOnLocalServer();
		SPWriterServiceInstance.Local.Unprovision();
		return true;
	}
}
