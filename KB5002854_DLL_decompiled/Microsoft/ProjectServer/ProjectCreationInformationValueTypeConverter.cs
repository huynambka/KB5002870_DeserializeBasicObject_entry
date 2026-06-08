using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(ProjectCreationInformation), TargetTypeId = "{1e88d96b-47f5-44ca-b0d2-7e8309cd03a8}")]
internal class ProjectCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(ProjectCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.ProjectCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		ProjectCreationInformation obj = new ProjectCreationInformation();
		return (ProjectCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		ProjectCreationInformation projectCreationInformation = target as ProjectCreationInformation;
		if (projectCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						projectCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "EnterpriseProjectTypeId":
						projectCreationInformation.EnterpriseProjectTypeId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Id":
						projectCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ListId":
						projectCreationInformation.ListId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						projectCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Start":
						projectCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "TaskList":
						projectCreationInformation.TaskList = DataConverter.GetObject<SPList>(item, proxyContext);
						break;
					case "WebId":
						projectCreationInformation.WebId = DataConverter.ToGuid(item, proxyContext);
						break;
					}
				}
			}
		}
		return projectCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		ProjectCreationInformation target = new ProjectCreationInformation();
		return (ProjectCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectCreationInformation projectCreationInformation))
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
			"Description" => projectCreationInformation.Description, 
			"EnterpriseProjectTypeId" => projectCreationInformation.EnterpriseProjectTypeId, 
			"Id" => projectCreationInformation.Id, 
			"ListId" => projectCreationInformation.ListId, 
			"Name" => projectCreationInformation.Name, 
			"Start" => projectCreationInformation.Start, 
			"TaskList" => projectCreationInformation.TaskList, 
			"WebId" => projectCreationInformation.WebId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectCreationInformation projectCreationInformation))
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
			projectCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "EnterpriseProjectTypeId":
			projectCreationInformation.EnterpriseProjectTypeId = propValue.ConvertTo<Guid>();
			break;
		case "Id":
			projectCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "ListId":
			projectCreationInformation.ListId = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			projectCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "Start":
			projectCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "TaskList":
			projectCreationInformation.TaskList = propValue.ConvertTo<SPList>();
			break;
		case "WebId":
			projectCreationInformation.WebId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectCreationInformation projectCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, projectCreationInformation.Description, proxyContext);
			writer.WriteName("EnterpriseProjectTypeId");
			DataConverter.WriteGuid(writer, projectCreationInformation.EnterpriseProjectTypeId, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, projectCreationInformation.Id, proxyContext);
			writer.WriteName("ListId");
			DataConverter.WriteGuid(writer, projectCreationInformation.ListId, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, projectCreationInformation.Name, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, projectCreationInformation.Start, proxyContext);
			writer.WriteName("WebId");
			DataConverter.WriteGuid(writer, projectCreationInformation.WebId, proxyContext);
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
			Name = "EnterpriseProjectTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "EnterpriseProjectTypeId",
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
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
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
			Name = "TaskList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
