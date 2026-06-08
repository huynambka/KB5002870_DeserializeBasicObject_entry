using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ValueTypeConverter(typeof(SitePageCreationInfo), TargetTypeId = "{b9a40ad5-fd75-45c9-9c21-eb9cc4c720ad}")]
internal class SitePageCreationInfoValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SitePageCreationInfo);

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SitePageCreationInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.IntrinsicRESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SitePageCreationInfo obj = new SitePageCreationInfo();
		return (object)(SitePageCreationInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SitePageCreationInfo val = (SitePageCreationInfo)((target is SitePageCreationInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CanvasContent1":
						val.CanvasContent1 = DataConverter.ToString(item, proxyContext);
						break;
					case "ContentTypeId":
						val.ContentTypeId = DataConverter.ToString(item, proxyContext);
						break;
					case "LayoutWebpartsContent":
						val.LayoutWebpartsContent = DataConverter.ToString(item, proxyContext);
						break;
					case "Name":
						val.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "PageLayoutType":
						val.PageLayoutType = DataConverter.ToString(item, proxyContext);
						break;
					case "PromotedState":
						val.PromotedState = DataConverter.ToEnum<PromotedState>(item, proxyContext);
						break;
					case "SourceItemId":
						val.SourceItemId = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "WebRelativeFolderPath":
						val.WebRelativeFolderPath = DataConverter.ToString(item, proxyContext);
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
		SitePageCreationInfo target = new SitePageCreationInfo();
		return (object)(SitePageCreationInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePageCreationInfo val = (SitePageCreationInfo)((target is SitePageCreationInfo) ? target : null);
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
			"CanvasContent1" => val.CanvasContent1, 
			"ContentTypeId" => val.ContentTypeId, 
			"LayoutWebpartsContent" => val.LayoutWebpartsContent, 
			"Name" => val.Name, 
			"PageLayoutType" => val.PageLayoutType, 
			"PromotedState" => val.PromotedState, 
			"SourceItemId" => val.SourceItemId, 
			"Title" => val.Title, 
			"WebRelativeFolderPath" => val.WebRelativeFolderPath, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePageCreationInfo val = (SitePageCreationInfo)((target is SitePageCreationInfo) ? target : null);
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
		case "CanvasContent1":
			val.CanvasContent1 = propValue.ConvertTo<string>();
			break;
		case "ContentTypeId":
			val.ContentTypeId = propValue.ConvertTo<string>();
			break;
		case "LayoutWebpartsContent":
			val.LayoutWebpartsContent = propValue.ConvertTo<string>();
			break;
		case "Name":
			val.Name = propValue.ConvertTo<string>();
			break;
		case "PageLayoutType":
			val.PageLayoutType = propValue.ConvertTo<string>();
			break;
		case "PromotedState":
			val.PromotedState = propValue.ConvertTo<PromotedState>();
			break;
		case "SourceItemId":
			val.SourceItemId = propValue.ConvertTo<int>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "WebRelativeFolderPath":
			val.WebRelativeFolderPath = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SitePageCreationInfo val = (SitePageCreationInfo)((target is SitePageCreationInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CanvasContent1");
			DataConverter.WriteString(writer, val.CanvasContent1, proxyContext);
			writer.WriteName("ContentTypeId");
			DataConverter.WriteString(writer, val.ContentTypeId, proxyContext);
			writer.WriteName("LayoutWebpartsContent");
			DataConverter.WriteString(writer, val.LayoutWebpartsContent, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			writer.WriteName("PageLayoutType");
			DataConverter.WriteString(writer, val.PageLayoutType, proxyContext);
			writer.WriteName("PromotedState");
			DataConverter.WriteEnum<PromotedState>(writer, val.PromotedState, proxyContext);
			writer.WriteName("SourceItemId");
			DataConverter.WriteInt32(writer, val.SourceItemId, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("WebRelativeFolderPath");
			DataConverter.WriteString(writer, val.WebRelativeFolderPath, proxyContext);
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
			Name = "CanvasContent1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanvasContent1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LayoutWebpartsContent",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LayoutWebpartsContent",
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
			ReadOnly = false,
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
			Name = "PageLayoutType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PageLayoutType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PromotedState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PromotedState),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(PromotedState)0,
			OriginalName = "PromotedState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SourceItemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "SourceItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebRelativeFolderPath",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebRelativeFolderPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
