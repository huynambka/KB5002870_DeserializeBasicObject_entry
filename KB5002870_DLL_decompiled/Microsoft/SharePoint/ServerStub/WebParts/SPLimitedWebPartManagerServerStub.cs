using System;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ServerStub.WebParts;

[ServerStub(typeof(SPLimitedWebPartManager), TargetTypeId = "{ac641ade-62df-49c9-af8e-abda6278e920}")]
internal class SPLimitedWebPartManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "HasPersonalizedParts", "Scope" };

	private static string[] s_refProperties = new string[1] { "WebParts" };

	private static Guid s_targetTypeId = new Guid("{ac641ade-62df-49c9-af8e-abda6278e920}");

	protected override Type TargetType => typeof(SPLimitedWebPartManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.WebParts.LimitedWebPartManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPWebPartDefinition AddWebPart_MethodProxy(SPLimitedWebPartManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		WebPart webPart = DataConverter.GetObject<WebPart>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.AddWebPart_Client(webPart, text, num);
	}

	private static string ExportWebPart_MethodProxy(SPLimitedWebPartManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.ExportWebPart_Client(guid);
	}

	private static SPWebPartDefinition ImportWebPart_MethodProxy(SPLimitedWebPartManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.ImportWebPart_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPLimitedWebPartManager val = (SPLimitedWebPartManager)((target is SPLimitedWebPartManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddWebPart":
			isVoid = false;
			CheckBlockedMethod("AddWebPart", proxyContext);
			return AddWebPart_MethodProxy(val, xmlargs, proxyContext);
		case "ExportWebPart":
			isVoid = false;
			CheckBlockedMethod("ExportWebPart", proxyContext);
			return ExportWebPart_MethodProxy(val, xmlargs, proxyContext);
		case "ImportWebPart":
			isVoid = false;
			CheckBlockedMethod("ImportWebPart", proxyContext);
			return ImportWebPart_MethodProxy(val, xmlargs, proxyContext);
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
		SPLimitedWebPartManager val = (SPLimitedWebPartManager)((target is SPLimitedWebPartManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "HasPersonalizedParts":
			CheckBlockedGetProperty("HasPersonalizedParts", proxyContext);
			return val.HasPersonalizedParts;
		case "Scope":
			CheckBlockedGetProperty("Scope", proxyContext);
			return val.Scope;
		case "WebParts":
			CheckBlockedGetProperty("WebParts", proxyContext);
			return val.WebParts_Client;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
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
		SPLimitedWebPartManager val = (SPLimitedWebPartManager)((target is SPLimitedWebPartManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "HasPersonalizedParts":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasPersonalizedParts", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasPersonalizedParts, proxyContext);
			break;
		case "Scope":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Scope", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, val.Scope, proxyContext);
			break;
		case "WebParts":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebParts", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.WebParts_Client, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPLimitedWebPartManager val = (SPLimitedWebPartManager)((target is SPLimitedWebPartManager) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("HasPersonalizedParts", proxyContext);
			writer.WriteName("HasPersonalizedParts");
			proxyContext.BeginPerformanceMarker("HasPersonalizedParts");
			DataConverter.WriteBoolean(writer, val.HasPersonalizedParts, proxyContext);
			proxyContext.EndPerformanceMarker("HasPersonalizedParts");
			CheckBlockedGetProperty("Scope", proxyContext);
			writer.WriteName("Scope");
			proxyContext.BeginPerformanceMarker("Scope");
			DataConverter.WriteEnum(writer, val.Scope, proxyContext);
			proxyContext.EndPerformanceMarker("Scope");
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

	private static SPWebPartDefinition AddWebPart_MethodProxy(SPLimitedWebPartManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		WebPart webPart = argument.ConvertTo<WebPart>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = argument.ConvertTo<int>();
		return target.AddWebPart_Client(webPart, text, num);
	}

	private static string ExportWebPart_MethodProxy(SPLimitedWebPartManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.ExportWebPart_Client(guid);
	}

	private static SPWebPartDefinition ImportWebPart_MethodProxy(SPLimitedWebPartManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.ImportWebPart_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPLimitedWebPartManager val = (SPLimitedWebPartManager)((target is SPLimitedWebPartManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddWebPart":
			isVoid = false;
			CheckBlockedMethod("AddWebPart", proxyContext);
			return AddWebPart_MethodProxy(val, xmlargs, proxyContext);
		case "ExportWebPart":
			isVoid = false;
			CheckBlockedMethod("ExportWebPart", proxyContext);
			return ExportWebPart_MethodProxy(val, xmlargs, proxyContext);
		case "ImportWebPart":
			isVoid = false;
			CheckBlockedMethod("ImportWebPart", proxyContext);
			return ImportWebPart_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "AddWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "AddWebPart_Client",
			WildcardPath = false,
			ReturnType = typeof(SPWebPartDefinition),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webPart",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(WebPart),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "zoneId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "zoneIndex",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExportWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ExportWebPart_Client",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webPartId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ImportWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ImportWebPart_Client",
			WildcardPath = false,
			ReturnType = typeof(SPWebPartDefinition),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webPartXml",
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
			Name = "HasPersonalizedParts",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasPersonalizedParts",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Scope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PersonalizationScope),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = PersonalizationScope.User,
			OriginalName = "Scope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebParts",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWebPartDefinitionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebParts_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
