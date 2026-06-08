using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRemoteWeb), TargetTypeId = "{e31f488b-8615-4434-87a8-381b3af1ee3b}")]
internal class SPRemoteWebServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "CanSendEmail", "ShareByEmailEnabled", "ShareByLinkEnabled" };

	private static string[] s_refProperties = new string[1] { "Web" };

	private static Guid s_targetTypeId = new Guid("{e31f488b-8615-4434-87a8-381b3af1ee3b}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPRemoteWeb);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RemoteWeb";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFile GetFileByServerRelativeUrl_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByServerRelativeUrl(text);
	}

	private static SPFile GetFileByServerRelativePath_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetFileByServerRelativePath(val);
	}

	private static SPFile GetFileByUrl_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByUrl(text);
	}

	private static SPList GetListById_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetListById(guid);
	}

	private static SPList GetListByServerRelativeUrl_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetListByServerRelativeUrl(text);
	}

	private static SPFolder GetFolderByServerRelativeUrl_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFolderByServerRelativeUrl(text);
	}

	private static SPGroup GetGroupById_MethodProxy(SPRemoteWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetGroupById(num);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRemoteWeb val = (SPRemoteWeb)((target is SPRemoteWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetFileByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativeUrl", proxyContext);
			return GetFileByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativePath", proxyContext);
			return GetFileByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByUrl", proxyContext);
			return GetFileByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetListById":
			isVoid = false;
			CheckBlockedMethod("GetListById", proxyContext);
			return GetListById_MethodProxy(val, xmlargs, proxyContext);
		case "GetListByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetListByServerRelativeUrl", proxyContext);
			return GetListByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativeUrl", proxyContext);
			return GetFolderByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetGroupById":
			isVoid = false;
			CheckBlockedMethod("GetGroupById", proxyContext);
			return GetGroupById_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRemoteWeb val = (SPRemoteWeb)((target is SPRemoteWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CanSendEmail":
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			return val.CanSendEmail;
		case "ShareByEmailEnabled":
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			return val.ShareByEmailEnabled;
		case "ShareByLinkEnabled":
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			return val.ShareByLinkEnabled;
		case "Web":
			CheckBlockedGetProperty("Web", proxyContext);
			return val.SPWeb;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static SPRemoteWeb SPRemoteWeb_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return new SPRemoteWeb(text);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SPRemoteWeb_ConProxy(xmlargs, proxyContext);
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPRemoteWeb val = (SPRemoteWeb)((target is SPRemoteWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CanSendEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			break;
		case "ShareByEmailEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			break;
		case "ShareByLinkEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShareByLinkEnabled, proxyContext);
			break;
		case "Web":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Web", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SPWeb, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRemoteWeb val = (SPRemoteWeb)((target is SPRemoteWeb) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			writer.WriteName("CanSendEmail");
			proxyContext.BeginPerformanceMarker("CanSendEmail");
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			proxyContext.EndPerformanceMarker("CanSendEmail");
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			writer.WriteName("ShareByEmailEnabled");
			proxyContext.BeginPerformanceMarker("ShareByEmailEnabled");
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ShareByEmailEnabled");
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			writer.WriteName("ShareByLinkEnabled");
			proxyContext.BeginPerformanceMarker("ShareByLinkEnabled");
			DataConverter.WriteBoolean(writer, val.ShareByLinkEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ShareByLinkEnabled");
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

	private static SPFile GetFileByServerRelativeUrl_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByServerRelativeUrl(text);
	}

	private static SPFile GetFileByServerRelativePath_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetFileByServerRelativePath(val);
	}

	private static SPFile GetFileByUrl_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByUrl(text);
	}

	private static SPList GetListById_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetListById(guid);
	}

	private static SPList GetListByServerRelativeUrl_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetListByServerRelativeUrl(text);
	}

	private static SPFolder GetFolderByServerRelativeUrl_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFolderByServerRelativeUrl(text);
	}

	private static SPGroup GetGroupById_MethodProxy(SPRemoteWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetGroupById(num);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRemoteWeb val = (SPRemoteWeb)((target is SPRemoteWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetFileByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativeUrl", proxyContext);
			return GetFileByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativePath", proxyContext);
			return GetFileByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByUrl", proxyContext);
			return GetFileByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetListById":
			isVoid = false;
			CheckBlockedMethod("GetListById", proxyContext);
			return GetListById_MethodProxy(val, xmlargs, proxyContext);
		case "GetListByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetListByServerRelativeUrl", proxyContext);
			return GetListByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativeUrl", proxyContext);
			return GetFolderByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetGroupById":
			isVoid = false;
			CheckBlockedMethod("GetGroupById", proxyContext);
			return GetGroupById_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SPRemoteWeb SPRemoteWeb_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return new SPRemoteWeb(text);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SPRemoteWeb_ConProxy(xmlargs, proxyContext);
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
			Name = ".ctor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "requestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByServerRelativePath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByServerRelativePath",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelatvieFilePath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByServerRelativeUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByServerRelativeUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativeFileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderByServerRelativeUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFolderByServerRelativeUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativeUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetGroupById",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetGroupById",
			WildcardPath = false,
			ReturnType = typeof(SPGroup),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "groupId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListById",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListById",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listGuid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListByServerRelativeUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListByServerRelativeUrl",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativeUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "CanSendEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanSendEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShareByEmailEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShareByEmailEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShareByLinkEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShareByLinkEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Web",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWeb),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SPWeb",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
