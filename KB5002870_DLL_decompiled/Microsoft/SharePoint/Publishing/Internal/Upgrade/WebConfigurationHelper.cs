using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal class WebConfigurationHelper
{
	private SPWebApplication webApplication;

	private XmlDocument webConfigurationXml;

	internal XmlDocument WebConfigurationXml
	{
		get
		{
			if (webConfigurationXml == null)
			{
				webConfigurationXml = new XmlDocument();
				CommonUtilities.LoadXmlString(webConfigurationXml, ApplicationWebConfigurationPath);
			}
			return webConfigurationXml;
		}
	}

	internal string ApplicationWebConfigurationPath => Path.Combine(ApplicationRootDirectoryPath, "web.config");

	internal string ApplicationRootDirectoryPath => webApplication.IisSettings[(SPUrlZone)0].Path.FullName;

	public WebConfigurationHelper(SPWebApplication webApp)
	{
		CommonUtilities.ConfirmNotNull(webApp, "webApp");
		webApplication = webApp;
	}

	internal void Update()
	{
		WebConfigurationXml.Save(ApplicationWebConfigurationPath);
	}
}
