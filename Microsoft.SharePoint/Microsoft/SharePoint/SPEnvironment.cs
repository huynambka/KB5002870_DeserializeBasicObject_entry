using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x0200135B RID: 4955
	internal static class SPEnvironment
	{
		// Token: 0x17003BC3 RID: 15299
		// (get) Token: 0x0600C616 RID: 50710 RVA: 0x004FCF9C File Offset: 0x004FB19C
		public static string GraphEndpointHost
		{
			get
			{
				return SPEnvironment.m_graphEndpointHost.Value;
			}
		}

		// Token: 0x17003BC4 RID: 15300
		// (get) Token: 0x0600C617 RID: 50711 RVA: 0x004FCFA8 File Offset: 0x004FB1A8
		public static string SubstrateEndpointHost
		{
			get
			{
				return "substrate.office.com";
			}
		}

		// Token: 0x17003BC5 RID: 15301
		// (get) Token: 0x0600C618 RID: 50712 RVA: 0x004FCFAF File Offset: 0x004FB1AF
		public static string MRUEndpointHost
		{
			get
			{
				return SPEnvironment.m_mruEndpointHost.Value;
			}
		}

		// Token: 0x17003BC6 RID: 15302
		// (get) Token: 0x0600C619 RID: 50713 RVA: 0x004FCFBB File Offset: 0x004FB1BB
		public static bool IsMediaServiceSupported
		{
			get
			{
				return SPEnvironment.m_isMediaServiceSupported.Value;
			}
		}

		// Token: 0x17003BC7 RID: 15303
		// (get) Token: 0x0600C61A RID: 50714 RVA: 0x004FCFC7 File Offset: 0x004FB1C7
		internal static bool IsSpo
		{
			get
			{
				return SPFarm.IsSPO;
			}
		}

		// Token: 0x17003BC8 RID: 15304
		// (get) Token: 0x0600C61B RID: 50715 RVA: 0x004FCFCE File Offset: 0x004FB1CE
		internal static bool IsBlackForest
		{
			get
			{
				return SPEnvironment.Name == "blackforest";
			}
		}

		// Token: 0x17003BC9 RID: 15305
		// (get) Token: 0x0600C61C RID: 50716 RVA: 0x004FCFDF File Offset: 0x004FB1DF
		private static string Name
		{
			get
			{
				return SPEnvironment.m_name.Value;
			}
		}

		// Token: 0x0600C61D RID: 50717 RVA: 0x004FCFEC File Offset: 0x004FB1EC
		private static string GetGraphEndpointHost()
		{
			string empty = string.Empty;
			string name = SPEnvironment.Name;
			string text;
			switch (text = name)
			{
			case "blackforest":
				return "graph.microsoft.de";
			case "edog":
			case "o365test":
				return "graph.microsoft-ppe.com";
			case "gallatin":
				return "microsoftgraph.chinacloudapi.cn ";
			case "prod":
			case "prodbubble":
				return "graph.microsoft.com";
			}
			ULS.SendTraceTag(25236041U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to determine Graph endpoint for environment '{0}'", new object[] { name });
			return empty;
		}

		// Token: 0x0600C61E RID: 50718 RVA: 0x004FD0E4 File Offset: 0x004FB2E4
		private static string GetMruEndpointHost()
		{
			string empty = string.Empty;
			string name = SPEnvironment.Name;
			string text;
			switch (text = name)
			{
			case "edog":
				return "https://ocws.edog.officeapps.live.com";
			case "o365test":
			case "gallatin":
			case "blackforest":
			case "prod":
			case "prodbubble":
			case "DProd":
				return "https://ocws.officeapps.live.com";
			}
			ULS.SendTraceTag(36282379U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to determine MRU endpoint for environment '{0}'", new object[] { name });
			return empty;
		}

		// Token: 0x0600C61F RID: 50719 RVA: 0x004FD1DC File Offset: 0x004FB3DC
		private static bool GetIsMediaServiceSupported()
		{
			string name = SPEnvironment.Name;
			return !string.IsNullOrEmpty(name) && name != "gallatin";
		}

		// Token: 0x0600C620 RID: 50720 RVA: 0x004FD204 File Offset: 0x004FB404
		private static string GetName()
		{
			string text = string.Empty;
			string text2 = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\Directory"))
			{
				if (registryKey != null)
				{
					text2 = registryKey.GetValue("ConfigurationPath", null) as string;
				}
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				text2 = text2.ToLower();
				string fileName = Path.GetFileName(text2);
				if (fileName.StartsWith("client_") && fileName.EndsWith(".config"))
				{
					text = fileName.Substring("client_".Length, fileName.Length - "client_".Length - ".config".Length);
				}
			}
			return text;
		}

		// Token: 0x0400748D RID: 29837
		private const string Environment_BlackForest = "blackforest";

		// Token: 0x0400748E RID: 29838
		private const string Environment_EDog = "edog";

		// Token: 0x0400748F RID: 29839
		private const string Environment_Gallatin = "gallatin";

		// Token: 0x04007490 RID: 29840
		private const string Environment_O365Test = "o365test";

		// Token: 0x04007491 RID: 29841
		private const string Environment_Prod = "prod";

		// Token: 0x04007492 RID: 29842
		private const string Environment_ProdBubble = "prodbubble";

		// Token: 0x04007493 RID: 29843
		private const string MossRegistryRoot = "SOFTWARE\\Microsoft\\Office Server\\16.0";

		// Token: 0x04007494 RID: 29844
		private const string SubstrateEndpointHost_Prod = "substrate.office.com";

		// Token: 0x04007495 RID: 29845
		private static readonly Lazy<string> m_graphEndpointHost = new Lazy<string>(new Func<string>(SPEnvironment.GetGraphEndpointHost));

		// Token: 0x04007496 RID: 29846
		private static readonly Lazy<string> m_mruEndpointHost = new Lazy<string>(new Func<string>(SPEnvironment.GetMruEndpointHost));

		// Token: 0x04007497 RID: 29847
		private static readonly Lazy<bool> m_isMediaServiceSupported = new Lazy<bool>(new Func<bool>(SPEnvironment.GetIsMediaServiceSupported));

		// Token: 0x04007498 RID: 29848
		private static readonly Lazy<string> m_name = new Lazy<string>(new Func<string>(SPEnvironment.GetName));
	}
}
