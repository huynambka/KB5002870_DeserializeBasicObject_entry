using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPContextWebInformation), TargetTypeId = "{df0c42fe-fc26-4d81-a32e-a40090d1acb7}")]
internal class SPContextWebInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPContextWebInformation);

	protected override string TargetTypeScriptClientFullName => "SP.ContextWebInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPContextWebInformation obj = new SPContextWebInformation();
		return (object)(SPContextWebInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPContextWebInformation target = new SPContextWebInformation();
		return (object)(SPContextWebInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPContextWebInformation val = (SPContextWebInformation)((target is SPContextWebInformation) ? target : null);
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
			"FormDigestTimeoutSeconds" => val.FormDigestTimeoutSeconds, 
			"FormDigestValue" => val.FormDigestValue, 
			"LibraryVersion" => val.LibraryVersion, 
			"SiteFullUrl" => val.SiteFullUrl, 
			"SupportedSchemaVersions" => val.SupportedSchemaVersions, 
			"WebFullUrl" => val.WebFullUrl, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPContextWebInformation val = (SPContextWebInformation)((target is SPContextWebInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("FormDigestTimeoutSeconds");
			DataConverter.WriteInt32(writer, val.FormDigestTimeoutSeconds, proxyContext);
			writer.WriteName("FormDigestValue");
			DataConverter.WriteString(writer, val.FormDigestValue, proxyContext);
			writer.WriteName("LibraryVersion");
			DataConverter.WriteString(writer, val.LibraryVersion, proxyContext);
			writer.WriteName("SiteFullUrl");
			DataConverter.WriteString(writer, val.SiteFullUrl, proxyContext);
			writer.WriteName("SupportedSchemaVersions");
			DataConverter.WriteStringArray(writer, val.SupportedSchemaVersions, proxyContext);
			writer.WriteName("WebFullUrl");
			DataConverter.WriteString(writer, val.WebFullUrl, proxyContext);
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
			Name = "FormDigestTimeoutSeconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FormDigestTimeoutSeconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FormDigestValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FormDigestValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LibraryVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LibraryVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteFullUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteFullUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SupportedSchemaVersions",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string[]),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SupportedSchemaVersions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebFullUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebFullUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
