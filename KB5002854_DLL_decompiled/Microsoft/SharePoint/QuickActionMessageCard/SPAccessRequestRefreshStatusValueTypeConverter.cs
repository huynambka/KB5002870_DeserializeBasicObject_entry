using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ValueTypeConverter(typeof(SPAccessRequestRefreshStatus), TargetTypeId = "{19014f53-8b85-45ae-b7c9-8eca4cddd274}")]
internal class SPAccessRequestRefreshStatusValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPAccessRequestRefreshStatus);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.QuickActionMessageCard.SPAccessRequestRefreshStatus";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAccessRequestRefreshStatus obj = new SPAccessRequestRefreshStatus();
		return (object)(SPAccessRequestRefreshStatus)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPAccessRequestRefreshStatus val = (SPAccessRequestRefreshStatus)((target is SPAccessRequestRefreshStatus) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "hasprofilepicture":
						val.HasProfilePicture = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "signature":
						val.Signature = DataConverter.ToString(item, proxyContext);
						break;
					case "status":
						val.Status = DataConverter.ToInt32(item, proxyContext);
						break;
					case "uniqueId":
						val.UniqueId = DataConverter.ToString(item, proxyContext);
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
		SPAccessRequestRefreshStatus target = new SPAccessRequestRefreshStatus();
		return (object)(SPAccessRequestRefreshStatus)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAccessRequestRefreshStatus val = (SPAccessRequestRefreshStatus)((target is SPAccessRequestRefreshStatus) ? target : null);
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
			"hasprofilepicture" => val.HasProfilePicture, 
			"signature" => val.Signature, 
			"status" => val.Status, 
			"uniqueId" => val.UniqueId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAccessRequestRefreshStatus val = (SPAccessRequestRefreshStatus)((target is SPAccessRequestRefreshStatus) ? target : null);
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
		case "hasprofilepicture":
			val.HasProfilePicture = propValue.ConvertTo<bool>();
			break;
		case "signature":
			val.Signature = propValue.ConvertTo<string>();
			break;
		case "status":
			val.Status = propValue.ConvertTo<int>();
			break;
		case "uniqueId":
			val.UniqueId = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAccessRequestRefreshStatus val = (SPAccessRequestRefreshStatus)((target is SPAccessRequestRefreshStatus) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("hasprofilepicture");
			DataConverter.WriteBoolean(writer, val.HasProfilePicture, proxyContext);
			writer.WriteName("signature");
			DataConverter.WriteString(writer, val.Signature, proxyContext);
			writer.WriteName("status");
			DataConverter.WriteInt32(writer, val.Status, proxyContext);
			writer.WriteName("uniqueId");
			DataConverter.WriteString(writer, val.UniqueId, proxyContext);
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
			Name = "hasprofilepicture",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasProfilePicture",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "signature",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Signature",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "uniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
