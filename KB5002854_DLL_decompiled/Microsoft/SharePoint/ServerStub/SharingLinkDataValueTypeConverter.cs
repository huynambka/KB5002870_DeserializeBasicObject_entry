using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SharingLinkData), TargetTypeId = "{28a0779d-8bc1-4f12-8d19-23fd631bea10}")]
internal class SharingLinkDataValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingLinkData);

	protected override string TargetTypeScriptClientFullName => "SP.SharingLinkData";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkData obj = new SharingLinkData();
		return (object)(SharingLinkData)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SharingLinkData val = (SharingLinkData)((target is SharingLinkData) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Expiration":
						val.Expiration = DataConverter.ToString(item, proxyContext);
						break;
					case "HasExternalGuestInvitees":
						val.HasExternalGuestInvitees = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsAnonymous":
						val.IsAnonymous = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsFormsLink":
						val.IsFormsLink = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsOriginatedFromSharingFlow":
						val.IsOriginatedFromSharingFlow = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsReviewLink":
						val.IsReviewLink = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsSharingLink":
						val.IsSharingLink = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsWritable":
						val.IsWritable = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LinkKind":
						val.LinkKind = DataConverter.ToEnum<SharingLinkKind>(item, proxyContext);
						break;
					case "ObjectType":
						val.ObjectType = DataConverter.ToEnum<SPSharedObjectType>(item, proxyContext);
						break;
					case "ObjectUniqueId":
						val.ObjectUniqueId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "RequiresPassword":
						val.RequiresPassword = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RestrictedShareMembership":
						val.RestrictedShareMembership = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ShareId":
						val.ShareId = DataConverter.ToGuid(item, proxyContext);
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
		SharingLinkData target = new SharingLinkData();
		return (object)(SharingLinkData)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingLinkData val = (SharingLinkData)((target is SharingLinkData) ? target : null);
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
			"Expiration" => val.Expiration, 
			"HasExternalGuestInvitees" => val.HasExternalGuestInvitees, 
			"IsAnonymous" => val.IsAnonymous, 
			"IsFormsLink" => val.IsFormsLink, 
			"IsOriginatedFromSharingFlow" => val.IsOriginatedFromSharingFlow, 
			"IsReviewLink" => val.IsReviewLink, 
			"IsSharingLink" => val.IsSharingLink, 
			"IsWritable" => val.IsWritable, 
			"LinkKind" => val.LinkKind, 
			"ObjectType" => val.ObjectType, 
			"ObjectUniqueId" => val.ObjectUniqueId, 
			"RequiresPassword" => val.RequiresPassword, 
			"RestrictedShareMembership" => val.RestrictedShareMembership, 
			"ShareId" => val.ShareId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingLinkData val = (SharingLinkData)((target is SharingLinkData) ? target : null);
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
		case "Expiration":
			val.Expiration = propValue.ConvertTo<string>();
			break;
		case "HasExternalGuestInvitees":
			val.HasExternalGuestInvitees = propValue.ConvertTo<bool>();
			break;
		case "IsAnonymous":
			val.IsAnonymous = propValue.ConvertTo<bool>();
			break;
		case "IsFormsLink":
			val.IsFormsLink = propValue.ConvertTo<bool>();
			break;
		case "IsOriginatedFromSharingFlow":
			val.IsOriginatedFromSharingFlow = propValue.ConvertTo<bool>();
			break;
		case "IsReviewLink":
			val.IsReviewLink = propValue.ConvertTo<bool>();
			break;
		case "IsSharingLink":
			val.IsSharingLink = propValue.ConvertTo<bool>();
			break;
		case "IsWritable":
			val.IsWritable = propValue.ConvertTo<bool>();
			break;
		case "LinkKind":
			val.LinkKind = propValue.ConvertTo<SharingLinkKind>();
			break;
		case "ObjectType":
			val.ObjectType = propValue.ConvertTo<SPSharedObjectType>();
			break;
		case "ObjectUniqueId":
			val.ObjectUniqueId = propValue.ConvertTo<Guid>();
			break;
		case "RequiresPassword":
			val.RequiresPassword = propValue.ConvertTo<bool>();
			break;
		case "RestrictedShareMembership":
			val.RestrictedShareMembership = propValue.ConvertTo<bool>();
			break;
		case "ShareId":
			val.ShareId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		SharingLinkData val = (SharingLinkData)((target is SharingLinkData) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Expiration");
			DataConverter.WriteString(writer, val.Expiration, proxyContext);
			writer.WriteName("HasExternalGuestInvitees");
			DataConverter.WriteBoolean(writer, val.HasExternalGuestInvitees, proxyContext);
			writer.WriteName("IsAnonymous");
			DataConverter.WriteBoolean(writer, val.IsAnonymous, proxyContext);
			writer.WriteName("IsFormsLink");
			DataConverter.WriteBoolean(writer, val.IsFormsLink, proxyContext);
			writer.WriteName("IsOriginatedFromSharingFlow");
			DataConverter.WriteBoolean(writer, val.IsOriginatedFromSharingFlow, proxyContext);
			writer.WriteName("IsReviewLink");
			DataConverter.WriteBoolean(writer, val.IsReviewLink, proxyContext);
			writer.WriteName("IsSharingLink");
			DataConverter.WriteBoolean(writer, val.IsSharingLink, proxyContext);
			writer.WriteName("IsWritable");
			DataConverter.WriteBoolean(writer, val.IsWritable, proxyContext);
			writer.WriteName("LinkKind");
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.LinkKind, proxyContext);
			writer.WriteName("ObjectType");
			DataConverter.WriteEnum<SPSharedObjectType>(writer, val.ObjectType, proxyContext);
			writer.WriteName("ObjectUniqueId");
			DataConverter.WriteGuid(writer, val.ObjectUniqueId, proxyContext);
			writer.WriteName("RequiresPassword");
			DataConverter.WriteBoolean(writer, val.RequiresPassword, proxyContext);
			writer.WriteName("RestrictedShareMembership");
			DataConverter.WriteBoolean(writer, val.RestrictedShareMembership, proxyContext);
			writer.WriteName("ShareId");
			DataConverter.WriteGuid(writer, val.ShareId, proxyContext);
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
			Name = "Expiration",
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
			Name = "HasExternalGuestInvitees",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasExternalGuestInvitees",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsAnonymous",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsAnonymous",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsFormsLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsFormsLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsOriginatedFromSharingFlow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsOriginatedFromSharingFlow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsReviewLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReviewLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharingLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharingLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWritable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWritable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkKind",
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
			Name = "ObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPSharedObjectType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPSharedObjectType)0,
			OriginalName = "ObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ObjectUniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ObjectUniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequiresPassword",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequiresPassword",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RestrictedShareMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RestrictedShareMembership",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShareId",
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
