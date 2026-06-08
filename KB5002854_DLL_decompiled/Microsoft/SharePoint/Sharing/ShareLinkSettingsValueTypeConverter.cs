using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(ShareLinkSettings), TargetTypeId = "{298f5c7c-dcd6-40ea-b0bf-86ee4e92aa26}")]
internal class ShareLinkSettingsValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ShareLinkSettings);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.ShareLinkSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ShareLinkSettings obj = new ShareLinkSettings();
		return (object)(ShareLinkSettings)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		ShareLinkSettings val = (ShareLinkSettings)((target is ShareLinkSettings) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "allowAnonymousAccess":
						val.AllowAnonymousAccess = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "expiration":
						val.Expiration = DataConverter.ToString(item, proxyContext);
						break;
					case "inviteesToRemove":
						val.InviteesToRemove = DataConverter.ToList<Principal>(item, proxyContext);
						break;
					case "linkKind":
						val.LinkKind = DataConverter.ToEnum<SharingLinkKind>(item, proxyContext);
						break;
					case "password":
						val.Password = DataConverter.ToString(item, proxyContext);
						break;
					case "restrictShareMembership":
						val.RestrictShareMembership = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "role":
						val.Role = DataConverter.ToEnum<Role>(item, proxyContext);
						break;
					case "shareId":
						val.ShareId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "updatePassword":
						val.UpdatePassword = DataConverter.ToBoolean(item, proxyContext);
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
		ShareLinkSettings target = new ShareLinkSettings();
		return (object)(ShareLinkSettings)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShareLinkSettings val = (ShareLinkSettings)((target is ShareLinkSettings) ? target : null);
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
			"allowAnonymousAccess" => val.AllowAnonymousAccess, 
			"expiration" => val.Expiration, 
			"inviteesToRemove" => val.InviteesToRemove, 
			"linkKind" => val.LinkKind, 
			"password" => val.Password, 
			"restrictShareMembership" => val.RestrictShareMembership, 
			"role" => val.Role, 
			"shareId" => val.ShareId, 
			"updatePassword" => val.UpdatePassword, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShareLinkSettings val = (ShareLinkSettings)((target is ShareLinkSettings) ? target : null);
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
		case "allowAnonymousAccess":
			val.AllowAnonymousAccess = propValue.ConvertTo<bool>();
			break;
		case "expiration":
			val.Expiration = propValue.ConvertTo<string>();
			break;
		case "inviteesToRemove":
			val.InviteesToRemove = propValue.ConvertTo<List<Principal>>();
			break;
		case "linkKind":
			val.LinkKind = propValue.ConvertTo<SharingLinkKind>();
			break;
		case "password":
			val.Password = propValue.ConvertTo<string>();
			break;
		case "restrictShareMembership":
			val.RestrictShareMembership = propValue.ConvertTo<bool>();
			break;
		case "role":
			val.Role = propValue.ConvertTo<Role>();
			break;
		case "shareId":
			val.ShareId = propValue.ConvertTo<Guid>();
			break;
		case "updatePassword":
			val.UpdatePassword = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		ShareLinkSettings val = (ShareLinkSettings)((target is ShareLinkSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("allowAnonymousAccess");
			DataConverter.WriteBoolean(writer, val.AllowAnonymousAccess, proxyContext);
			writer.WriteName("expiration");
			DataConverter.WriteString(writer, val.Expiration, proxyContext);
			writer.WriteName("inviteesToRemove");
			DataConverter.WriteList(writer, val.InviteesToRemove, proxyContext);
			writer.WriteName("linkKind");
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.LinkKind, proxyContext);
			writer.WriteName("password");
			DataConverter.WriteString(writer, val.Password, proxyContext);
			writer.WriteName("restrictShareMembership");
			DataConverter.WriteBoolean(writer, val.RestrictShareMembership, proxyContext);
			writer.WriteName("role");
			DataConverter.WriteEnum<Role>(writer, val.Role, proxyContext);
			writer.WriteName("shareId");
			DataConverter.WriteGuid(writer, val.ShareId, proxyContext);
			writer.WriteName("updatePassword");
			DataConverter.WriteBoolean(writer, val.UpdatePassword, proxyContext);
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
			Name = "allowAnonymousAccess",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowAnonymousAccess",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "expiration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Expiration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "inviteesToRemove",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<Principal>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InviteesToRemove",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "linkKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkKind),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingLinkKind)0,
			OriginalName = "LinkKind",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "password",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Password",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "restrictShareMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RestrictShareMembership",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "role",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Role),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(Role)0,
			OriginalName = "Role",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "shareId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ShareId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "updatePassword",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UpdatePassword",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
