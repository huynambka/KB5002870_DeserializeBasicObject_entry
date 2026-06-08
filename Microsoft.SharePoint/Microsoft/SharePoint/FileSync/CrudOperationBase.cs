using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003441 RID: 13377
	internal abstract class CrudOperationBase : ICrudOperation
	{
		// Token: 0x0601F30E RID: 127758 RVA: 0x00AB9704 File Offset: 0x00AB7904
		protected CrudOperationBase(WriteMode WriteMode)
		{
			this.WriteMode = WriteMode;
		}

		// Token: 0x1700A0C6 RID: 41158
		// (get) Token: 0x0601F30F RID: 127759 RVA: 0x00AB9713 File Offset: 0x00AB7913
		// (set) Token: 0x0601F310 RID: 127760 RVA: 0x00AB971B File Offset: 0x00AB791B
		public WriteMode WriteMode { get; set; }

		// Token: 0x0601F311 RID: 127761
		public abstract SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext);

		// Token: 0x0601F312 RID: 127762 RVA: 0x00AB9724 File Offset: 0x00AB7924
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
				ULS.SendTraceTag(4485262U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: ResourceID[{0}], ParentResourceID[{1}]", new object[] { change.ResourceID, change.ParentResourceID });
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
				ULS.SendTraceTag(4571227U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: Invalid Command: {0}", new object[] { change.WriteMode });
				throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: Invalid Command");
			}
			if (change.ItemType != SyncItemType.Document && change.ItemType != SyncItemType.Folder)
			{
				ULS.SendTraceTag(4485263U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: Invalid ItemType: {0}", new object[] { change.ItemType });
				throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: record.ItemType");
			}
			if ((change.WriteMode != WriteMode.Create || !string.IsNullOrEmpty(change.ResourceID)) && string.IsNullOrEmpty(change.ETag))
			{
				ULS.SendTraceTag(4485264U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudOperationBase.ValidateAndNormalizeInputs: MissingETag. ResourceID:{0}; WriteModeL:{1}", new object[] { change.ResourceID, change.WriteMode });
				throw new SyncInvalidOperationException("ValidateAndNormalizeInputs: record.ETag");
			}
			return change;
		}
	}
}
