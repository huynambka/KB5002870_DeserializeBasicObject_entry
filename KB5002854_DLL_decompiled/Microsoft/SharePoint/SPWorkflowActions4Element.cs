using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWorkflowActions4Element : SPElementDefinition
{
	public static string RootTag => "WorkflowActions4";

	public string ActionsXML => base.XmlDefinition.InnerXml;

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
	}
}
