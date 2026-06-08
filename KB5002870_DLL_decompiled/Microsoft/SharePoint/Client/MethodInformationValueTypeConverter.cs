using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ValueTypeConverter(typeof(MethodInformation), TargetTypeId = "{1614a4e8-648a-43c4-bbb7-eff8b3d668a9}")]
internal class MethodInformationValueTypeConverter : ValueTypeConverter
{
	protected internal override Type TargetType => typeof(MethodInformation);

	protected internal override string TargetTypeScriptClientFullName => "SP.MethodInformation";

	protected internal override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected internal override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		MethodInformation obj = new MethodInformation();
		return (MethodInformation)InitFromXml(obj, node, proxyContext);
	}

	protected internal override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		MethodInformation target = new MethodInformation();
		return (MethodInformation)InitFrom(target, values, proxyContext);
	}

	protected internal override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is MethodInformation methodInformation))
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
			"IsBeta" => methodInformation.IsBeta, 
			"Name" => methodInformation.Name, 
			"Parameters" => methodInformation.Parameters, 
			"ReturnTypeFullName" => methodInformation.ReturnTypeFullName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected internal override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is MethodInformation methodInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("IsBeta");
			DataConverter.WriteBoolean(writer, methodInformation.IsBeta, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, methodInformation.Name, proxyContext);
			writer.WriteName("Parameters");
			DataConverter.WriteAsJsonArray(writer, methodInformation.Parameters, proxyContext);
			writer.WriteName("ReturnTypeFullName");
			DataConverter.WriteString(writer, methodInformation.ReturnTypeFullName, proxyContext);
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
			Name = "Parameters",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<ParameterInformation>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Parameters",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReturnTypeFullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ReturnTypeFullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
