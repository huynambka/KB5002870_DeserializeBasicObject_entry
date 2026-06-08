using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
internal class AddDirectInvokeHeader : SPWebConfigIisSiteAction
{
	public override string Description => "Add X-MS-InvokeApp header for interoperability with Windows 8 and Internet Explorer 10.";

	public override void Upgrade()
	{
		EnsureCustomHeader("X-MS-InvokeApp", "1; RequireReadOnly");
	}

	private void EnsureCustomHeader(string headerName, string defaultValue)
	{
		string text = "configuration/system.webServer/httpProtocol/customHeaders";
		string xpath = text + "/add[@name='" + headerName + "']";
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode(xpath);
		if (xmlNode == null)
		{
			XmlElement xmlElement = base.AppWebConfig.CreateElement("add");
			xmlElement.SetAttribute("name", headerName);
			xmlElement.SetAttribute("value", defaultValue);
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument(text, base.AppWebConfig, xmlElement);
			base.AppWebConfigModified = true;
		}
	}
}
