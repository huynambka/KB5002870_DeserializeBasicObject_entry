using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPQuery), TargetTypeId = "{3d248d7b-fc86-40a3-aa97-02a75d69fb8a}")]
internal class SPQueryValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPQuery);

	protected override string TargetTypeScriptClientFullName => "SP.CamlQuery";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPQuery obj = new SPQuery();
		return (object)(SPQuery)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPQuery val = (SPQuery)((target is SPQuery) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AllowIncrementalResults":
						val.AllowIncrementalResults = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "DatesInUtc":
						val.DatesInUtc = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "FolderServerRelativePath":
						val.FolderServerRelativePath_Client = DataConverter.GetObject<SPResourcePath>(item, proxyContext);
						break;
					case "FolderServerRelativeUrl":
						val.FolderServerRelativeUrl_Client = DataConverter.ToString(item, proxyContext);
						break;
					case "ListItemCollectionPosition":
						val.ListItemCollectionPosition = DataConverter.GetObject<SPListItemCollectionPosition>(item, proxyContext);
						break;
					case "ViewXml":
						val.ViewXml = DataConverter.ToString(item, proxyContext);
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
		SPQuery target = new SPQuery();
		return (object)(SPQuery)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPQuery val = (SPQuery)((target is SPQuery) ? target : null);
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
			"AllowIncrementalResults" => val.AllowIncrementalResults, 
			"DatesInUtc" => val.DatesInUtc, 
			"FolderServerRelativePath" => val.FolderServerRelativePath_Client, 
			"FolderServerRelativeUrl" => val.FolderServerRelativeUrl_Client, 
			"ListItemCollectionPosition" => val.ListItemCollectionPosition, 
			"ViewXml" => val.ViewXml, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPQuery val = (SPQuery)((target is SPQuery) ? target : null);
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
		case "AllowIncrementalResults":
			val.AllowIncrementalResults = propValue.ConvertTo<bool>();
			break;
		case "DatesInUtc":
			val.DatesInUtc = propValue.ConvertTo<bool>();
			break;
		case "FolderServerRelativePath":
			val.FolderServerRelativePath_Client = propValue.ConvertTo<SPResourcePath>();
			break;
		case "FolderServerRelativeUrl":
			val.FolderServerRelativeUrl_Client = propValue.ConvertTo<string>();
			break;
		case "ListItemCollectionPosition":
			val.ListItemCollectionPosition = propValue.ConvertTo<SPListItemCollectionPosition>();
			break;
		case "ViewXml":
			val.ViewXml = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPQuery val = (SPQuery)((target is SPQuery) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AllowIncrementalResults");
			DataConverter.WriteBoolean(writer, val.AllowIncrementalResults, proxyContext);
			writer.WriteName("DatesInUtc");
			DataConverter.WriteBoolean(writer, val.DatesInUtc, proxyContext);
			writer.WriteName("FolderServerRelativePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.FolderServerRelativePath_Client, proxyContext);
			writer.WriteName("FolderServerRelativeUrl");
			DataConverter.WriteString(writer, val.FolderServerRelativeUrl_Client, proxyContext);
			writer.WriteName("ListItemCollectionPosition");
			DataConverter.WriteAsJson<SPListItemCollectionPosition>(writer, val.ListItemCollectionPosition, proxyContext);
			writer.WriteName("ViewXml");
			DataConverter.WriteString(writer, val.ViewXml, proxyContext);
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
			Name = "AllowIncrementalResults",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowIncrementalResults",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DatesInUtc",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DatesInUtc",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FolderServerRelativePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FolderServerRelativePath_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FolderServerRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FolderServerRelativeUrl_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListItemCollectionPosition",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItemCollectionPosition),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListItemCollectionPosition",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
