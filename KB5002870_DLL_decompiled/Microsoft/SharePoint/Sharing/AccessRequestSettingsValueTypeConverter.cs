using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(AccessRequestSettings), TargetTypeId = "{cba89c6c-1469-4ac8-a582-6e199fbcf925}")]
internal class AccessRequestSettingsValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(AccessRequestSettings);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.AccessRequestSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		AccessRequestSettings obj = new AccessRequestSettings();
		return (object)(AccessRequestSettings)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		AccessRequestSettings val = (AccessRequestSettings)((target is AccessRequestSettings) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "hasPendingAccessRequests":
						val.HasPendingAccessRequests = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "pendingAccessRequestsLink":
						val.PendingAccessRequestsLink = DataConverter.ToString(item, proxyContext);
						break;
					case "requiresAccessApproval":
						val.RequiresAccessApproval = DataConverter.ToBoolean(item, proxyContext);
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
		AccessRequestSettings target = new AccessRequestSettings();
		return (object)(AccessRequestSettings)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AccessRequestSettings val = (AccessRequestSettings)((target is AccessRequestSettings) ? target : null);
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
			"hasPendingAccessRequests" => val.HasPendingAccessRequests, 
			"pendingAccessRequestsLink" => val.PendingAccessRequestsLink, 
			"requiresAccessApproval" => val.RequiresAccessApproval, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AccessRequestSettings val = (AccessRequestSettings)((target is AccessRequestSettings) ? target : null);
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
		case "hasPendingAccessRequests":
			val.HasPendingAccessRequests = propValue.ConvertTo<bool>();
			break;
		case "pendingAccessRequestsLink":
			val.PendingAccessRequestsLink = propValue.ConvertTo<string>();
			break;
		case "requiresAccessApproval":
			val.RequiresAccessApproval = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		AccessRequestSettings val = (AccessRequestSettings)((target is AccessRequestSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("hasPendingAccessRequests");
			DataConverter.WriteBoolean(writer, val.HasPendingAccessRequests, proxyContext);
			writer.WriteName("pendingAccessRequestsLink");
			DataConverter.WriteString(writer, val.PendingAccessRequestsLink, proxyContext);
			writer.WriteName("requiresAccessApproval");
			DataConverter.WriteBoolean(writer, val.RequiresAccessApproval, proxyContext);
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
			Name = "hasPendingAccessRequests",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasPendingAccessRequests",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "pendingAccessRequestsLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PendingAccessRequestsLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "requiresAccessApproval",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequiresAccessApproval",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
