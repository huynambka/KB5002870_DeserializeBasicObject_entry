using System;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface IDataClass : IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	Version Version { get; }

	string Namespace { get; }

	IMetadataCatalog Catalog { get; }

	object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance);

	object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs);

	ILobSystem GetLobSystem();

	INamedMethodDictionary GetMethods();

	INamedMethodInstanceDictionary GetMethodInstances();

	INamedMethodInstanceDictionary GetMethodInstances(MethodInstanceType stereotype);

	IMethodInstance GetMethodInstance(string name, MethodInstanceType stereotype);

	INamedActionDictionary GetActions();

	bool ContainsDefaultAction();

	IAction GetDefaultAction();
}
