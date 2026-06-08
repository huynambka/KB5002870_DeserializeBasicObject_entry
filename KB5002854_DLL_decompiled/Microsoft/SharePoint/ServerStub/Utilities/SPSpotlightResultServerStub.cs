using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPSpotlightResult), TargetTypeId = "{49dc00d0-6338-4c4d-8827-2d82a867cd44}")]
internal class SPSpotlightResultServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "Order", "ResultCode" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{49dc00d0-6338-4c4d-8827-2d82a867cd44}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPSpotlightResult);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.SpotlightResult";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSpotlightResult val = (SPSpotlightResult)((target is SPSpotlightResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Order":
			CheckBlockedGetProperty("Order", proxyContext);
			return val.Order;
		case "ResultCode":
			CheckBlockedGetProperty("ResultCode", proxyContext);
			return val.ResultCode;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSpotlightResult val = (SPSpotlightResult)((target is SPSpotlightResult) ? target : null);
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
		case "Order":
			CheckBlockedSetProperty("Order", proxyContext);
			val.Order = DataConverter.ToReadOnlyCollection<int>(node, proxyContext);
			break;
		case "ResultCode":
			CheckBlockedSetProperty("ResultCode", proxyContext);
			val.ResultCode = DataConverter.ToEnum<SPSpotlightResultCode>(node, proxyContext);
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPSpotlightResult val = (SPSpotlightResult)((target is SPSpotlightResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Order":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Order", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.Order, proxyContext);
			break;
		case "ResultCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResultCode", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPSpotlightResultCode>(writer, val.ResultCode, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPSpotlightResult val = (SPSpotlightResult)((target is SPSpotlightResult) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Order", proxyContext);
			writer.WriteName("Order");
			proxyContext.BeginPerformanceMarker("Order");
			DataConverter.WriteAsJsonArray(writer, val.Order, proxyContext);
			proxyContext.EndPerformanceMarker("Order");
			CheckBlockedGetProperty("ResultCode", proxyContext);
			writer.WriteName("ResultCode");
			proxyContext.BeginPerformanceMarker("ResultCode");
			DataConverter.WriteEnum<SPSpotlightResultCode>(writer, val.ResultCode, proxyContext);
			proxyContext.EndPerformanceMarker("ResultCode");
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
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSpotlightResult val = (SPSpotlightResult)((target is SPSpotlightResult) ? target : null);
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
		case "Order":
			CheckBlockedSetProperty("Order", proxyContext);
			val.Order = node.ConvertTo<IEnumerable<int>>();
			break;
		case "ResultCode":
			CheckBlockedSetProperty("ResultCode", proxyContext);
			val.ResultCode = node.ConvertTo<SPSpotlightResultCode>();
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
			Name = "Order",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<int>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Order",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResultCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPSpotlightResultCode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPSpotlightResultCode)0,
			OriginalName = "ResultCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
