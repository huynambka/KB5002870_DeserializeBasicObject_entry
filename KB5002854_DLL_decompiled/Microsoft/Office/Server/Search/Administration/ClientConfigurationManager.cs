using System;
using System.Configuration;
using System.IO;

namespace Microsoft.Office.Server.Search.Administration;

internal static class ClientConfigurationManager
{
	private const string ConfigurationFilename = "client.config";

	internal static Configuration OpenClientConfiguration(string filePath)
	{
		return OpenClientConfiguration(filePath, null);
	}

	internal static Configuration OpenClientConfiguration(string filePath, string locationSubPath)
	{
		if (filePath == null)
		{
			throw new ArgumentNullException("filePath");
		}
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		exeConfigurationFileMap.ExeConfigFilename = Path.Combine(filePath, "client.config");
		return ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
	}
}
