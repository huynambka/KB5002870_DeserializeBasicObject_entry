using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPEventReceiverDefinition), TargetTypeId = "{a8d3515c-1135-4fff-95a6-4e5e5fff4adc}")]
internal class SPEventReceiverDefinitionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[8] { "ReceiverAssembly", "ReceiverClass", "ReceiverId", "ReceiverName", "SequenceNumber", "Synchronization", "EventType", "ReceiverUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{a8d3515c-1135-4fff-95a6-4e5e5fff4adc}");

	private static string[] s_keyProperties = new string[1] { "ReceiverId" };

	protected override Type TargetType => typeof(SPEventReceiverDefinition);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.EventReceiverDefinition";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPEventReceiverDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPEventReceiverDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete_Client();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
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
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ReceiverAssembly":
			CheckBlockedGetProperty("ReceiverAssembly", proxyContext);
			return val.Assembly;
		case "ReceiverClass":
			CheckBlockedGetProperty("ReceiverClass", proxyContext);
			return val.Class;
		case "ReceiverId":
			CheckBlockedGetProperty("ReceiverId", proxyContext);
			return val.Id;
		case "ReceiverName":
			CheckBlockedGetProperty("ReceiverName", proxyContext);
			return val.Name;
		case "SequenceNumber":
			CheckBlockedGetProperty("SequenceNumber", proxyContext);
			return val.SequenceNumber;
		case "Synchronization":
			CheckBlockedGetProperty("Synchronization", proxyContext);
			return val.Synchronization;
		case "EventType":
			CheckBlockedGetProperty("EventType", proxyContext);
			return val.Type;
		case "ReceiverUrl":
			CheckBlockedGetProperty("ReceiverUrl", proxyContext);
			return val.Url;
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
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ReceiverAssembly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReceiverAssembly", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Assembly, proxyContext);
			break;
		case "ReceiverClass":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReceiverClass", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Class, proxyContext);
			break;
		case "ReceiverId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReceiverId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "ReceiverName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReceiverName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "SequenceNumber":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SequenceNumber", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.SequenceNumber, proxyContext);
			break;
		case "Synchronization":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Synchronization", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPEventReceiverSynchronization>(writer, val.Synchronization, proxyContext);
			break;
		case "EventType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPEventReceiverType>(writer, val.Type, proxyContext);
			break;
		case "ReceiverUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReceiverUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ReceiverAssembly", proxyContext);
			writer.WriteName("ReceiverAssembly");
			proxyContext.BeginPerformanceMarker("ReceiverAssembly");
			DataConverter.WriteString(writer, val.Assembly, proxyContext);
			proxyContext.EndPerformanceMarker("ReceiverAssembly");
			CheckBlockedGetProperty("ReceiverClass", proxyContext);
			writer.WriteName("ReceiverClass");
			proxyContext.BeginPerformanceMarker("ReceiverClass");
			DataConverter.WriteString(writer, val.Class, proxyContext);
			proxyContext.EndPerformanceMarker("ReceiverClass");
			CheckBlockedGetProperty("ReceiverId", proxyContext);
			writer.WriteName("ReceiverId");
			proxyContext.BeginPerformanceMarker("ReceiverId");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("ReceiverId");
			CheckBlockedGetProperty("ReceiverName", proxyContext);
			writer.WriteName("ReceiverName");
			proxyContext.BeginPerformanceMarker("ReceiverName");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("ReceiverName");
			CheckBlockedGetProperty("SequenceNumber", proxyContext);
			writer.WriteName("SequenceNumber");
			proxyContext.BeginPerformanceMarker("SequenceNumber");
			DataConverter.WriteInt32(writer, val.SequenceNumber, proxyContext);
			proxyContext.EndPerformanceMarker("SequenceNumber");
			CheckBlockedGetProperty("Synchronization", proxyContext);
			writer.WriteName("Synchronization");
			proxyContext.BeginPerformanceMarker("Synchronization");
			DataConverter.WriteEnum<SPEventReceiverSynchronization>(writer, val.Synchronization, proxyContext);
			proxyContext.EndPerformanceMarker("Synchronization");
			CheckBlockedGetProperty("EventType", proxyContext);
			writer.WriteName("EventType");
			proxyContext.BeginPerformanceMarker("EventType");
			DataConverter.WriteEnum<SPEventReceiverType>(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("EventType");
			CheckBlockedGetProperty("ReceiverUrl", proxyContext);
			writer.WriteName("ReceiverUrl");
			proxyContext.BeginPerformanceMarker("ReceiverUrl");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("ReceiverUrl");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.ObjectUrlPath;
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

	private static void Update_MethodProxy(SPEventReceiverDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPEventReceiverDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete_Client();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEventReceiverDefinition val = (SPEventReceiverDefinition)((target is SPEventReceiverDefinition) ? target : null);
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
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "ReceiverAssembly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Assembly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReceiverClass",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Class",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReceiverId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReceiverName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SequenceNumber",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "SequenceNumber",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Synchronization",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPEventReceiverSynchronization),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPEventReceiverSynchronization)0,
			OriginalName = "Synchronization",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EventType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPEventReceiverType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPEventReceiverType)0,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReceiverUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
