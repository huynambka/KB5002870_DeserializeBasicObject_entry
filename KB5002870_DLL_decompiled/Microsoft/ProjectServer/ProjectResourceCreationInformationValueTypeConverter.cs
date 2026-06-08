using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(ProjectResourceCreationInformation), TargetTypeId = "{69b89190-b8dc-4025-b0d1-a81e4cbd605c}")]
internal class ProjectResourceCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(ProjectResourceCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.ProjectResourceCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		ProjectResourceCreationInformation obj = new ProjectResourceCreationInformation();
		return (ProjectResourceCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		ProjectResourceCreationInformation projectResourceCreationInformation = target as ProjectResourceCreationInformation;
		if (projectResourceCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Account":
						projectResourceCreationInformation.Account = DataConverter.ToString(item, proxyContext);
						break;
					case "Email":
						projectResourceCreationInformation.Email = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						projectResourceCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Name":
						projectResourceCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Notes":
						projectResourceCreationInformation.Notes = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return projectResourceCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		ProjectResourceCreationInformation target = new ProjectResourceCreationInformation();
		return (ProjectResourceCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectResourceCreationInformation projectResourceCreationInformation))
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
			"Account" => projectResourceCreationInformation.Account, 
			"Email" => projectResourceCreationInformation.Email, 
			"Id" => projectResourceCreationInformation.Id, 
			"Name" => projectResourceCreationInformation.Name, 
			"Notes" => projectResourceCreationInformation.Notes, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectResourceCreationInformation projectResourceCreationInformation))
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
		case "Account":
			projectResourceCreationInformation.Account = propValue.ConvertTo<string>();
			break;
		case "Email":
			projectResourceCreationInformation.Email = propValue.ConvertTo<string>();
			break;
		case "Id":
			projectResourceCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Name":
			projectResourceCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "Notes":
			projectResourceCreationInformation.Notes = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectResourceCreationInformation projectResourceCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Account");
			DataConverter.WriteString(writer, projectResourceCreationInformation.Account, proxyContext);
			writer.WriteName("Email");
			DataConverter.WriteString(writer, projectResourceCreationInformation.Email, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, projectResourceCreationInformation.Id, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, projectResourceCreationInformation.Name, proxyContext);
			writer.WriteName("Notes");
			DataConverter.WriteString(writer, projectResourceCreationInformation.Notes, proxyContext);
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
			Name = "Account",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Account",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Email",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Email",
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
	}
}
