using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITypeReflector
{
	object Instantiate(TypeDescriptor typeDescriptor, MethodInstance methodInstance);

	object Instantiate(TypeDescriptor collectionTypeDescriptor, int size, MethodInstance methodInstance);

	object Get(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, object instance);

	object Get(TypeDescriptor collectionTypeDescriptor, TypeDescriptor instanceRootTypeDescriptor, object instance, int index);

	void Set(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, ref object instance, object value);

	void Set(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, ref object instance, object value, int index);

	Type GetDotNetType(TypeDescriptor typeDescriptor);

	Type ResolveDotNetType(string abstractTypeName);
}
