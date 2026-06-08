using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(StageDetailPageCreationInformation), TargetTypeId = "{04c2bf02-2097-4e62-a46d-37b135f55a18}")]
internal class StageDetailPageCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(StageDetailPageCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.StageDetailPageCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		StageDetailPageCreationInformation obj = new StageDetailPageCreationInformation();
		return (StageDetailPageCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		StageDetailPageCreationInformation stageDetailPageCreationInformation = target as StageDetailPageCreationInformation;
		if (stageDetailPageCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						stageDetailPageCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						stageDetailPageCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Position":
						stageDetailPageCreationInformation.Position = DataConverter.ToInt32(item, proxyContext);
						break;
					case "RequiresAttention":
						stageDetailPageCreationInformation.RequiresAttention = DataConverter.ToBoolean(item, proxyContext);
						break;
					}
				}
			}
		}
		return stageDetailPageCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		StageDetailPageCreationInformation target = new StageDetailPageCreationInformation();
		return (StageDetailPageCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageDetailPageCreationInformation stageDetailPageCreationInformation))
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
			"Description" => stageDetailPageCreationInformation.Description, 
			"Id" => stageDetailPageCreationInformation.Id, 
			"Position" => stageDetailPageCreationInformation.Position, 
			"RequiresAttention" => stageDetailPageCreationInformation.RequiresAttention, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StageDetailPageCreationInformation stageDetailPageCreationInformation))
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
			stageDetailPageCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "Id":
			stageDetailPageCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Position":
			stageDetailPageCreationInformation.Position = propValue.ConvertTo<int>();
			break;
		case "RequiresAttention":
			stageDetailPageCreationInformation.RequiresAttention = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StageDetailPageCreationInformation stageDetailPageCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, stageDetailPageCreationInformation.Description, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, stageDetailPageCreationInformation.Id, proxyContext);
			writer.WriteName("Position");
			DataConverter.WriteInt32(writer, stageDetailPageCreationInformation.Position, proxyContext);
			writer.WriteName("RequiresAttention");
			DataConverter.WriteBoolean(writer, stageDetailPageCreationInformation.RequiresAttention, proxyContext);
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
		yield return new PropertyInformation
		{
			Name = "RequiresAttention",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequiresAttention",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
