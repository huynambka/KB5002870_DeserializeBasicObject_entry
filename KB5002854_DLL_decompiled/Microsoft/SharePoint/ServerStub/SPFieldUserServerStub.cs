using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldUser), TargetTypeId = "{ebd2fb89-e8a2-46c4-b317-9b2347121765}")]
internal class SPFieldUserServerStub : SPFieldLookupServerStub
{
	private static string[] s_valueProperties = new string[4] { "AllowDisplay", "Presence", "SelectionGroup", "SelectionMode" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{ebd2fb89-e8a2-46c4-b317-9b2347121765}");

	protected override Type TargetType => typeof(SPFieldUser);

	protected override Type TargetBaseType => typeof(SPFieldLookup);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldUser";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldUser val = (SPFieldUser)((target is SPFieldUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowDisplay":
			CheckBlockedGetProperty("AllowDisplay", proxyContext);
			return val.AllowDisplay;
		case "Presence":
			CheckBlockedGetProperty("Presence", proxyContext);
			return val.Presence;
		case "SelectionGroup":
			CheckBlockedGetProperty("SelectionGroup", proxyContext);
			return val.SelectionGroup;
		case "SelectionMode":
			CheckBlockedGetProperty("SelectionMode", proxyContext);
			return val.SelectionMode;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldUser val = (SPFieldUser)((target is SPFieldUser) ? target : null);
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
		case "AllowDisplay":
			CheckBlockedSetProperty("AllowDisplay", proxyContext);
			val.AllowDisplay = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Presence":
			CheckBlockedSetProperty("Presence", proxyContext);
			val.Presence = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "SelectionGroup":
			CheckBlockedSetProperty("SelectionGroup", proxyContext);
			val.SelectionGroup = DataConverter.ToInt32(node, proxyContext);
			break;
		case "SelectionMode":
			CheckBlockedSetProperty("SelectionMode", proxyContext);
			val.SelectionMode = DataConverter.ToEnum<SPFieldUserSelectionMode>(node, proxyContext);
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
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFieldUser val = (SPFieldUser)((target is SPFieldUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowDisplay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowDisplay", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowDisplay, proxyContext);
			break;
		case "Presence":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Presence", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Presence, proxyContext);
			break;
		case "SelectionGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SelectionGroup", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.SelectionGroup, proxyContext);
			break;
		case "SelectionMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SelectionMode", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFieldUserSelectionMode>(writer, val.SelectionMode, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		SPFieldUser val = (SPFieldUser)((target is SPFieldUser) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowDisplay", proxyContext);
			writer.WriteName("AllowDisplay");
			proxyContext.BeginPerformanceMarker("AllowDisplay");
			DataConverter.WriteBoolean(writer, val.AllowDisplay, proxyContext);
			proxyContext.EndPerformanceMarker("AllowDisplay");
			CheckBlockedGetProperty("Presence", proxyContext);
			writer.WriteName("Presence");
			proxyContext.BeginPerformanceMarker("Presence");
			DataConverter.WriteBoolean(writer, val.Presence, proxyContext);
			proxyContext.EndPerformanceMarker("Presence");
			CheckBlockedGetProperty("SelectionGroup", proxyContext);
			writer.WriteName("SelectionGroup");
			proxyContext.BeginPerformanceMarker("SelectionGroup");
			DataConverter.WriteInt32(writer, val.SelectionGroup, proxyContext);
			proxyContext.EndPerformanceMarker("SelectionGroup");
			CheckBlockedGetProperty("SelectionMode", proxyContext);
			writer.WriteName("SelectionMode");
			proxyContext.BeginPerformanceMarker("SelectionMode");
			DataConverter.WriteEnum<SPFieldUserSelectionMode>(writer, val.SelectionMode, proxyContext);
			proxyContext.EndPerformanceMarker("SelectionMode");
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
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldUser val = (SPFieldUser)((target is SPFieldUser) ? target : null);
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
		case "AllowDisplay":
			CheckBlockedSetProperty("AllowDisplay", proxyContext);
			val.AllowDisplay = node.ConvertTo<bool>();
			break;
		case "Presence":
			CheckBlockedSetProperty("Presence", proxyContext);
			val.Presence = node.ConvertTo<bool>();
			break;
		case "SelectionGroup":
			CheckBlockedSetProperty("SelectionGroup", proxyContext);
			val.SelectionGroup = node.ConvertTo<int>();
			break;
		case "SelectionMode":
			CheckBlockedSetProperty("SelectionMode", proxyContext);
			val.SelectionMode = node.ConvertTo<SPFieldUserSelectionMode>();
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
			Name = "AllowDisplay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowDisplay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Presence",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Presence",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SelectionGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "SelectionGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SelectionMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldUserSelectionMode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFieldUserSelectionMode)0,
			OriginalName = "SelectionMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
