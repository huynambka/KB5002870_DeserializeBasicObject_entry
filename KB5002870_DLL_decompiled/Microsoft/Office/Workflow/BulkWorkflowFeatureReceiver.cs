using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BulkWorkflowFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties != null)
		{
			object parent = properties.Feature.Parent;
			SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
			if (!(val is SPAdministrationWebApplication))
			{
				PolicyConfigService.EnsureJobDefinitionDefaultSchedule(val, "BulkWorkflow");
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		BulkWorkflowWIJD value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<BulkWorkflowWIJD>(BulkWorkflowWIJD.BulkWorkflowJobName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
