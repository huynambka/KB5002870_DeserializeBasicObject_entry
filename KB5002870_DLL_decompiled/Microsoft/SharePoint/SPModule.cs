using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPModule
{
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPModulePropertyBag
	{
		private string m_strName;

		private SPPropertyBag m_properties;

		public string this[string strKey]
		{
			get
			{
				return m_properties[m_strName + strKey];
			}
			set
			{
				m_properties[m_strName + strKey] = value;
			}
		}

		internal SPModulePropertyBag(SPModule module)
		{
			m_strName = module.Name;
			m_properties = module.ParentWeb.Properties;
		}

		public void Update()
		{
			m_properties.Update();
		}
	}

	private string m_strName;

	private string m_strUrl;

	private bool m_fEnabled;

	private SPWeb m_web;

	private SPModulePropertyBag m_properties;

	public string Name => m_strName;

	public string Url => m_strUrl;

	public bool Enabled
	{
		get
		{
			return m_fEnabled;
		}
		set
		{
			if (value != m_fEnabled)
			{
				m_web.Request.EnableModule(m_web.Url, m_strName, value);
				m_fEnabled = value;
			}
		}
	}

	public SPWeb ParentWeb => m_web;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.NestedClass)]
	public SPModulePropertyBag Properties
	{
		get
		{
			if (m_properties == null)
			{
				m_properties = new SPModulePropertyBag(this);
			}
			return m_properties;
		}
	}

	internal SPModule(SPWeb web, string strName, string strUrl, bool enabled)
	{
		m_strName = strName;
		m_strUrl = strUrl;
		m_fEnabled = enabled;
		m_web = web;
	}

	internal static void ActivateFromFeature(SPFeatureDefinition featdef, XmlNode xnModule, SPWeb web)
	{
		string outerXml = xnModule.OuterXml;
		web.AllowUnsafeUpdates = true;
		ISPEnableModuleCallback enableModuleCallback = featdef.SPFeatureDefinitionContext.GetEnableModuleCallback(featdef);
		string bstrSetupDirectory;
		string bstrFeatureDirectory;
		if (enableModuleCallback != null)
		{
			bstrSetupDirectory = enableModuleCallback.GetTemplatePath();
			bstrFeatureDirectory = enableModuleCallback.GetTemplateRelativePathForFeature();
		}
		else
		{
			bstrSetupDirectory = Path.Combine(featdef.SetupFullPath, "Template");
			bstrFeatureDirectory = Path.Combine("Features", featdef.DirectoryName);
		}
		bool forceUnghost = featdef.ForceUnghost;
		web.Request.EnableModuleFromXml(bstrSetupDirectory, bstrFeatureDirectory, web.Url, outerXml, forceUnghost, enableModuleCallback);
	}
}
