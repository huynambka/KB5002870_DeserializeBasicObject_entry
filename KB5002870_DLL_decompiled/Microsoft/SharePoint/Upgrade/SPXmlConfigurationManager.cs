using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPXmlConfigurationManager
{
	private const string XmlFilter = "*.xml";

	private const string ConfigUpgradeFolderPath = "CONFIG\\Upgrade";

	private static object s_xmlConfigurationManagerCurrentVersion;

	private static object s_xmlConfigurationManagerPreviousVersion;

	private int m_iCompatibilityLevel;

	private string m_strXmlConfigurationFolderPath;

	private List<SPXmlConfiguration> m_lstXmlConfigurations;

	private ConcurrentDictionary<string, List<SPXmlConfiguration>> m_dictXmlConfigurations;

	private SPLog m_log;

	internal static SPXmlConfigurationManager InstancePreviousVersion
	{
		get
		{
			if (s_xmlConfigurationManagerPreviousVersion == null)
			{
				SPXmlConfigurationManager sPXmlConfigurationManager = new SPXmlConfigurationManager();
				sPXmlConfigurationManager.m_iCompatibilityLevel = 14;
				Interlocked.CompareExchange(ref s_xmlConfigurationManagerPreviousVersion, sPXmlConfigurationManager, null);
			}
			return (SPXmlConfigurationManager)s_xmlConfigurationManagerPreviousVersion;
		}
	}

	internal static SPXmlConfigurationManager InstanceCurrentVersion
	{
		get
		{
			if (s_xmlConfigurationManagerCurrentVersion == null)
			{
				SPXmlConfigurationManager sPXmlConfigurationManager = new SPXmlConfigurationManager();
				sPXmlConfigurationManager.m_iCompatibilityLevel = 15;
				Interlocked.CompareExchange(ref s_xmlConfigurationManagerCurrentVersion, sPXmlConfigurationManager, null);
			}
			return (SPXmlConfigurationManager)s_xmlConfigurationManagerCurrentVersion;
		}
	}

	internal SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	internal string XmlConfigurationFolderPath
	{
		get
		{
			if (m_strXmlConfigurationFolderPath == null)
			{
				m_strXmlConfigurationFolderPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("CONFIG\\Upgrade", m_iCompatibilityLevel);
			}
			return m_strXmlConfigurationFolderPath;
		}
	}

	private ConcurrentDictionary<string, List<SPXmlConfiguration>> XmlConfigurationFileDictionary
	{
		get
		{
			if (m_dictXmlConfigurations == null)
			{
				m_dictXmlConfigurations = new ConcurrentDictionary<string, List<SPXmlConfiguration>>();
			}
			return m_dictXmlConfigurations;
		}
	}

	private List<SPXmlConfiguration> XmlConfigurationFiles
	{
		get
		{
			if (m_lstXmlConfigurations == null)
			{
				List<SPXmlConfiguration> list = new List<SPXmlConfiguration>();
				new FileIOPermission(FileIOPermissionAccess.Read, XmlConfigurationFolderPath).Assert();
				bool flag;
				try
				{
					flag = Directory.Exists(XmlConfigurationFolderPath);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (flag)
				{
					Log.DebugTag(2459348u, "Reading xml configuration files from " + XmlConfigurationFolderPath);
					new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, XmlConfigurationFolderPath).Assert();
					string[] files;
					try
					{
						files = Directory.GetFiles(XmlConfigurationFolderPath, "*.xml");
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					SPXmlConfiguration sPXmlConfiguration = null;
					for (int i = 0; i < files.Length; i++)
					{
						if (files[i].EndsWith(".xml", ignoreCase: true, CultureInfo.InvariantCulture))
						{
							sPXmlConfiguration = null;
							try
							{
								sPXmlConfiguration = new SPXmlConfiguration(files[i]);
							}
							catch (Exception exception)
							{
								Log.ErrorTag(2459349u, "Exception thrown during xml configuration file load", exception);
							}
							if (sPXmlConfiguration != null && sPXmlConfiguration.IsValid)
							{
								Log.DebugTag(2459350u, string.Format(CultureInfo.InvariantCulture, "Loaded xml configuration file: {0}.", new object[1] { files[i] }));
								list.Add(sPXmlConfiguration);
							}
							else
							{
								Log.ErrorTag(2459351u, string.Format(CultureInfo.InvariantCulture, "Skipped invalid xml configuration file: {0}.", new object[1] { files[i] }));
							}
						}
					}
				}
				if (list.Count == 0)
				{
					Log.DebugTag(2459352u, "No xml configuration files loaded.");
				}
				Interlocked.CompareExchange(ref m_lstXmlConfigurations, list, null);
			}
			return m_lstXmlConfigurations;
		}
	}

	internal static SPXmlConfigurationManager GetInstanceByCompatibilityLevel(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return InstancePreviousVersion;
		}
		return InstanceCurrentVersion;
	}

	internal List<SPXmlConfiguration> SelectXmlConfigurations(string strXPath)
	{
		if (!XmlConfigurationFileDictionary.TryGetValue(strXPath, out var value))
		{
			value = new List<SPXmlConfiguration>();
			foreach (SPXmlConfiguration xmlConfigurationFile in XmlConfigurationFiles)
			{
				if (xmlConfigurationFile.SelectSingleNode(strXPath, SPXmlConfiguration.XmlNamespaceManager) != null)
				{
					value.Add(xmlConfigurationFile);
				}
			}
			XmlConfigurationFileDictionary[strXPath] = value;
		}
		return value;
	}

	internal void Invalidate()
	{
		m_log = null;
		m_lstXmlConfigurations = null;
		m_dictXmlConfigurations = null;
	}
}
