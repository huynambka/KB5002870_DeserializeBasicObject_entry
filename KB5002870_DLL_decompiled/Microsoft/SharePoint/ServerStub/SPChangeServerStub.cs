using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPChange), TargetTypeId = "{c717121b-f82f-4afb-a2b7-25f67522120f}")]
internal class SPChangeServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[5] { "ChangeToken", "ChangeType", "RelativeTime", "SiteId", "Time" };

	private static string[] s_refProperties = new string[0];

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "RelativeTime" };

	private static Guid s_targetTypeId = new Guid("{c717121b-f82f-4afb-a2b7-25f67522120f}");

	protected override Type TargetType => typeof(SPChange);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Change";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChange val = (SPChange)((target is SPChange) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ChangeToken":
			CheckBlockedGetProperty("ChangeToken", proxyContext);
			return val.ChangeToken;
		case "ChangeType":
			CheckBlockedGetProperty("ChangeType", proxyContext);
			return val.ChangeType;
		case "RelativeTime":
			CheckBlockedGetProperty("RelativeTime", proxyContext);
			return val.RelativeTime;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "Time":
			CheckBlockedGetProperty("Time", proxyContext);
			return val.Time;
		default:
			return base.GetProperty(target, propName, proxyContext);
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPChange val = (SPChange)((target is SPChange) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ChangeToken":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ChangeToken", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.ChangeToken, proxyContext);
			break;
		case "ChangeType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ChangeType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPChangeType>(writer, val.ChangeType, proxyContext);
			break;
		case "RelativeTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RelativeTime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RelativeTime, proxyContext);
			break;
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			break;
		case "Time":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Time", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Time, proxyContext);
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
		SPChange val = (SPChange)((target is SPChange) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ChangeToken", proxyContext);
			writer.WriteName("ChangeToken");
			proxyContext.BeginPerformanceMarker("ChangeToken");
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.ChangeToken, proxyContext);
			proxyContext.EndPerformanceMarker("ChangeToken");
			CheckBlockedGetProperty("ChangeType", proxyContext);
			writer.WriteName("ChangeType");
			proxyContext.BeginPerformanceMarker("ChangeType");
			DataConverter.WriteEnum<SPChangeType>(writer, val.ChangeType, proxyContext);
			proxyContext.EndPerformanceMarker("ChangeType");
			CheckBlockedGetProperty("SiteId", proxyContext);
			writer.WriteName("SiteId");
			proxyContext.BeginPerformanceMarker("SiteId");
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteId");
			CheckBlockedGetProperty("Time", proxyContext);
			writer.WriteName("Time");
			proxyContext.BeginPerformanceMarker("Time");
			DataConverter.WriteDateTime(writer, val.Time, proxyContext);
			proxyContext.EndPerformanceMarker("Time");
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
			Name = "ChangeToken",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPChangeToken),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ChangeToken",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ChangeType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPChangeType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPChangeType)0,
			OriginalName = "ChangeType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RelativeTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RelativeTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Time",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Time",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
