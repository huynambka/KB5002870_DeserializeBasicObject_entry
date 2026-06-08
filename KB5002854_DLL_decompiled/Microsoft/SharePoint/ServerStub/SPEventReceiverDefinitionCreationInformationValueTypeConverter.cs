using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPEventReceiverDefinitionCreationInformation), TargetTypeId = "{2c15382f-b6e4-41f6-8616-4cbe0080a5de}")]
internal class SPEventReceiverDefinitionCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPEventReceiverDefinitionCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.EventReceiverDefinitionCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPEventReceiverDefinitionCreationInformation obj = new SPEventReceiverDefinitionCreationInformation();
		return (object)(SPEventReceiverDefinitionCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPEventReceiverDefinitionCreationInformation val = (SPEventReceiverDefinitionCreationInformation)((target is SPEventReceiverDefinitionCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ReceiverAssembly":
						val.Assembly = DataConverter.ToString(item, proxyContext);
						break;
					case "ReceiverClass":
						val.Class = DataConverter.ToString(item, proxyContext);
						break;
					case "ReceiverName":
						val.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "SequenceNumber":
						val.SequenceNumber = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Synchronization":
						val.Synchronization = DataConverter.ToEnum<SPEventReceiverSynchronization>(item, proxyContext);
						break;
					case "EventType":
						val.Type = DataConverter.ToEnum<SPEventReceiverType>(item, proxyContext);
						break;
					case "ReceiverUrl":
						val.Url = DataConverter.ToString(item, proxyContext);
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
		SPEventReceiverDefinitionCreationInformation target = new SPEventReceiverDefinitionCreationInformation();
		return (object)(SPEventReceiverDefinitionCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEventReceiverDefinitionCreationInformation val = (SPEventReceiverDefinitionCreationInformation)((target is SPEventReceiverDefinitionCreationInformation) ? target : null);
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
			"ReceiverAssembly" => val.Assembly, 
			"ReceiverClass" => val.Class, 
			"ReceiverName" => val.Name, 
			"SequenceNumber" => val.SequenceNumber, 
			"Synchronization" => val.Synchronization, 
			"EventType" => val.Type, 
			"ReceiverUrl" => val.Url, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEventReceiverDefinitionCreationInformation val = (SPEventReceiverDefinitionCreationInformation)((target is SPEventReceiverDefinitionCreationInformation) ? target : null);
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
		case "ReceiverAssembly":
			val.Assembly = propValue.ConvertTo<string>();
			break;
		case "ReceiverClass":
			val.Class = propValue.ConvertTo<string>();
			break;
		case "ReceiverName":
			val.Name = propValue.ConvertTo<string>();
			break;
		case "SequenceNumber":
			val.SequenceNumber = propValue.ConvertTo<int>();
			break;
		case "Synchronization":
			val.Synchronization = propValue.ConvertTo<SPEventReceiverSynchronization>();
			break;
		case "EventType":
			val.Type = propValue.ConvertTo<SPEventReceiverType>();
			break;
		case "ReceiverUrl":
			val.Url = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverDefinitionCreationInformation val = (SPEventReceiverDefinitionCreationInformation)((target is SPEventReceiverDefinitionCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ReceiverAssembly");
			DataConverter.WriteString(writer, val.Assembly, proxyContext);
			writer.WriteName("ReceiverClass");
			DataConverter.WriteString(writer, val.Class, proxyContext);
			writer.WriteName("ReceiverName");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			writer.WriteName("SequenceNumber");
			DataConverter.WriteInt32(writer, val.SequenceNumber, proxyContext);
			writer.WriteName("Synchronization");
			DataConverter.WriteEnum<SPEventReceiverSynchronization>(writer, val.Synchronization, proxyContext);
			writer.WriteName("EventType");
			DataConverter.WriteEnum<SPEventReceiverType>(writer, val.Type, proxyContext);
			writer.WriteName("ReceiverUrl");
			DataConverter.WriteString(writer, val.Url, proxyContext);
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
			Name = "ReceiverAssembly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "ReceiverName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
