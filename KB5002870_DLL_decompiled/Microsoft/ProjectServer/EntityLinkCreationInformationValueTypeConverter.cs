using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EntityLinkCreationInformation), TargetTypeId = "{8d15d7ed-7a87-4f41-9faa-a24acf12793c}")]
internal class EntityLinkCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EntityLinkCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EntityLinkCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EntityLinkCreationInformation obj = new EntityLinkCreationInformation();
		return (EntityLinkCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EntityLinkCreationInformation entityLinkCreationInformation = target as EntityLinkCreationInformation;
		if (entityLinkCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "EntityLinkType":
						entityLinkCreationInformation.EntityLinkType = DataConverter.ToEnum<EntityLinks.EntityLinkType>(item, proxyContext);
						break;
					case "Id":
						entityLinkCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Label":
						entityLinkCreationInformation.Label = DataConverter.ToString(item, proxyContext);
						break;
					case "Url":
						entityLinkCreationInformation.Url = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return entityLinkCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EntityLinkCreationInformation target = new EntityLinkCreationInformation();
		return (EntityLinkCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EntityLinkCreationInformation entityLinkCreationInformation))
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
			"EntityLinkType" => entityLinkCreationInformation.EntityLinkType, 
			"Id" => entityLinkCreationInformation.Id, 
			"Label" => entityLinkCreationInformation.Label, 
			"Url" => entityLinkCreationInformation.Url, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EntityLinkCreationInformation entityLinkCreationInformation))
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
		case "EntityLinkType":
			entityLinkCreationInformation.EntityLinkType = propValue.ConvertTo<EntityLinks.EntityLinkType>();
			break;
		case "Id":
			entityLinkCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Label":
			entityLinkCreationInformation.Label = propValue.ConvertTo<string>();
			break;
		case "Url":
			entityLinkCreationInformation.Url = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EntityLinkCreationInformation entityLinkCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("EntityLinkType");
			DataConverter.WriteEnum(writer, entityLinkCreationInformation.EntityLinkType, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, entityLinkCreationInformation.Id, proxyContext);
			writer.WriteName("Label");
			DataConverter.WriteString(writer, entityLinkCreationInformation.Label, proxyContext);
			writer.WriteName("Url");
			DataConverter.WriteString(writer, entityLinkCreationInformation.Url, proxyContext);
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
			Name = "EntityLinkType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EntityLinks.EntityLinkType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = EntityLinks.EntityLinkType.Conversation,
			OriginalName = "EntityLinkType",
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
			Name = "Label",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Label",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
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
