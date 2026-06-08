using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Offlining;

public interface IOperation
{
	int Id { get; }

	OperationStatus OperationStatus { get; }

	MethodInstanceType MethodInstanceType { get; }

	DateTime LastExecuted { get; }

	DateTime NextRetryAfter { get; }

	Exception LastException { get; }

	int RetryCount { get; }

	IEntity Entity { get; }

	ILobSystemInstance LobSystemInstance { get; }

	Guid ActivityId { get; }

	void Retry();

	void CancelSingleOperation();

	void CancelAllDependentOperations();

	IOperationCollection GetDependentOperations();

	IOperationCollection GetAllDependencies();

	IOperationCollection GetDirectDependencies();
}
