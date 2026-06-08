using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[ServerStub(typeof(SPSiteHealthSummary), TargetTypeId = "{9b6a775c-ee99-4df4-b251-3e004216d5b0}")]
internal class SPSiteHealthSummaryServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "FailedErrorCount", "FailedWarningCount", "PassedCount", "Results" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{9b6a775c-ee99-4df4-b251-3e004216d5b0}");

	protected override Type TargetType => typeof(SPSiteHealthSummary);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SiteHealth.SiteHealthSummary";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		SPSiteHealthSummary val = (SPSiteHealthSummary)((target is SPSiteHealthSummary) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "FailedErrorCount":
			CheckBlockedGetProperty("FailedErrorCount", proxyContext);
			return val.FailedErrorCount;
		case "FailedWarningCount":
			CheckBlockedGetProperty("FailedWarningCount", proxyContext);
			return val.FailedWarningCount;
		case "PassedCount":
			CheckBlockedGetProperty("PassedCount", proxyContext);
			return val.PassedCount;
		case "Results":
			CheckBlockedGetProperty("Results", proxyContext);
			return val.Results;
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPSiteHealthSummary val = (SPSiteHealthSummary)((target is SPSiteHealthSummary) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "FailedErrorCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FailedErrorCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.FailedErrorCount, proxyContext);
			break;
		case "FailedWarningCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FailedWarningCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.FailedWarningCount, proxyContext);
			break;
		case "PassedCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PassedCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.PassedCount, proxyContext);
			break;
		case "Results":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Results", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.Results, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPSiteHealthSummary val = (SPSiteHealthSummary)((target is SPSiteHealthSummary) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FailedErrorCount", proxyContext);
			writer.WriteName("FailedErrorCount");
			proxyContext.BeginPerformanceMarker("FailedErrorCount");
			DataConverter.WriteInt32(writer, val.FailedErrorCount, proxyContext);
			proxyContext.EndPerformanceMarker("FailedErrorCount");
			CheckBlockedGetProperty("FailedWarningCount", proxyContext);
			writer.WriteName("FailedWarningCount");
			proxyContext.BeginPerformanceMarker("FailedWarningCount");
			DataConverter.WriteInt32(writer, val.FailedWarningCount, proxyContext);
			proxyContext.EndPerformanceMarker("FailedWarningCount");
			CheckBlockedGetProperty("PassedCount", proxyContext);
			writer.WriteName("PassedCount");
			proxyContext.BeginPerformanceMarker("PassedCount");
			DataConverter.WriteInt32(writer, val.PassedCount, proxyContext);
			proxyContext.EndPerformanceMarker("PassedCount");
			CheckBlockedGetProperty("Results", proxyContext);
			writer.WriteName("Results");
			proxyContext.BeginPerformanceMarker("Results");
			DataConverter.WriteList(writer, val.Results, proxyContext);
			proxyContext.EndPerformanceMarker("Results");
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
			Name = "FailedErrorCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FailedErrorCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FailedWarningCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "FailedWarningCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PassedCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PassedCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Results",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<SPSiteHealthResult>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Results",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
