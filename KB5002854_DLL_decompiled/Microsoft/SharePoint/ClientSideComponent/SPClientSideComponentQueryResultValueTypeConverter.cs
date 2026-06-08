using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ValueTypeConverter(typeof(SPClientSideComponentQueryResult), TargetTypeId = "{aab91efe-8e87-4b0f-8dcb-51f556f9ac01}")]
internal class SPClientSideComponentQueryResultValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPClientSideComponentQueryResult);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.ClientSideComponent.SPClientSideComponentQueryResult";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPClientSideComponentQueryResult obj = new SPClientSideComponentQueryResult();
		return (object)(SPClientSideComponentQueryResult)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPClientSideComponentQueryResult val = (SPClientSideComponentQueryResult)((target is SPClientSideComponentQueryResult) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ComponentType":
						val.ComponentType = DataConverter.ToEnum<SPClientSideComponentType>(item, proxyContext);
						break;
					case "Id":
						((SPManifestServerQueryResult)val).Id = DataConverter.ToString(item, proxyContext);
						break;
					case "Manifest":
						((SPManifestServerQueryResult)val).Manifest = DataConverter.ToString(item, proxyContext);
						break;
					case "ManifestType":
						val.ManifestType = DataConverter.ToEnum<SPClientSideManifestType>(item, proxyContext);
						break;
					case "Name":
						val.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Status":
						((SPManifestServerQueryResult)val).Status = DataConverter.ToEnum<SPClientSideQueryStatus>(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPClientSideComponentQueryResult target = new SPClientSideComponentQueryResult();
		return (object)(SPClientSideComponentQueryResult)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPClientSideComponentQueryResult val = (SPClientSideComponentQueryResult)((target is SPClientSideComponentQueryResult) ? target : null);
		if (val == null)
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
			"ComponentType" => val.ComponentType, 
			"Id" => ((SPManifestServerQueryResult)val).Id, 
			"Manifest" => ((SPManifestServerQueryResult)val).Manifest, 
			"ManifestType" => val.ManifestType, 
			"Name" => val.Name, 
			"Status" => ((SPManifestServerQueryResult)val).Status, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPClientSideComponentQueryResult val = (SPClientSideComponentQueryResult)((target is SPClientSideComponentQueryResult) ? target : null);
		if (val == null)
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
		case "ComponentType":
			val.ComponentType = propValue.ConvertTo<SPClientSideComponentType>();
			break;
		case "Id":
			((SPManifestServerQueryResult)val).Id = propValue.ConvertTo<string>();
			break;
		case "Manifest":
			((SPManifestServerQueryResult)val).Manifest = propValue.ConvertTo<string>();
			break;
		case "ManifestType":
			val.ManifestType = propValue.ConvertTo<SPClientSideManifestType>();
			break;
		case "Name":
			val.Name = propValue.ConvertTo<string>();
			break;
		case "Status":
			((SPManifestServerQueryResult)val).Status = propValue.ConvertTo<SPClientSideQueryStatus>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SPClientSideComponentQueryResult val = (SPClientSideComponentQueryResult)((target is SPClientSideComponentQueryResult) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ComponentType");
			DataConverter.WriteEnum<SPClientSideComponentType>(writer, val.ComponentType, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteString(writer, ((SPManifestServerQueryResult)val).Id, proxyContext);
			writer.WriteName("Manifest");
			DataConverter.WriteString(writer, ((SPManifestServerQueryResult)val).Manifest, proxyContext);
			writer.WriteName("ManifestType");
			DataConverter.WriteEnum<SPClientSideManifestType>(writer, val.ManifestType, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			writer.WriteName("Status");
			DataConverter.WriteEnum<SPClientSideQueryStatus>(writer, ((SPManifestServerQueryResult)val).Status, proxyContext);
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
			Name = "ComponentType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPClientSideComponentType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPClientSideComponentType)0,
			OriginalName = "ComponentType",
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
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Manifest",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Manifest",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ManifestType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPClientSideManifestType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPClientSideManifestType)0,
			OriginalName = "ManifestType",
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
			Name = "Status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPClientSideQueryStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPClientSideQueryStatus)0,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
