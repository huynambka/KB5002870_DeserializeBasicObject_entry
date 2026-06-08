using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Discovery;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ExportEventReceiver : SPItemEventReceiver
{
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemDeleting(properties);
		if (properties != null && properties.ListItem != null)
		{
			try
			{
				Export export = new Export(properties.ListItem);
				export.ParentCase.CaseStatistics.DecrementExportStatusCount(export.Status);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1860948u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Export item deletion threw argument exception");
			}
		}
	}
}
