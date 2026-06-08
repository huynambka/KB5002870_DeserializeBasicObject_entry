using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class MaterializerFactory
{
	protected MaterializerFactory()
	{
	}

	public static IPropertyMaterializer CreatePropertyMaterializer()
	{
		return PropertyMaterializer.Value;
	}

	public static ILobSystemInstanceMaterializer CreateLobSystemInstanceMaterializer()
	{
		return LobSystemInstanceMaterializer.Value;
	}

	public static ILobSystemMaterializer CreateLobSystemMaterializer()
	{
		return LobSystemMaterializer.Value;
	}

	public static IDataClassMaterializer CreateDataClassMaterializer()
	{
		return DataClassMaterializer.Value;
	}

	public static IEntityMaterializer CreateEntityMaterializer()
	{
		return EntityMaterializer.Value;
	}

	public static IActionMaterializer CreateActionMaterializer()
	{
		return ActionMaterializer.Value;
	}

	public static IActionParameterMaterializer CreateActionParameterMaterializer()
	{
		return ActionParameterMaterializer.Value;
	}

	public static IMethodMaterializer CreateMethodMaterializer()
	{
		return MethodMaterializer.Value;
	}

	public static IMethodInstanceMaterializer CreateMethodInstanceMaterializer()
	{
		return MethodInstanceMaterializer.Value;
	}

	public static IParameterMaterializer CreateParameterMaterializer()
	{
		return ParameterMaterializer.Value;
	}

	public static ITypeDescriptorMaterializer CreateTypeDescriptorMaterializer()
	{
		return TypeDescriptorMaterializer.Value;
	}

	public static IIdentifierMaterializer CreateIdentifierMaterializer()
	{
		return IdentifierMaterializer.Value;
	}

	public static IFilterDescriptorMaterializer CreateFilterDescriptorMaterializer()
	{
		return FilterDescriptorMaterializer.Value;
	}

	public static IDefaultValueMaterializer CreateDefaultValueMaterializer()
	{
		return DefaultValueMaterializer.Value;
	}

	public static ILocalizedNameMaterializer CreateLocalizedNameMaterializer()
	{
		return LocalizedNameMaterializer.Value;
	}

	public static IAccessControlListMaterializer CreateAccessControlListMaterializer()
	{
		return AccessControlListMaterializer.Value;
	}

	public static IAssociationMaterializer CreateAssociationMaterializer()
	{
		return AssociationMaterializer.Value;
	}
}
