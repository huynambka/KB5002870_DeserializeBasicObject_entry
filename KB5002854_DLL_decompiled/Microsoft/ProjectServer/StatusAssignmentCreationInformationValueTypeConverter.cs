using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(StatusAssignmentCreationInformation), TargetTypeId = "{2b7abc77-4aea-4a63-9eec-ef34a21c8ba1}")]
internal class StatusAssignmentCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(StatusAssignmentCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.StatusAssignmentCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		StatusAssignmentCreationInformation obj = new StatusAssignmentCreationInformation();
		return (StatusAssignmentCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		StatusAssignmentCreationInformation statusAssignmentCreationInformation = target as StatusAssignmentCreationInformation;
		if (statusAssignmentCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Comment":
						statusAssignmentCreationInformation.Comment = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						statusAssignmentCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ProjectId":
						statusAssignmentCreationInformation.ProjectId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Task":
						statusAssignmentCreationInformation.Task = DataConverter.GetObject<StatusTaskCreationInformation>(item, proxyContext);
						break;
					}
				}
			}
		}
		return statusAssignmentCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		StatusAssignmentCreationInformation target = new StatusAssignmentCreationInformation();
		return (StatusAssignmentCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusAssignmentCreationInformation statusAssignmentCreationInformation))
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
			"Comment" => statusAssignmentCreationInformation.Comment, 
			"Id" => statusAssignmentCreationInformation.Id, 
			"ProjectId" => statusAssignmentCreationInformation.ProjectId, 
			"Task" => statusAssignmentCreationInformation.Task, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusAssignmentCreationInformation statusAssignmentCreationInformation))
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
		case "Comment":
			statusAssignmentCreationInformation.Comment = propValue.ConvertTo<string>();
			break;
		case "Id":
			statusAssignmentCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "ProjectId":
			statusAssignmentCreationInformation.ProjectId = propValue.ConvertTo<Guid>();
			break;
		case "Task":
			statusAssignmentCreationInformation.Task = propValue.ConvertTo<StatusTaskCreationInformation>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StatusAssignmentCreationInformation statusAssignmentCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Comment");
			DataConverter.WriteString(writer, statusAssignmentCreationInformation.Comment, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, statusAssignmentCreationInformation.Id, proxyContext);
			writer.WriteName("ProjectId");
			DataConverter.WriteGuid(writer, statusAssignmentCreationInformation.ProjectId, proxyContext);
			writer.WriteName("Task");
			DataConverter.WriteAsJson(writer, statusAssignmentCreationInformation.Task, proxyContext);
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
			Name = "Task",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StatusTaskCreationInformation),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Task",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
