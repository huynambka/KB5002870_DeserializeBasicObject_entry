using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ValueTypeConverter(typeof(Section), TargetTypeId = "{b895e075-2c50-40b6-91c1-48b18ef130dd}")]
internal class SectionValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(Section);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.QuickActionMessageCard.Section";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		Section obj = new Section();
		return (object)(Section)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		Section val = (Section)((target is Section) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "activityImage":
						val.ActivityImage = DataConverter.ToString(item, proxyContext);
						break;
					case "activityImageStyle":
						val.ActivityImageStyle = DataConverter.ToString(item, proxyContext);
						break;
					case "activityText":
						val.ActivityText = DataConverter.ToString(item, proxyContext);
						break;
					case "activityTitle":
						val.ActivityTitle = DataConverter.ToString(item, proxyContext);
						break;
					case "heroImage":
						val.HeroImage = DataConverter.GetObject<HeroImage>(item, proxyContext);
						break;
					case "startGroup":
						val.StartGroup = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "text":
						val.Text = DataConverter.ToString(item, proxyContext);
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
		Section target = new Section();
		return (object)(Section)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Section val = (Section)((target is Section) ? target : null);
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
			"activityImage" => val.ActivityImage, 
			"activityImageStyle" => val.ActivityImageStyle, 
			"activityText" => val.ActivityText, 
			"activityTitle" => val.ActivityTitle, 
			"heroImage" => val.HeroImage, 
			"startGroup" => val.StartGroup, 
			"text" => val.Text, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Section val = (Section)((target is Section) ? target : null);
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
		case "activityImage":
			val.ActivityImage = propValue.ConvertTo<string>();
			break;
		case "activityImageStyle":
			val.ActivityImageStyle = propValue.ConvertTo<string>();
			break;
		case "activityText":
			val.ActivityText = propValue.ConvertTo<string>();
			break;
		case "activityTitle":
			val.ActivityTitle = propValue.ConvertTo<string>();
			break;
		case "heroImage":
			val.HeroImage = propValue.ConvertTo<HeroImage>();
			break;
		case "startGroup":
			val.StartGroup = propValue.ConvertTo<bool>();
			break;
		case "text":
			val.Text = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Section val = (Section)((target is Section) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("activityImage");
			DataConverter.WriteString(writer, val.ActivityImage, proxyContext);
			writer.WriteName("activityImageStyle");
			DataConverter.WriteString(writer, val.ActivityImageStyle, proxyContext);
			writer.WriteName("activityText");
			DataConverter.WriteString(writer, val.ActivityText, proxyContext);
			writer.WriteName("activityTitle");
			DataConverter.WriteString(writer, val.ActivityTitle, proxyContext);
			writer.WriteName("heroImage");
			DataConverter.WriteAsJson<HeroImage>(writer, val.HeroImage, proxyContext);
			writer.WriteName("startGroup");
			DataConverter.WriteBoolean(writer, val.StartGroup, proxyContext);
			writer.WriteName("text");
			DataConverter.WriteString(writer, val.Text, proxyContext);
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
			Name = "activityImage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityImage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "activityImageStyle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityImageStyle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "activityText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "activityTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "heroImage",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(HeroImage),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HeroImage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "startGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "StartGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "text",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Text",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
