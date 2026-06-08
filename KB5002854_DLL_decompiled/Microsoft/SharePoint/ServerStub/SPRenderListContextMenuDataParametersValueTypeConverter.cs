using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRenderListContextMenuDataParameters), TargetTypeId = "{775a72c4-6d8f-457f-ad76-d2779ca29921}")]
internal class SPRenderListContextMenuDataParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRenderListContextMenuDataParameters);

	protected override string TargetTypeScriptClientFullName => "SP.RenderListContextMenuDataParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRenderListContextMenuDataParameters obj = new SPRenderListContextMenuDataParameters();
		return (object)(SPRenderListContextMenuDataParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRenderListContextMenuDataParameters val = (SPRenderListContextMenuDataParameters)((target is SPRenderListContextMenuDataParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CascDelWarnMessage":
						val.CascDelWarnMessage = DataConverter.ToString(item, proxyContext);
						break;
					case "CustomAction":
						val.CustomAction = DataConverter.ToString(item, proxyContext);
						break;
					case "Field":
						val.Field = DataConverter.ToString(item, proxyContext);
						break;
					case "ID":
						val.ID = DataConverter.ToString(item, proxyContext);
						break;
					case "InplaceFullListSearch":
						val.InplaceFullListSearch = DataConverter.ToString(item, proxyContext);
						break;
					case "InplaceSearchQuery":
						val.InplaceSearchQuery = DataConverter.ToString(item, proxyContext);
						break;
					case "IsCSR":
						val.IsCSR = DataConverter.ToString(item, proxyContext);
						break;
					case "IsXslView":
						val.IsXslView = DataConverter.ToString(item, proxyContext);
						break;
					case "ItemId":
						val.ItemId = DataConverter.ToString(item, proxyContext);
						break;
					case "ListViewPageUrl":
						val.ListViewPageUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "OverrideScope":
						val.OverrideScope = DataConverter.ToString(item, proxyContext);
						break;
					case "RootFolder":
						val.RootFolder = DataConverter.ToString(item, proxyContext);
						break;
					case "View":
						val.View = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewCount":
						val.ViewCount = DataConverter.ToString(item, proxyContext);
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
		SPRenderListContextMenuDataParameters target = new SPRenderListContextMenuDataParameters();
		return (object)(SPRenderListContextMenuDataParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListContextMenuDataParameters val = (SPRenderListContextMenuDataParameters)((target is SPRenderListContextMenuDataParameters) ? target : null);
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
			"CascDelWarnMessage" => val.CascDelWarnMessage, 
			"CustomAction" => val.CustomAction, 
			"Field" => val.Field, 
			"ID" => val.ID, 
			"InplaceFullListSearch" => val.InplaceFullListSearch, 
			"InplaceSearchQuery" => val.InplaceSearchQuery, 
			"IsCSR" => val.IsCSR, 
			"IsXslView" => val.IsXslView, 
			"ItemId" => val.ItemId, 
			"ListViewPageUrl" => val.ListViewPageUrl, 
			"OverrideScope" => val.OverrideScope, 
			"RootFolder" => val.RootFolder, 
			"View" => val.View, 
			"ViewCount" => val.ViewCount, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListContextMenuDataParameters val = (SPRenderListContextMenuDataParameters)((target is SPRenderListContextMenuDataParameters) ? target : null);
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
		case "CascDelWarnMessage":
			val.CascDelWarnMessage = propValue.ConvertTo<string>();
			break;
		case "CustomAction":
			val.CustomAction = propValue.ConvertTo<string>();
			break;
		case "Field":
			val.Field = propValue.ConvertTo<string>();
			break;
		case "ID":
			val.ID = propValue.ConvertTo<string>();
			break;
		case "InplaceFullListSearch":
			val.InplaceFullListSearch = propValue.ConvertTo<string>();
			break;
		case "InplaceSearchQuery":
			val.InplaceSearchQuery = propValue.ConvertTo<string>();
			break;
		case "IsCSR":
			val.IsCSR = propValue.ConvertTo<string>();
			break;
		case "IsXslView":
			val.IsXslView = propValue.ConvertTo<string>();
			break;
		case "ItemId":
			val.ItemId = propValue.ConvertTo<string>();
			break;
		case "ListViewPageUrl":
			val.ListViewPageUrl = propValue.ConvertTo<string>();
			break;
		case "OverrideScope":
			val.OverrideScope = propValue.ConvertTo<string>();
			break;
		case "RootFolder":
			val.RootFolder = propValue.ConvertTo<string>();
			break;
		case "View":
			val.View = propValue.ConvertTo<string>();
			break;
		case "ViewCount":
			val.ViewCount = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRenderListContextMenuDataParameters val = (SPRenderListContextMenuDataParameters)((target is SPRenderListContextMenuDataParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CascDelWarnMessage");
			DataConverter.WriteString(writer, val.CascDelWarnMessage, proxyContext);
			writer.WriteName("CustomAction");
			DataConverter.WriteString(writer, val.CustomAction, proxyContext);
			writer.WriteName("Field");
			DataConverter.WriteString(writer, val.Field, proxyContext);
			writer.WriteName("ID");
			DataConverter.WriteString(writer, val.ID, proxyContext);
			writer.WriteName("InplaceFullListSearch");
			DataConverter.WriteString(writer, val.InplaceFullListSearch, proxyContext);
			writer.WriteName("InplaceSearchQuery");
			DataConverter.WriteString(writer, val.InplaceSearchQuery, proxyContext);
			writer.WriteName("IsCSR");
			DataConverter.WriteString(writer, val.IsCSR, proxyContext);
			writer.WriteName("IsXslView");
			DataConverter.WriteString(writer, val.IsXslView, proxyContext);
			writer.WriteName("ItemId");
			DataConverter.WriteString(writer, val.ItemId, proxyContext);
			writer.WriteName("ListViewPageUrl");
			DataConverter.WriteString(writer, val.ListViewPageUrl, proxyContext);
			writer.WriteName("OverrideScope");
			DataConverter.WriteString(writer, val.OverrideScope, proxyContext);
			writer.WriteName("RootFolder");
			DataConverter.WriteString(writer, val.RootFolder, proxyContext);
			writer.WriteName("View");
			DataConverter.WriteString(writer, val.View, proxyContext);
			writer.WriteName("ViewCount");
			DataConverter.WriteString(writer, val.ViewCount, proxyContext);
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
			Name = "CascDelWarnMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CascDelWarnMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomAction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomAction",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Field",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Field",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InplaceFullListSearch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InplaceFullListSearch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InplaceSearchQuery",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InplaceSearchQuery",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCSR",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IsCSR",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsXslView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IsXslView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListViewPageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListViewPageUrl",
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
			Name = "RootFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RootFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "View",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "View",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
