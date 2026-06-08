using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebConfigIisSiteAction : SPIisWebSiteWssAction
{
	private XmlDocument m_xdAppWebConfig;

	private XmlDocument m_xdAppWPResourcesWebConfig;

	private bool m_bAppWebConfigModified;

	private bool m_bAppWPResourcesWebConfigModified;

	protected string AppWebConfigPath
	{
		get
		{
			string text = null;
			return SPUtility.AppendPathSeparator(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString()) + "web.config";
		}
	}

	protected string AppWPResourcesWebConfigPath
	{
		get
		{
			string text = null;
			return SPUtility.AppendPathSeparator(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString()) + SPUtility.AppendPathSeparator("wpresources") + "web.config";
		}
	}

	protected XmlDocument AppWebConfig
	{
		get
		{
			if (m_xdAppWebConfig == null)
			{
				string appWebConfigPath = AppWebConfigPath;
				FileInfo fileInfo = new FileInfo(appWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2467143u, string.Format(CultureInfo.InvariantCulture, "Application Web Config for this IIS site ({0}) is found at {1}.", new object[2]
					{
						base.IisWebSite.InstanceId,
						appWebConfigPath
					}));
					m_xdAppWebConfig = new XmlDocument();
					m_xdAppWebConfig.Load(appWebConfigPath);
				}
				else
				{
					base.Log.ErrorTag(2467144u, string.Format(CultureInfo.InvariantCulture, "Application Web Config for this IIS site ({0}) could not be found at {1}.", new object[2]
					{
						base.IisWebSite.InstanceId,
						appWebConfigPath
					}));
				}
			}
			return m_xdAppWebConfig;
		}
	}

	protected XmlDocument AppWPResourcesWebConfig
	{
		get
		{
			if (m_xdAppWPResourcesWebConfig == null)
			{
				string appWPResourcesWebConfigPath = AppWPResourcesWebConfigPath;
				FileInfo fileInfo = new FileInfo(appWPResourcesWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2467145u, string.Format(CultureInfo.InvariantCulture, "Application Resource Web Config for this IIS site ({0}) is found at {1}.", new object[2]
					{
						base.IisWebSite.InstanceId,
						appWPResourcesWebConfigPath
					}));
					m_xdAppWPResourcesWebConfig = new XmlDocument();
					using XmlTextReader xmlTextReader = new XmlTextReader(appWPResourcesWebConfigPath);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					m_xdAppWPResourcesWebConfig.Load(xmlTextReader);
				}
				else
				{
					base.Log.ErrorTag(2467146u, string.Format(CultureInfo.InvariantCulture, "Application Resource Web Config for this IIS site ({0}) could not be found at {1}.", new object[2]
					{
						base.IisWebSite.InstanceId,
						appWPResourcesWebConfigPath
					}));
				}
			}
			return m_xdAppWPResourcesWebConfig;
		}
	}

	protected bool AppWebConfigModified
	{
		get
		{
			return m_bAppWebConfigModified;
		}
		set
		{
			m_bAppWebConfigModified = value;
		}
	}

	protected bool AppWPResourcesWebConfigModified
	{
		get
		{
			return m_bAppWPResourcesWebConfigModified;
		}
		set
		{
			m_bAppWPResourcesWebConfigModified = value;
		}
	}

	public override void Commit()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			if (AppWebConfigModified)
			{
				AppWebConfig.Save(AppWebConfigPath);
			}
			if (AppWPResourcesWebConfigModified)
			{
				AppWPResourcesWebConfig.Save(AppWPResourcesWebConfigPath);
			}
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (AppWebConfigModified && !administrationOperation.DoSaveXmlDocument(AppWebConfig.InnerXml, AppWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { AppWebConfigPath }));
			}
			if (AppWPResourcesWebConfigModified && !administrationOperation.DoSaveXmlDocument(AppWPResourcesWebConfig.InnerXml, AppWPResourcesWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { AppWPResourcesWebConfigPath }));
			}
		}
		base.Commit();
	}

	public override void Rollback()
	{
		base.Rollback();
	}
}
