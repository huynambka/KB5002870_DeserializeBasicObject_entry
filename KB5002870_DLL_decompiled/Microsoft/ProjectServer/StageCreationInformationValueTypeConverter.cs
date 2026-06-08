using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(StageCreationInformation), TargetTypeId = "{9f32eaa1-0131-41fe-bf60-7063fdd7c288}")]
internal class StageCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(StageCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.StageCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		StageCreationInformation obj = new StageCreationInformation();
		return (StageCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		StageCreationInformation stageCreationInformation = target as StageCreationInformation;
		if (stageCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Behavior":
						stageCreationInformation.Behavior = DataConverter.ToEnum<StrategicImpactBehavior>(item, proxyContext);
						break;
					case "CheckInRequired":
						stageCreationInformation.CheckInRequired = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "CustomFields":
						stageCreationInformation.CustomFields = DataConverter.ToReadOnlyCollection<StageCustomFieldCreationInformation>(item, proxyContext);
						break;
					case "Description":
						stageCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						stageCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						stageCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "PhaseId":
						stageCreationInformation.PhaseId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ProjectDetailPages":
						stageCreationInformation.ProjectDetailPages = DataConverter.ToReadOnlyCollection<StageDetailPageCreationInformation>(item, proxyContext);
						break;
					case "SubmitDescription":
						stageCreationInformation.SubmitDescription = DataConverter.ToString(item, proxyContext);
						break;
					case "WorkflowStatusPageId":
						stageCreationInformation.WorkflowStatusPageId = DataConverter.ToGuid(item, proxyContext);
						break;
					}
				}
			}
		}
		return stageCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		StageCreationInformation target = new StageCreationInformation();
		return (StageCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageCreationInformation stageCreationInformation))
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
			"Behavior" => stageCreationInformation.Behavior, 
			"CheckInRequired" => stageCreationInformation.CheckInRequired, 
			"CustomFields" => stageCreationInformation.CustomFields, 
			"Description" => stageCreationInformation.Description, 
			"Id" => stageCreationInformation.Id, 
			"Name" => stageCreationInformation.Name, 
			"PhaseId" => stageCreationInformation.PhaseId, 
			"ProjectDetailPages" => stageCreationInformation.ProjectDetailPages, 
			"SubmitDescription" => stageCreationInformation.SubmitDescription, 
			"WorkflowStatusPageId" => stageCreationInformation.WorkflowStatusPageId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageCreationInformation stageCreationInformation))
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
		case "Behavior":
			stageCreationInformation.Behavior = propValue.ConvertTo<StrategicImpactBehavior>();
			break;
		case "CheckInRequired":
			stageCreationInformation.CheckInRequired = propValue.ConvertTo<bool>();
			break;
		case "CustomFields":
			stageCreationInformation.CustomFields = propValue.ConvertTo<ReadOnlyCollection<StageCustomFieldCreationInformation>>();
			break;
		case "Description":
			stageCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "Id":
			stageCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			stageCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "PhaseId":
			stageCreationInformation.PhaseId = propValue.ConvertTo<Guid>();
			break;
		case "ProjectDetailPages":
			stageCreationInformation.ProjectDetailPages = propValue.ConvertTo<ReadOnlyCollection<StageDetailPageCreationInformation>>();
			break;
		case "SubmitDescription":
			stageCreationInformation.SubmitDescription = propValue.ConvertTo<string>();
			break;
		case "WorkflowStatusPageId":
			stageCreationInformation.WorkflowStatusPageId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StageCreationInformation stageCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Behavior");
			DataConverter.WriteEnum(writer, stageCreationInformation.Behavior, proxyContext);
			writer.WriteName("CheckInRequired");
			DataConverter.WriteBoolean(writer, stageCreationInformation.CheckInRequired, proxyContext);
			writer.WriteName("CustomFields");
			DataConverter.WriteAsJsonArray(writer, stageCreationInformation.CustomFields, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, stageCreationInformation.Description, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, stageCreationInformation.Id, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, stageCreationInformation.Name, proxyContext);
			writer.WriteName("PhaseId");
			DataConverter.WriteGuid(writer, stageCreationInformation.PhaseId, proxyContext);
			writer.WriteName("ProjectDetailPages");
			DataConverter.WriteAsJsonArray(writer, stageCreationInformation.ProjectDetailPages, proxyContext);
			writer.WriteName("SubmitDescription");
			DataConverter.WriteString(writer, stageCreationInformation.SubmitDescription, proxyContext);
			writer.WriteName("WorkflowStatusPageId");
			DataConverter.WriteGuid(writer, stageCreationInformation.WorkflowStatusPageId, proxyContext);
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
			Name = "Behavior",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StrategicImpactBehavior),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = StrategicImpactBehavior.NotSpecified,
			OriginalName = "Behavior",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckInRequired",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CheckInRequired",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<StageCustomFieldCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomFields",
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
			Name = "PhaseId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "PhaseId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectDetailPages",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<StageDetailPageCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectDetailPages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SubmitDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubmitDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowStatusPageId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WorkflowStatusPageId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
