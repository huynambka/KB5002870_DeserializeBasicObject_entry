using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ServerStub(typeof(NotificationCallback), TargetTypeId = "{87d0a4ee-8341-4848-8078-5135a1357a9d}")]
internal class NotificationCallbackServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "NotificationContext", "NotificationEndpoint", "NotificationForwarderType" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{87d0a4ee-8341-4848-8078-5135a1357a9d}");

	protected override Type TargetType => typeof(NotificationCallback);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Runtime.NotificationCallback";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "NotificationContext":
			CheckBlockedGetProperty("NotificationContext", proxyContext);
			return val.NotificationContext;
		case "NotificationEndpoint":
			CheckBlockedGetProperty("NotificationEndpoint", proxyContext);
			return val.NotificationEndpoint;
		case "NotificationForwarderType":
			CheckBlockedGetProperty("NotificationForwarderType", proxyContext);
			return val.NotificationForwarderType;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "NotificationContext":
			CheckBlockedSetProperty("NotificationContext", proxyContext);
			val.NotificationContext = DataConverter.ToString(node, proxyContext);
			break;
		case "NotificationForwarderType":
			CheckBlockedSetProperty("NotificationForwarderType", proxyContext);
			val.NotificationForwarderType = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static NotificationCallback NotificationCallback_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return new NotificationCallback(text);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NotificationCallback_ConProxy(xmlargs, proxyContext);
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
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "NotificationContext":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NotificationContext", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NotificationContext, proxyContext);
			break;
		case "NotificationEndpoint":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NotificationEndpoint", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NotificationEndpoint, proxyContext);
			break;
		case "NotificationForwarderType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NotificationForwarderType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NotificationForwarderType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("NotificationContext", proxyContext);
			writer.WriteName("NotificationContext");
			proxyContext.BeginPerformanceMarker("NotificationContext");
			DataConverter.WriteString(writer, val.NotificationContext, proxyContext);
			proxyContext.EndPerformanceMarker("NotificationContext");
			CheckBlockedGetProperty("NotificationEndpoint", proxyContext);
			writer.WriteName("NotificationEndpoint");
			proxyContext.BeginPerformanceMarker("NotificationEndpoint");
			DataConverter.WriteString(writer, val.NotificationEndpoint, proxyContext);
			proxyContext.EndPerformanceMarker("NotificationEndpoint");
			CheckBlockedGetProperty("NotificationForwarderType", proxyContext);
			writer.WriteName("NotificationForwarderType");
			proxyContext.BeginPerformanceMarker("NotificationForwarderType");
			DataConverter.WriteString(writer, val.NotificationForwarderType, proxyContext);
			proxyContext.EndPerformanceMarker("NotificationForwarderType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "4da630b6-36c5-4f55-8e01-5cd40e96104d:" + BCSObjectFactory.GetNotificationCallbackCanonicalId(val);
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

	private static NotificationCallback NotificationCallback_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return new NotificationCallback(text);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NotificationCallback_ConProxy(xmlargs, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NotificationCallback val = (NotificationCallback)((target is NotificationCallback) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "NotificationContext":
			CheckBlockedSetProperty("NotificationContext", proxyContext);
			val.NotificationContext = node.ConvertTo<string>();
			break;
		case "NotificationForwarderType":
			CheckBlockedSetProperty("NotificationForwarderType", proxyContext);
			val.NotificationForwarderType = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			Name = "notificationEndpoint",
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
			Name = "NotificationContext",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NotificationContext",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NotificationEndpoint",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NotificationEndpoint",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NotificationForwarderType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NotificationForwarderType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
