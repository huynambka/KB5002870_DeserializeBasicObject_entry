using System;
using System.Configuration;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class ClientConfigurationManager
{
	private const string ConfigurationFilename = "client.config";

	public static Configuration OpenClientConfiguration(string filePath)
	{
		return OpenClientConfiguration(filePath, null);
	}

	public static Configuration OpenClientConfiguration(string filePath, string locationSubPath)
	{
		if (filePath == null)
		{
			throw new ArgumentNullException("filePath");
		}
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		exeConfigurationFileMap.ExeConfigFilename = Path.Combine(filePath, "client.config");
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				return ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
			}
		}
		catch
		{
			throw;
		}
	}
}
