using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ItemFieldConnectorId : ItemFieldConnector
{
	internal override void SetPropertyFromXml(SPListItem item, XPathNavigator node, ListField fieldInformation, Document document)
	{
	}
}
