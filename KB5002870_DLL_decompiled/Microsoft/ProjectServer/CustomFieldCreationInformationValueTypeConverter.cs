using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(CustomFieldCreationInformation), TargetTypeId = "{e98c4be3-a6b6-4801-ba6a-9394a5c25177}")]
internal class CustomFieldCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CustomFieldCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.CustomFieldCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		CustomFieldCreationInformation obj = new CustomFieldCreationInformation();
		return (CustomFieldCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CustomFieldCreationInformation customFieldCreationInformation = target as CustomFieldCreationInformation;
		if (customFieldCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						customFieldCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "EntityType":
						customFieldCreationInformation.EntityType = DataConverter.GetObject<Entity>(item, proxyContext);
						break;
					case "EntityTypeId":
						customFieldCreationInformation.EntityTypeId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "FieldType":
						customFieldCreationInformation.FieldType = DataConverter.ToEnum<Microsoft.Office.Project.Server.Library.CustomField.Type>(item, proxyContext);
						break;
					case "Formula":
						customFieldCreationInformation.Formula = DataConverter.ToString(item, proxyContext);
						break;
					case "GraphicalIndicatorNonSummary":
						customFieldCreationInformation.GraphicalIndicatorNonSummary = DataConverter.ToString(item, proxyContext);
						break;
					case "GraphicalIndicatorProjectSummary":
						customFieldCreationInformation.GraphicalIndicatorProjectSummary = DataConverter.ToString(item, proxyContext);
						break;
					case "GraphicalIndicatorSummary":
						customFieldCreationInformation.GraphicalIndicatorSummary = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						customFieldCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "IsEditableInVisibility":
						customFieldCreationInformation.IsEditableInVisibility = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsMultilineText":
						customFieldCreationInformation.IsMultilineText = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsRequired":
						customFieldCreationInformation.IsRequired = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsWorkflowControlled":
						customFieldCreationInformation.IsWorkflowControlled = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LookupAllowMultiSelect":
						customFieldCreationInformation.LookupAllowMultiSelect = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LookupDefaultValue":
						customFieldCreationInformation.LookupDefaultValue = DataConverter.ToGuid(item, proxyContext);
						break;
					case "LookupTable":
						customFieldCreationInformation.LookupTable = DataConverter.GetObject<LookupTable>(item, proxyContext);
						break;
					case "LookupTableId":
						customFieldCreationInformation.LookupTableId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						customFieldCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "ShowToolTip":
						customFieldCreationInformation.ShowToolTip = DataConverter.ToBoolean(item, proxyContext);
						break;
					}
				}
			}
		}
		return customFieldCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		CustomFieldCreationInformation target = new CustomFieldCreationInformation();
		return (CustomFieldCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CustomFieldCreationInformation customFieldCreationInformation))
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
			"Description" => customFieldCreationInformation.Description, 
			"EntityType" => customFieldCreationInformation.EntityType, 
			"EntityTypeId" => customFieldCreationInformation.EntityTypeId, 
			"FieldType" => customFieldCreationInformation.FieldType, 
			"Formula" => customFieldCreationInformation.Formula, 
			"GraphicalIndicatorNonSummary" => customFieldCreationInformation.GraphicalIndicatorNonSummary, 
			"GraphicalIndicatorProjectSummary" => customFieldCreationInformation.GraphicalIndicatorProjectSummary, 
			"GraphicalIndicatorSummary" => customFieldCreationInformation.GraphicalIndicatorSummary, 
			"Id" => customFieldCreationInformation.Id, 
			"IsEditableInVisibility" => customFieldCreationInformation.IsEditableInVisibility, 
			"IsMultilineText" => customFieldCreationInformation.IsMultilineText, 
			"IsRequired" => customFieldCreationInformation.IsRequired, 
			"IsWorkflowControlled" => customFieldCreationInformation.IsWorkflowControlled, 
			"LookupAllowMultiSelect" => customFieldCreationInformation.LookupAllowMultiSelect, 
			"LookupDefaultValue" => customFieldCreationInformation.LookupDefaultValue, 
			"LookupTable" => customFieldCreationInformation.LookupTable, 
			"LookupTableId" => customFieldCreationInformation.LookupTableId, 
			"Name" => customFieldCreationInformation.Name, 
			"ShowToolTip" => customFieldCreationInformation.ShowToolTip, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CustomFieldCreationInformation customFieldCreationInformation))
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
			customFieldCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "EntityType":
			customFieldCreationInformation.EntityType = propValue.ConvertTo<Entity>();
			break;
		case "EntityTypeId":
			customFieldCreationInformation.EntityTypeId = propValue.ConvertTo<Guid>();
			break;
		case "FieldType":
			customFieldCreationInformation.FieldType = propValue.ConvertTo<Microsoft.Office.Project.Server.Library.CustomField.Type>();
			break;
		case "Formula":
			customFieldCreationInformation.Formula = propValue.ConvertTo<string>();
			break;
		case "GraphicalIndicatorNonSummary":
			customFieldCreationInformation.GraphicalIndicatorNonSummary = propValue.ConvertTo<string>();
			break;
		case "GraphicalIndicatorProjectSummary":
			customFieldCreationInformation.GraphicalIndicatorProjectSummary = propValue.ConvertTo<string>();
			break;
		case "GraphicalIndicatorSummary":
			customFieldCreationInformation.GraphicalIndicatorSummary = propValue.ConvertTo<string>();
			break;
		case "Id":
			customFieldCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "IsEditableInVisibility":
			customFieldCreationInformation.IsEditableInVisibility = propValue.ConvertTo<bool>();
			break;
		case "IsMultilineText":
			customFieldCreationInformation.IsMultilineText = propValue.ConvertTo<bool>();
			break;
		case "IsRequired":
			customFieldCreationInformation.IsRequired = propValue.ConvertTo<bool>();
			break;
		case "IsWorkflowControlled":
			customFieldCreationInformation.IsWorkflowControlled = propValue.ConvertTo<bool>();
			break;
		case "LookupAllowMultiSelect":
			customFieldCreationInformation.LookupAllowMultiSelect = propValue.ConvertTo<bool>();
			break;
		case "LookupDefaultValue":
			customFieldCreationInformation.LookupDefaultValue = propValue.ConvertTo<Guid>();
			break;
		case "LookupTable":
			customFieldCreationInformation.LookupTable = propValue.ConvertTo<LookupTable>();
			break;
		case "LookupTableId":
			customFieldCreationInformation.LookupTableId = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			customFieldCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "ShowToolTip":
			customFieldCreationInformation.ShowToolTip = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is CustomFieldCreationInformation customFieldCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, customFieldCreationInformation.Description, proxyContext);
			writer.WriteName("EntityTypeId");
			DataConverter.WriteGuid(writer, customFieldCreationInformation.EntityTypeId, proxyContext);
			writer.WriteName("FieldType");
			DataConverter.WriteEnum(writer, customFieldCreationInformation.FieldType, proxyContext);
			writer.WriteName("Formula");
			DataConverter.WriteString(writer, customFieldCreationInformation.Formula, proxyContext);
			writer.WriteName("GraphicalIndicatorNonSummary");
			DataConverter.WriteString(writer, customFieldCreationInformation.GraphicalIndicatorNonSummary, proxyContext);
			writer.WriteName("GraphicalIndicatorProjectSummary");
			DataConverter.WriteString(writer, customFieldCreationInformation.GraphicalIndicatorProjectSummary, proxyContext);
			writer.WriteName("GraphicalIndicatorSummary");
			DataConverter.WriteString(writer, customFieldCreationInformation.GraphicalIndicatorSummary, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, customFieldCreationInformation.Id, proxyContext);
			writer.WriteName("IsEditableInVisibility");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.IsEditableInVisibility, proxyContext);
			writer.WriteName("IsMultilineText");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.IsMultilineText, proxyContext);
			writer.WriteName("IsRequired");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.IsRequired, proxyContext);
			writer.WriteName("IsWorkflowControlled");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.IsWorkflowControlled, proxyContext);
			writer.WriteName("LookupAllowMultiSelect");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.LookupAllowMultiSelect, proxyContext);
			writer.WriteName("LookupDefaultValue");
			DataConverter.WriteGuid(writer, customFieldCreationInformation.LookupDefaultValue, proxyContext);
			writer.WriteName("LookupTableId");
			DataConverter.WriteGuid(writer, customFieldCreationInformation.LookupTableId, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, customFieldCreationInformation.Name, proxyContext);
			writer.WriteName("ShowToolTip");
			DataConverter.WriteBoolean(writer, customFieldCreationInformation.ShowToolTip, proxyContext);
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
			Name = "EntityType",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Entity),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "EntityTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.CustomField.Type),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Microsoft.Office.Project.Server.Library.CustomField.Type)0,
			OriginalName = "FieldType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Formula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Formula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorNonSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorNonSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorProjectSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorProjectSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsEditableInVisibility",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEditableInVisibility",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMultilineText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMultilineText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRequired",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRequired",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWorkflowControlled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWorkflowControlled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupAllowMultiSelect",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LookupAllowMultiSelect",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupDefaultValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupDefaultValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupTable",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTable),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupTable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupTableId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupTableId",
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
			Name = "ShowToolTip",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowToolTip",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
