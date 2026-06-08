using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B4 RID: 12468
	internal class SPXmlConfigurationManager
	{
		// Token: 0x17009B56 RID: 39766
		// (get) Token: 0x0601E38D RID: 123789 RVA: 0x00A76B10 File Offset: 0x00A74D10
		internal static SPXmlConfigurationManager InstancePreviousVersion
		{
			get
			{
				if (SPXmlConfigurationManager.s_xmlConfigurationManagerPreviousVersion == null)
				{
					Interlocked.CompareExchange(ref SPXmlConfigurationManager.s_xmlConfigurationManagerPreviousVersion, new SPXmlConfigurationManager
					{
						m_iCompatibilityLevel = 14
					}, null);
				}
				return (SPXmlConfigurationManager)SPXmlConfigurationManager.s_xmlConfigurationManagerPreviousVersion;
			}
		}

		// Token: 0x17009B57 RID: 39767
		// (get) Token: 0x0601E38E RID: 123790 RVA: 0x00A76B4C File Offset: 0x00A74D4C
		internal static SPXmlConfigurationManager InstanceCurrentVersion
		{
			get
			{
				if (SPXmlConfigurationManager.s_xmlConfigurationManagerCurrentVersion == null)
				{
					Interlocked.CompareExchange(ref SPXmlConfigurationManager.s_xmlConfigurationManagerCurrentVersion, new SPXmlConfigurationManager
					{
						m_iCompatibilityLevel = 15
					}, null);
				}
				return (SPXmlConfigurationManager)SPXmlConfigurationManager.s_xmlConfigurationManagerCurrentVersion;
			}
		}

		// Token: 0x17009B58 RID: 39768
		// (get) Token: 0x0601E38F RID: 123791 RVA: 0x00A76B85 File Offset: 0x00A74D85
		internal SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x17009B59 RID: 39769
		// (get) Token: 0x0601E390 RID: 123792 RVA: 0x00A76BA6 File Offset: 0x00A74DA6
		internal string XmlConfigurationFolderPath
		{
			get
			{
				if (this.m_strXmlConfigurationFolderPath == null)
				{
					this.m_strXmlConfigurationFolderPath = SPUtility.GetVersionedGenericSetupPath("CONFIG\\Upgrade", this.m_iCompatibilityLevel);
				}
				return this.m_strXmlConfigurationFolderPath;
			}
		}

		// Token: 0x17009B5A RID: 39770
		// (get) Token: 0x0601E391 RID: 123793 RVA: 0x00A76BCC File Offset: 0x00A74DCC
		private ConcurrentDictionary<string, List<SPXmlConfiguration>> XmlConfigurationFileDictionary
		{
			get
			{
				if (this.m_dictXmlConfigurations == null)
				{
					this.m_dictXmlConfigurations = new ConcurrentDictionary<string, List<SPXmlConfiguration>>();
				}
				return this.m_dictXmlConfigurations;
			}
		}

		// Token: 0x17009B5B RID: 39771
		// (get) Token: 0x0601E392 RID: 123794 RVA: 0x00A76BE8 File Offset: 0x00A74DE8
		private List<SPXmlConfiguration> XmlConfigurationFiles
		{
			get
			{
				if (this.m_lstXmlConfigurations == null)
				{
					List<SPXmlConfiguration> list = new List<SPXmlConfiguration>();
					new FileIOPermission(FileIOPermissionAccess.Read, this.XmlConfigurationFolderPath).Assert();
					bool flag;
					try
					{
						flag = Directory.Exists(this.XmlConfigurationFolderPath);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (flag)
					{
						this.Log.DebugTag(2459348U, "Reading xml configuration files from " + this.XmlConfigurationFolderPath);
						new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, this.XmlConfigurationFolderPath).Assert();
						string[] files;
						try
						{
							files = Directory.GetFiles(this.XmlConfigurationFolderPath, "*.xml");
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						SPXmlConfiguration spxmlConfiguration = null;
						for (int i = 0; i < files.Length; i++)
						{
							if (files[i].EndsWith(".xml", true, CultureInfo.InvariantCulture))
							{
								spxmlConfiguration = null;
								try
								{
									spxmlConfiguration = new SPXmlConfiguration(files[i]);
								}
								catch (Exception ex)
								{
									this.Log.ErrorTag(2459349U, "Exception thrown during xml configuration file load", ex);
								}
								if (spxmlConfiguration != null && spxmlConfiguration.IsValid)
								{
									this.Log.DebugTag(2459350U, string.Format(CultureInfo.InvariantCulture, "Loaded xml configuration file: {0}.", new object[] { files[i] }));
									list.Add(spxmlConfiguration);
								}
								else
								{
									this.Log.ErrorTag(2459351U, string.Format(CultureInfo.InvariantCulture, "Skipped invalid xml configuration file: {0}.", new object[] { files[i] }));
								}
							}
						}
					}
					if (list.Count == 0)
					{
						this.Log.DebugTag(2459352U, "No xml configuration files loaded.");
					}
					Interlocked.CompareExchange<List<SPXmlConfiguration>>(ref this.m_lstXmlConfigurations, list, null);
				}
				return this.m_lstXmlConfigurations;
			}
		}

		// Token: 0x0601E393 RID: 123795 RVA: 0x00A76DA8 File Offset: 0x00A74FA8
		internal static SPXmlConfigurationManager GetInstanceByCompatibilityLevel(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return SPXmlConfigurationManager.InstancePreviousVersion;
			}
			return SPXmlConfigurationManager.InstanceCurrentVersion;
		}

		// Token: 0x0601E394 RID: 123796 RVA: 0x00A76DBC File Offset: 0x00A74FBC
		internal List<SPXmlConfiguration> SelectXmlConfigurations(string strXPath)
		{
			List<SPXmlConfiguration> list;
			if (!this.XmlConfigurationFileDictionary.TryGetValue(strXPath, out list))
			{
				list = new List<SPXmlConfiguration>();
				foreach (SPXmlConfiguration spxmlConfiguration in this.XmlConfigurationFiles)
				{
					if (spxmlConfiguration.SelectSingleNode(strXPath, SPXmlConfiguration.XmlNamespaceManager) != null)
					{
						list.Add(spxmlConfiguration);
					}
				}
				this.XmlConfigurationFileDictionary[strXPath] = list;
			}
			return list;
		}

		// Token: 0x0601E395 RID: 123797 RVA: 0x00A76E44 File Offset: 0x00A75044
		internal void Invalidate()
		{
			this.m_log = null;
			this.m_lstXmlConfigurations = null;
			this.m_dictXmlConfigurations = null;
		}

		// Token: 0x040192CB RID: 103115
		private const string XmlFilter = "*.xml";

		// Token: 0x040192CC RID: 103116
		private const string ConfigUpgradeFolderPath = "CONFIG\\Upgrade";

		// Token: 0x040192CD RID: 103117
		private static object s_xmlConfigurationManagerCurrentVersion;

		// Token: 0x040192CE RID: 103118
		private static object s_xmlConfigurationManagerPreviousVersion;

		// Token: 0x040192CF RID: 103119
		private int m_iCompatibilityLevel;

		// Token: 0x040192D0 RID: 103120
		private string m_strXmlConfigurationFolderPath;

		// Token: 0x040192D1 RID: 103121
		private List<SPXmlConfiguration> m_lstXmlConfigurations;

		// Token: 0x040192D2 RID: 103122
		private ConcurrentDictionary<string, List<SPXmlConfiguration>> m_dictXmlConfigurations;

		// Token: 0x040192D3 RID: 103123
		private SPLog m_log;
	}
}
