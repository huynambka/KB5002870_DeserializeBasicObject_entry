using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ValueTypeConverter(typeof(PropertyInformation), TargetTypeId = "{8a97615e-a7ae-4e30-9934-aedfb947f7e1}")]
internal class PropertyInformationValueTypeConverter : ValueTypeConverter
{
	protected internal override Type TargetType => typeof(PropertyInformation);

	protected internal override string TargetTypeScriptClientFullName => "SP.PropertyInformation";

	protected internal override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected internal override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		PropertyInformation obj = new PropertyInformation();
		return (PropertyInformation)InitFromXml(obj, node, proxyContext);
	}

	protected internal override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		PropertyInformation target = new PropertyInformation();
		return (PropertyInformation)InitFrom(target, values, proxyContext);
	}

	protected internal override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PropertyInformation propertyInformation))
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
			"ExcludeFromDefaultRetrieval" => propertyInformation.ExcludeFromDefaultRetrieval, 
			"IsBeta" => propertyInformation.IsBeta, 
			"Name" => propertyInformation.Name, 
			"PropertyTypeFullName" => propertyInformation.PropertyTypeFullName, 
			"ReadOnly" => propertyInformation.ReadOnly, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected internal override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PropertyInformation propertyInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ExcludeFromDefaultRetrieval");
			DataConverter.WriteBoolean(writer, propertyInformation.ExcludeFromDefaultRetrieval, proxyContext);
			writer.WriteName("IsBeta");
			DataConverter.WriteBoolean(writer, propertyInformation.IsBeta, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, propertyInformation.Name, proxyContext);
			writer.WriteName("PropertyTypeFullName");
			DataConverter.WriteString(writer, propertyInformation.PropertyTypeFullName, proxyContext);
			writer.WriteName("ReadOnly");
			DataConverter.WriteBoolean(writer, propertyInformation.ReadOnly, proxyContext);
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
			Name = "ExcludeFromDefaultRetrieval",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeFromDefaultRetrieval",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsBeta",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsBeta",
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
			Name = "PropertyTypeFullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PropertyTypeFullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
