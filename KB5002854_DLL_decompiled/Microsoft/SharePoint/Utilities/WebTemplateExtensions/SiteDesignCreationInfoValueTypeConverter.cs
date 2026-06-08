using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ValueTypeConverter(typeof(SiteDesignCreationInfo), TargetTypeId = "{630f7da6-399a-4067-a574-251ea3a5c105}")]
internal class SiteDesignCreationInfoValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SiteDesignCreationInfo);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Utilities.WebTemplateExtensions.SiteDesignCreationInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SiteDesignCreationInfo obj = new SiteDesignCreationInfo();
		return (object)(SiteDesignCreationInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SiteDesignCreationInfo val = (SiteDesignCreationInfo)((target is SiteDesignCreationInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "IsDefault":
						val.IsDefault = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "PreviewImageAltText":
						val.PreviewImageAltText = DataConverter.ToString(item, proxyContext);
						break;
					case "PreviewImageUrl":
						val.PreviewImageUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "SiteScriptIds":
						val.SiteScriptIds = DataConverter.ToGuidArray(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "WebTemplate":
						val.WebTemplate = DataConverter.ToString(item, proxyContext);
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
		SiteDesignCreationInfo target = new SiteDesignCreationInfo();
		return (object)(SiteDesignCreationInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SiteDesignCreationInfo val = (SiteDesignCreationInfo)((target is SiteDesignCreationInfo) ? target : null);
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
			"Description" => val.Description, 
			"IsDefault" => val.IsDefault, 
			"PreviewImageAltText" => val.PreviewImageAltText, 
			"PreviewImageUrl" => val.PreviewImageUrl, 
			"SiteScriptIds" => val.SiteScriptIds, 
			"Title" => val.Title, 
			"WebTemplate" => val.WebTemplate, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SiteDesignCreationInfo val = (SiteDesignCreationInfo)((target is SiteDesignCreationInfo) ? target : null);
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
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "IsDefault":
			val.IsDefault = propValue.ConvertTo<bool>();
			break;
		case "PreviewImageAltText":
			val.PreviewImageAltText = propValue.ConvertTo<string>();
			break;
		case "PreviewImageUrl":
			val.PreviewImageUrl = propValue.ConvertTo<string>();
			break;
		case "SiteScriptIds":
			val.SiteScriptIds = propValue.ConvertTo<Guid[]>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "WebTemplate":
			val.WebTemplate = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SiteDesignCreationInfo val = (SiteDesignCreationInfo)((target is SiteDesignCreationInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("IsDefault");
			DataConverter.WriteBoolean(writer, val.IsDefault, proxyContext);
			writer.WriteName("PreviewImageAltText");
			DataConverter.WriteString(writer, val.PreviewImageAltText, proxyContext);
			writer.WriteName("PreviewImageUrl");
			DataConverter.WriteString(writer, val.PreviewImageUrl, proxyContext);
			writer.WriteName("SiteScriptIds");
			DataConverter.WriteGuidArray(writer, val.SiteScriptIds, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("WebTemplate");
			DataConverter.WriteString(writer, val.WebTemplate, proxyContext);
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
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDefault",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDefault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PreviewImageAltText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PreviewImageAltText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PreviewImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PreviewImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteScriptIds",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid[]),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteScriptIds",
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
			Name = "WebTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
