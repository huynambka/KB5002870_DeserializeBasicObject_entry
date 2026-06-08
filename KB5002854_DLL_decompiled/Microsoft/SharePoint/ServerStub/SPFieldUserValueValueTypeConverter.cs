using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPFieldUserValue), TargetTypeId = "{c956ab54-16bd-4c18-89d2-996f57282a6f}")]
internal class SPFieldUserValueValueTypeConverter : SPFieldLookupValueValueTypeConverter
{
	protected override Type TargetType => typeof(SPFieldUserValue);

	protected override Type TargetBaseType => typeof(SPFieldLookupValue);

	protected override string TargetTypeScriptClientFullName => "SP.FieldUserValue";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CustomCreateFromXml(XmlNode node, ProxyContext context)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string text = string.Empty;
		int num = -1;
		foreach (XmlNode childNode in node.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode.Attributes["Name"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (value == "LookupValue")
				{
					text = DataConverter.ToString(childNode, context);
				}
				else if (value == "LookupId")
				{
					num = DataConverter.ToInt32(childNode, context);
				}
			}
		}
		return (object)new SPFieldUserValue(SPContext.Current.Web, num, text);
	}

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPFieldUserValue obj = new SPFieldUserValue();
		return (object)(SPFieldUserValue)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPFieldUserValue target = new SPFieldUserValue();
		return (object)(SPFieldUserValue)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldUserValue val = (SPFieldUserValue)((target is SPFieldUserValue) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Email")
		{
			return val.Email_Client;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldUserValue val = (SPFieldUserValue)((target is SPFieldUserValue) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Email");
			DataConverter.WriteString(writer, val.Email_Client, proxyContext);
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
			Name = "Email",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Email_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
