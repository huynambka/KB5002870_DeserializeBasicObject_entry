using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(TaskCreationInformation), TargetTypeId = "{d9571758-4216-4b89-815f-68540fafd74a}")]
internal class TaskCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TaskCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.TaskCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		TaskCreationInformation obj = new TaskCreationInformation();
		return (TaskCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		TaskCreationInformation taskCreationInformation = target as TaskCreationInformation;
		if (taskCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AddAfterId":
						taskCreationInformation.AddAfterId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Duration":
						taskCreationInformation.Duration = DataConverter.ToString(item, proxyContext);
						break;
					case "Finish":
						taskCreationInformation.Finish = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Id":
						taskCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "IsManual":
						taskCreationInformation.IsManual = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Name":
						taskCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Notes":
						taskCreationInformation.Notes = DataConverter.ToString(item, proxyContext);
						break;
					case "ParentId":
						taskCreationInformation.ParentId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Start":
						taskCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "StatusManager":
						taskCreationInformation.StatusManager = DataConverter.GetObject<SPUser>(item, proxyContext);
						break;
					}
				}
			}
		}
		return taskCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		TaskCreationInformation target = new TaskCreationInformation();
		return (TaskCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskCreationInformation taskCreationInformation))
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
			"AddAfterId" => taskCreationInformation.AddAfterId, 
			"Duration" => taskCreationInformation.Duration, 
			"Finish" => taskCreationInformation.Finish, 
			"Id" => taskCreationInformation.Id, 
			"IsManual" => taskCreationInformation.IsManual, 
			"Name" => taskCreationInformation.Name, 
			"Notes" => taskCreationInformation.Notes, 
			"ParentId" => taskCreationInformation.ParentId, 
			"Start" => taskCreationInformation.Start, 
			"StatusManager" => taskCreationInformation.StatusManager, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskCreationInformation taskCreationInformation))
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
		case "AddAfterId":
			taskCreationInformation.AddAfterId = propValue.ConvertTo<Guid>();
			break;
		case "Duration":
			taskCreationInformation.Duration = propValue.ConvertTo<string>();
			break;
		case "Finish":
			taskCreationInformation.Finish = propValue.ConvertTo<DateTime>();
			break;
		case "Id":
			taskCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "IsManual":
			taskCreationInformation.IsManual = propValue.ConvertTo<bool>();
			break;
		case "Name":
			taskCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "Notes":
			taskCreationInformation.Notes = propValue.ConvertTo<string>();
			break;
		case "ParentId":
			taskCreationInformation.ParentId = propValue.ConvertTo<Guid>();
			break;
		case "Start":
			taskCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "StatusManager":
			taskCreationInformation.StatusManager = propValue.ConvertTo<SPUser>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TaskCreationInformation taskCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AddAfterId");
			DataConverter.WriteGuid(writer, taskCreationInformation.AddAfterId, proxyContext);
			writer.WriteName("Duration");
			DataConverter.WriteString(writer, taskCreationInformation.Duration, proxyContext);
			writer.WriteName("Finish");
			DataConverter.WriteDateTime(writer, taskCreationInformation.Finish, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, taskCreationInformation.Id, proxyContext);
			writer.WriteName("IsManual");
			DataConverter.WriteBoolean(writer, taskCreationInformation.IsManual, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, taskCreationInformation.Name, proxyContext);
			writer.WriteName("Notes");
			DataConverter.WriteString(writer, taskCreationInformation.Notes, proxyContext);
			writer.WriteName("ParentId");
			DataConverter.WriteGuid(writer, taskCreationInformation.ParentId, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, taskCreationInformation.Start, proxyContext);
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
			Name = "AddAfterId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AddAfterId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Duration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Duration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "IsManual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsManual",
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
			Name = "ParentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ParentId",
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
			Name = "StatusManager",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StatusManager",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
