using System;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListTemplateProvisioningEventReceiver : SPListEventReceiver
{
	private const int RecordLibraryTemplateId = 1302;

	internal static readonly string ReceiverName = typeof(ListTemplateProvisioningEventReceiver).Name;

	public override void ListAdded(SPListEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPListEventReceiver)this).ListAdded(properties);
		if (properties.FeatureId == DlcFeatureIds.InPlaceRecords && properties.TemplateId == 1302)
		{
			ULS.SendTraceTag(880440881u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Provisioning a RecordLibrary '{0}'.", properties.ListTitle);
			EventReceiverUtility.RunAndHandleVersionConflicts(properties, delegate(SPList list)
			{
				Records.ConfigureListForAutoDeclarationCoreNoUpdate(list);
			});
			ULS.SendTraceTag(880440882u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Provisioned a RecordLibrary '{0}'.", properties.ListTitle);
		}
	}
}
