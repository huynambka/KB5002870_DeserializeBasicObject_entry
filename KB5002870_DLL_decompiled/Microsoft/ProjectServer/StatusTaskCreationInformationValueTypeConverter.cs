using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(StatusTaskCreationInformation), TargetTypeId = "{46b2e157-f944-44fc-84e9-292b0595c1de}")]
internal class StatusTaskCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(StatusTaskCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.StatusTaskCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		StatusTaskCreationInformation obj = new StatusTaskCreationInformation();
		return (StatusTaskCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		StatusTaskCreationInformation statusTaskCreationInformation = target as StatusTaskCreationInformation;
		if (statusTaskCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Finish":
						statusTaskCreationInformation.Finish = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Id":
						statusTaskCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						statusTaskCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "ParentId":
						statusTaskCreationInformation.ParentId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Start":
						statusTaskCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Work":
						statusTaskCreationInformation.Work = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return statusTaskCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		StatusTaskCreationInformation target = new StatusTaskCreationInformation();
		return (StatusTaskCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusTaskCreationInformation statusTaskCreationInformation))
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
			"Finish" => statusTaskCreationInformation.Finish, 
			"Id" => statusTaskCreationInformation.Id, 
			"Name" => statusTaskCreationInformation.Name, 
			"ParentId" => statusTaskCreationInformation.ParentId, 
			"Start" => statusTaskCreationInformation.Start, 
			"Work" => statusTaskCreationInformation.Work, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusTaskCreationInformation statusTaskCreationInformation))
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
			statusTaskCreationInformation.Finish = propValue.ConvertTo<DateTime>();
			break;
		case "Id":
			statusTaskCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			statusTaskCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "ParentId":
			statusTaskCreationInformation.ParentId = propValue.ConvertTo<Guid>();
			break;
		case "Start":
			statusTaskCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "Work":
			statusTaskCreationInformation.Work = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StatusTaskCreationInformation statusTaskCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Finish");
			DataConverter.WriteDateTime(writer, statusTaskCreationInformation.Finish, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, statusTaskCreationInformation.Id, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, statusTaskCreationInformation.Name, proxyContext);
			writer.WriteName("ParentId");
			DataConverter.WriteGuid(writer, statusTaskCreationInformation.ParentId, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, statusTaskCreationInformation.Start, proxyContext);
			writer.WriteName("Work");
			DataConverter.WriteString(writer, statusTaskCreationInformation.Work, proxyContext);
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
			Name = "Work",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Work",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
