using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPDlpPolicyTip), TargetTypeId = "{4fc085d6-53cb-4668-bc9b-ae1e54209812}")]
internal class SPDlpPolicyTipServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[7] { "AppliedActionsText", "ComplianceUrl", "GeneralText", "LastProcessedTime", "MatchedConditionDescriptions", "OverrideOptions", "TwoLetterISOLanguageName" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{4fc085d6-53cb-4668-bc9b-ae1e54209812}");

	protected override Type TargetType => typeof(SPDlpPolicyTip);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.DlpPolicyTip";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPDlpPolicyTip val = (SPDlpPolicyTip)((target is SPDlpPolicyTip) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppliedActionsText":
			CheckBlockedGetProperty("AppliedActionsText", proxyContext);
			return val.AppliedActionsText;
		case "ComplianceUrl":
			CheckBlockedGetProperty("ComplianceUrl", proxyContext);
			return val.ComplianceUrl;
		case "GeneralText":
			CheckBlockedGetProperty("GeneralText", proxyContext);
			return val.GeneralText;
		case "LastProcessedTime":
			CheckBlockedGetProperty("LastProcessedTime", proxyContext);
			return val.LastProcessedTime;
		case "MatchedConditionDescriptions":
			CheckBlockedGetProperty("MatchedConditionDescriptions", proxyContext);
			return val.MatchedConditionDescriptions;
		case "OverrideOptions":
			CheckBlockedGetProperty("OverrideOptions", proxyContext);
			return val.OverrideOptions;
		case "TwoLetterISOLanguageName":
			CheckBlockedGetProperty("TwoLetterISOLanguageName", proxyContext);
			return val.TwoLetterISOLanguageName;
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
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPDlpPolicyTip val = (SPDlpPolicyTip)((target is SPDlpPolicyTip) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppliedActionsText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppliedActionsText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AppliedActionsText, proxyContext);
			break;
		case "ComplianceUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ComplianceUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.ComplianceUrl, proxyContext);
			break;
		case "GeneralText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GeneralText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GeneralText, proxyContext);
			break;
		case "LastProcessedTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastProcessedTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastProcessedTime, proxyContext);
			break;
		case "MatchedConditionDescriptions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MatchedConditionDescriptions", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.MatchedConditionDescriptions, proxyContext);
			break;
		case "OverrideOptions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OverrideOptions", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRuleOverrideOptions>(writer, val.OverrideOptions, proxyContext);
			break;
		case "TwoLetterISOLanguageName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TwoLetterISOLanguageName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TwoLetterISOLanguageName, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		SPDlpPolicyTip val = (SPDlpPolicyTip)((target is SPDlpPolicyTip) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppliedActionsText", proxyContext);
			writer.WriteName("AppliedActionsText");
			proxyContext.BeginPerformanceMarker("AppliedActionsText");
			DataConverter.WriteString(writer, val.AppliedActionsText, proxyContext);
			proxyContext.EndPerformanceMarker("AppliedActionsText");
			CheckBlockedGetProperty("ComplianceUrl", proxyContext);
			writer.WriteName("ComplianceUrl");
			proxyContext.BeginPerformanceMarker("ComplianceUrl");
			DataConverter.WriteAsJson(writer, val.ComplianceUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ComplianceUrl");
			CheckBlockedGetProperty("GeneralText", proxyContext);
			writer.WriteName("GeneralText");
			proxyContext.BeginPerformanceMarker("GeneralText");
			DataConverter.WriteString(writer, val.GeneralText, proxyContext);
			proxyContext.EndPerformanceMarker("GeneralText");
			CheckBlockedGetProperty("LastProcessedTime", proxyContext);
			writer.WriteName("LastProcessedTime");
			proxyContext.BeginPerformanceMarker("LastProcessedTime");
			DataConverter.WriteDateTime(writer, val.LastProcessedTime, proxyContext);
			proxyContext.EndPerformanceMarker("LastProcessedTime");
			CheckBlockedGetProperty("MatchedConditionDescriptions", proxyContext);
			writer.WriteName("MatchedConditionDescriptions");
			proxyContext.BeginPerformanceMarker("MatchedConditionDescriptions");
			DataConverter.WriteAsJsonArray(writer, val.MatchedConditionDescriptions, proxyContext);
			proxyContext.EndPerformanceMarker("MatchedConditionDescriptions");
			CheckBlockedGetProperty("OverrideOptions", proxyContext);
			writer.WriteName("OverrideOptions");
			proxyContext.BeginPerformanceMarker("OverrideOptions");
			DataConverter.WriteEnum<SPRuleOverrideOptions>(writer, val.OverrideOptions, proxyContext);
			proxyContext.EndPerformanceMarker("OverrideOptions");
			CheckBlockedGetProperty("TwoLetterISOLanguageName", proxyContext);
			writer.WriteName("TwoLetterISOLanguageName");
			proxyContext.BeginPerformanceMarker("TwoLetterISOLanguageName");
			DataConverter.WriteString(writer, val.TwoLetterISOLanguageName, proxyContext);
			proxyContext.EndPerformanceMarker("TwoLetterISOLanguageName");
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
			Name = "AppliedActionsText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppliedActionsText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ComplianceUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ComplianceUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GeneralText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GeneralText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastProcessedTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastProcessedTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MatchedConditionDescriptions",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MatchedConditionDescriptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OverrideOptions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRuleOverrideOptions),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRuleOverrideOptions)0,
			OriginalName = "OverrideOptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TwoLetterISOLanguageName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TwoLetterISOLanguageName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
