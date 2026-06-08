using System.Data;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IEntityInstance : IInstance, IFieldValueDictionary
{
	IEntity Entity { get; }

	OperationMode InstanceOperationMode { get; }

	ILobSystemInstance LobSystemInstance { get; }

	DataTable EntityAsDataTable { get; }

	DataTable EntityAsFormattedDataTable { get; }

	string RelatedSpecificFinderName { get; }

	void Delete();

	void Update();

	Identity GetIdentity();

	object GetFormatted(IField field);

	object GetFormatted(string fieldName);

	void Associate(IEntityInstance instance, IAssociation association);

	void Disassociate(IEntityInstance instance, IAssociation association);

	void Associate(EntityInstanceCollection instances, IAssociation association);

	void Disassociate(EntityInstanceCollection instances, IAssociation association);

	Identity GetAssociatedInstanceIdentity(IAssociation association, IEntity entity);

	IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association);

	IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, OperationMode mode);

	IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters);

	IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters, OperationMode mode);

	byte[] GetSecurityDescriptor();

	IEntityInstance SwitchView(string specificFinderName);

	IEntityInstance SwitchView(string specificFinderName, bool readNow);
}
