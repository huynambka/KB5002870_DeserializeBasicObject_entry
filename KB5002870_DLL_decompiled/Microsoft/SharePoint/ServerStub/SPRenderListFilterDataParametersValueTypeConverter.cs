using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRenderListFilterDataParameters), TargetTypeId = "{5932e072-c4e0-4809-b1c9-88077c4df471}")]
internal class SPRenderListFilterDataParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRenderListFilterDataParameters);

	protected override string TargetTypeScriptClientFullName => "SP.RenderListFilterDataParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRenderListFilterDataParameters obj = new SPRenderListFilterDataParameters();
		return (object)(SPRenderListFilterDataParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRenderListFilterDataParameters val = (SPRenderListFilterDataParameters)((target is SPRenderListFilterDataParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ExcludeFieldFilteringHtml":
						val.ExcludeFieldFilteringHtml = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "FieldInternalName":
						val.FieldInternalName = DataConverter.ToString(item, proxyContext);
						break;
					case "OverrideScope":
						val.OverrideScope = DataConverter.ToString(item, proxyContext);
						break;
					case "ProcessQStringToCAML":
						val.ProcessQStringToCAML = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewId":
						val.ViewId = DataConverter.ToString(item, proxyContext);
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
		SPRenderListFilterDataParameters target = new SPRenderListFilterDataParameters();
		return (object)(SPRenderListFilterDataParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListFilterDataParameters val = (SPRenderListFilterDataParameters)((target is SPRenderListFilterDataParameters) ? target : null);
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
			"ExcludeFieldFilteringHtml" => val.ExcludeFieldFilteringHtml, 
			"FieldInternalName" => val.FieldInternalName, 
			"OverrideScope" => val.OverrideScope, 
			"ProcessQStringToCAML" => val.ProcessQStringToCAML, 
			"ViewId" => val.ViewId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListFilterDataParameters val = (SPRenderListFilterDataParameters)((target is SPRenderListFilterDataParameters) ? target : null);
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
		case "ExcludeFieldFilteringHtml":
			val.ExcludeFieldFilteringHtml = propValue.ConvertTo<bool>();
			break;
		case "FieldInternalName":
			val.FieldInternalName = propValue.ConvertTo<string>();
			break;
		case "OverrideScope":
			val.OverrideScope = propValue.ConvertTo<string>();
			break;
		case "ProcessQStringToCAML":
			val.ProcessQStringToCAML = propValue.ConvertTo<string>();
			break;
		case "ViewId":
			val.ViewId = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRenderListFilterDataParameters val = (SPRenderListFilterDataParameters)((target is SPRenderListFilterDataParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ExcludeFieldFilteringHtml");
			DataConverter.WriteBoolean(writer, val.ExcludeFieldFilteringHtml, proxyContext);
			writer.WriteName("FieldInternalName");
			DataConverter.WriteString(writer, val.FieldInternalName, proxyContext);
			writer.WriteName("OverrideScope");
			DataConverter.WriteString(writer, val.OverrideScope, proxyContext);
			writer.WriteName("ProcessQStringToCAML");
			DataConverter.WriteString(writer, val.ProcessQStringToCAML, proxyContext);
			writer.WriteName("ViewId");
			DataConverter.WriteString(writer, val.ViewId, proxyContext);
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
			Name = "ExcludeFieldFilteringHtml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeFieldFilteringHtml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldInternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldInternalName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OverrideScope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OverrideScope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProcessQStringToCAML",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProcessQStringToCAML",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
