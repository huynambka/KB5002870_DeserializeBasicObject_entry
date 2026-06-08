using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(LookupEntryCreationInformation), TargetTypeId = "{94b03b0e-e73f-42f2-907e-bfa010beb957}")]
internal class LookupEntryCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(LookupEntryCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.LookupEntryCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		LookupEntryCreationInformation obj = new LookupEntryCreationInformation();
		return (LookupEntryCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		LookupEntryCreationInformation lookupEntryCreationInformation = target as LookupEntryCreationInformation;
		if (lookupEntryCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						lookupEntryCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						lookupEntryCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ParentId":
						lookupEntryCreationInformation.ParentId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "SortIndex":
						lookupEntryCreationInformation.SortIndex = DataConverter.ToDecimal(item, proxyContext);
						break;
					case "Value":
						lookupEntryCreationInformation.Value = DataConverter.GetObject<LookupEntryValue>(item, proxyContext);
						break;
					}
				}
			}
		}
		return lookupEntryCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		LookupEntryCreationInformation target = new LookupEntryCreationInformation();
		return (LookupEntryCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupEntryCreationInformation lookupEntryCreationInformation))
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
			"Description" => lookupEntryCreationInformation.Description, 
			"Id" => lookupEntryCreationInformation.Id, 
			"ParentId" => lookupEntryCreationInformation.ParentId, 
			"SortIndex" => lookupEntryCreationInformation.SortIndex, 
			"Value" => lookupEntryCreationInformation.Value, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupEntryCreationInformation lookupEntryCreationInformation))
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
		case "Description":
			lookupEntryCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "Id":
			lookupEntryCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "ParentId":
			lookupEntryCreationInformation.ParentId = propValue.ConvertTo<Guid>();
			break;
		case "SortIndex":
			lookupEntryCreationInformation.SortIndex = propValue.ConvertTo<decimal>();
			break;
		case "Value":
			lookupEntryCreationInformation.Value = propValue.ConvertTo<LookupEntryValue>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupEntryCreationInformation lookupEntryCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, lookupEntryCreationInformation.Description, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, lookupEntryCreationInformation.Id, proxyContext);
			writer.WriteName("ParentId");
			DataConverter.WriteGuid(writer, lookupEntryCreationInformation.ParentId, proxyContext);
			writer.WriteName("SortIndex");
			DataConverter.WriteDecimal(writer, lookupEntryCreationInformation.SortIndex, proxyContext);
			writer.WriteName("Value");
			DataConverter.WriteAsJson(writer, lookupEntryCreationInformation.Value, proxyContext);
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
			Name = "ParentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ParentId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SortIndex",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(decimal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0m,
			OriginalName = "SortIndex",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Value",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupEntryValue),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Value",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
