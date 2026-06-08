using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class MetadataWebServiceApplicationBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
{
	internal MetadataWebServiceApplicationBackupBehaviorAttribute()
	{
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		CommonUtilities.ConfirmNotNull(args, "args");
		MetadataWebServiceApplication metadataWebServiceApplication = ((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication as MetadataWebServiceApplication;
		if ((SPPersistedObject)(object)metadataWebServiceApplication != (SPPersistedObject)null)
		{
			bool isFarmSelected = ((SPBackupRestoreInformation)args).Self.IsFarmSelected;
			metadataWebServiceApplication.DatabaseMapper.LogRestore(isFarmSelected);
		}
		return true;
	}
}
