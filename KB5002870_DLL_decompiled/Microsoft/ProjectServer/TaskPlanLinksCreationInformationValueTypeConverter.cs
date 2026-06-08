using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(TaskPlanLinksCreationInformation), TargetTypeId = "{080392fb-e06a-4086-bf2e-c5dbac5dc2e4}")]
internal class TaskPlanLinksCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TaskPlanLinksCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.TaskPlanLinksCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		TaskPlanLinksCreationInformation obj = new TaskPlanLinksCreationInformation();
		return (TaskPlanLinksCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		TaskPlanLinksCreationInformation taskPlanLinksCreationInformation = target as TaskPlanLinksCreationInformation;
		if (taskPlanLinksCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "GroupId":
						taskPlanLinksCreationInformation.GroupId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "PlanId":
						taskPlanLinksCreationInformation.PlanId = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return taskPlanLinksCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		TaskPlanLinksCreationInformation target = new TaskPlanLinksCreationInformation();
		return (TaskPlanLinksCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskPlanLinksCreationInformation taskPlanLinksCreationInformation))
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
			"GroupId" => taskPlanLinksCreationInformation.GroupId, 
			"PlanId" => taskPlanLinksCreationInformation.PlanId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskPlanLinksCreationInformation taskPlanLinksCreationInformation))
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
		case "GroupId":
			taskPlanLinksCreationInformation.GroupId = propValue.ConvertTo<Guid>();
			break;
		case "PlanId":
			taskPlanLinksCreationInformation.PlanId = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TaskPlanLinksCreationInformation taskPlanLinksCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("GroupId");
			DataConverter.WriteGuid(writer, taskPlanLinksCreationInformation.GroupId, proxyContext);
			writer.WriteName("PlanId");
			DataConverter.WriteString(writer, taskPlanLinksCreationInformation.PlanId, proxyContext);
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
			Name = "GroupId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "GroupId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlanId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PlanId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
