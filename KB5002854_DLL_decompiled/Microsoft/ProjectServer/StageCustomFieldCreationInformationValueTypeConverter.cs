using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(StageCustomFieldCreationInformation), TargetTypeId = "{ee2262c3-3fff-414e-98b2-44f850fef529}")]
internal class StageCustomFieldCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(StageCustomFieldCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.StageCustomFieldCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		StageCustomFieldCreationInformation obj = new StageCustomFieldCreationInformation();
		return (StageCustomFieldCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		StageCustomFieldCreationInformation stageCustomFieldCreationInformation = target as StageCustomFieldCreationInformation;
		if (stageCustomFieldCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Id":
						stageCustomFieldCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ReadOnly":
						stageCustomFieldCreationInformation.ReadOnly = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Required":
						stageCustomFieldCreationInformation.Required = DataConverter.ToBoolean(item, proxyContext);
						break;
					}
				}
			}
		}
		return stageCustomFieldCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		StageCustomFieldCreationInformation target = new StageCustomFieldCreationInformation();
		return (StageCustomFieldCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageCustomFieldCreationInformation stageCustomFieldCreationInformation))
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
			"Id" => stageCustomFieldCreationInformation.Id, 
			"ReadOnly" => stageCustomFieldCreationInformation.ReadOnly, 
			"Required" => stageCustomFieldCreationInformation.Required, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageCustomFieldCreationInformation stageCustomFieldCreationInformation))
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
			stageCustomFieldCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "ReadOnly":
			stageCustomFieldCreationInformation.ReadOnly = propValue.ConvertTo<bool>();
			break;
		case "Required":
			stageCustomFieldCreationInformation.Required = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StageCustomFieldCreationInformation stageCustomFieldCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, stageCustomFieldCreationInformation.Id, proxyContext);
			writer.WriteName("ReadOnly");
			DataConverter.WriteBoolean(writer, stageCustomFieldCreationInformation.ReadOnly, proxyContext);
			writer.WriteName("Required");
			DataConverter.WriteBoolean(writer, stageCustomFieldCreationInformation.Required, proxyContext);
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
			Name = "ReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Required",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Required",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
