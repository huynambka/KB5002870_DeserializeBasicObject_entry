using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(ShortcutTargetInfo), TargetTypeId = "{7d40e829-711f-4672-9a7c-4098782bfa58}")]
internal class ShortcutTargetInfoServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "siteId", "uniqueId", "url", "webId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7d40e829-711f-4672-9a7c-4098782bfa58}");

	protected override Type TargetType => typeof(ShortcutTargetInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.ShortcutTargetInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShortcutTargetInfo val = (ShortcutTargetInfo)((target is ShortcutTargetInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "siteId":
			CheckBlockedGetProperty("siteId", proxyContext);
			return val.siteId;
		case "uniqueId":
			CheckBlockedGetProperty("uniqueId", proxyContext);
			return val.uniqueId;
		case "url":
			CheckBlockedGetProperty("url", proxyContext);
			return val.url;
		case "webId":
			CheckBlockedGetProperty("webId", proxyContext);
			return val.webId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShortcutTargetInfo val = (ShortcutTargetInfo)((target is ShortcutTargetInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "siteId":
			CheckBlockedSetProperty("siteId", proxyContext);
			val.siteId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "uniqueId":
			CheckBlockedSetProperty("uniqueId", proxyContext);
			val.uniqueId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "url":
			CheckBlockedSetProperty("url", proxyContext);
			val.url = DataConverter.ToString(node, proxyContext);
			break;
		case "webId":
			CheckBlockedSetProperty("webId", proxyContext);
			val.webId = DataConverter.ToGuid(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		ShortcutTargetInfo val = (ShortcutTargetInfo)((target is ShortcutTargetInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "siteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("siteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.siteId, proxyContext);
			break;
		case "uniqueId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("uniqueId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.uniqueId, proxyContext);
			break;
		case "url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.url, proxyContext);
			break;
		case "webId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("webId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.webId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		ShortcutTargetInfo val = (ShortcutTargetInfo)((target is ShortcutTargetInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("siteId", proxyContext);
			writer.WriteName("siteId");
			proxyContext.BeginPerformanceMarker("siteId");
			DataConverter.WriteGuid(writer, val.siteId, proxyContext);
			proxyContext.EndPerformanceMarker("siteId");
			CheckBlockedGetProperty("uniqueId", proxyContext);
			writer.WriteName("uniqueId");
			proxyContext.BeginPerformanceMarker("uniqueId");
			DataConverter.WriteGuid(writer, val.uniqueId, proxyContext);
			proxyContext.EndPerformanceMarker("uniqueId");
			CheckBlockedGetProperty("url", proxyContext);
			writer.WriteName("url");
			proxyContext.BeginPerformanceMarker("url");
			DataConverter.WriteString(writer, val.url, proxyContext);
			proxyContext.EndPerformanceMarker("url");
			CheckBlockedGetProperty("webId", proxyContext);
			writer.WriteName("webId");
			proxyContext.BeginPerformanceMarker("webId");
			DataConverter.WriteGuid(writer, val.webId, proxyContext);
			proxyContext.EndPerformanceMarker("webId");
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShortcutTargetInfo val = (ShortcutTargetInfo)((target is ShortcutTargetInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "siteId":
			CheckBlockedSetProperty("siteId", proxyContext);
			val.siteId = node.ConvertTo<Guid>();
			break;
		case "uniqueId":
			CheckBlockedSetProperty("uniqueId", proxyContext);
			val.uniqueId = node.ConvertTo<Guid>();
			break;
		case "url":
			CheckBlockedSetProperty("url", proxyContext);
			val.url = node.ConvertTo<string>();
			break;
		case "webId":
			CheckBlockedSetProperty("webId", proxyContext);
			val.webId = node.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			Name = "siteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "siteId",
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
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "uniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "webId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "webId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
