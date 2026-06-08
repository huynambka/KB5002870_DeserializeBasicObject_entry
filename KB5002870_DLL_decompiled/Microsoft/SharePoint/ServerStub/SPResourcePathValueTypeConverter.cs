using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPResourcePath), TargetTypeId = "{a265a356-274b-4e6c-b0ef-bbc22bd0969a}")]
internal class SPResourcePathValueTypeConverter : ValueTypeConverter
{
	private const string DecodedUrlPropertyName = "DecodedUrl";

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPResourcePath);

	protected override string TargetTypeScriptClientFullName => "SP.ResourcePath";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CustomCreateFromXml(XmlNode node, ProxyContext context)
	{
		string text = string.Empty;
		foreach (XmlNode childNode in node.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes["Name"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (value == "DecodedUrl")
				{
					text = DataConverter.ToString(childNode, context);
					break;
				}
			}
		}
		return SPResourcePath.FromDecodedUrl(text);
	}

	protected override object CustomCreateFrom(NamedClientValueCollection values, ProxyContext context)
	{
		string text = string.Empty;
		if (values != null && values.TryGetValue("DecodedUrl", out var value))
		{
			text = value.ConvertTo<string>();
		}
		return SPResourcePath.FromDecodedUrl(text);
	}

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPResourcePath val = (SPResourcePath)((target is SPResourcePath) ? target : null);
		if (val == (SPResourcePath)null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "DecodedUrl")
		{
			return val.DecodedUrl;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPResourcePath val = (SPResourcePath)((target is SPResourcePath) ? target : null);
		if (!(val == (SPResourcePath)null))
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("DecodedUrl");
			DataConverter.WriteString(writer, val.DecodedUrl, proxyContext);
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
			Name = "DecodedUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DecodedUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
