using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPContentTypeId), TargetTypeId = "{da0f1e90-296f-480e-bc27-cefe51eff241}")]
internal class SPContentTypeIdValueTypeConverter : ValueTypeConverter
{
	private const string StringValuePropertyName = "StringValue";

	private static readonly Guid SPContentTypeIdRestCustomTypeConverterKillSwitch = new Guid("{9124E275-9221-4326-B056-9A66D942FBC4}");

	protected override Type TargetType => typeof(SPContentTypeId);

	protected override string TargetTypeScriptClientFullName => "SP.ContentTypeId";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CustomCreateFromXml(XmlNode node, ProxyContext context)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		foreach (XmlNode childNode in node.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes["Name"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (value == "StringValue")
				{
					text = DataConverter.ToString(childNode, context);
					break;
				}
			}
		}
		return (object)new SPContentTypeId(text);
	}

	protected override object CustomCreateFrom(NamedClientValueCollection values, ProxyContext context)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (SPKillSwitch.IsActivated(SPContentTypeIdRestCustomTypeConverterKillSwitch, "04/10/2018", "Use custom REST type converter for SPContentTypeId class"))
		{
			return base.CustomCreateFrom(values, context);
		}
		string text = string.Empty;
		if (values != null && values.TryGetValue("StringValue", out var value))
		{
			text = value.ConvertTo<string>();
		}
		return (object)new SPContentTypeId(text);
	}

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = (SPContentTypeId)InitFromXml((object)default(SPContentTypeId), node, proxyContext);
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		SPContentTypeId val = (SPContentTypeId)target;
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "StringValue")
		{
			return ((SPContentTypeId)(ref val)).StringValue;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (target != null)
		{
			SPContentTypeId val = (SPContentTypeId)target;
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("StringValue");
			DataConverter.WriteString(writer, ((SPContentTypeId)(ref val)).StringValue, proxyContext);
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
			Name = "StringValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StringValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
