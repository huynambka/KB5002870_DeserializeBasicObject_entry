using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002306 RID: 8966
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRibbonPopulateQueryCommand : SPRibbonCommand
	{
		// Token: 0x06016032 RID: 90162 RVA: 0x0086AF8E File Offset: 0x0086918E
		public SPRibbonPopulateQueryCommand(string commandId, string getMenuXmlFunctionName)
			: this(commandId, getMenuXmlFunctionName, null)
		{
		}

		// Token: 0x06016033 RID: 90163 RVA: 0x0086AF99 File Offset: 0x00869199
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
}
