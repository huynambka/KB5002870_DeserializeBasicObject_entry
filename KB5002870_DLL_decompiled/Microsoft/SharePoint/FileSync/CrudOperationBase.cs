using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal abstract class CrudOperationBase : ICrudOperation
{
	public WriteMode WriteMode { get; set; }

	protected CrudOperationBase(WriteMode WriteMode)
	{
		this.WriteMode = WriteMode;
	}

	public abstract SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext);

	protected static SyncChange ValidateAndNormalizeInputs(SyncChange change, WriteMode WriteMode)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(change.ResourceID))
		{
			flag = true;
		}
		else if (!string.IsNullOrEmpty(change.ParentResourceID) && !string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(change.RelationshipName)))
		{
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(4485262u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: ResourceID[{0}], ParentResourceID[{1}]", change.ResourceID, change.ParentResourceID);
			throw new SyncArgumentNullException("Invalid ResourceID|ParentResourceID|RelationshipNameCombination");
		}
		if (!string.IsNullOrEmpty(change.ParentResourceID))
		{
			change.ParentResourceID = SyncUtils.NormalizeGuid(change.ParentResourceID);
		}
		else
		{
			change.ParentResourceID = string.Empty;
		}
		if (!string.IsNullOrEmpty(change.ResourceID))
		{
			change.ResourceID = SyncUtils.NormalizeGuid(change.ResourceID);
		}
		else
		{
			change.ResourceID = string.Empty;
		}
		if (change.WriteMode != WriteMode)
		{
			ULS.SendTraceTag(4571227u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: Invalid Command: {0}", change.WriteMode);
			throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: Invalid Command");
		}
		if (change.ItemType != SyncItemType.Document && change.ItemType != SyncItemType.Folder)
		{
			ULS.SendTraceTag(4485263u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: Invalid ItemType: {0}", change.ItemType);
			throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: record.ItemType");
		}
		if ((change.WriteMode != WriteMode.Create || !string.IsNullOrEmpty(change.ResourceID)) && string.IsNullOrEmpty(change.ETag))
		{
			ULS.SendTraceTag(4485264u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: MissingETag. ResourceID:{0}; WriteModeL:{1}", change.ResourceID, change.WriteMode);
			throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: record.ETag");
		}
		return change;
	}
}
