using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ServerStub(typeof(SPSiteScriptUtility), TargetTypeId = "{bf89bd43-b0cf-4dab-ab0c-1a55b0d898a8}")]
internal class SPSiteScriptUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{bf89bd43-b0cf-4dab-ab0c-1a55b0d898a8}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPSiteScriptUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Utilities.WebTemplateExtensions.SiteScriptUtility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static SiteScriptMetadata GetSiteScriptMetadata_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPSiteScriptUtility.GetSiteScriptMetadata(guid);
	}

	private static SiteScriptMetadata CreateSiteScript_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptCreationInfo val = DataConverter.GetObject<SiteScriptCreationInfo>(argument, proxyContext);
		return SPSiteScriptUtility.CreateSiteScript(val);
	}

	private static void DeleteSiteScript_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SPSiteScriptUtility.DeleteSiteScript(guid);
	}

	private static List<SiteScriptMetadata> GetSiteScripts_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.GetSiteScripts();
	}

	private static SiteDesignMetadata GetSiteDesignMetadata_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPSiteScriptUtility.GetSiteDesignMetadata(guid);
	}

	private static SiteDesignMetadata CreateSiteDesign_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteDesignCreationInfo val = DataConverter.GetObject<SiteDesignCreationInfo>(argument, proxyContext);
		return SPSiteScriptUtility.CreateSiteDesign(val);
	}

	private static void DeleteSiteDesign_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SPSiteScriptUtility.DeleteSiteDesign(guid);
	}

	private static List<SiteDesignMetadata> GetSiteDesigns_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.GetSiteDesigns();
	}

	private static bool ValidatePendingWebTemplateExtension_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.ValidatePendingWebTemplateExtension();
	}

	private static bool ApplyImplicitSiteDesign_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.ApplyImplicitSiteDesign();
	}

	private static void GrantSiteDesignRights_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SiteDesignPrincipalRights val = DataConverter.ToEnum<SiteDesignPrincipalRights>(argument, proxyContext);
		SPSiteScriptUtility.GrantSiteDesignRights(guid, array, val);
	}

	private static void RevokeSiteDesignRights_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		SPSiteScriptUtility.RevokeSiteDesignRights(guid, array);
	}

	private static List<SiteDesignPrincipal> GetSiteDesignRights_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPSiteScriptUtility.GetSiteDesignRights(guid);
	}

	private static SiteScriptMetadata UpdateSiteScript_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptMetadata val = DataConverter.GetObject<SiteScriptMetadata>(argument, proxyContext);
		return SPSiteScriptUtility.UpdateSiteScript(val);
	}

	private static SiteScriptMetadata UpdateSiteScriptContent_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptUpdateInfo val = DataConverter.GetObject<SiteScriptUpdateInfo>(argument, proxyContext);
		return SPSiteScriptUtility.UpdateSiteScriptContent(val);
	}

	private static SiteDesignMetadata UpdateSiteDesign_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteDesignMetadata val = DataConverter.GetObject<SiteDesignMetadata>(argument, proxyContext);
		return SPSiteScriptUtility.UpdateSiteDesign(val);
	}

	private static List<SiteScriptActionResult> ApplySiteDesign_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPSiteScriptUtility.ApplySiteDesign(text, guid);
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
		case "GetSiteScriptMetadata":
			isVoid = false;
			CheckBlockedMethod("GetSiteScriptMetadata", proxyContext);
			return GetSiteScriptMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateSiteScript":
			isVoid = false;
			CheckBlockedMethod("CreateSiteScript", proxyContext);
			return CreateSiteScript_MethodProxy(xmlargs, proxyContext);
		case "DeleteSiteScript":
			isVoid = true;
			CheckBlockedMethod("DeleteSiteScript", proxyContext);
			DeleteSiteScript_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteScripts":
			isVoid = false;
			CheckBlockedMethod("GetSiteScripts", proxyContext);
			return GetSiteScripts_MethodProxy(xmlargs, proxyContext);
		case "GetSiteDesignMetadata":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesignMetadata", proxyContext);
			return GetSiteDesignMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateSiteDesign":
			isVoid = false;
			CheckBlockedMethod("CreateSiteDesign", proxyContext);
			return CreateSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "DeleteSiteDesign":
			isVoid = true;
			CheckBlockedMethod("DeleteSiteDesign", proxyContext);
			DeleteSiteDesign_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteDesigns":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesigns", proxyContext);
			return GetSiteDesigns_MethodProxy(xmlargs, proxyContext);
		case "ValidatePendingWebTemplateExtension":
			isVoid = false;
			CheckBlockedMethod("ValidatePendingWebTemplateExtension", proxyContext);
			return ValidatePendingWebTemplateExtension_MethodProxy(xmlargs, proxyContext);
		case "ApplyImplicitSiteDesign":
			isVoid = false;
			CheckBlockedMethod("ApplyImplicitSiteDesign", proxyContext);
			return ApplyImplicitSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "GrantSiteDesignRights":
			isVoid = true;
			CheckBlockedMethod("GrantSiteDesignRights", proxyContext);
			GrantSiteDesignRights_MethodProxy(xmlargs, proxyContext);
			return null;
		case "RevokeSiteDesignRights":
			isVoid = true;
			CheckBlockedMethod("RevokeSiteDesignRights", proxyContext);
			RevokeSiteDesignRights_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteDesignRights":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesignRights", proxyContext);
			return GetSiteDesignRights_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteScript":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteScript", proxyContext);
			return UpdateSiteScript_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteScriptContent":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteScriptContent", proxyContext);
			return UpdateSiteScriptContent_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteDesign":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteDesign", proxyContext);
			return UpdateSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "ApplySiteDesign":
			isVoid = false;
			CheckBlockedMethod("ApplySiteDesign", proxyContext);
			return ApplySiteDesign_MethodProxy(xmlargs, proxyContext);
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

	private static SiteScriptMetadata GetSiteScriptMetadata_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPSiteScriptUtility.GetSiteScriptMetadata(guid);
	}

	private static SiteScriptMetadata CreateSiteScript_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptCreationInfo val = argument.ConvertTo<SiteScriptCreationInfo>();
		return SPSiteScriptUtility.CreateSiteScript(val);
	}

	private static void DeleteSiteScript_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		SPSiteScriptUtility.DeleteSiteScript(guid);
	}

	private static List<SiteScriptMetadata> GetSiteScripts_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.GetSiteScripts();
	}

	private static SiteDesignMetadata GetSiteDesignMetadata_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPSiteScriptUtility.GetSiteDesignMetadata(guid);
	}

	private static SiteDesignMetadata CreateSiteDesign_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteDesignCreationInfo val = argument.ConvertTo<SiteDesignCreationInfo>();
		return SPSiteScriptUtility.CreateSiteDesign(val);
	}

	private static void DeleteSiteDesign_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		SPSiteScriptUtility.DeleteSiteDesign(guid);
	}

	private static List<SiteDesignMetadata> GetSiteDesigns_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.GetSiteDesigns();
	}

	private static bool ValidatePendingWebTemplateExtension_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.ValidatePendingWebTemplateExtension();
	}

	private static bool ApplyImplicitSiteDesign_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPSiteScriptUtility.ApplyImplicitSiteDesign();
	}

	private static void GrantSiteDesignRights_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string[] array = argument.ConvertTo<string[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SiteDesignPrincipalRights val = argument.ConvertTo<SiteDesignPrincipalRights>();
		SPSiteScriptUtility.GrantSiteDesignRights(guid, array, val);
	}

	private static void RevokeSiteDesignRights_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string[] array = argument.ConvertTo<string[]>();
		SPSiteScriptUtility.RevokeSiteDesignRights(guid, array);
	}

	private static List<SiteDesignPrincipal> GetSiteDesignRights_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPSiteScriptUtility.GetSiteDesignRights(guid);
	}

	private static SiteScriptMetadata UpdateSiteScript_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptMetadata val = argument.ConvertTo<SiteScriptMetadata>();
		return SPSiteScriptUtility.UpdateSiteScript(val);
	}

	private static SiteScriptMetadata UpdateSiteScriptContent_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteScriptUpdateInfo val = argument.ConvertTo<SiteScriptUpdateInfo>();
		return SPSiteScriptUtility.UpdateSiteScriptContent(val);
	}

	private static SiteDesignMetadata UpdateSiteDesign_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SiteDesignMetadata val = argument.ConvertTo<SiteDesignMetadata>();
		return SPSiteScriptUtility.UpdateSiteDesign(val);
	}

	private static List<SiteScriptActionResult> ApplySiteDesign_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		return SPSiteScriptUtility.ApplySiteDesign(text, guid);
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
		case "GetSiteScriptMetadata":
			isVoid = false;
			CheckBlockedMethod("GetSiteScriptMetadata", proxyContext);
			return GetSiteScriptMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateSiteScript":
			isVoid = false;
			CheckBlockedMethod("CreateSiteScript", proxyContext);
			return CreateSiteScript_MethodProxy(xmlargs, proxyContext);
		case "DeleteSiteScript":
			isVoid = true;
			CheckBlockedMethod("DeleteSiteScript", proxyContext);
			DeleteSiteScript_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteScripts":
			isVoid = false;
			CheckBlockedMethod("GetSiteScripts", proxyContext);
			return GetSiteScripts_MethodProxy(xmlargs, proxyContext);
		case "GetSiteDesignMetadata":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesignMetadata", proxyContext);
			return GetSiteDesignMetadata_MethodProxy(xmlargs, proxyContext);
		case "CreateSiteDesign":
			isVoid = false;
			CheckBlockedMethod("CreateSiteDesign", proxyContext);
			return CreateSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "DeleteSiteDesign":
			isVoid = true;
			CheckBlockedMethod("DeleteSiteDesign", proxyContext);
			DeleteSiteDesign_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteDesigns":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesigns", proxyContext);
			return GetSiteDesigns_MethodProxy(xmlargs, proxyContext);
		case "ValidatePendingWebTemplateExtension":
			isVoid = false;
			CheckBlockedMethod("ValidatePendingWebTemplateExtension", proxyContext);
			return ValidatePendingWebTemplateExtension_MethodProxy(xmlargs, proxyContext);
		case "ApplyImplicitSiteDesign":
			isVoid = false;
			CheckBlockedMethod("ApplyImplicitSiteDesign", proxyContext);
			return ApplyImplicitSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "GrantSiteDesignRights":
			isVoid = true;
			CheckBlockedMethod("GrantSiteDesignRights", proxyContext);
			GrantSiteDesignRights_MethodProxy(xmlargs, proxyContext);
			return null;
		case "RevokeSiteDesignRights":
			isVoid = true;
			CheckBlockedMethod("RevokeSiteDesignRights", proxyContext);
			RevokeSiteDesignRights_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSiteDesignRights":
			isVoid = false;
			CheckBlockedMethod("GetSiteDesignRights", proxyContext);
			return GetSiteDesignRights_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteScript":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteScript", proxyContext);
			return UpdateSiteScript_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteScriptContent":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteScriptContent", proxyContext);
			return UpdateSiteScriptContent_MethodProxy(xmlargs, proxyContext);
		case "UpdateSiteDesign":
			isVoid = false;
			CheckBlockedMethod("UpdateSiteDesign", proxyContext);
			return UpdateSiteDesign_MethodProxy(xmlargs, proxyContext);
		case "ApplySiteDesign":
			isVoid = false;
			CheckBlockedMethod("ApplySiteDesign", proxyContext);
			return ApplySiteDesign_MethodProxy(xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "ApplyImplicitSiteDesign",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ApplyImplicitSiteDesign",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "ApplySiteDesign",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ApplySiteDesign",
			WildcardPath = false,
			ReturnType = typeof(List<SiteScriptActionResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "siteDesignId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateSiteDesign",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CreateSiteDesign",
			WildcardPath = false,
			ReturnType = typeof(SiteDesignMetadata),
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
			ParameterType = typeof(SiteDesignCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateSiteScript",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CreateSiteScript",
			WildcardPath = false,
			ReturnType = typeof(SiteScriptMetadata),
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
			ParameterType = typeof(SiteScriptCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteSiteDesign",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteSiteDesign",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteSiteScript",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteSiteScript",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSiteDesignMetadata",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSiteDesignMetadata",
			WildcardPath = false,
			ReturnType = typeof(SiteDesignMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSiteDesignRights",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSiteDesignRights",
			WildcardPath = false,
			ReturnType = typeof(List<SiteDesignPrincipal>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetSiteDesigns",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSiteDesigns",
			WildcardPath = false,
			ReturnType = typeof(List<SiteDesignMetadata>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GetSiteScriptMetadata",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSiteScriptMetadata",
			WildcardPath = false,
			ReturnType = typeof(SiteScriptMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetSiteScripts",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSiteScripts",
			WildcardPath = false,
			ReturnType = typeof(List<SiteScriptMetadata>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GrantSiteDesignRights",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GrantSiteDesignRights",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "principalNames",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "grantedRights",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SiteDesignPrincipalRights),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RevokeSiteDesignRights",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RevokeSiteDesignRights",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "principalNames",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateSiteDesign",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateSiteDesign",
			WildcardPath = false,
			ReturnType = typeof(SiteDesignMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "updateInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SiteDesignMetadata),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateSiteScript",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateSiteScript",
			WildcardPath = false,
			ReturnType = typeof(SiteScriptMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "updateInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SiteScriptMetadata),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateSiteScriptContent",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateSiteScriptContent",
			WildcardPath = false,
			ReturnType = typeof(SiteScriptMetadata),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "updateInfo",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SiteScriptUpdateInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
