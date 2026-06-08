using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebConfigWebServerAction : SPWebServerAction
{
	private XmlDocument m_xdLayoutsWebConfig;

	private XmlDocument m_xdWPResourcesWebConfig;

	private XmlDocument m_xdIsapiWebConfig;

	private bool m_bLayoutsWebConfigModified;

	private bool m_bWPResourcesWebConfigModified;

	private bool m_bIsapiWebConfigModified;

	private XmlDocument m_xdConfigWebConfig;

	private bool m_bConfigWebConfigModified;

	protected static string LayoutsWebConfigPath => SPUtility.AppendPathSeparator(Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath()) + "web.config";

	protected static string IsapiWebConfigPath => SPUtility.AppendPathSeparator(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("isapi")) + "web.config";

	protected static string WPResourcesWebConfigPath => SPUtility.AppendPathSeparator(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath("wpresources")) + "web.config";

	protected static string ConfigWebConfigPath => SPUtility.AppendPathSeparator(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH)) + "web.config";

	protected XmlDocument ConfigWebConfig
	{
		get
		{
			if (m_xdConfigWebConfig == null)
			{
				string configWebConfigPath = ConfigWebConfigPath;
				FileInfo fileInfo = new FileInfo(configWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2458584u, string.Format(CultureInfo.InvariantCulture, "Config Web Config is found at {0}", new object[1] { configWebConfigPath }));
					m_xdConfigWebConfig = new XmlDocument();
					m_xdConfigWebConfig.Load(configWebConfigPath);
				}
				else
				{
					base.Log.ErrorTag(2458585u, string.Format(CultureInfo.InvariantCulture, "Config Web Config could not be found: {0}", new object[1] { configWebConfigPath }));
				}
			}
			return m_xdConfigWebConfig;
		}
	}

	protected XmlDocument LayoutsWebConfig
	{
		get
		{
			if (m_xdLayoutsWebConfig == null)
			{
				string layoutsWebConfigPath = LayoutsWebConfigPath;
				FileInfo fileInfo = new FileInfo(layoutsWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2458586u, string.Format(CultureInfo.InvariantCulture, "Layouts Web Config is found at {0}", new object[1] { layoutsWebConfigPath }));
					m_xdLayoutsWebConfig = new XmlDocument();
					m_xdLayoutsWebConfig.Load(layoutsWebConfigPath);
				}
				else
				{
					base.Log.ErrorTag(2458587u, string.Format(CultureInfo.InvariantCulture, "Layouts Web Config could not be found: {0}", new object[1] { layoutsWebConfigPath }));
				}
			}
			return m_xdLayoutsWebConfig;
		}
	}

	protected XmlDocument IsapiWebConfig
	{
		get
		{
			if (m_xdIsapiWebConfig == null)
			{
				string isapiWebConfigPath = IsapiWebConfigPath;
				FileInfo fileInfo = new FileInfo(isapiWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2458588u, string.Format(CultureInfo.InvariantCulture, "Isapi Web Config is found at {0}", new object[1] { isapiWebConfigPath }));
					m_xdIsapiWebConfig = new XmlDocument();
					m_xdIsapiWebConfig.Load(isapiWebConfigPath);
				}
				else
				{
					base.Log.ErrorTag(2458589u, string.Format(CultureInfo.InvariantCulture, "Isapi Web Config could not be found: {0}", new object[1] { isapiWebConfigPath }));
				}
			}
			return m_xdIsapiWebConfig;
		}
	}

	protected XmlDocument WPResourcesWebConfig
	{
		get
		{
			if (m_xdWPResourcesWebConfig == null)
			{
				string wPResourcesWebConfigPath = WPResourcesWebConfigPath;
				FileInfo fileInfo = new FileInfo(wPResourcesWebConfigPath);
				if (fileInfo.Exists)
				{
					base.Log.DebugTag(2458590u, string.Format(CultureInfo.InvariantCulture, "Resource Web Config is found at {0}", new object[1] { wPResourcesWebConfigPath }));
					m_xdWPResourcesWebConfig = new XmlDocument();
					m_xdWPResourcesWebConfig.Load(wPResourcesWebConfigPath);
				}
				else
				{
					base.Log.ErrorTag(2458591u, string.Format(CultureInfo.InvariantCulture, "Resource Web Config could not be found: {0}", new object[1] { wPResourcesWebConfigPath }));
				}
			}
			return m_xdWPResourcesWebConfig;
		}
	}

	protected bool LayoutsWebConfigModified
	{
		get
		{
			return m_bLayoutsWebConfigModified;
		}
		set
		{
			m_bLayoutsWebConfigModified = value;
		}
	}

	protected bool IsapiWebConfigModified
	{
		get
		{
			return m_bIsapiWebConfigModified;
		}
		set
		{
			m_bIsapiWebConfigModified = value;
		}
	}

	protected bool WPResourcesWebConfigModified
	{
		get
		{
			return m_bWPResourcesWebConfigModified;
		}
		set
		{
			m_bWPResourcesWebConfigModified = value;
		}
	}

	protected bool ConfigWebConfigModified
	{
		get
		{
			return m_bConfigWebConfigModified;
		}
		set
		{
			m_bConfigWebConfigModified = value;
		}
	}

	public override void Commit()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			if (LayoutsWebConfigModified)
			{
				LayoutsWebConfig.Save(LayoutsWebConfigPath);
			}
			if (IsapiWebConfigModified)
			{
				IsapiWebConfig.Save(IsapiWebConfigPath);
			}
			if (WPResourcesWebConfigModified)
			{
				WPResourcesWebConfig.Save(WPResourcesWebConfigPath);
			}
			if (ConfigWebConfigModified)
			{
				ConfigWebConfig.Save(ConfigWebConfigPath);
			}
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (LayoutsWebConfigModified && !administrationOperation.DoSaveXmlDocument(LayoutsWebConfig.InnerXml, LayoutsWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { LayoutsWebConfigPath }));
			}
			if (IsapiWebConfigModified && !administrationOperation.DoSaveXmlDocument(IsapiWebConfig.InnerXml, IsapiWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { IsapiWebConfigPath }));
			}
			if (WPResourcesWebConfigModified && !administrationOperation.DoSaveXmlDocument(WPResourcesWebConfig.InnerXml, WPResourcesWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { WPResourcesWebConfigPath }));
			}
			if (ConfigWebConfigModified && !administrationOperation.DoSaveXmlDocument(ConfigWebConfig.InnerXml, ConfigWebConfigPath))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[1] { ConfigWebConfigPath }));
			}
		}
		base.Commit();
	}

	public override void Rollback()
	{
		base.Rollback();
	}
}
