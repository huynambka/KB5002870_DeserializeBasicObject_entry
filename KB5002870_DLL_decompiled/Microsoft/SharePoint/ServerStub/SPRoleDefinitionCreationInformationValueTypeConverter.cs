using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRoleDefinitionCreationInformation), TargetTypeId = "{59eddf82-1018-4677-8067-69e16efd3495}")]
internal class SPRoleDefinitionCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRoleDefinitionCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.RoleDefinitionCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRoleDefinitionCreationInformation obj = new SPRoleDefinitionCreationInformation();
		return (object)(SPRoleDefinitionCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRoleDefinitionCreationInformation val = (SPRoleDefinitionCreationInformation)((target is SPRoleDefinitionCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "BasePermissions":
						val.BasePermissions = DataConverter.GetObject<SPBasePermissions_Client>(item, proxyContext);
						break;
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Name":
						val.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Order":
						val.Order = DataConverter.ToInt32(item, proxyContext);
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
		SPRoleDefinitionCreationInformation target = new SPRoleDefinitionCreationInformation();
		return (object)(SPRoleDefinitionCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRoleDefinitionCreationInformation val = (SPRoleDefinitionCreationInformation)((target is SPRoleDefinitionCreationInformation) ? target : null);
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
			"BasePermissions" => val.BasePermissions, 
			"Description" => val.Description, 
			"Name" => val.Name, 
			"Order" => val.Order, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRoleDefinitionCreationInformation val = (SPRoleDefinitionCreationInformation)((target is SPRoleDefinitionCreationInformation) ? target : null);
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
		case "BasePermissions":
			val.BasePermissions = propValue.ConvertTo<SPBasePermissions_Client>();
			break;
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "Name":
			val.Name = propValue.ConvertTo<string>();
			break;
		case "Order":
			val.Order = propValue.ConvertTo<int>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRoleDefinitionCreationInformation val = (SPRoleDefinitionCreationInformation)((target is SPRoleDefinitionCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("BasePermissions");
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.BasePermissions, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			writer.WriteName("Order");
			DataConverter.WriteInt32(writer, val.Order, proxyContext);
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
			Name = "BasePermissions",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BasePermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "Order",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Order",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
