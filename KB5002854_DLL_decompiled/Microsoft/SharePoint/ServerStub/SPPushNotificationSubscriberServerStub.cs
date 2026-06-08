using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPPushNotificationSubscriber), TargetTypeId = "{1489add2-5d3a-4de8-9445-49259462dceb}")]
internal class SPPushNotificationSubscriberServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "CustomArgs", "DeviceAppInstanceId", "LastModifiedTimeStamp", "RegistrationTimeStamp", "ServiceToken", "SubscriberType" };

	private static string[] s_refProperties = new string[1] { "User" };

	private static Guid s_targetTypeId = new Guid("{1489add2-5d3a-4de8-9445-49259462dceb}");

	protected override Type TargetType => typeof(SPPushNotificationSubscriber);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.PushNotificationSubscriber";

	protected override string PatchUpdateMethodName => "Update";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPPushNotificationSubscriber target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CustomArgs":
			CheckBlockedGetProperty("CustomArgs", proxyContext);
			return val.CustomArgs;
		case "DeviceAppInstanceId":
			CheckBlockedGetProperty("DeviceAppInstanceId", proxyContext);
			return val.DeviceAppInstanceId;
		case "LastModifiedTimeStamp":
			CheckBlockedGetProperty("LastModifiedTimeStamp", proxyContext);
			return val.LastModifiedTimeStamp;
		case "RegistrationTimeStamp":
			CheckBlockedGetProperty("RegistrationTimeStamp", proxyContext);
			return val.RegistrationTimeStamp;
		case "ServiceToken":
			CheckBlockedGetProperty("ServiceToken", proxyContext);
			return val.ServiceToken;
		case "SubscriberType":
			CheckBlockedGetProperty("SubscriberType", proxyContext);
			return val.SubscriberType;
		case "User":
			CheckBlockedGetProperty("User", proxyContext);
			return val.User;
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
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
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
		case "CustomArgs":
			CheckBlockedSetProperty("CustomArgs", proxyContext);
			val.CustomArgs = DataConverter.ToString(node, proxyContext);
			break;
		case "ServiceToken":
			CheckBlockedSetProperty("ServiceToken", proxyContext);
			val.ServiceToken = DataConverter.ToString(node, proxyContext);
			break;
		case "SubscriberType":
			CheckBlockedSetProperty("SubscriberType", proxyContext);
			val.SubscriberType = DataConverter.ToString(node, proxyContext);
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
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CustomArgs":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomArgs", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomArgs, proxyContext);
			break;
		case "DeviceAppInstanceId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeviceAppInstanceId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.DeviceAppInstanceId, proxyContext);
			break;
		case "LastModifiedTimeStamp":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastModifiedTimeStamp", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastModifiedTimeStamp, proxyContext);
			break;
		case "RegistrationTimeStamp":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegistrationTimeStamp", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.RegistrationTimeStamp, proxyContext);
			break;
		case "ServiceToken":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServiceToken", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServiceToken, proxyContext);
			break;
		case "SubscriberType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SubscriberType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SubscriberType, proxyContext);
			break;
		case "User":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("User", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.User, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CustomArgs", proxyContext);
			writer.WriteName("CustomArgs");
			proxyContext.BeginPerformanceMarker("CustomArgs");
			DataConverter.WriteString(writer, val.CustomArgs, proxyContext);
			proxyContext.EndPerformanceMarker("CustomArgs");
			CheckBlockedGetProperty("DeviceAppInstanceId", proxyContext);
			writer.WriteName("DeviceAppInstanceId");
			proxyContext.BeginPerformanceMarker("DeviceAppInstanceId");
			DataConverter.WriteGuid(writer, val.DeviceAppInstanceId, proxyContext);
			proxyContext.EndPerformanceMarker("DeviceAppInstanceId");
			CheckBlockedGetProperty("LastModifiedTimeStamp", proxyContext);
			writer.WriteName("LastModifiedTimeStamp");
			proxyContext.BeginPerformanceMarker("LastModifiedTimeStamp");
			DataConverter.WriteDateTime(writer, val.LastModifiedTimeStamp, proxyContext);
			proxyContext.EndPerformanceMarker("LastModifiedTimeStamp");
			CheckBlockedGetProperty("RegistrationTimeStamp", proxyContext);
			writer.WriteName("RegistrationTimeStamp");
			proxyContext.BeginPerformanceMarker("RegistrationTimeStamp");
			DataConverter.WriteDateTime(writer, val.RegistrationTimeStamp, proxyContext);
			proxyContext.EndPerformanceMarker("RegistrationTimeStamp");
			CheckBlockedGetProperty("ServiceToken", proxyContext);
			writer.WriteName("ServiceToken");
			proxyContext.BeginPerformanceMarker("ServiceToken");
			DataConverter.WriteString(writer, val.ServiceToken, proxyContext);
			proxyContext.EndPerformanceMarker("ServiceToken");
			CheckBlockedGetProperty("SubscriberType", proxyContext);
			writer.WriteName("SubscriberType");
			proxyContext.BeginPerformanceMarker("SubscriberType");
			DataConverter.WriteString(writer, val.SubscriberType, proxyContext);
			proxyContext.EndPerformanceMarker("SubscriberType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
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

	private static void Update_MethodProxy(SPPushNotificationSubscriber target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPushNotificationSubscriber val = (SPPushNotificationSubscriber)((target is SPPushNotificationSubscriber) ? target : null);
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
		case "CustomArgs":
			CheckBlockedSetProperty("CustomArgs", proxyContext);
			val.CustomArgs = node.ConvertTo<string>();
			break;
		case "ServiceToken":
			CheckBlockedSetProperty("ServiceToken", proxyContext);
			val.ServiceToken = node.ConvertTo<string>();
			break;
		case "SubscriberType":
			CheckBlockedSetProperty("SubscriberType", proxyContext);
			val.SubscriberType = node.ConvertTo<string>();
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
			Name = "CustomArgs",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomArgs",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeviceAppInstanceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "DeviceAppInstanceId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastModifiedTimeStamp",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastModifiedTimeStamp",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegistrationTimeStamp",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "RegistrationTimeStamp",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServiceToken",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServiceToken",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SubscriberType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubscriberType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "User",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "User",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
