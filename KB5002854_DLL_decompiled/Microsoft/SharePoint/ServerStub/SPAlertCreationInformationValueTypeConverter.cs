using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPAlertCreationInformation), TargetTypeId = "{f0c12e8e-54f5-4e31-b015-f4f824eea024}")]
internal class SPAlertCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPAlertCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.AlertCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAlertCreationInformation obj = new SPAlertCreationInformation();
		return (object)(SPAlertCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPAlertCreationInformation val = (SPAlertCreationInformation)((target is SPAlertCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AlertFrequency":
						val.AlertFrequency = DataConverter.ToEnum<SPAlertFrequency>(item, proxyContext);
						break;
					case "AlertTemplateName":
						val.AlertTemplateName = DataConverter.ToString(item, proxyContext);
						break;
					case "AlertTime":
						val.AlertTime = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "AlertType":
						val.AlertType = DataConverter.ToEnum<SPAlertType>(item, proxyContext);
						break;
					case "AlwaysNotify":
						val.AlwaysNotify = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "DeliveryChannels":
						val.DeliveryChannels = DataConverter.ToEnum<SPAlertDeliveryChannels>(item, proxyContext);
						break;
					case "EventType":
						val.EventType = DataConverter.ToEnum<SPEventType>(item, proxyContext);
						break;
					case "EventTypeBitmask":
						val.EventTypeBitmask = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Filter":
						val.Filter = DataConverter.ToString(item, proxyContext);
						break;
					case "Item":
						val.Item = DataConverter.GetObject<SPListItem>(item, proxyContext);
						break;
					case "List":
						val.List = DataConverter.GetObject<SPList>(item, proxyContext);
						break;
					case "Properties":
						val.Properties = DataConverter.ToDictionary<string>(item, proxyContext);
						break;
					case "Status":
						val.Status = DataConverter.ToEnum<SPAlertStatus>(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "User":
						val.User = DataConverter.GetObject<SPUser>(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAlertCreationInformation target = new SPAlertCreationInformation();
		return (object)(SPAlertCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlertCreationInformation val = (SPAlertCreationInformation)((target is SPAlertCreationInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"AlertFrequency" => val.AlertFrequency, 
			"AlertTemplateName" => val.AlertTemplateName, 
			"AlertTime" => val.AlertTime, 
			"AlertType" => val.AlertType, 
			"AlwaysNotify" => val.AlwaysNotify, 
			"DeliveryChannels" => val.DeliveryChannels, 
			"EventType" => val.EventType, 
			"EventTypeBitmask" => val.EventTypeBitmask, 
			"Filter" => val.Filter, 
			"Item" => val.Item, 
			"List" => val.List, 
			"Properties" => val.Properties, 
			"Status" => val.Status, 
			"Title" => val.Title, 
			"User" => val.User, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAlertCreationInformation val = (SPAlertCreationInformation)((target is SPAlertCreationInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AlertFrequency":
			val.AlertFrequency = propValue.ConvertTo<SPAlertFrequency>();
			break;
		case "AlertTemplateName":
			val.AlertTemplateName = propValue.ConvertTo<string>();
			break;
		case "AlertTime":
			val.AlertTime = propValue.ConvertTo<DateTime>();
			break;
		case "AlertType":
			val.AlertType = propValue.ConvertTo<SPAlertType>();
			break;
		case "AlwaysNotify":
			val.AlwaysNotify = propValue.ConvertTo<bool>();
			break;
		case "DeliveryChannels":
			val.DeliveryChannels = propValue.ConvertTo<SPAlertDeliveryChannels>();
			break;
		case "EventType":
			val.EventType = propValue.ConvertTo<SPEventType>();
			break;
		case "EventTypeBitmask":
			val.EventTypeBitmask = propValue.ConvertTo<int>();
			break;
		case "Filter":
			val.Filter = propValue.ConvertTo<string>();
			break;
		case "Item":
			val.Item = propValue.ConvertTo<SPListItem>();
			break;
		case "List":
			val.List = propValue.ConvertTo<SPList>();
			break;
		case "Properties":
			val.Properties = propValue.ConvertTo<Dictionary<string, string>>();
			break;
		case "Status":
			val.Status = propValue.ConvertTo<SPAlertStatus>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "User":
			val.User = propValue.ConvertTo<SPUser>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		SPAlertCreationInformation val = (SPAlertCreationInformation)((target is SPAlertCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AlertFrequency");
			DataConverter.WriteEnum<SPAlertFrequency>(writer, val.AlertFrequency, proxyContext);
			writer.WriteName("AlertTemplateName");
			DataConverter.WriteString(writer, val.AlertTemplateName, proxyContext);
			writer.WriteName("AlertTime");
			DataConverter.WriteDateTime(writer, val.AlertTime, proxyContext);
			writer.WriteName("AlertType");
			DataConverter.WriteEnum<SPAlertType>(writer, val.AlertType, proxyContext);
			writer.WriteName("AlwaysNotify");
			DataConverter.WriteBoolean(writer, val.AlwaysNotify, proxyContext);
			writer.WriteName("DeliveryChannels");
			DataConverter.WriteEnum<SPAlertDeliveryChannels>(writer, val.DeliveryChannels, proxyContext);
			writer.WriteName("EventType");
			DataConverter.WriteEnum<SPEventType>(writer, val.EventType, proxyContext);
			writer.WriteName("EventTypeBitmask");
			DataConverter.WriteInt32(writer, val.EventTypeBitmask, proxyContext);
			writer.WriteName("Filter");
			DataConverter.WriteString(writer, val.Filter, proxyContext);
			writer.WriteName("Properties");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.Properties, proxyContext);
			writer.WriteName("Status");
			DataConverter.WriteEnum<SPAlertStatus>(writer, val.Status, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
		}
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
			ReadOnly = false,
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
			ExcludeFromDefaultRetrieval = false,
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
			ReadOnly = false,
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
			Name = "EventTypeBitmask",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EventTypeBitmask",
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
			Name = "Item",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItem),
			ReadOnly = false,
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
			Name = "List",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = false,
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
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties",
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
			ReadOnly = false,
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
