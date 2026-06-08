using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(AssignmentCreationInformation), TargetTypeId = "{f9c5fe6f-1a1b-4134-bc78-c145400f9b58}")]
internal class AssignmentCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(AssignmentCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.AssignmentCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		AssignmentCreationInformation obj = new AssignmentCreationInformation();
		return (AssignmentCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		AssignmentCreationInformation assignmentCreationInformation = target as AssignmentCreationInformation;
		if (assignmentCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Finish":
						assignmentCreationInformation.Finish = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Id":
						assignmentCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Notes":
						assignmentCreationInformation.Notes = DataConverter.ToString(item, proxyContext);
						break;
					case "ResourceId":
						assignmentCreationInformation.ResourceId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Start":
						assignmentCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "TaskId":
						assignmentCreationInformation.TaskId = DataConverter.ToGuid(item, proxyContext);
						break;
					}
				}
			}
		}
		return assignmentCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		AssignmentCreationInformation target = new AssignmentCreationInformation();
		return (AssignmentCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is AssignmentCreationInformation assignmentCreationInformation))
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
			"Finish" => assignmentCreationInformation.Finish, 
			"Id" => assignmentCreationInformation.Id, 
			"Notes" => assignmentCreationInformation.Notes, 
			"ResourceId" => assignmentCreationInformation.ResourceId, 
			"Start" => assignmentCreationInformation.Start, 
			"TaskId" => assignmentCreationInformation.TaskId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is AssignmentCreationInformation assignmentCreationInformation))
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
		case "Finish":
			assignmentCreationInformation.Finish = propValue.ConvertTo<DateTime>();
			break;
		case "Id":
			assignmentCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Notes":
			assignmentCreationInformation.Notes = propValue.ConvertTo<string>();
			break;
		case "ResourceId":
			assignmentCreationInformation.ResourceId = propValue.ConvertTo<Guid>();
			break;
		case "Start":
			assignmentCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "TaskId":
			assignmentCreationInformation.TaskId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is AssignmentCreationInformation assignmentCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Finish");
			DataConverter.WriteDateTime(writer, assignmentCreationInformation.Finish, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, assignmentCreationInformation.Id, proxyContext);
			writer.WriteName("Notes");
			DataConverter.WriteString(writer, assignmentCreationInformation.Notes, proxyContext);
			writer.WriteName("ResourceId");
			DataConverter.WriteGuid(writer, assignmentCreationInformation.ResourceId, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, assignmentCreationInformation.Start, proxyContext);
			writer.WriteName("TaskId");
			DataConverter.WriteGuid(writer, assignmentCreationInformation.TaskId, proxyContext);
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
			Name = "Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Finish",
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
			Name = "Notes",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Notes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ResourceId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
