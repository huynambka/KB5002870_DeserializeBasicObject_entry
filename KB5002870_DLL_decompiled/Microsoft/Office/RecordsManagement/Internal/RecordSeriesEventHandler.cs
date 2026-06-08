using System;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[Obsolete("The Record Series is deprecated - use the routing rules list.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RecordSeriesEventHandler : SPItemEventReceiver
{
	private const string strClassName = "Microsoft.Office.RecordsManagement.Internal.RecordSeriesEventHandler";

	private const string strHandlerName = "Records Repository Record Routing";

	public static void EnsureSetup(SPList list)
	{
		throw new InvalidOperationException();
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException();
		}
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
	}
}
