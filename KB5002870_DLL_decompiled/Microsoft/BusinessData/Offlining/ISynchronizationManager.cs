using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface ISynchronizationManager
{
	bool WorkOffline { get; set; }

	void PopulateCache(IView view, ILobSystemInstance lobSystemInstance, Identity identity);

	void PopulateCache(string entityNamespace, string entityName, string viewName, ILobSystemInstance lobSystemInstance, Identity identity);

	void PopulateCache(IEntity thisEntity, IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance);

	void PopulateCache(IEntity destinationEntity, EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	Identity ResolveIdentity(Guid temporaryId);

	Identity ResolveIdentity(Identity identity);

	IOperation GetOperation(int operationId);

	IOperationCollection GetOperations();

	IProgressSummary GetOperationExecutionSummary();

	IEnumerator<IEntityInstance> GetAllInstancesInError(IView view);

	IOperationCollection GetAllOperationsInError();
}
