using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IEntity : IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	long EstimatedInstanceCount { get; }

	IView GetAssociationView(IAssociation association);

	IView GetSpecificFinderView(string methodInstanceName);

	IView GetDefaultSpecificFinderView();

	IView GetBulkSpecificFinderView(string methodInstanceName);

	IView GetDefaultBulkSpecificFinderView();

	IView GetFinderView(string methodInstanceName);

	IView GetIdentityEnumeratorView();

	IView GetChangedIdentityEnumeratorView();

	IView GetDeletedIdentityEnumeratorView();

	IView GetBulkIdentityEnumeratorView();

	IView GetCreatorView(string methodInstanceName);

	IView GetUpdaterView(string updaterName);

	INamedAssociationDictionary GetDestinationAssociations();

	INamedAssociationDictionary GetSourceAssociations();

	int GetIdentifierCount();

	IIdentifierCollection GetIdentifiers();

	OperationMode GetDefaultOperationMode();

	long[] CheckAccess(Identity[] instanceIdentities, ILobSystemInstance lobSystemInstance);

	byte[] GetSecurityDescriptor(Identity id, ILobSystemInstance lsi);

	Identity Create(IFieldValueDictionary fieldValues, ILobSystemInstance lsi);

	Identity Create(IFieldValueDictionary fieldValues, Identity assignedIdentity, ILobSystemInstance lsi);

	Identity Create(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi);

	Identity Create(IFieldValueDictionary fieldValues, Identity assignedIdentity, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity assignedIdentity, ILobSystemInstance lsi);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity assignedIdentity, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi, OperationMode mode);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity assignedIdentity, ILobSystemInstance lsi, OperationMode mode);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi, OperationMode mode);

	EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity assignedIdentity, AssociationEntityInstancesDictionary associatedInstances, ILobSystemInstance lsi, OperationMode mode);

	IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance);

	IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance);

	IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode);

	IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance, bool readNow);

	IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow);

	IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode, bool readNow);

	IFilterCollection GetDefaultFinderFilters();

	IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode mode);

	IEntityInstanceEnumerator EnumerateIdentities(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator EnumerateChangedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator EnumerateDeletedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode);

	IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode);

	void Associate(EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance);

	void Disassociate(EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance);

	INamedAssociationGroupDictionary GetAssociationGroups();

	IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, ILobSystemInstance lsi);

	IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi);

	IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi, OperationMode mode);

	IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, ILobSystemInstance lsi);

	IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, IFilterCollection filters, ILobSystemInstance lsi);

	IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);

	IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode);

	IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode);

	IEntityInstanceEnumerator BulkEnumerateIdentities(IList<Identity> identities, ILobSystemInstance lobSystemInstance);

	object ExecuteScalar(string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance);
}
