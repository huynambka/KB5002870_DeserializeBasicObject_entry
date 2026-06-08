using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ServerStub(typeof(SPRecipeUtility), TargetTypeId = "{1ba9626e-5b0a-4529-960a-f1a23bab2671}")]
internal class SPRecipeUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{1ba9626e-5b0a-4529-960a-f1a23bab2671}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPRecipeUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Utilities.WebTemplateExtensions.RecipeUtility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static RecipeMetadata GetRecipeMetadata_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPRecipeUtility.GetRecipeMetadata(guid);
	}

	private static RecipeMetadata CreateRecipe_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		RecipeCreationInfo val = DataConverter.GetObject<RecipeCreationInfo>(argument, proxyContext);
		return SPRecipeUtility.CreateRecipe(val);
	}

	private static void DeleteRecipe_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SPRecipeUtility.DeleteRecipe(guid);
	}

	private static List<RecipeMetadata> GetRecipes_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.GetRecipes();
	}

	private static FormulaMetadata GetFormulaMetadata_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPRecipeUtility.GetFormulaMetadata(guid);
	}

	private static FormulaMetadata CreateFormula_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FormulaCreationInfo val = DataConverter.GetObject<FormulaCreationInfo>(argument, proxyContext);
		return SPRecipeUtility.CreateFormula(val);
	}

	private static void DeleteFormula_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SPRecipeUtility.DeleteFormula(guid);
	}

	private static List<FormulaMetadata> GetFormulas_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.GetFormulas();
	}

	private static bool ValidatePendingWebTemplateExtension_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.ValidatePendingWebTemplateExtension();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetRecipeMetadata":
			isVoid = false;
			CheckBlockedMethod("GetRecipeMetadata", proxyContext);
			return GetRecipeMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateRecipe":
			isVoid = false;
			CheckBlockedMethod("CreateRecipe", proxyContext);
			return CreateRecipe_MethodProxy(xmlargs, proxyContext);
		case "DeleteRecipe":
			isVoid = true;
			CheckBlockedMethod("DeleteRecipe", proxyContext);
			DeleteRecipe_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetRecipes":
			isVoid = false;
			CheckBlockedMethod("GetRecipes", proxyContext);
			return GetRecipes_MethodProxy(xmlargs, proxyContext);
		case "GetFormulaMetadata":
			isVoid = false;
			CheckBlockedMethod("GetFormulaMetadata", proxyContext);
			return GetFormulaMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateFormula":
			isVoid = false;
			CheckBlockedMethod("CreateFormula", proxyContext);
			return CreateFormula_MethodProxy(xmlargs, proxyContext);
		case "DeleteFormula":
			isVoid = true;
			CheckBlockedMethod("DeleteFormula", proxyContext);
			DeleteFormula_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetFormulas":
			isVoid = false;
			CheckBlockedMethod("GetFormulas", proxyContext);
			return GetFormulas_MethodProxy(xmlargs, proxyContext);
		case "ValidatePendingWebTemplateExtension":
			isVoid = false;
			CheckBlockedMethod("ValidatePendingWebTemplateExtension", proxyContext);
			return ValidatePendingWebTemplateExtension_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static RecipeMetadata GetRecipeMetadata_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPRecipeUtility.GetRecipeMetadata(guid);
	}

	private static RecipeMetadata CreateRecipe_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		RecipeCreationInfo val = argument.ConvertTo<RecipeCreationInfo>();
		return SPRecipeUtility.CreateRecipe(val);
	}

	private static void DeleteRecipe_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		SPRecipeUtility.DeleteRecipe(guid);
	}

	private static List<RecipeMetadata> GetRecipes_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.GetRecipes();
	}

	private static FormulaMetadata GetFormulaMetadata_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPRecipeUtility.GetFormulaMetadata(guid);
	}

	private static FormulaMetadata CreateFormula_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FormulaCreationInfo val = argument.ConvertTo<FormulaCreationInfo>();
		return SPRecipeUtility.CreateFormula(val);
	}

	private static void DeleteFormula_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		SPRecipeUtility.DeleteFormula(guid);
	}

	private static List<FormulaMetadata> GetFormulas_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.GetFormulas();
	}

	private static bool ValidatePendingWebTemplateExtension_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPRecipeUtility.ValidatePendingWebTemplateExtension();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetRecipeMetadata":
			isVoid = false;
			CheckBlockedMethod("GetRecipeMetadata", proxyContext);
			return GetRecipeMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateRecipe":
			isVoid = false;
			CheckBlockedMethod("CreateRecipe", proxyContext);
			return CreateRecipe_MethodProxy(xmlargs, proxyContext);
		case "DeleteRecipe":
			isVoid = true;
			CheckBlockedMethod("DeleteRecipe", proxyContext);
			DeleteRecipe_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetRecipes":
			isVoid = false;
			CheckBlockedMethod("GetRecipes", proxyContext);
			return GetRecipes_MethodProxy(xmlargs, proxyContext);
		case "GetFormulaMetadata":
			isVoid = false;
			CheckBlockedMethod("GetFormulaMetadata", proxyContext);
			return GetFormulaMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateFormula":
			isVoid = false;
			CheckBlockedMethod("CreateFormula", proxyContext);
			return CreateFormula_MethodProxy(xmlargs, proxyContext);
		case "DeleteFormula":
			isVoid = true;
			CheckBlockedMethod("DeleteFormula", proxyContext);
			DeleteFormula_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetFormulas":
			isVoid = false;
			CheckBlockedMethod("GetFormulas", proxyContext);
			return GetFormulas_MethodProxy(xmlargs, proxyContext);
		case "ValidatePendingWebTemplateExtension":
			isVoid = false;
			CheckBlockedMethod("ValidatePendingWebTemplateExtension", proxyContext);
			return ValidatePendingWebTemplateExtension_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "CreateFormula",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CreateFormula",
			WildcardPath = false,
			ReturnType = typeof(FormulaMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "info",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(FormulaCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateRecipe",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CreateRecipe",
			WildcardPath = false,
			ReturnType = typeof(RecipeMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "info",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(RecipeCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteFormula",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteFormula",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteRecipe",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteRecipe",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFormulaMetadata",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFormulaMetadata",
			WildcardPath = false,
			ReturnType = typeof(FormulaMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formulaGuid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetFormulas",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFormulas",
			WildcardPath = false,
			ReturnType = typeof(List<FormulaMetadata>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GetRecipeMetadata",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetRecipeMetadata",
			WildcardPath = false,
			ReturnType = typeof(RecipeMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "recipeGuid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetRecipes",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetRecipes",
			WildcardPath = false,
			ReturnType = typeof(List<RecipeMetadata>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "ValidatePendingWebTemplateExtension",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ValidatePendingWebTemplateExtension",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
	}
}
