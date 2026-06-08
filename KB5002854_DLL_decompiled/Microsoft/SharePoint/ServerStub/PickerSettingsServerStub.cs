using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(PickerSettings), TargetTypeId = "{8d31357d-328a-45cc-a5ab-b15c9c83eb71}")]
internal class PickerSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "AllowEmailAddresses", "AllowOnlyEmailAddresses", "PrincipalAccountType", "PrincipalSource", "QuerySettings", "VisibleSuggestions" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{8d31357d-328a-45cc-a5ab-b15c9c83eb71}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(PickerSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.PickerSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		PickerSettings val = (PickerSettings)((target is PickerSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowEmailAddresses":
			CheckBlockedGetProperty("AllowEmailAddresses", proxyContext);
			return val.AllowEmailAddresses;
		case "AllowOnlyEmailAddresses":
			CheckBlockedGetProperty("AllowOnlyEmailAddresses", proxyContext);
			return val.AllowOnlyEmailAddresses;
		case "PrincipalAccountType":
			CheckBlockedGetProperty("PrincipalAccountType", proxyContext);
			return val.PrincipalAccountType;
		case "PrincipalSource":
			CheckBlockedGetProperty("PrincipalSource", proxyContext);
			return val.PrincipalSource;
		case "QuerySettings":
			CheckBlockedGetProperty("QuerySettings", proxyContext);
			return val.QuerySettings;
		case "VisibleSuggestions":
			CheckBlockedGetProperty("VisibleSuggestions", proxyContext);
			return val.VisibleSuggestions;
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		PickerSettings val = (PickerSettings)((target is PickerSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowEmailAddresses":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowEmailAddresses", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowEmailAddresses, proxyContext);
			break;
		case "AllowOnlyEmailAddresses":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowOnlyEmailAddresses", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowOnlyEmailAddresses, proxyContext);
			break;
		case "PrincipalAccountType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrincipalAccountType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PrincipalAccountType, proxyContext);
			break;
		case "PrincipalSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrincipalSource", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPPrincipalSource>(writer, val.PrincipalSource, proxyContext);
			break;
		case "QuerySettings":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("QuerySettings", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<PeoplePickerQuerySettings>(writer, val.QuerySettings, proxyContext);
			break;
		case "VisibleSuggestions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VisibleSuggestions", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.VisibleSuggestions, proxyContext);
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
		PickerSettings val = (PickerSettings)((target is PickerSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowEmailAddresses", proxyContext);
			writer.WriteName("AllowEmailAddresses");
			proxyContext.BeginPerformanceMarker("AllowEmailAddresses");
			DataConverter.WriteBoolean(writer, val.AllowEmailAddresses, proxyContext);
			proxyContext.EndPerformanceMarker("AllowEmailAddresses");
			CheckBlockedGetProperty("AllowOnlyEmailAddresses", proxyContext);
			writer.WriteName("AllowOnlyEmailAddresses");
			proxyContext.BeginPerformanceMarker("AllowOnlyEmailAddresses");
			DataConverter.WriteBoolean(writer, val.AllowOnlyEmailAddresses, proxyContext);
			proxyContext.EndPerformanceMarker("AllowOnlyEmailAddresses");
			CheckBlockedGetProperty("PrincipalAccountType", proxyContext);
			writer.WriteName("PrincipalAccountType");
			proxyContext.BeginPerformanceMarker("PrincipalAccountType");
			DataConverter.WriteString(writer, val.PrincipalAccountType, proxyContext);
			proxyContext.EndPerformanceMarker("PrincipalAccountType");
			CheckBlockedGetProperty("PrincipalSource", proxyContext);
			writer.WriteName("PrincipalSource");
			proxyContext.BeginPerformanceMarker("PrincipalSource");
			DataConverter.WriteEnum<SPPrincipalSource>(writer, val.PrincipalSource, proxyContext);
			proxyContext.EndPerformanceMarker("PrincipalSource");
			CheckBlockedGetProperty("QuerySettings", proxyContext);
			writer.WriteName("QuerySettings");
			proxyContext.BeginPerformanceMarker("QuerySettings");
			DataConverter.WriteAsJson<PeoplePickerQuerySettings>(writer, val.QuerySettings, proxyContext);
			proxyContext.EndPerformanceMarker("QuerySettings");
			CheckBlockedGetProperty("VisibleSuggestions", proxyContext);
			writer.WriteName("VisibleSuggestions");
			proxyContext.BeginPerformanceMarker("VisibleSuggestions");
			DataConverter.WriteInt32(writer, val.VisibleSuggestions, proxyContext);
			proxyContext.EndPerformanceMarker("VisibleSuggestions");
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
			Name = "AllowEmailAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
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
			Name = "AllowOnlyEmailAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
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
			Name = "PrincipalAccountType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrincipalAccountType",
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
			ReadOnly = true,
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
			Name = "QuerySettings",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PeoplePickerQuerySettings),
			ReadOnly = true,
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
			Name = "VisibleSuggestions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "VisibleSuggestions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
