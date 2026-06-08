using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonPopulateQueryCommand : SPRibbonCommand
{
	public SPRibbonPopulateQueryCommand(string commandId, string getMenuXmlFunctionName)
		: this(commandId, getMenuXmlFunctionName, null)
	{
	}

	public SPRibbonPopulateQueryCommand(string commandId, string getMenuXmlFunctionName, string enabledStatement)
		: base(commandId, null, enabledStatement)
	{
		if (string.IsNullOrEmpty(getMenuXmlFunctionName))
		{
			throw new ArgumentNullException("getMenuXmlFunctionName");
		}
		base.HandlerStatement = "properties.PopulationXML = " + getMenuXmlFunctionName + "()";
	}
}
