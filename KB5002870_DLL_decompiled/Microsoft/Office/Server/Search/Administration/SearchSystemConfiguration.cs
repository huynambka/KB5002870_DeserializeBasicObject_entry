using System;
using System.Configuration;
using System.Management;
using System.Security.Principal;
using System.ServiceModel.Activation.Configuration;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SearchSystemConfiguration
{
	internal static void ConfigurePortSharingService()
	{
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
		if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
		{
			return;
		}
		NTAccount nTAccount = new NTAccount("WSS_WPG");
		try
		{
			SecurityIdentifier sid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			Configuration configuration = OpenSMSvcHostConfig();
			if (configuration != null)
			{
				ConfigureNetTcpSection(configuration, null, 50);
				AddAllowedNetTcpUser(configuration, sid);
				configuration.Save();
			}
		}
		catch
		{
		}
	}

	internal static Configuration OpenSMSvcHostConfig()
	{
		string text = null;
		WqlObjectQuery query = new WqlObjectQuery("SELECT * FROM Win32_Service WHERE Name = 'NetTcpPortSharing'");
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(query);
		ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
		if (managementObjectCollection.Count >= 1)
		{
			foreach (ManagementObject item in managementObjectCollection)
			{
				text = (string)item.GetPropertyValue("PathName");
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
				exeConfigurationFileMap.ExeConfigFilename = text + ".config";
				return ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
			}
		}
		return null;
	}

	internal static void ConfigureNetTcpSection(Configuration config, int? listenBacklog = null, int? maxPendingAccepts = null, int? maxPendingConnections = null, TimeSpan? receiveTimeout = null, bool? teredoEnabled = null)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (config.SectionGroups["system.serviceModel.activation"] is ServiceModelActivationSectionGroup serviceModelActivationSectionGroup && serviceModelActivationSectionGroup.Sections["net.tcp"] is NetTcpSection netTcpSection)
		{
			if (receiveTimeout.HasValue)
			{
				netTcpSection.ReceiveTimeout = receiveTimeout.Value;
			}
			if (listenBacklog.HasValue)
			{
				netTcpSection.ListenBacklog = listenBacklog.Value;
			}
			if (maxPendingConnections.HasValue)
			{
				netTcpSection.MaxPendingConnections = maxPendingConnections.Value;
			}
			if (maxPendingAccepts.HasValue)
			{
				netTcpSection.MaxPendingAccepts = maxPendingAccepts.Value;
			}
			if (teredoEnabled.HasValue)
			{
				netTcpSection.TeredoEnabled = teredoEnabled.Value;
			}
		}
	}

	internal static void AddAllowedNetTcpUser(Configuration config, SecurityIdentifier sid)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (sid == null)
		{
			throw new ArgumentNullException("sid");
		}
		if (config.SectionGroups["system.serviceModel.activation"] is ServiceModelActivationSectionGroup serviceModelActivationSectionGroup && serviceModelActivationSectionGroup.Sections["net.tcp"] is NetTcpSection netTcpSection)
		{
			SecurityIdentifierElement element = new SecurityIdentifierElement(sid);
			netTcpSection.AllowAccounts.Add(element);
		}
	}
}
