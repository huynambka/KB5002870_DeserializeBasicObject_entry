using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldCalculated), TargetTypeId = "{f9ee4627-2914-46cd-806a-4921f96a0c72}")]
internal class SPFieldCalculatedServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[6] { "CurrencyLocaleId", "DateFormat", "DisplayFormat", "Formula", "OutputType", "ShowAsPercentage" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{f9ee4627-2914-46cd-806a-4921f96a0c72}");

	protected override Type TargetType => typeof(SPFieldCalculated);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldCalculated";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCalculated val = (SPFieldCalculated)((target is SPFieldCalculated) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CurrencyLocaleId":
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			return val.CurrencyLocaleId;
		case "DateFormat":
			CheckBlockedGetProperty("DateFormat", proxyContext);
			return val.DateFormat;
		case "DisplayFormat":
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			return val.DisplayFormat_client;
		case "Formula":
			CheckBlockedGetProperty("Formula", proxyContext);
			return val.Formula;
		case "OutputType":
			CheckBlockedGetProperty("OutputType", proxyContext);
			return val.OutputType;
		case "ShowAsPercentage":
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			return val.ShowAsPercentage;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCalculated val = (SPFieldCalculated)((target is SPFieldCalculated) ? target : null);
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
		case "CurrencyLocaleId":
			CheckBlockedSetProperty("CurrencyLocaleId", proxyContext);
			val.CurrencyLocaleId = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DateFormat":
			CheckBlockedSetProperty("DateFormat", proxyContext);
			val.DateFormat = DataConverter.ToEnum<SPDateTimeFieldFormatType>(node, proxyContext);
			break;
		case "Formula":
			CheckBlockedSetProperty("Formula", proxyContext);
			val.Formula = DataConverter.ToString(node, proxyContext);
			break;
		case "OutputType":
			CheckBlockedSetProperty("OutputType", proxyContext);
			val.OutputType = DataConverter.ToEnum<SPFieldType>(node, proxyContext);
			break;
		case "ShowAsPercentage":
			CheckBlockedSetProperty("ShowAsPercentage", proxyContext);
			val.ShowAsPercentage = DataConverter.ToBoolean(node, proxyContext);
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
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFieldCalculated val = (SPFieldCalculated)((target is SPFieldCalculated) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CurrencyLocaleId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.CurrencyLocaleId, proxyContext);
			break;
		case "DateFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DateFormat", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPDateTimeFieldFormatType>(writer, val.DateFormat, proxyContext);
			break;
		case "DisplayFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.DisplayFormat_client, proxyContext);
			break;
		case "Formula":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Formula", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Formula, proxyContext);
			break;
		case "OutputType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OutputType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFieldType>(writer, val.OutputType, proxyContext);
			break;
		case "ShowAsPercentage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowAsPercentage, proxyContext);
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
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCalculated val = (SPFieldCalculated)((target is SPFieldCalculated) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			writer.WriteName("CurrencyLocaleId");
			proxyContext.BeginPerformanceMarker("CurrencyLocaleId");
			DataConverter.WriteInt32(writer, val.CurrencyLocaleId, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyLocaleId");
			CheckBlockedGetProperty("DateFormat", proxyContext);
			writer.WriteName("DateFormat");
			proxyContext.BeginPerformanceMarker("DateFormat");
			DataConverter.WriteEnum<SPDateTimeFieldFormatType>(writer, val.DateFormat, proxyContext);
			proxyContext.EndPerformanceMarker("DateFormat");
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			writer.WriteName("DisplayFormat");
			proxyContext.BeginPerformanceMarker("DisplayFormat");
			DataConverter.WriteInt32(writer, val.DisplayFormat_client, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayFormat");
			CheckBlockedGetProperty("Formula", proxyContext);
			writer.WriteName("Formula");
			proxyContext.BeginPerformanceMarker("Formula");
			DataConverter.WriteString(writer, val.Formula, proxyContext);
			proxyContext.EndPerformanceMarker("Formula");
			CheckBlockedGetProperty("OutputType", proxyContext);
			writer.WriteName("OutputType");
			proxyContext.BeginPerformanceMarker("OutputType");
			DataConverter.WriteEnum<SPFieldType>(writer, val.OutputType, proxyContext);
			proxyContext.EndPerformanceMarker("OutputType");
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			writer.WriteName("ShowAsPercentage");
			proxyContext.BeginPerformanceMarker("ShowAsPercentage");
			DataConverter.WriteBoolean(writer, val.ShowAsPercentage, proxyContext);
			proxyContext.EndPerformanceMarker("ShowAsPercentage");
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
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCalculated val = (SPFieldCalculated)((target is SPFieldCalculated) ? target : null);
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
		case "CurrencyLocaleId":
			CheckBlockedSetProperty("CurrencyLocaleId", proxyContext);
			val.CurrencyLocaleId = node.ConvertTo<int>();
			break;
		case "DateFormat":
			CheckBlockedSetProperty("DateFormat", proxyContext);
			val.DateFormat = node.ConvertTo<SPDateTimeFieldFormatType>();
			break;
		case "Formula":
			CheckBlockedSetProperty("Formula", proxyContext);
			val.Formula = node.ConvertTo<string>();
			break;
		case "OutputType":
			CheckBlockedSetProperty("OutputType", proxyContext);
			val.OutputType = node.ConvertTo<SPFieldType>();
			break;
		case "ShowAsPercentage":
			CheckBlockedSetProperty("ShowAsPercentage", proxyContext);
			val.ShowAsPercentage = node.ConvertTo<bool>();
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
			Name = "CurrencyLocaleId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CurrencyLocaleId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DateFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPDateTimeFieldFormatType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPDateTimeFieldFormatType)0,
			OriginalName = "DateFormat",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisplayFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DisplayFormat_client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Formula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Formula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OutputType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFieldType)0,
			OriginalName = "OutputType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowAsPercentage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowAsPercentage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
