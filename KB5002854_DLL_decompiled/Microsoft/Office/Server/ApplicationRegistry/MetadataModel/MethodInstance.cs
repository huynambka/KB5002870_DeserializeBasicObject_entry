using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MethodInstance : AccessControlledMetadataObject
{
	internal const string MethodIdFieldName = "methodId";

	internal const string ReturnTypeDescriptorIdFieldName = "returnTypeDescriptorId";

	internal const string MethodInstanceTypeFieldName = "methodInstanceType";

	private static IMethodInstanceMaterializer methodInstanceMaterializer = MaterializerFactory.CreateMethodInstanceMaterializer();

	private static IMethodMaterializer methodMaterializer = MaterializerFactory.CreateMethodMaterializer();

	private static ITypeDescriptorMaterializer typeDescriptorMaterializer = MaterializerFactory.CreateTypeDescriptorMaterializer();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private MethodInstanceType methodInstanceType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint returnTypeDescriptorId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint methodId;

	public MethodInstanceType MethodInstanceType => methodInstanceType;

	internal MethodInstance()
	{
		Initialize();
	}

	public static MethodInstance GetById(uint methodInstanceId)
	{
		return (MethodInstance)methodInstanceMaterializer.GetById(methodInstanceId);
	}

	public Method GetMethod()
	{
		return (Method)methodMaterializer.GetById(methodId);
	}

	public FilterCollection GetFilters()
	{
		return GetMethod().GetFilters(this);
	}

	public TypeDescriptor GetReturnTypeDescriptor()
	{
		return (TypeDescriptor)typeDescriptorMaterializer.GetById(returnTypeDescriptorId);
	}

	protected new void Initialize()
	{
		methodId = 0u;
		returnTypeDescriptorId = 0u;
		methodInstanceType = MethodInstanceType.GenericInvoker;
	}
}
