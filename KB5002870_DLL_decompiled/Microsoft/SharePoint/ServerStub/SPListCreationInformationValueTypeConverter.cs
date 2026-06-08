using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPListCreationInformation), TargetTypeId = "{e247b7fc-095e-4ea4-a4c9-c5d373723d8c}")]
internal class SPListCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPListCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.ListCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPListCreationInformation obj = new SPListCreationInformation();
		return (object)(SPListCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPListCreationInformation val = (SPListCreationInformation)((target is SPListCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CustomSchemaXml":
						val.CustomSchemaXml = DataConverter.ToString(item, proxyContext);
						break;
					case "DataSourceProperties":
						val.DataSourceProperties = DataConverter.ToDictionary<string>(item, proxyContext);
						break;
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "DocumentTemplateType":
						val.DocumentTemplateType = DataConverter.ToInt32(item, proxyContext);
						break;
					case "ListTemplate":
						val.ListTemplate = DataConverter.GetObject<SPListTemplate>(item, proxyContext);
						break;
					case "QuickLaunchOption":
						val.QuickLaunchOption = DataConverter.ToEnum<QuickLaunchOptions>(item, proxyContext);
						break;
					case "TemplateFeatureId":
						val.TemplateFeatureId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "TemplateType":
						val.TemplateType = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "Url":
						val.Url = DataConverter.ToString(item, proxyContext);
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
		SPListCreationInformation target = new SPListCreationInformation();
		return (object)(SPListCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListCreationInformation val = (SPListCreationInformation)((target is SPListCreationInformation) ? target : null);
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
			"CustomSchemaXml" => val.CustomSchemaXml, 
			"DataSourceProperties" => val.DataSourceProperties, 
			"Description" => val.Description, 
			"DocumentTemplateType" => val.DocumentTemplateType, 
			"ListTemplate" => val.ListTemplate, 
			"QuickLaunchOption" => val.QuickLaunchOption, 
			"TemplateFeatureId" => val.TemplateFeatureId, 
			"TemplateType" => val.TemplateType, 
			"Title" => val.Title, 
			"Url" => val.Url, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListCreationInformation val = (SPListCreationInformation)((target is SPListCreationInformation) ? target : null);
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
		case "CustomSchemaXml":
			val.CustomSchemaXml = propValue.ConvertTo<string>();
			break;
		case "DataSourceProperties":
			val.DataSourceProperties = propValue.ConvertTo<IDictionary<string, string>>();
			break;
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "DocumentTemplateType":
			val.DocumentTemplateType = propValue.ConvertTo<int>();
			break;
		case "ListTemplate":
			val.ListTemplate = propValue.ConvertTo<SPListTemplate>();
			break;
		case "QuickLaunchOption":
			val.QuickLaunchOption = propValue.ConvertTo<QuickLaunchOptions>();
			break;
		case "TemplateFeatureId":
			val.TemplateFeatureId = propValue.ConvertTo<Guid>();
			break;
		case "TemplateType":
			val.TemplateType = propValue.ConvertTo<int>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "Url":
			val.Url = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		SPListCreationInformation val = (SPListCreationInformation)((target is SPListCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CustomSchemaXml");
			DataConverter.WriteString(writer, val.CustomSchemaXml, proxyContext);
			writer.WriteName("DataSourceProperties");
			DataConverter.WriteDictionary(writer, val.DataSourceProperties, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("DocumentTemplateType");
			DataConverter.WriteInt32(writer, val.DocumentTemplateType, proxyContext);
			writer.WriteName("QuickLaunchOption");
			DataConverter.WriteEnum<QuickLaunchOptions>(writer, val.QuickLaunchOption, proxyContext);
			writer.WriteName("TemplateFeatureId");
			DataConverter.WriteGuid(writer, val.TemplateFeatureId, proxyContext);
			writer.WriteName("TemplateType");
			DataConverter.WriteInt32(writer, val.TemplateType, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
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
			Name = "CustomSchemaXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomSchemaXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DataSourceProperties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DataSourceProperties",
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
			Name = "DocumentTemplateType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DocumentTemplateType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListTemplate),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QuickLaunchOption",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(QuickLaunchOptions),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(QuickLaunchOptions)0,
			OriginalName = "QuickLaunchOption",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TemplateFeatureId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TemplateFeatureId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TemplateType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TemplateType",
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
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
