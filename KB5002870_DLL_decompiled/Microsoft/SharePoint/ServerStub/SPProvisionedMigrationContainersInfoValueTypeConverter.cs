using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPProvisionedMigrationContainersInfo), TargetTypeId = "{f562770d-c45c-4080-9b5d-cddec7d1fc15}")]
internal class SPProvisionedMigrationContainersInfoValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPProvisionedMigrationContainersInfo);

	protected override string TargetTypeScriptClientFullName => "SP.ProvisionedMigrationContainersInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPProvisionedMigrationContainersInfo obj = new SPProvisionedMigrationContainersInfo();
		return (object)(SPProvisionedMigrationContainersInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPProvisionedMigrationContainersInfo val = (SPProvisionedMigrationContainersInfo)((target is SPProvisionedMigrationContainersInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "DataContainerUri":
						val.DataContainerUri = DataConverter.GetObject<Uri>(item, proxyContext);
						break;
					case "EncryptionKey":
						val.EncryptionKey = DataConverter.ToByteArray(item, proxyContext);
						break;
					case "MetadataContainerUri":
						val.MetadataContainerUri = DataConverter.GetObject<Uri>(item, proxyContext);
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
		SPProvisionedMigrationContainersInfo target = new SPProvisionedMigrationContainersInfo();
		return (object)(SPProvisionedMigrationContainersInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPProvisionedMigrationContainersInfo val = (SPProvisionedMigrationContainersInfo)((target is SPProvisionedMigrationContainersInfo) ? target : null);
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
			"DataContainerUri" => val.DataContainerUri, 
			"EncryptionKey" => val.EncryptionKey, 
			"MetadataContainerUri" => val.MetadataContainerUri, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPProvisionedMigrationContainersInfo val = (SPProvisionedMigrationContainersInfo)((target is SPProvisionedMigrationContainersInfo) ? target : null);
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
		case "DataContainerUri":
			val.DataContainerUri = propValue.ConvertTo<Uri>();
			break;
		case "EncryptionKey":
			val.EncryptionKey = propValue.ConvertTo<byte[]>();
			break;
		case "MetadataContainerUri":
			val.MetadataContainerUri = propValue.ConvertTo<Uri>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPProvisionedMigrationContainersInfo val = (SPProvisionedMigrationContainersInfo)((target is SPProvisionedMigrationContainersInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("DataContainerUri");
			DataConverter.WriteAsJson(writer, val.DataContainerUri, proxyContext);
			writer.WriteName("EncryptionKey");
			DataConverter.WriteByteArray(writer, val.EncryptionKey, proxyContext);
			writer.WriteName("MetadataContainerUri");
			DataConverter.WriteAsJson(writer, val.MetadataContainerUri, proxyContext);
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
			Name = "DataContainerUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DataContainerUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EncryptionKey",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(byte[]),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EncryptionKey",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MetadataContainerUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MetadataContainerUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
