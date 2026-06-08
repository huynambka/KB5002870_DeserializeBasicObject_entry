using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(TimeSheetLineCreationInformation), TargetTypeId = "{dbbd87af-f81d-413f-9899-957de504618a}")]
internal class TimeSheetLineCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TimeSheetLineCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.TimeSheetLineCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		TimeSheetLineCreationInformation obj = new TimeSheetLineCreationInformation();
		return (TimeSheetLineCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		TimeSheetLineCreationInformation timeSheetLineCreationInformation = target as TimeSheetLineCreationInformation;
		if (timeSheetLineCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AssignmentId":
						timeSheetLineCreationInformation.AssignmentId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Comment":
						timeSheetLineCreationInformation.Comment = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						timeSheetLineCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "LineClass":
						timeSheetLineCreationInformation.LineClass = DataConverter.ToEnum<TimeSheetLineClass>(item, proxyContext);
						break;
					case "ProjectId":
						timeSheetLineCreationInformation.ProjectId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "TaskName":
						timeSheetLineCreationInformation.TaskName = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return timeSheetLineCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		TimeSheetLineCreationInformation target = new TimeSheetLineCreationInformation();
		return (TimeSheetLineCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetLineCreationInformation timeSheetLineCreationInformation))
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
			"AssignmentId" => timeSheetLineCreationInformation.AssignmentId, 
			"Comment" => timeSheetLineCreationInformation.Comment, 
			"Id" => timeSheetLineCreationInformation.Id, 
			"LineClass" => timeSheetLineCreationInformation.LineClass, 
			"ProjectId" => timeSheetLineCreationInformation.ProjectId, 
			"TaskName" => timeSheetLineCreationInformation.TaskName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetLineCreationInformation timeSheetLineCreationInformation))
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
		case "AssignmentId":
			timeSheetLineCreationInformation.AssignmentId = propValue.ConvertTo<Guid>();
			break;
		case "Comment":
			timeSheetLineCreationInformation.Comment = propValue.ConvertTo<string>();
			break;
		case "Id":
			timeSheetLineCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "LineClass":
			timeSheetLineCreationInformation.LineClass = propValue.ConvertTo<TimeSheetLineClass>();
			break;
		case "ProjectId":
			timeSheetLineCreationInformation.ProjectId = propValue.ConvertTo<Guid>();
			break;
		case "TaskName":
			timeSheetLineCreationInformation.TaskName = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TimeSheetLineCreationInformation timeSheetLineCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AssignmentId");
			DataConverter.WriteGuid(writer, timeSheetLineCreationInformation.AssignmentId, proxyContext);
			writer.WriteName("Comment");
			DataConverter.WriteString(writer, timeSheetLineCreationInformation.Comment, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, timeSheetLineCreationInformation.Id, proxyContext);
			writer.WriteName("LineClass");
			DataConverter.WriteEnum(writer, timeSheetLineCreationInformation.LineClass, proxyContext);
			writer.WriteName("ProjectId");
			DataConverter.WriteGuid(writer, timeSheetLineCreationInformation.ProjectId, proxyContext);
			writer.WriteName("TaskName");
			DataConverter.WriteString(writer, timeSheetLineCreationInformation.TaskName, proxyContext);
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
			Name = "AssignmentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AssignmentId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Comment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comment",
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
			Name = "LineClass",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetLineClass),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimeSheetLineClass.StandardLine,
			OriginalName = "LineClass",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjectId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
