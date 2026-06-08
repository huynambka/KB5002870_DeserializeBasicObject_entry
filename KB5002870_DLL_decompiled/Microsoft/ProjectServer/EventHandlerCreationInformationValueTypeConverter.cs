using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EventHandlerCreationInformation), TargetTypeId = "{5e2b3370-c655-4803-acd8-b3705905e433}")]
internal class EventHandlerCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EventHandlerCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EventHandlerCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EventHandlerCreationInformation obj = new EventHandlerCreationInformation();
		return (EventHandlerCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EventHandlerCreationInformation eventHandlerCreationInformation = target as EventHandlerCreationInformation;
		if (eventHandlerCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AssemblyName":
						eventHandlerCreationInformation.AssemblyName = DataConverter.ToString(item, proxyContext);
						break;
					case "ClassName":
						eventHandlerCreationInformation.ClassName = DataConverter.ToString(item, proxyContext);
						break;
					case "Description":
						eventHandlerCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "EndpointUrl":
						eventHandlerCreationInformation.EndpointUrl = DataConverter.GetObject<Uri>(item, proxyContext);
						break;
					case "EventId":
						eventHandlerCreationInformation.EventId = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Id":
						eventHandlerCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						eventHandlerCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Order":
						eventHandlerCreationInformation.Order = DataConverter.ToInt32(item, proxyContext);
						break;
					}
				}
			}
		}
		return eventHandlerCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EventHandlerCreationInformation target = new EventHandlerCreationInformation();
		return (EventHandlerCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EventHandlerCreationInformation eventHandlerCreationInformation))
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
			"AssemblyName" => eventHandlerCreationInformation.AssemblyName, 
			"ClassName" => eventHandlerCreationInformation.ClassName, 
			"Description" => eventHandlerCreationInformation.Description, 
			"EndpointUrl" => eventHandlerCreationInformation.EndpointUrl, 
			"EventId" => eventHandlerCreationInformation.EventId, 
			"Id" => eventHandlerCreationInformation.Id, 
			"Name" => eventHandlerCreationInformation.Name, 
			"Order" => eventHandlerCreationInformation.Order, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EventHandlerCreationInformation eventHandlerCreationInformation))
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
		case "AssemblyName":
			eventHandlerCreationInformation.AssemblyName = propValue.ConvertTo<string>();
			break;
		case "ClassName":
			eventHandlerCreationInformation.ClassName = propValue.ConvertTo<string>();
			break;
		case "Description":
			eventHandlerCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "EndpointUrl":
			eventHandlerCreationInformation.EndpointUrl = propValue.ConvertTo<Uri>();
			break;
		case "EventId":
			eventHandlerCreationInformation.EventId = propValue.ConvertTo<int>();
			break;
		case "Id":
			eventHandlerCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			eventHandlerCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "Order":
			eventHandlerCreationInformation.Order = propValue.ConvertTo<int>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EventHandlerCreationInformation eventHandlerCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AssemblyName");
			DataConverter.WriteString(writer, eventHandlerCreationInformation.AssemblyName, proxyContext);
			writer.WriteName("ClassName");
			DataConverter.WriteString(writer, eventHandlerCreationInformation.ClassName, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, eventHandlerCreationInformation.Description, proxyContext);
			writer.WriteName("EndpointUrl");
			DataConverter.WriteAsJson(writer, eventHandlerCreationInformation.EndpointUrl, proxyContext);
			writer.WriteName("EventId");
			DataConverter.WriteInt32(writer, eventHandlerCreationInformation.EventId, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, eventHandlerCreationInformation.Id, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, eventHandlerCreationInformation.Name, proxyContext);
			writer.WriteName("Order");
			DataConverter.WriteInt32(writer, eventHandlerCreationInformation.Order, proxyContext);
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
			Name = "AssemblyName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssemblyName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ClassName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ClassName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EndpointUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EndpointUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EventId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EventId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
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
			Name = "Name",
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
			Name = "Order",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Order",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
