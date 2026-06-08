using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Infrastructure;

public interface ITypeReflector
{
	object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance);

	object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size, IMethodInstance methodInstance);

	object Instantiate(ITypeDescriptor typeDescriptor);

	object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size);

	object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance);

	object Get(ITypeDescriptor collectionTypeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance, int index);

	void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value);

	void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value, int index);

	int GetCollectionSize(ITypeDescriptor collectionTypeDescriptor, object instance);

	Type GetDotNetType(ITypeDescriptor typeDescriptor);

	Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct);
}
