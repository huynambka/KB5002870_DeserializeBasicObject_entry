using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface IOfflineEntityInstance : IEntityInstance, IInstance, IFieldValueDictionary
{
	bool IsAuthoritative { get; }

	SynchronizationStatus SynchronizationStatus { get; }

	bool HasAssociationErrors { get; }

	IEntityInstance GetAuthoritativeData();

	IEntityInstance GetAuthoritativeData(out IAuthoritativeDataInformation authoritativeDataInformation);

	void RequestRefresh();

	void MakeObsolete();

	IOperation GetFailedOperation();

	IOperation GetLastOperation();

	IOperationCollection GetAssociationOperations();

	IOperationCollection GetFailedAssociationOperations();

	void CancelAllInstanceOperations();

	void GetConflictData(out ConflictData[] conflictData);

	void ReplaceChanges();
}
