using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAlert), TargetTypeId = "{004daa6c-acc5-48fc-877a-2604a2cb3358}")]
internal class SPAlertServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[16]
	{
		"AlertFrequency", "AlertTemplateName", "AlertTime", "AlertType", "AlwaysNotify", "DeliveryChannels", "EventType", "Filter", "ID", "ItemID",
		"ListID", "ListUrl", "Properties", "Status", "Title", "UserId"
	};

	private static string[] s_refProperties = new string[4] { "AllProperties", "Item", "List", "User" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[4] { "AlertTime", "ItemID", "ListID", "ListUrl" };

	private static Guid s_targetTypeId = new Guid("{004daa6c-acc5-48fc-877a-2604a2cb3358}");

	protected override Type TargetType => typeof(SPAlert);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Alert";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void UpdateAlert_MethodProxy(SPAlert target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "UpdateAlert")
		{
			isVoid = true;
			CheckBlockedMethod("UpdateAlert", proxyContext);
			UpdateAlert_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AlertFrequency":
			CheckBlockedGetProperty("AlertFrequency", proxyContext);
			return val.AlertFrequency;
		case "AlertTemplateName":
			CheckBlockedGetProperty("AlertTemplateName", proxyContext);
			return val.AlertTemplateName;
		case "AlertTime":
			CheckBlockedGetProperty("AlertTime", proxyContext);
			return val.AlertTime;
		case "AlertType":
			CheckBlockedGetProperty("AlertType", proxyContext);
			return val.AlertType;
		case "AllProperties":
			CheckBlockedGetProperty("AllProperties", proxyContext);
			return val.AllProperties;
		case "AlwaysNotify":
			CheckBlockedGetProperty("AlwaysNotify", proxyContext);
			return val.AlwaysNotify;
		case "DeliveryChannels":
			CheckBlockedGetProperty("DeliveryChannels", proxyContext);
			return val.DeliveryChannels;
		case "EventType":
			CheckBlockedGetProperty("EventType", proxyContext);
			return val.EventType;
		case "Filter":
			CheckBlockedGetProperty("Filter", proxyContext);
			return val.Filter;
		case "ID":
			CheckBlockedGetProperty("ID", proxyContext);
			return val.ID;
		case "Item":
			CheckBlockedGetProperty("Item", proxyContext);
			return val.Item;
		case "ItemID":
			CheckBlockedGetProperty("ItemID", proxyContext);
			return val.ItemID;
		case "List":
			CheckBlockedGetProperty("List", proxyContext);
			return val.List;
		case "ListID":
			CheckBlockedGetProperty("ListID", proxyContext);
			return val.ListID;
		case "ListUrl":
			CheckBlockedGetProperty("ListUrl", proxyContext);
			return val.ListUrl;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return val.PropertiesDictionary;
		case "Status":
			CheckBlockedGetProperty("Status", proxyContext);
			return val.Status;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "User":
			CheckBlockedGetProperty("User", proxyContext);
			return val.User;
		case "UserId":
			CheckBlockedGetProperty("UserId", proxyContext);
			return val.UserId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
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
		case "AlertFrequency":
			CheckBlockedSetProperty("AlertFrequency", proxyContext);
			val.AlertFrequency = DataConverter.ToEnum<SPAlertFrequency>(node, proxyContext);
			break;
		case "AlertTime":
			CheckBlockedSetProperty("AlertTime", proxyContext);
			val.AlertTime = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "AlwaysNotify":
			CheckBlockedSetProperty("AlwaysNotify", proxyContext);
			val.AlwaysNotify = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DeliveryChannels":
			CheckBlockedSetProperty("DeliveryChannels", proxyContext);
			val.DeliveryChannels = DataConverter.ToEnum<SPAlertDeliveryChannels>(node, proxyContext);
			break;
		case "EventType":
			CheckBlockedSetProperty("EventType", proxyContext);
			val.EventType = DataConverter.ToEnum<SPEventType>(node, proxyContext);
			break;
		case "Filter":
			CheckBlockedSetProperty("Filter", proxyContext);
			val.Filter = DataConverter.ToString(node, proxyContext);
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			val.Status = DataConverter.ToEnum<SPAlertStatus>(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AlertFrequency":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlertFrequency", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAlertFrequency>(writer, val.AlertFrequency, proxyContext);
			break;
		case "AlertTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlertTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AlertTemplateName, proxyContext);
			break;
		case "AlertTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlertTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.AlertTime, proxyContext);
			break;
		case "AlertType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlertType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAlertType>(writer, val.AlertType, proxyContext);
			break;
		case "AllProperties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllProperties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AllProperties, field.ObjectQuery, proxyContext);
			break;
		case "AlwaysNotify":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlwaysNotify", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AlwaysNotify, proxyContext);
			break;
		case "DeliveryChannels":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeliveryChannels", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAlertDeliveryChannels>(writer, val.DeliveryChannels, proxyContext);
			break;
		case "EventType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPEventType>(writer, val.EventType, proxyContext);
			break;
		case "Filter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Filter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Filter, proxyContext);
			break;
		case "ID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ID", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			break;
		case "Item":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Item", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Item, field.ObjectQuery, proxyContext);
			break;
		case "ItemID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemID", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemID, proxyContext);
			break;
		case "List":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("List", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.List, field.ObjectQuery, proxyContext);
			break;
		case "ListID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListID", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListID, proxyContext);
			break;
		case "ListUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListUrl, proxyContext);
			break;
		case "Properties":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.PropertiesDictionary, proxyContext);
			break;
		case "Status":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Status", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAlertStatus>(writer, val.Status, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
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
		case "UserId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.UserId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AlertFrequency", proxyContext);
			writer.WriteName("AlertFrequency");
			proxyContext.BeginPerformanceMarker("AlertFrequency");
			DataConverter.WriteEnum<SPAlertFrequency>(writer, val.AlertFrequency, proxyContext);
			proxyContext.EndPerformanceMarker("AlertFrequency");
			CheckBlockedGetProperty("AlertTemplateName", proxyContext);
			writer.WriteName("AlertTemplateName");
			proxyContext.BeginPerformanceMarker("AlertTemplateName");
			DataConverter.WriteString(writer, val.AlertTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("AlertTemplateName");
			CheckBlockedGetProperty("AlertType", proxyContext);
			writer.WriteName("AlertType");
			proxyContext.BeginPerformanceMarker("AlertType");
			DataConverter.WriteEnum<SPAlertType>(writer, val.AlertType, proxyContext);
			proxyContext.EndPerformanceMarker("AlertType");
			CheckBlockedGetProperty("AlwaysNotify", proxyContext);
			writer.WriteName("AlwaysNotify");
			proxyContext.BeginPerformanceMarker("AlwaysNotify");
			DataConverter.WriteBoolean(writer, val.AlwaysNotify, proxyContext);
			proxyContext.EndPerformanceMarker("AlwaysNotify");
			CheckBlockedGetProperty("DeliveryChannels", proxyContext);
			writer.WriteName("DeliveryChannels");
			proxyContext.BeginPerformanceMarker("DeliveryChannels");
			DataConverter.WriteEnum<SPAlertDeliveryChannels>(writer, val.DeliveryChannels, proxyContext);
			proxyContext.EndPerformanceMarker("DeliveryChannels");
			CheckBlockedGetProperty("EventType", proxyContext);
			writer.WriteName("EventType");
			proxyContext.BeginPerformanceMarker("EventType");
			DataConverter.WriteEnum<SPEventType>(writer, val.EventType, proxyContext);
			proxyContext.EndPerformanceMarker("EventType");
			CheckBlockedGetProperty("Filter", proxyContext);
			writer.WriteName("Filter");
			proxyContext.BeginPerformanceMarker("Filter");
			DataConverter.WriteString(writer, val.Filter, proxyContext);
			proxyContext.EndPerformanceMarker("Filter");
			CheckBlockedGetProperty("ID", proxyContext);
			writer.WriteName("ID");
			proxyContext.BeginPerformanceMarker("ID");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("ID");
			CheckBlockedGetProperty("Properties", proxyContext);
			writer.WriteName("Properties");
			proxyContext.BeginPerformanceMarker("Properties");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.PropertiesDictionary, proxyContext);
			proxyContext.EndPerformanceMarker("Properties");
			CheckBlockedGetProperty("Status", proxyContext);
			writer.WriteName("Status");
			proxyContext.BeginPerformanceMarker("Status");
			DataConverter.WriteEnum<SPAlertStatus>(writer, val.Status, proxyContext);
			proxyContext.EndPerformanceMarker("Status");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("UserId", proxyContext);
			writer.WriteName("UserId");
			proxyContext.BeginPerformanceMarker("UserId");
			DataConverter.WriteInt32(writer, val.UserId, proxyContext);
			proxyContext.EndPerformanceMarker("UserId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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

	private static void UpdateAlert_MethodProxy(SPAlert target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "UpdateAlert")
		{
			isVoid = true;
			CheckBlockedMethod("UpdateAlert", proxyContext);
			UpdateAlert_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlert val = (SPAlert)((target is SPAlert) ? target : null);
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
		case "AlertFrequency":
			CheckBlockedSetProperty("AlertFrequency", proxyContext);
			val.AlertFrequency = node.ConvertTo<SPAlertFrequency>();
			break;
		case "AlertTime":
			CheckBlockedSetProperty("AlertTime", proxyContext);
			val.AlertTime = node.ConvertTo<DateTime>();
			break;
		case "AlwaysNotify":
			CheckBlockedSetProperty("AlwaysNotify", proxyContext);
			val.AlwaysNotify = node.ConvertTo<bool>();
			break;
		case "DeliveryChannels":
			CheckBlockedSetProperty("DeliveryChannels", proxyContext);
			val.DeliveryChannels = node.ConvertTo<SPAlertDeliveryChannels>();
			break;
		case "EventType":
			CheckBlockedSetProperty("EventType", proxyContext);
			val.EventType = node.ConvertTo<SPEventType>();
			break;
		case "Filter":
			CheckBlockedSetProperty("Filter", proxyContext);
			val.Filter = node.ConvertTo<string>();
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			val.Status = node.ConvertTo<SPAlertStatus>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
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
			Name = "UpdateAlert",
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
			Name = "AlertFrequency",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAlertFrequency),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAlertFrequency)0,
			OriginalName = "AlertFrequency",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlertTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AlertTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlertTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "AlertTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlertType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAlertType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAlertType)0,
			OriginalName = "AlertType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllProperties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AllProperties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlwaysNotify",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AlwaysNotify",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeliveryChannels",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAlertDeliveryChannels),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAlertDeliveryChannels)0,
			OriginalName = "DeliveryChannels",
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
			PropertyType = typeof(SPEventType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPEventType)0,
			OriginalName = "EventType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Filter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Filter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Item",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItem),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Item",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "List",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPList),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "List",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PropertiesDictionary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAlertStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAlertStatus)0,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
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
		yield return new PropertyInformation
		{
			Name = "UserId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "UserId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
