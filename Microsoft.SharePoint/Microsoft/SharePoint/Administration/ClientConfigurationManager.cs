using System;
using System.Configuration;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B21 RID: 2849
	internal static class ClientConfigurationManager
	{
		// Token: 0x06007A29 RID: 31273 RVA: 0x00385CC0 File Offset: 0x00383EC0
		public static Configuration OpenClientConfiguration(string filePath)
		{
			return ClientConfigurationManager.OpenClientConfiguration(filePath, null);
		}

		// Token: 0x06007A2A RID: 31274 RVA: 0x00385CCC File Offset: 0x00383ECC
		public static Configuration OpenClientConfiguration(string filePath, string locationSubPath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
			exeConfigurationFileMap.ExeConfigFilename = Path.Combine(filePath, "client.config");
			Configuration configuration;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
				}
			}
			catch
			{
				throw;
			}
			return configuration;
		}

		// Token: 0x0400454A RID: 17738
		private const string ConfigurationFilename = "client.config";
	}
}
