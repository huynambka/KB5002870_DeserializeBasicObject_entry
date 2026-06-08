using System;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public static class SoftDeletionHelper
{
	public static void SoftDelete(PolicyConfigProvider policyConfigProvider, PolicyConfigBase objectToDelete)
	{
		ArgumentValidator.ThrowIfNull("policyConfigProvider", policyConfigProvider);
		ArgumentValidator.ThrowIfNull("objectToDelete", objectToDelete);
		if (!(objectToDelete is PolicyDefinitionConfig) && !(objectToDelete is PolicyBindingConfig) && !(objectToDelete is PolicyRuleConfig))
		{
			throw new NotSupportedException("the object type is not supported: " + objectToDelete.GetType().Name);
		}
		if (ShouldProcess(objectToDelete))
		{
			objectToDelete.ResetChangeTracking();
			PolicyConfigBase originalObject = objectToDelete.Clone();
			objectToDelete.SetMode(Mode.PendingDeletion);
			policyConfigProvider.Save(objectToDelete, originalObject);
		}
	}

	internal static bool ShouldProcess(PolicyConfigBase objectToDelete)
	{
		Mode mode = objectToDelete.GetMode();
		if (mode != Mode.PendingDeletion)
		{
			return mode != Mode.Deleted;
		}
		return false;
	}
}
