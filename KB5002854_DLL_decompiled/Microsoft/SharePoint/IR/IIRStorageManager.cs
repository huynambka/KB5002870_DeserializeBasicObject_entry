using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.IR;

internal interface IIRStorageManager
{
	IRCollection CollectionCreate(IRCollection iRCollection);

	void CollectionDelete(Guid collectionId);

	bool CollectionExists(string compositeKey);

	IRCollection CollectionRead(Guid collectionId);

	Collection<IRCollection> CollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort);

	IRCollection CollectionUpdate(IRCollection iRCollection);

	IRCollection CollectionUpsert(IRCollection iRCollection);

	IRReference ReferenceCreate(IRReference iRReference);

	void ReferenceDelete(Guid ReferenceId);

	bool ReferenceExists(string compositeKey);

	IRReference ReferenceRead(Guid referenceId);

	Collection<IRReference> ReferenceReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

	IRReference ReferenceUpdate(IRReference iRReference);

	IRReference ReferenceUpsert(IRReference iRReference);

	IRReferenceCollection ReferenceCollectionCreate(IRReferenceCollection iRReferenceCollection);

	void ReferenceCollectionDelete(Guid ReferenceCollectionId);

	bool ReferenceCollectionExists(string compositeKey);

	IRReferenceCollection ReferenceCollectionRead(Guid referenceCollectionId);

	Collection<IRReferenceCollection> ReferenceCollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort);

	IRReferenceCollection ReferenceCollectionUpdate(IRReferenceCollection iRReferenceCollection);

	IRReferenceCollection ReferenceCollectionUpsert(IRReferenceCollection iRReferenceCollection);
}
