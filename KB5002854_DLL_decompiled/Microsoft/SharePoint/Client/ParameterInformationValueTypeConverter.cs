using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ValueTypeConverter(typeof(ParameterInformation), TargetTypeId = "{e5f1c7ba-713a-4685-a6d0-236c18923b28}")]
internal class ParameterInformationValueTypeConverter : ValueTypeConverter
{
	protected internal override Type TargetType => typeof(ParameterInformation);

	protected internal override string TargetTypeScriptClientFullName => "SP.ParameterInformation";

	protected internal override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected internal override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		ParameterInformation obj = new ParameterInformation();
		return (ParameterInformation)InitFromXml(obj, node, proxyContext);
	}

	protected internal override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		ParameterInformation target = new ParameterInformation();
		return (ParameterInformation)InitFrom(target, values, proxyContext);
	}

	protected internal override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ParameterInformation parameterInformation))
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
			"Name" => parameterInformation.Name, 
			"ParameterTypeFullName" => parameterInformation.ParameterTypeFullName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected internal override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ParameterInformation parameterInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, parameterInformation.Name, proxyContext);
			writer.WriteName("ParameterTypeFullName");
			DataConverter.WriteString(writer, parameterInformation.ParameterTypeFullName, proxyContext);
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
			Name = "ParameterTypeFullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParameterTypeFullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
