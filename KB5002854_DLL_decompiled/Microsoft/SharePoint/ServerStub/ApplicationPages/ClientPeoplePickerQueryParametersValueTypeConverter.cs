using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.ApplicationPages;

[ValueTypeConverter(typeof(ClientPeoplePickerQueryParameters), TargetTypeId = "{ac9358c6-e9b1-4514-bf6e-106acbfb19ce}")]
internal class ClientPeoplePickerQueryParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(ClientPeoplePickerQueryParameters);

	protected override string TargetTypeScriptClientFullName => "SP.UI.ApplicationPages.ClientPeoplePickerQueryParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ClientPeoplePickerQueryParameters obj = new ClientPeoplePickerQueryParameters();
		return (object)(ClientPeoplePickerQueryParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		ClientPeoplePickerQueryParameters val = (ClientPeoplePickerQueryParameters)((target is ClientPeoplePickerQueryParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AllowEmailAddresses":
						val.AllowEmailAddresses = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "AllowMultipleEntities":
						val.AllowMultipleEntities = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "AllowOnlyEmailAddresses":
						val.AllowOnlyEmailAddresses = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "AllUrlZones":
						val.AllUrlZones = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "EnabledClaimProviders":
						val.EnabledClaimProviders = DataConverter.ToString(item, proxyContext);
						break;
					case "ForceClaims":
						val.ForceClaims = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "MaximumEntitySuggestions":
						val.MaximumEntitySuggestions = DataConverter.ToInt32(item, proxyContext);
						break;
					case "PrincipalSource":
						val.PrincipalSource = DataConverter.ToEnum<SPPrincipalSource>(item, proxyContext);
						break;
					case "PrincipalType":
						val.PrincipalType = DataConverter.ToEnum<SPPrincipalType>(item, proxyContext);
						break;
					case "QuerySettings":
						val.QuerySettings = DataConverter.GetObject<PeoplePickerQuerySettings>(item, proxyContext);
						break;
					case "QueryString":
						val.QueryString = DataConverter.ToString(item, proxyContext);
						break;
					case "Required":
						val.Required = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "SharePointGroupID":
						val.SharePointGroupID = DataConverter.ToInt32(item, proxyContext);
						break;
					case "UrlZone":
						val.UrlZone = DataConverter.ToEnum<SPUrlZone>(item, proxyContext);
						break;
					case "UrlZoneSpecified":
						val.UrlZoneSpecified = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Web":
						val.Web = DataConverter.GetObject<SPWeb>(item, proxyContext);
						break;
					case "WebApplicationID":
						val.WebApplicationID = DataConverter.ToGuid(item, proxyContext);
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
		ClientPeoplePickerQueryParameters target = new ClientPeoplePickerQueryParameters();
		return (object)(ClientPeoplePickerQueryParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ClientPeoplePickerQueryParameters val = (ClientPeoplePickerQueryParameters)((target is ClientPeoplePickerQueryParameters) ? target : null);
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
			"AllowEmailAddresses" => val.AllowEmailAddresses, 
			"AllowMultipleEntities" => val.AllowMultipleEntities, 
			"AllowOnlyEmailAddresses" => val.AllowOnlyEmailAddresses, 
			"AllUrlZones" => val.AllUrlZones, 
			"EnabledClaimProviders" => val.EnabledClaimProviders, 
			"ForceClaims" => val.ForceClaims, 
			"MaximumEntitySuggestions" => val.MaximumEntitySuggestions, 
			"PrincipalSource" => val.PrincipalSource, 
			"PrincipalType" => val.PrincipalType, 
			"QuerySettings" => val.QuerySettings, 
			"QueryString" => val.QueryString, 
			"Required" => val.Required, 
			"SharePointGroupID" => val.SharePointGroupID, 
			"UrlZone" => val.UrlZone, 
			"UrlZoneSpecified" => val.UrlZoneSpecified, 
			"Web" => val.Web, 
			"WebApplicationID" => val.WebApplicationID, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ClientPeoplePickerQueryParameters val = (ClientPeoplePickerQueryParameters)((target is ClientPeoplePickerQueryParameters) ? target : null);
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
		case "AllowEmailAddresses":
			val.AllowEmailAddresses = propValue.ConvertTo<bool>();
			break;
		case "AllowMultipleEntities":
			val.AllowMultipleEntities = propValue.ConvertTo<bool>();
			break;
		case "AllowOnlyEmailAddresses":
			val.AllowOnlyEmailAddresses = propValue.ConvertTo<bool>();
			break;
		case "AllUrlZones":
			val.AllUrlZones = propValue.ConvertTo<bool>();
			break;
		case "EnabledClaimProviders":
			val.EnabledClaimProviders = propValue.ConvertTo<string>();
			break;
		case "ForceClaims":
			val.ForceClaims = propValue.ConvertTo<bool>();
			break;
		case "MaximumEntitySuggestions":
			val.MaximumEntitySuggestions = propValue.ConvertTo<int>();
			break;
		case "PrincipalSource":
			val.PrincipalSource = propValue.ConvertTo<SPPrincipalSource>();
			break;
		case "PrincipalType":
			val.PrincipalType = propValue.ConvertTo<SPPrincipalType>();
			break;
		case "QuerySettings":
			val.QuerySettings = propValue.ConvertTo<PeoplePickerQuerySettings>();
			break;
		case "QueryString":
			val.QueryString = propValue.ConvertTo<string>();
			break;
		case "Required":
			val.Required = propValue.ConvertTo<bool>();
			break;
		case "SharePointGroupID":
			val.SharePointGroupID = propValue.ConvertTo<int>();
			break;
		case "UrlZone":
			val.UrlZone = propValue.ConvertTo<SPUrlZone>();
			break;
		case "UrlZoneSpecified":
			val.UrlZoneSpecified = propValue.ConvertTo<bool>();
			break;
		case "Web":
			val.Web = propValue.ConvertTo<SPWeb>();
			break;
		case "WebApplicationID":
			val.WebApplicationID = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		ClientPeoplePickerQueryParameters val = (ClientPeoplePickerQueryParameters)((target is ClientPeoplePickerQueryParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AllowEmailAddresses");
			DataConverter.WriteBoolean(writer, val.AllowEmailAddresses, proxyContext);
			writer.WriteName("AllowMultipleEntities");
			DataConverter.WriteBoolean(writer, val.AllowMultipleEntities, proxyContext);
			writer.WriteName("AllowOnlyEmailAddresses");
			DataConverter.WriteBoolean(writer, val.AllowOnlyEmailAddresses, proxyContext);
			writer.WriteName("AllUrlZones");
			DataConverter.WriteBoolean(writer, val.AllUrlZones, proxyContext);
			writer.WriteName("EnabledClaimProviders");
			DataConverter.WriteString(writer, val.EnabledClaimProviders, proxyContext);
			writer.WriteName("ForceClaims");
			DataConverter.WriteBoolean(writer, val.ForceClaims, proxyContext);
			writer.WriteName("MaximumEntitySuggestions");
			DataConverter.WriteInt32(writer, val.MaximumEntitySuggestions, proxyContext);
			writer.WriteName("PrincipalSource");
			DataConverter.WriteEnum<SPPrincipalSource>(writer, val.PrincipalSource, proxyContext);
			writer.WriteName("PrincipalType");
			DataConverter.WriteEnum<SPPrincipalType>(writer, val.PrincipalType, proxyContext);
			writer.WriteName("QuerySettings");
			DataConverter.WriteAsJson<PeoplePickerQuerySettings>(writer, val.QuerySettings, proxyContext);
			writer.WriteName("QueryString");
			DataConverter.WriteString(writer, val.QueryString, proxyContext);
			writer.WriteName("Required");
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
			writer.WriteName("SharePointGroupID");
			DataConverter.WriteInt32(writer, val.SharePointGroupID, proxyContext);
			writer.WriteName("UrlZone");
			DataConverter.WriteEnum<SPUrlZone>(writer, val.UrlZone, proxyContext);
			writer.WriteName("UrlZoneSpecified");
			DataConverter.WriteBoolean(writer, val.UrlZoneSpecified, proxyContext);
			writer.WriteName("WebApplicationID");
			DataConverter.WriteGuid(writer, val.WebApplicationID, proxyContext);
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
			Name = "AllowEmailAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowEmailAddresses",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowMultipleEntities",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMultipleEntities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowOnlyEmailAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowOnlyEmailAddresses",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllUrlZones",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllUrlZones",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnabledClaimProviders",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EnabledClaimProviders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ForceClaims",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ForceClaims",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaximumEntitySuggestions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MaximumEntitySuggestions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrincipalSource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPrincipalSource),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPPrincipalSource)0,
			OriginalName = "PrincipalSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrincipalType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPrincipalType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPPrincipalType)0,
			OriginalName = "PrincipalType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QuerySettings",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PeoplePickerQuerySettings),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "QuerySettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QueryString",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "QueryString",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Required",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Required",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharePointGroupID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "SharePointGroupID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UrlZone",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUrlZone),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPUrlZone)0,
			OriginalName = "UrlZone",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UrlZoneSpecified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UrlZoneSpecified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Web",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWeb),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Web",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebApplicationID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebApplicationID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
