using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWorkflowActionsElement : SPElementDefinition
{
	public static string RootTag => "WorkflowActions";

	public string ActionsXML => base.XmlDefinition.InnerXml;

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
	}
}
