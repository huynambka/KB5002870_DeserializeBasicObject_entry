using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.SharePoint.ServerStub.Navigation;

[ValueTypeConverter(typeof(EditableAspMenuState), TargetTypeId = "{b85a901b-328e-4378-922f-4f9ae35b36e0}")]
internal class EditableAspMenuStateValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EditableAspMenuState);

	protected override string TargetTypeScriptClientFullName => "SP.MenuState";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		EditableAspMenuState obj = new EditableAspMenuState();
		return (object)(EditableAspMenuState)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EditableAspMenuState val = (EditableAspMenuState)((target is EditableAspMenuState) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "FriendlyUrlPrefix":
						val.FriendlyUrlPrefix = DataConverter.ToString(item, proxyContext);
						break;
					case "Nodes":
						val.Nodes = DataConverter.ToList<EditableAspMenuNode>(item, proxyContext);
						break;
					case "SimpleUrl":
						val.SimpleUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "SPSitePrefix":
						val.SPSitePrefix = DataConverter.ToString(item, proxyContext);
						break;
					case "SPWebPrefix":
						val.SPWebPrefix = DataConverter.ToString(item, proxyContext);
						break;
					case "StartingNodeKey":
						val.StartingNodeKey = DataConverter.ToString(item, proxyContext);
						break;
					case "StartingNodeTitle":
						val.StartingNodeTitle = DataConverter.ToString(item, proxyContext);
						break;
					case "Version":
						val.Version = DataConverter.ToString(item, proxyContext);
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
		EditableAspMenuState target = new EditableAspMenuState();
		return (object)(EditableAspMenuState)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EditableAspMenuState val = (EditableAspMenuState)((target is EditableAspMenuState) ? target : null);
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
			"FriendlyUrlPrefix" => val.FriendlyUrlPrefix, 
			"Nodes" => val.Nodes, 
			"SimpleUrl" => val.SimpleUrl, 
			"SPSitePrefix" => val.SPSitePrefix, 
			"SPWebPrefix" => val.SPWebPrefix, 
			"StartingNodeKey" => val.StartingNodeKey, 
			"StartingNodeTitle" => val.StartingNodeTitle, 
			"Version" => val.Version, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EditableAspMenuState val = (EditableAspMenuState)((target is EditableAspMenuState) ? target : null);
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
		case "FriendlyUrlPrefix":
			val.FriendlyUrlPrefix = propValue.ConvertTo<string>();
			break;
		case "Nodes":
			val.Nodes = propValue.ConvertTo<List<EditableAspMenuNode>>();
			break;
		case "SimpleUrl":
			val.SimpleUrl = propValue.ConvertTo<string>();
			break;
		case "SPSitePrefix":
			val.SPSitePrefix = propValue.ConvertTo<string>();
			break;
		case "SPWebPrefix":
			val.SPWebPrefix = propValue.ConvertTo<string>();
			break;
		case "StartingNodeKey":
			val.StartingNodeKey = propValue.ConvertTo<string>();
			break;
		case "StartingNodeTitle":
			val.StartingNodeTitle = propValue.ConvertTo<string>();
			break;
		case "Version":
			val.Version = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		EditableAspMenuState val = (EditableAspMenuState)((target is EditableAspMenuState) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("FriendlyUrlPrefix");
			DataConverter.WriteString(writer, val.FriendlyUrlPrefix, proxyContext);
			writer.WriteName("Nodes");
			DataConverter.WriteList(writer, val.Nodes, proxyContext);
			writer.WriteName("SimpleUrl");
			DataConverter.WriteString(writer, val.SimpleUrl, proxyContext);
			writer.WriteName("SPSitePrefix");
			DataConverter.WriteString(writer, val.SPSitePrefix, proxyContext);
			writer.WriteName("SPWebPrefix");
			DataConverter.WriteString(writer, val.SPWebPrefix, proxyContext);
			writer.WriteName("StartingNodeKey");
			DataConverter.WriteString(writer, val.StartingNodeKey, proxyContext);
			writer.WriteName("StartingNodeTitle");
			DataConverter.WriteString(writer, val.StartingNodeTitle, proxyContext);
			writer.WriteName("Version");
			DataConverter.WriteString(writer, val.Version, proxyContext);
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
			Name = "FriendlyUrlPrefix",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FriendlyUrlPrefix",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Nodes",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<EditableAspMenuNode>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Nodes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SimpleUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SimpleUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SPSitePrefix",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SPSitePrefix",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SPWebPrefix",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SPWebPrefix",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartingNodeKey",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StartingNodeKey",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartingNodeTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StartingNodeTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Version",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Version",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
