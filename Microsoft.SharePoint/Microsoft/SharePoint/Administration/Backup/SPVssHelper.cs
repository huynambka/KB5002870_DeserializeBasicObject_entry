using System;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C97 RID: 3223
	internal static class SPVssHelper
	{
		// Token: 0x06008A3D RID: 35389 RVA: 0x003D2C98 File Offset: 0x003D0E98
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

		// Token: 0x06008A3E RID: 35390 RVA: 0x003D2CF8 File Offset: 0x003D0EF8
		private static void RemoveRegistryKeys()
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}", true);
			if (registryKey != null)
			{
				Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}");
				registryKey.Close();
			}
		}

		// Token: 0x06008A3F RID: 35391 RVA: 0x003D2D30 File Offset: 0x003D0F30
		public static void CreateWssWriterServiceInConfigDB()
		{
			SPFarm local = SPFarm.Local;
			SPWriterServiceInstance.LogWssWriterEvents("Entering CreateWssWriterServiceInConfigDB", 0);
			if (local.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName) == null)
			{
				SPWriterService spwriterService = new SPWriterService(SPConstants.VssWriterServiceName, local);
				SPApplicationPool applicationPool = SPAdministrationWebApplication.Local.ApplicationPool;
				SPProcessIdentity processIdentity = spwriterService.ProcessIdentity;
				processIdentity.Username = applicationPool.Username;
				processIdentity.CurrentIdentityType = applicationPool.CurrentIdentityType;
				spwriterService.ProcessIdentity.IsCredentialUpdateEnabled = false;
				spwriterService.ProcessIdentity.IsCredentialDeploymentEnabled = false;
				spwriterService.Update();
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving CreateWssWriterServiceInConfigDB", 0);
		}

		// Token: 0x06008A40 RID: 35392 RVA: 0x003D2DC8 File Offset: 0x003D0FC8
		public static void EnsureWssWriterServiceInstanceOnLocalServer()
		{
			SPWriterServiceInstance.LogWssWriterEvents("Entering EnsureWssWriterServiceInstanceOnLocalServer", 0);
			SPFarm local = SPFarm.Local;
			SPServer local2 = SPServer.Local;
			SPWriterService value = local.Services.GetValue<SPWriterService>(SPConstants.VssWriterServiceName);
			if (value != null && SPWriterServiceInstance.Local == null)
			{
				SPWriterServiceInstance spwriterServiceInstance = new SPWriterServiceInstance(string.Empty, local2, value);
				local2.ServiceInstances.Ensure(spwriterServiceInstance);
				SPWindowsServiceInstance.Enable(SPConstants.VssWriterServiceName, true);
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving EnsureWssWriterServiceInstanceOnLocalServer", 0);
		}

		// Token: 0x06008A41 RID: 35393 RVA: 0x003D2E43 File Offset: 0x003D1043
		public static bool StartWssWriter()
		{
			SPVssHelper.AddRegistryKeys();
			SPVssHelper.CreateWssWriterServiceInConfigDB();
			SPVssHelper.EnsureWssWriterServiceInstanceOnLocalServer();
			SPWriterServiceInstance.Local.Provision();
			return true;
		}

		// Token: 0x06008A42 RID: 35394 RVA: 0x003D2E5F File Offset: 0x003D105F
		public static bool StopWssWriter()
		{
			SPVssHelper.RemoveRegistryKeys();
			SPVssHelper.EnsureWssWriterServiceInstanceOnLocalServer();
			SPWriterServiceInstance.Local.Unprovision();
			return true;
		}

		// Token: 0x04004DD6 RID: 19926
		internal const string applicationRegKeyPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\WindowsServerBackup\\Application Support\\{da452614-4858-5e53-a512-38aab25c61ad}";

		// Token: 0x04004DD7 RID: 19927
		internal const string applicationIdentifierName = "Application Identifier";

		// Token: 0x04004DD8 RID: 19928
		internal const string useSameVssContextName = "UseSameVssContext";
	}
}
