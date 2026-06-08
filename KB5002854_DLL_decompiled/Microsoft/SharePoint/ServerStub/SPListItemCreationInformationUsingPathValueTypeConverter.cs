using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPListItemCreationInformationUsingPath), TargetTypeId = "{b3776c4e-509d-4bed-983f-cddc43118e30}")]
internal class SPListItemCreationInformationUsingPathValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPListItemCreationInformationUsingPath);

	protected override string TargetTypeScriptClientFullName => "SP.ListItemCreationInformationUsingPath";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPListItemCreationInformationUsingPath obj = new SPListItemCreationInformationUsingPath();
		return (object)(SPListItemCreationInformationUsingPath)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPListItemCreationInformationUsingPath val = (SPListItemCreationInformationUsingPath)((target is SPListItemCreationInformationUsingPath) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "FolderPath":
						val.FolderPath = DataConverter.GetObject<SPResourcePath>(item, proxyContext);
						break;
					case "LeafName":
						val.LeafName = DataConverter.GetObject<SPResourcePath>(item, proxyContext);
						break;
					case "UnderlyingObjectType":
						val.UnderlyingObjectType = DataConverter.ToEnum<SPFileSystemObjectType>(item, proxyContext);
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
		SPListItemCreationInformationUsingPath target = new SPListItemCreationInformationUsingPath();
		return (object)(SPListItemCreationInformationUsingPath)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItemCreationInformationUsingPath val = (SPListItemCreationInformationUsingPath)((target is SPListItemCreationInformationUsingPath) ? target : null);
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
			"FolderPath" => val.FolderPath, 
			"LeafName" => val.LeafName, 
			"UnderlyingObjectType" => val.UnderlyingObjectType, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItemCreationInformationUsingPath val = (SPListItemCreationInformationUsingPath)((target is SPListItemCreationInformationUsingPath) ? target : null);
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
		case "FolderPath":
			val.FolderPath = propValue.ConvertTo<SPResourcePath>();
			break;
		case "LeafName":
			val.LeafName = propValue.ConvertTo<SPResourcePath>();
			break;
		case "UnderlyingObjectType":
			val.UnderlyingObjectType = propValue.ConvertTo<SPFileSystemObjectType>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SPListItemCreationInformationUsingPath val = (SPListItemCreationInformationUsingPath)((target is SPListItemCreationInformationUsingPath) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("FolderPath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.FolderPath, proxyContext);
			writer.WriteName("LeafName");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.LeafName, proxyContext);
			writer.WriteName("UnderlyingObjectType");
			DataConverter.WriteEnum<SPFileSystemObjectType>(writer, val.UnderlyingObjectType, proxyContext);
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
			Name = "FolderPath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FolderPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LeafName",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LeafName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UnderlyingObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileSystemObjectType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileSystemObjectType)0,
			OriginalName = "UnderlyingObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
