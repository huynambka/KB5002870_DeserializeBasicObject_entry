using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.SharePoint.ServerStub.Navigation;

[ValueTypeConverter(typeof(SPNavigationNodeCreationInformation), TargetTypeId = "{7aaaa605-79a9-4fda-ae1e-db952e5083e0}")]
internal class SPNavigationNodeCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPNavigationNodeCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.NavigationNodeCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPNavigationNodeCreationInformation obj = new SPNavigationNodeCreationInformation();
		return (object)(SPNavigationNodeCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPNavigationNodeCreationInformation val = (SPNavigationNodeCreationInformation)((target is SPNavigationNodeCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AsLastNode":
						val.AsLastNode = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsExternal":
						val.IsExternal = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "PreviousNode":
						val.PreviousNode = DataConverter.GetObject<SPNavigationNode>(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "Url":
						val.Url = DataConverter.ToString(item, proxyContext);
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
		SPNavigationNodeCreationInformation target = new SPNavigationNodeCreationInformation();
		return (object)(SPNavigationNodeCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNavigationNodeCreationInformation val = (SPNavigationNodeCreationInformation)((target is SPNavigationNodeCreationInformation) ? target : null);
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
			"AsLastNode" => val.AsLastNode, 
			"IsExternal" => val.IsExternal, 
			"PreviousNode" => val.PreviousNode, 
			"Title" => val.Title, 
			"Url" => val.Url, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNavigationNodeCreationInformation val = (SPNavigationNodeCreationInformation)((target is SPNavigationNodeCreationInformation) ? target : null);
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
		case "AsLastNode":
			val.AsLastNode = propValue.ConvertTo<bool>();
			break;
		case "IsExternal":
			val.IsExternal = propValue.ConvertTo<bool>();
			break;
		case "PreviousNode":
			val.PreviousNode = propValue.ConvertTo<SPNavigationNode>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "Url":
			val.Url = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPNavigationNodeCreationInformation val = (SPNavigationNodeCreationInformation)((target is SPNavigationNodeCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AsLastNode");
			DataConverter.WriteBoolean(writer, val.AsLastNode, proxyContext);
			writer.WriteName("IsExternal");
			DataConverter.WriteBoolean(writer, val.IsExternal, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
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
			Name = "AsLastNode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AsLastNode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsExternal",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsExternal",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PreviousNode",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPNavigationNode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PreviousNode",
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
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
