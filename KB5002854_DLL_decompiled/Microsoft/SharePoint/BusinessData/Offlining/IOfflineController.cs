using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Offlining;

internal interface IOfflineController
{
	Identity Create(Identity id, IView view, string lobSystemInstance, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, HashCode hash);

	IOfflineEntityInstance Read(IView view, Identity id, ILobSystemInstance lobSystemInstance, out DateTime lastRefreshAt, out AuthoritativeDataStatus status);

	IEntityInstanceEnumerator ReadMultiple(IView view, IList<Identity> identities, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

	IOfflineEntityInstance ReadPrevious(IView view, Identity id, ILobSystemInstance lobSystemInstance, int previousForOperationId);

	IOfflineEntityInstance ReadResulting(IView view, Identity id, ILobSystemInstance lobSystemInstance, int resultOfOperationId, out Guid rowId);

	IOfflineEntityInstance ReadAuthoritative(IView view, Identity id, ILobSystemInstance lobSystemInstance);

	void Update(IView view, Identity id, string lobSystemInstance, bool ignoreConflictDetection, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, byte[] currentHash, HashCode hash);

	void UpdateAuthoritative(IView view, Identity id, string lobSystemInstance, IDictionary<string, Pair<Type, object>> fieldvalues, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associations, DateTime nextRefresh, AuthoritativeDataStatus authoritativeDataStatus, HashCode hash);

	void Delete(IView view, Identity id, string lobSystemInstance, bool ignoreConflicts);

	void DeleteAuthoritative(IView view, Identity id, string lobSystemInstance);

	IEntityInstanceEnumerator Query(IView view, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

	IEntityInstanceEnumerator QueryAssociated(IView targetView, IDictionary<Pair<AssociationInfo, IEntity>, Identity> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

	IEntityInstanceEnumerator QueryAssociatedNonForeignKey(IView targetView, IDictionary<Pair<AssociationInfo, IEntity>, Identity> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool reverse, bool acceptInvalidData);

	IEntityInstanceEnumerator QueryAssociatedNonForeignKeyMultiple(IView targetView, IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> sourceIdentities, IList<Pair<string, UserInputFilter>> filters, ILobSystemInstance lobSystemInstance, bool reverse, bool acceptInvalidData);

	IEntityInstanceEnumerator QueryAssociatedMultiple(IView targetView, IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> sourceIdentities, IList<Pair<string, UserInputFilter>> targetFilters, ILobSystemInstance lobSystemInstance, bool acceptInvalidData);

	IAssociatedIdSetEnumerator EnumerateAssociatedNonForeignKey(IEntity inputEntity, IView outputView, IList<Identity> identities, AssociationInfo association, ILobSystemInstance lobSystemInstance, IList<Pair<string, UserInputFilter>> targetFilters, bool reverse, bool acceptInvalidData);

	void Associate(IList<Pair<IEntity, Identity>> sourceIds, Identity destinationId, AssociationInfo association, string lobSystemInstance);

	void Disassociate(IList<Pair<IEntity, Identity>> sourceIds, Identity destinationId, AssociationInfo association, string lobSystemInstance);

	IList<string> GetFieldNames(IView view);
}
