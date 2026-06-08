using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPChangeLogItemQuery), TargetTypeId = "{820ed5a1-95f7-493b-88fa-266e9db920af}")]
internal class SPChangeLogItemQueryValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPChangeLogItemQuery);

	protected override string TargetTypeScriptClientFullName => "SP.ChangeLogItemQuery";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPChangeLogItemQuery obj = new SPChangeLogItemQuery();
		return (object)(SPChangeLogItemQuery)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPChangeLogItemQuery val = (SPChangeLogItemQuery)((target is SPChangeLogItemQuery) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ChangeToken":
						val.ChangeToken = DataConverter.ToString(item, proxyContext);
						break;
					case "Contains":
						val.Contains = DataConverter.ToString(item, proxyContext);
						break;
					case "Query":
						val.Query = DataConverter.ToString(item, proxyContext);
						break;
					case "QueryOptions":
						val.QueryOptions = DataConverter.ToString(item, proxyContext);
						break;
					case "RowLimit":
						val.RowLimit = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewFields":
						val.ViewFields = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewName":
						val.ViewName = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPChangeLogItemQuery target = new SPChangeLogItemQuery();
		return (object)(SPChangeLogItemQuery)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeLogItemQuery val = (SPChangeLogItemQuery)((target is SPChangeLogItemQuery) ? target : null);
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
			"ChangeToken" => val.ChangeToken, 
			"Contains" => val.Contains, 
			"Query" => val.Query, 
			"QueryOptions" => val.QueryOptions, 
			"RowLimit" => val.RowLimit, 
			"ViewFields" => val.ViewFields, 
			"ViewName" => val.ViewName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeLogItemQuery val = (SPChangeLogItemQuery)((target is SPChangeLogItemQuery) ? target : null);
		if (val == null)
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
		case "ChangeToken":
			val.ChangeToken = propValue.ConvertTo<string>();
			break;
		case "Contains":
			val.Contains = propValue.ConvertTo<string>();
			break;
		case "Query":
			val.Query = propValue.ConvertTo<string>();
			break;
		case "QueryOptions":
			val.QueryOptions = propValue.ConvertTo<string>();
			break;
		case "RowLimit":
			val.RowLimit = propValue.ConvertTo<string>();
			break;
		case "ViewFields":
			val.ViewFields = propValue.ConvertTo<string>();
			break;
		case "ViewName":
			val.ViewName = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPChangeLogItemQuery val = (SPChangeLogItemQuery)((target is SPChangeLogItemQuery) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ChangeToken");
			DataConverter.WriteString(writer, val.ChangeToken, proxyContext);
			writer.WriteName("Contains");
			DataConverter.WriteString(writer, val.Contains, proxyContext);
			writer.WriteName("Query");
			DataConverter.WriteString(writer, val.Query, proxyContext);
			writer.WriteName("QueryOptions");
			DataConverter.WriteString(writer, val.QueryOptions, proxyContext);
			writer.WriteName("RowLimit");
			DataConverter.WriteString(writer, val.RowLimit, proxyContext);
			writer.WriteName("ViewFields");
			DataConverter.WriteString(writer, val.ViewFields, proxyContext);
			writer.WriteName("ViewName");
			DataConverter.WriteString(writer, val.ViewName, proxyContext);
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
			Name = "ChangeToken",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ChangeToken",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Contains",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Contains",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Query",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Query",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QueryOptions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "QueryOptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RowLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RowLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
