using System.Collections.Generic;
using System.Data;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.Runtime;

public interface ISharedEntityState
{
	IEntity TargetEntity { get; }

	ITypeDescriptor RootTypeDescriptor { get; }

	IParameter RootTypeDescriptorParameter { get; }

	IDictionary<string, ITypeDescriptorCollection> MemberTypeDescriptorDictionary { get; }

	IDictionary<string, object> MemberRendererDictionary { get; }

	ITypeDescriptorCollection ChildTypeDescriptors { get; }

	ILobSystem LobSystem { get; }

	ILobSystemInstance LobSystemInstance { get; }

	DataTable DataTableForm { get; }

	IEnumerator<ITypeDescriptor> TargetEntityIdentifierTypeDescriptors { get; }
}
