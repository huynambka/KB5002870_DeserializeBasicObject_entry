using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.SharePoint.ServerStub.Navigation;

[ValueTypeConverter(typeof(EditableAspMenuNode), TargetTypeId = "{b85a901b-328e-4378-922f-4f9ae35b36e1}")]
internal class EditableAspMenuNodeValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EditableAspMenuNode);

	protected override string TargetTypeScriptClientFullName => "SP.MenuNode";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		EditableAspMenuNode obj = new EditableAspMenuNode();
		return (object)(EditableAspMenuNode)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		EditableAspMenuNode val = (EditableAspMenuNode)((target is EditableAspMenuNode) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CustomProperties":
						val.CustomProperties = DataConverter.ToDictionary<string>(item, proxyContext);
						break;
					case "FriendlyUrlSegment":
						val.FriendlyUrlSegment = DataConverter.ToString(item, proxyContext);
						break;
					case "IsDeleted":
						val.IsDeleted = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsHidden":
						val.IsHidden = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Key":
						val.Key = DataConverter.ToString(item, proxyContext);
						break;
					case "Nodes":
						val.Nodes = DataConverter.ToList<EditableAspMenuNode>(item, proxyContext);
						break;
					case "NodeType":
						val.NodeType = DataConverter.ToEnum<EditableAspMenuNodeType>(item, proxyContext);
						break;
					case "SimpleUrl":
						val.SimpleUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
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
		EditableAspMenuNode target = new EditableAspMenuNode();
		return (object)(EditableAspMenuNode)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EditableAspMenuNode val = (EditableAspMenuNode)((target is EditableAspMenuNode) ? target : null);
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
			"CustomProperties" => val.CustomProperties, 
			"FriendlyUrlSegment" => val.FriendlyUrlSegment, 
			"IsDeleted" => val.IsDeleted, 
			"IsHidden" => val.IsHidden, 
			"Key" => val.Key, 
			"Nodes" => val.Nodes, 
			"NodeType" => val.NodeType, 
			"SimpleUrl" => val.SimpleUrl, 
			"Title" => val.Title, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EditableAspMenuNode val = (EditableAspMenuNode)((target is EditableAspMenuNode) ? target : null);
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
		case "CustomProperties":
			val.CustomProperties = propValue.ConvertTo<Dictionary<string, string>>();
			break;
		case "FriendlyUrlSegment":
			val.FriendlyUrlSegment = propValue.ConvertTo<string>();
			break;
		case "IsDeleted":
			val.IsDeleted = propValue.ConvertTo<bool>();
			break;
		case "IsHidden":
			val.IsHidden = propValue.ConvertTo<bool>();
			break;
		case "Key":
			val.Key = propValue.ConvertTo<string>();
			break;
		case "Nodes":
			val.Nodes = propValue.ConvertTo<List<EditableAspMenuNode>>();
			break;
		case "NodeType":
			val.NodeType = propValue.ConvertTo<EditableAspMenuNodeType>();
			break;
		case "SimpleUrl":
			val.SimpleUrl = propValue.ConvertTo<string>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		EditableAspMenuNode val = (EditableAspMenuNode)((target is EditableAspMenuNode) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CustomProperties");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.CustomProperties, proxyContext);
			writer.WriteName("FriendlyUrlSegment");
			DataConverter.WriteString(writer, val.FriendlyUrlSegment, proxyContext);
			writer.WriteName("IsDeleted");
			DataConverter.WriteBoolean(writer, val.IsDeleted, proxyContext);
			writer.WriteName("IsHidden");
			DataConverter.WriteBoolean(writer, val.IsHidden, proxyContext);
			writer.WriteName("Key");
			DataConverter.WriteString(writer, val.Key, proxyContext);
			writer.WriteName("Nodes");
			DataConverter.WriteList(writer, val.Nodes, proxyContext);
			writer.WriteName("NodeType");
			DataConverter.WriteEnum<EditableAspMenuNodeType>(writer, val.NodeType, proxyContext);
			writer.WriteName("SimpleUrl");
			DataConverter.WriteString(writer, val.SimpleUrl, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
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
			Name = "CustomProperties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomProperties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FriendlyUrlSegment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FriendlyUrlSegment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDeleted",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDeleted",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsHidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsHidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Key",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Key",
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
			Name = "NodeType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EditableAspMenuNodeType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(EditableAspMenuNodeType)0,
			OriginalName = "NodeType",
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
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
