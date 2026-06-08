using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ValueTypeConverter(typeof(PageLayoutCreationInformation), TargetTypeId = "{d36987c1-ddf0-4e73-8b1a-e7e444ef3d3f}")]
internal class PageLayoutCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(PageLayoutCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.PageLayoutCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		PageLayoutCreationInformation obj = new PageLayoutCreationInformation();
		return (object)(PageLayoutCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		PageLayoutCreationInformation val = (PageLayoutCreationInformation)((target is PageLayoutCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AssociatedContentTypeId":
						val.AssociatedContentTypeId = DataConverter.ToString(item, proxyContext);
						break;
					case "MasterPageUrl":
						val.MasterPageUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "NewPageLayoutEditablePath":
						val.NewPageLayoutEditablePath = DataConverter.ToString(item, proxyContext);
						break;
					case "NewPageLayoutNameWithoutExtension":
						val.NewPageLayoutNameWithoutExtension = DataConverter.ToString(item, proxyContext);
						break;
					case "Web":
						val.Web = DataConverter.GetObject<SPWeb>(item, proxyContext);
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
		PageLayoutCreationInformation target = new PageLayoutCreationInformation();
		return (object)(PageLayoutCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		PageLayoutCreationInformation val = (PageLayoutCreationInformation)((target is PageLayoutCreationInformation) ? target : null);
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
			"AssociatedContentTypeId" => val.AssociatedContentTypeId, 
			"MasterPageUrl" => val.MasterPageUrl, 
			"NewPageLayoutEditablePath" => val.NewPageLayoutEditablePath, 
			"NewPageLayoutNameWithoutExtension" => val.NewPageLayoutNameWithoutExtension, 
			"Web" => val.Web, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		PageLayoutCreationInformation val = (PageLayoutCreationInformation)((target is PageLayoutCreationInformation) ? target : null);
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
		case "AssociatedContentTypeId":
			val.AssociatedContentTypeId = propValue.ConvertTo<string>();
			break;
		case "MasterPageUrl":
			val.MasterPageUrl = propValue.ConvertTo<string>();
			break;
		case "NewPageLayoutEditablePath":
			val.NewPageLayoutEditablePath = propValue.ConvertTo<string>();
			break;
		case "NewPageLayoutNameWithoutExtension":
			val.NewPageLayoutNameWithoutExtension = propValue.ConvertTo<string>();
			break;
		case "Web":
			val.Web = propValue.ConvertTo<SPWeb>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		PageLayoutCreationInformation val = (PageLayoutCreationInformation)((target is PageLayoutCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AssociatedContentTypeId");
			DataConverter.WriteString(writer, val.AssociatedContentTypeId, proxyContext);
			writer.WriteName("MasterPageUrl");
			DataConverter.WriteString(writer, val.MasterPageUrl, proxyContext);
			writer.WriteName("NewPageLayoutEditablePath");
			DataConverter.WriteString(writer, val.NewPageLayoutEditablePath, proxyContext);
			writer.WriteName("NewPageLayoutNameWithoutExtension");
			DataConverter.WriteString(writer, val.NewPageLayoutNameWithoutExtension, proxyContext);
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
			Name = "AssociatedContentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociatedContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MasterPageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MasterPageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NewPageLayoutEditablePath",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NewPageLayoutEditablePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NewPageLayoutNameWithoutExtension",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NewPageLayoutNameWithoutExtension",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Web",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWeb),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Web",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
