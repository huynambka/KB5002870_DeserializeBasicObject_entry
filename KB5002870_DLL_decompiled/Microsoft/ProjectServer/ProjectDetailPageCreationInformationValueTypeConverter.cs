using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(ProjectDetailPageCreationInformation), TargetTypeId = "{6abc7861-5ad4-4354-94fb-3dda8cd47ae4}")]
internal class ProjectDetailPageCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(ProjectDetailPageCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.ProjectDetailPageCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		ProjectDetailPageCreationInformation obj = new ProjectDetailPageCreationInformation();
		return (ProjectDetailPageCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		ProjectDetailPageCreationInformation projectDetailPageCreationInformation = target as ProjectDetailPageCreationInformation;
		if (projectDetailPageCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Id":
						projectDetailPageCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "IsCreate":
						projectDetailPageCreationInformation.IsCreate = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Position":
						projectDetailPageCreationInformation.Position = DataConverter.ToInt32(item, proxyContext);
						break;
					}
				}
			}
		}
		return projectDetailPageCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		ProjectDetailPageCreationInformation target = new ProjectDetailPageCreationInformation();
		return (ProjectDetailPageCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectDetailPageCreationInformation projectDetailPageCreationInformation))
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
			"Id" => projectDetailPageCreationInformation.Id, 
			"IsCreate" => projectDetailPageCreationInformation.IsCreate, 
			"Position" => projectDetailPageCreationInformation.Position, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectDetailPageCreationInformation projectDetailPageCreationInformation))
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
		case "Id":
			projectDetailPageCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "IsCreate":
			projectDetailPageCreationInformation.IsCreate = propValue.ConvertTo<bool>();
			break;
		case "Position":
			projectDetailPageCreationInformation.Position = propValue.ConvertTo<int>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectDetailPageCreationInformation projectDetailPageCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, projectDetailPageCreationInformation.Id, proxyContext);
			writer.WriteName("IsCreate");
			DataConverter.WriteBoolean(writer, projectDetailPageCreationInformation.IsCreate, proxyContext);
			writer.WriteName("Position");
			DataConverter.WriteInt32(writer, projectDetailPageCreationInformation.Position, proxyContext);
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
			Name = "IsCreate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCreate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Position",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Position",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
