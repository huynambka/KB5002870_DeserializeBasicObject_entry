using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EnterpriseResourceCreationInformation), TargetTypeId = "{4a670666-e25a-42a5-aaf1-f517d9fdae9a}")]
internal class EnterpriseResourceCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EnterpriseResourceCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseResourceCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EnterpriseResourceCreationInformation obj = new EnterpriseResourceCreationInformation();
		return (EnterpriseResourceCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EnterpriseResourceCreationInformation enterpriseResourceCreationInformation = target as EnterpriseResourceCreationInformation;
		if (enterpriseResourceCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Id":
						enterpriseResourceCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "IsBudget":
						enterpriseResourceCreationInformation.IsBudget = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsGeneric":
						enterpriseResourceCreationInformation.IsGeneric = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsInactive":
						enterpriseResourceCreationInformation.IsInactive = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Name":
						enterpriseResourceCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "ResourceType":
						enterpriseResourceCreationInformation.ResourceType = DataConverter.ToEnum<EnterpriseResourceType>(item, proxyContext);
						break;
					}
				}
			}
		}
		return enterpriseResourceCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EnterpriseResourceCreationInformation target = new EnterpriseResourceCreationInformation();
		return (EnterpriseResourceCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCreationInformation enterpriseResourceCreationInformation))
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
			"Id" => enterpriseResourceCreationInformation.Id, 
			"IsBudget" => enterpriseResourceCreationInformation.IsBudget, 
			"IsGeneric" => enterpriseResourceCreationInformation.IsGeneric, 
			"IsInactive" => enterpriseResourceCreationInformation.IsInactive, 
			"Name" => enterpriseResourceCreationInformation.Name, 
			"ResourceType" => enterpriseResourceCreationInformation.ResourceType, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCreationInformation enterpriseResourceCreationInformation))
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
		case "Id":
			enterpriseResourceCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "IsBudget":
			enterpriseResourceCreationInformation.IsBudget = propValue.ConvertTo<bool>();
			break;
		case "IsGeneric":
			enterpriseResourceCreationInformation.IsGeneric = propValue.ConvertTo<bool>();
			break;
		case "IsInactive":
			enterpriseResourceCreationInformation.IsInactive = propValue.ConvertTo<bool>();
			break;
		case "Name":
			enterpriseResourceCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "ResourceType":
			enterpriseResourceCreationInformation.ResourceType = propValue.ConvertTo<EnterpriseResourceType>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseResourceCreationInformation enterpriseResourceCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, enterpriseResourceCreationInformation.Id, proxyContext);
			writer.WriteName("IsBudget");
			DataConverter.WriteBoolean(writer, enterpriseResourceCreationInformation.IsBudget, proxyContext);
			writer.WriteName("IsGeneric");
			DataConverter.WriteBoolean(writer, enterpriseResourceCreationInformation.IsGeneric, proxyContext);
			writer.WriteName("IsInactive");
			DataConverter.WriteBoolean(writer, enterpriseResourceCreationInformation.IsInactive, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, enterpriseResourceCreationInformation.Name, proxyContext);
			writer.WriteName("ResourceType");
			DataConverter.WriteEnum(writer, enterpriseResourceCreationInformation.ResourceType, proxyContext);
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
			Name = "IsBudget",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsBudget",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsGeneric",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsGeneric",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsInactive",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsInactive",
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
			Name = "ResourceType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResourceType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = EnterpriseResourceType.NotSpecified,
			OriginalName = "ResourceType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
