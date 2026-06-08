using System;
using System.Reflection;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal interface ITypeDescriptorInternal
{
	MemberInfo ReflectionMemberInfo { get; set; }

	Type ResolvedType { get; set; }

	InterpretedRule[] Rules { get; set; }

	bool DoesChildrenContainRules { get; }

	ITypeDescriptorCollection GetTypeDescriptorsWithIdentifiers();

	ITypeDescriptorCollection GetTypeDescriptorsRecursive();

	ITypeDescriptorCollection GetTypeDescriptorsRecursive(Filter filterDelegate);

	ITypeDescriptorCollection GetLeaves();
}
