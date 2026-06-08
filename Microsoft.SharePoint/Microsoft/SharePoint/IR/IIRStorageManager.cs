using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCD RID: 7117
	internal interface IIRStorageManager
	{
		// Token: 0x06011A2F RID: 72239
		IRCollection CollectionCreate(IRCollection iRCollection);

		// Token: 0x06011A30 RID: 72240
		void CollectionDelete(Guid collectionId);

		// Token: 0x06011A31 RID: 72241
		bool CollectionExists(string compositeKey);

		// Token: 0x06011A32 RID: 72242
		IRCollection CollectionRead(Guid collectionId);

		// Token: 0x06011A33 RID: 72243
		Collection<IRCollection> CollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort);

		// Token: 0x06011A34 RID: 72244
		IRCollection CollectionUpdate(IRCollection iRCollection);

		// Token: 0x06011A35 RID: 72245
		IRCollection CollectionUpsert(IRCollection iRCollection);

		// Token: 0x06011A36 RID: 72246
		IRReference ReferenceCreate(IRReference iRReference);

		// Token: 0x06011A37 RID: 72247
		void ReferenceDelete(Guid ReferenceId);

		// Token: 0x06011A38 RID: 72248
		bool ReferenceExists(string compositeKey);

		// Token: 0x06011A39 RID: 72249
		IRReference ReferenceRead(Guid referenceId);

		// Token: 0x06011A3A RID: 72250
		Collection<IRReference> ReferenceReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

		// Token: 0x06011A3B RID: 72251
		IRReference ReferenceUpdate(IRReference iRReference);

		// Token: 0x06011A3C RID: 72252
		IRReference ReferenceUpsert(IRReference iRReference);

		// Token: 0x06011A3D RID: 72253
		IRReferenceCollection ReferenceCollectionCreate(IRReferenceCollection iRReferenceCollection);

		// Token: 0x06011A3E RID: 72254
		void ReferenceCollectionDelete(Guid ReferenceCollectionId);

		// Token: 0x06011A3F RID: 72255
		bool ReferenceCollectionExists(string compositeKey);

		// Token: 0x06011A40 RID: 72256
		IRReferenceCollection ReferenceCollectionRead(Guid referenceCollectionId);

		// Token: 0x06011A41 RID: 72257
		Collection<IRReferenceCollection> ReferenceCollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort);

		// Token: 0x06011A42 RID: 72258
		IRReferenceCollection ReferenceCollectionUpdate(IRReferenceCollection iRReferenceCollection);

		// Token: 0x06011A43 RID: 72259
		IRReferenceCollection ReferenceCollectionUpsert(IRReferenceCollection iRReferenceCollection);
	}
}
