using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub.ApplicationPages;

[ValueTypeConverter(typeof(PeoplePickerQuerySettings), TargetTypeId = "{836910b9-5dd8-4cdb-9863-4e7154de92d2}")]
internal class PeoplePickerQuerySettingsValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(PeoplePickerQuerySettings);

	protected override string TargetTypeScriptClientFullName => "SP.UI.ApplicationPages.PeoplePickerQuerySettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		PeoplePickerQuerySettings obj = new PeoplePickerQuerySettings();
		return (object)(PeoplePickerQuerySettings)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		PeoplePickerQuerySettings val = (PeoplePickerQuerySettings)((target is PeoplePickerQuerySettings) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ExcludeAllUsersOnTenantClaim":
						val.ExcludeAllUsersOnTenantClaim = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsSharing":
						val.IsSharing = DataConverter.ToBoolean(item, proxyContext);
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
		PeoplePickerQuerySettings target = new PeoplePickerQuerySettings();
		return (object)(PeoplePickerQuerySettings)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		PeoplePickerQuerySettings val = (PeoplePickerQuerySettings)((target is PeoplePickerQuerySettings) ? target : null);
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
			"ExcludeAllUsersOnTenantClaim" => val.ExcludeAllUsersOnTenantClaim, 
			"IsSharing" => val.IsSharing, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		PeoplePickerQuerySettings val = (PeoplePickerQuerySettings)((target is PeoplePickerQuerySettings) ? target : null);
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
		case "ExcludeAllUsersOnTenantClaim":
			val.ExcludeAllUsersOnTenantClaim = propValue.ConvertTo<bool>();
			break;
		case "IsSharing":
			val.IsSharing = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		PeoplePickerQuerySettings val = (PeoplePickerQuerySettings)((target is PeoplePickerQuerySettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ExcludeAllUsersOnTenantClaim");
			DataConverter.WriteBoolean(writer, val.ExcludeAllUsersOnTenantClaim, proxyContext);
			writer.WriteName("IsSharing");
			DataConverter.WriteBoolean(writer, val.IsSharing, proxyContext);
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
			Name = "ExcludeAllUsersOnTenantClaim",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeAllUsersOnTenantClaim",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharing",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharing",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
