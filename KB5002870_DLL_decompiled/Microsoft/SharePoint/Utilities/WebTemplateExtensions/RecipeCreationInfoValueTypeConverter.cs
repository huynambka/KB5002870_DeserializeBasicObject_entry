using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ValueTypeConverter(typeof(RecipeCreationInfo), TargetTypeId = "{7fac39be-2f0a-44cc-9fab-0d5c98d34f59}")]
internal class RecipeCreationInfoValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(RecipeCreationInfo);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Utilities.WebTemplateExtensions.RecipeCreationInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		RecipeCreationInfo obj = new RecipeCreationInfo();
		return (object)(RecipeCreationInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		RecipeCreationInfo val = (RecipeCreationInfo)((target is RecipeCreationInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Content":
						val.Content = DataConverter.ToString(item, proxyContext);
						break;
					case "ContentStream":
						val.ContentStream = DataConverter.ToStream(item, proxyContext);
						break;
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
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
		RecipeCreationInfo target = new RecipeCreationInfo();
		return (object)(RecipeCreationInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		RecipeCreationInfo val = (RecipeCreationInfo)((target is RecipeCreationInfo) ? target : null);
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
			"Content" => val.Content, 
			"ContentStream" => val.ContentStream, 
			"Description" => val.Description, 
			"Title" => val.Title, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		RecipeCreationInfo val = (RecipeCreationInfo)((target is RecipeCreationInfo) ? target : null);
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
		case "Content":
			val.Content = propValue.ConvertTo<string>();
			break;
		case "ContentStream":
			val.ContentStream = propValue.ConvertTo<Stream>();
			break;
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		RecipeCreationInfo val = (RecipeCreationInfo)((target is RecipeCreationInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Content");
			DataConverter.WriteString(writer, val.Content, proxyContext);
			writer.WriteName("ContentStream");
			DataConverter.WriteStream(writer, val.ContentStream, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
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
			Name = "Content",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Content",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentStream",
			IsStatic = false,
			PropertyODataType = ODataType.Invalid,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Stream),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentStream",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
	}
}
