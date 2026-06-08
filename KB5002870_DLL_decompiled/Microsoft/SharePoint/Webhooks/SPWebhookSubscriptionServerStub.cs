using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Webhooks;

[ServerStub(typeof(SPWebhookSubscription), TargetTypeId = "{7a71a510-b052-4c9d-adcd-07220ebb8069}")]
internal class SPWebhookSubscriptionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "clientState", "expirationDateTime", "id", "notificationUrl", "resource", "resourceData" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7a71a510-b052-4c9d-adcd-07220ebb8069}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPWebhookSubscription);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Webhooks.Subscription";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "Delete";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void Update_MethodProxy(SPWebhookSubscription target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWebhookSubscriptionInformation val = DataConverter.GetObject<SPWebhookSubscriptionInformation>(argument, proxyContext);
		target.Update(val);
	}

	private static void Delete_MethodProxy(SPWebhookSubscription target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "clientState":
			CheckBlockedGetProperty("clientState", proxyContext);
			return val.clientState;
		case "expirationDateTime":
			CheckBlockedGetProperty("expirationDateTime", proxyContext);
			return val.expirationDateTime;
		case "id":
			CheckBlockedGetProperty("id", proxyContext);
			return val.id;
		case "notificationUrl":
			CheckBlockedGetProperty("notificationUrl", proxyContext);
			return val.notificationUrl;
		case "resource":
			CheckBlockedGetProperty("resource", proxyContext);
			return val.resource;
		case "resourceData":
			CheckBlockedGetProperty("resourceData", proxyContext);
			return val.resourceData;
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
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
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
		case "clientState":
			CheckBlockedSetProperty("clientState", proxyContext);
			val.clientState = DataConverter.ToString(node, proxyContext);
			break;
		case "expirationDateTime":
			CheckBlockedSetProperty("expirationDateTime", proxyContext);
			val.expirationDateTime = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "notificationUrl":
			CheckBlockedSetProperty("notificationUrl", proxyContext);
			val.notificationUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "resource":
			CheckBlockedSetProperty("resource", proxyContext);
			val.resource = DataConverter.ToString(node, proxyContext);
			break;
		case "resourceData":
			CheckBlockedSetProperty("resourceData", proxyContext);
			val.resourceData = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "clientState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("clientState", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.clientState, proxyContext);
			break;
		case "expirationDateTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("expirationDateTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.expirationDateTime, proxyContext);
			break;
		case "id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.id, proxyContext);
			break;
		case "notificationUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("notificationUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.notificationUrl, proxyContext);
			break;
		case "resource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("resource", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.resource, proxyContext);
			break;
		case "resourceData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("resourceData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.resourceData, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("clientState", proxyContext);
			writer.WriteName("clientState");
			proxyContext.BeginPerformanceMarker("clientState");
			DataConverter.WriteString(writer, val.clientState, proxyContext);
			proxyContext.EndPerformanceMarker("clientState");
			CheckBlockedGetProperty("expirationDateTime", proxyContext);
			writer.WriteName("expirationDateTime");
			proxyContext.BeginPerformanceMarker("expirationDateTime");
			DataConverter.WriteDateTime(writer, val.expirationDateTime, proxyContext);
			proxyContext.EndPerformanceMarker("expirationDateTime");
			CheckBlockedGetProperty("id", proxyContext);
			writer.WriteName("id");
			proxyContext.BeginPerformanceMarker("id");
			DataConverter.WriteGuid(writer, val.id, proxyContext);
			proxyContext.EndPerformanceMarker("id");
			CheckBlockedGetProperty("notificationUrl", proxyContext);
			writer.WriteName("notificationUrl");
			proxyContext.BeginPerformanceMarker("notificationUrl");
			DataConverter.WriteString(writer, val.notificationUrl, proxyContext);
			proxyContext.EndPerformanceMarker("notificationUrl");
			CheckBlockedGetProperty("resource", proxyContext);
			writer.WriteName("resource");
			proxyContext.BeginPerformanceMarker("resource");
			DataConverter.WriteString(writer, val.resource, proxyContext);
			proxyContext.EndPerformanceMarker("resource");
			CheckBlockedGetProperty("resourceData", proxyContext);
			writer.WriteName("resourceData");
			proxyContext.BeginPerformanceMarker("resourceData");
			DataConverter.WriteString(writer, val.resourceData, proxyContext);
			proxyContext.EndPerformanceMarker("resourceData");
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

	private static void Update_MethodProxy(SPWebhookSubscription target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWebhookSubscriptionInformation val = argument.ConvertTo<SPWebhookSubscriptionInformation>();
		target.Update(val);
	}

	private static void Delete_MethodProxy(SPWebhookSubscription target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebhookSubscription val = (SPWebhookSubscription)((target is SPWebhookSubscription) ? target : null);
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
		case "clientState":
			CheckBlockedSetProperty("clientState", proxyContext);
			val.clientState = node.ConvertTo<string>();
			break;
		case "expirationDateTime":
			CheckBlockedSetProperty("expirationDateTime", proxyContext);
			val.expirationDateTime = node.ConvertTo<DateTime>();
			break;
		case "notificationUrl":
			CheckBlockedSetProperty("notificationUrl", proxyContext);
			val.notificationUrl = node.ConvertTo<string>();
			break;
		case "resource":
			CheckBlockedSetProperty("resource", proxyContext);
			val.resource = node.ConvertTo<string>();
			break;
		case "resourceData":
			CheckBlockedSetProperty("resourceData", proxyContext);
			val.resourceData = node.ConvertTo<string>();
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
		yield return new MethodInformation
		{
			Name = "Delete",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWebhookSubscriptionInformation),
			ParameterODataType = ODataType.ComplexType,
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
			Name = "clientState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "clientState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "expirationDateTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "expirationDateTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "notificationUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "notificationUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "resource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "resource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "resourceData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "resourceData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
