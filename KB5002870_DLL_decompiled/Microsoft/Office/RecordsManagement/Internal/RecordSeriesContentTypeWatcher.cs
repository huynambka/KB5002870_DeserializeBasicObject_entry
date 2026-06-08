using System;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[Obsolete("The Record Series is deprecated - use the routing rules list.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RecordSeriesContentTypeWatcher : SPListEventReceiver
{
	private const string strClassName = "Microsoft.Office.RecordsManagement.Internal.RecordSeriesContentTypeWatcher";

	private const string strHandlerName = "Records Repository Schema Monitor";

	private const string strProvisionProperty = "_RecordSeriesContentTypeWatcherProvisioned";

	public static void EnsureSetup(SPList list)
	{
		throw new InvalidOperationException();
	}
}
