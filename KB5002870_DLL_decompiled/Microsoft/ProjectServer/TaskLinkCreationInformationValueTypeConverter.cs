using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(TaskLinkCreationInformation), TargetTypeId = "{735b458f-32e6-4629-a7a5-ecc8451e2fe1}")]
internal class TaskLinkCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TaskLinkCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.TaskLinkCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		TaskLinkCreationInformation obj = new TaskLinkCreationInformation();
		return (TaskLinkCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		TaskLinkCreationInformation taskLinkCreationInformation = target as TaskLinkCreationInformation;
		if (taskLinkCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "DependencyType":
						taskLinkCreationInformation.DependencyType = DataConverter.ToEnum<DependencyType>(item, proxyContext);
						break;
					case "EndId":
						taskLinkCreationInformation.EndId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Id":
						taskLinkCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "LinkLagDuration":
						taskLinkCreationInformation.LinkLagDuration = DataConverter.ToString(item, proxyContext);
						break;
					case "StartId":
						taskLinkCreationInformation.StartId = DataConverter.ToGuid(item, proxyContext);
						break;
					}
				}
			}
		}
		return taskLinkCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		TaskLinkCreationInformation target = new TaskLinkCreationInformation();
		return (TaskLinkCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskLinkCreationInformation taskLinkCreationInformation))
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
			"DependencyType" => taskLinkCreationInformation.DependencyType, 
			"EndId" => taskLinkCreationInformation.EndId, 
			"Id" => taskLinkCreationInformation.Id, 
			"LinkLagDuration" => taskLinkCreationInformation.LinkLagDuration, 
			"StartId" => taskLinkCreationInformation.StartId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskLinkCreationInformation taskLinkCreationInformation))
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
		case "DependencyType":
			taskLinkCreationInformation.DependencyType = propValue.ConvertTo<DependencyType>();
			break;
		case "EndId":
			taskLinkCreationInformation.EndId = propValue.ConvertTo<Guid>();
			break;
		case "Id":
			taskLinkCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "LinkLagDuration":
			taskLinkCreationInformation.LinkLagDuration = propValue.ConvertTo<string>();
			break;
		case "StartId":
			taskLinkCreationInformation.StartId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (target is TaskLinkCreationInformation taskLinkCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("DependencyType");
			DataConverter.WriteEnum<DependencyType>(writer, taskLinkCreationInformation.DependencyType, proxyContext);
			writer.WriteName("EndId");
			DataConverter.WriteGuid(writer, taskLinkCreationInformation.EndId, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, taskLinkCreationInformation.Id, proxyContext);
			writer.WriteName("LinkLagDuration");
			DataConverter.WriteString(writer, taskLinkCreationInformation.LinkLagDuration, proxyContext);
			writer.WriteName("StartId");
			DataConverter.WriteGuid(writer, taskLinkCreationInformation.StartId, proxyContext);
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
			Name = "DependencyType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DependencyType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(DependencyType)0,
			OriginalName = "DependencyType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EndId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "EndId",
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
			Name = "LinkLagDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkLagDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "StartId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
