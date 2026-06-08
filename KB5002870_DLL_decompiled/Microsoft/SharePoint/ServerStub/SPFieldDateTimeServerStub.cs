using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldDateTime), TargetTypeId = "{4f9dc9b4-d900-40eb-94b9-008abbfb22e1}")]
internal class SPFieldDateTimeServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[3] { "DateTimeCalendarType", "DisplayFormat", "FriendlyDisplayFormat" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{4f9dc9b4-d900-40eb-94b9-008abbfb22e1}");

	protected override Type TargetType => typeof(SPFieldDateTime);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldDateTime";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldDateTime val = (SPFieldDateTime)((target is SPFieldDateTime) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DateTimeCalendarType":
			CheckBlockedGetProperty("DateTimeCalendarType", proxyContext);
			return val.CalendarType;
		case "DisplayFormat":
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			return val.DisplayFormat;
		case "FriendlyDisplayFormat":
			CheckBlockedGetProperty("FriendlyDisplayFormat", proxyContext);
			return val.FriendlyDisplayFormat;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldDateTime val = (SPFieldDateTime)((target is SPFieldDateTime) ? target : null);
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
		case "DateTimeCalendarType":
			CheckBlockedSetProperty("DateTimeCalendarType", proxyContext);
			val.CalendarType = DataConverter.ToEnum<SPCalendarType>(node, proxyContext);
			break;
		case "DisplayFormat":
			CheckBlockedSetProperty("DisplayFormat", proxyContext);
			val.DisplayFormat = DataConverter.ToEnum<SPDateTimeFieldFormatType>(node, proxyContext);
			break;
		case "FriendlyDisplayFormat":
			CheckBlockedSetProperty("FriendlyDisplayFormat", proxyContext);
			val.FriendlyDisplayFormat = DataConverter.ToEnum<SPDateTimeFieldFriendlyFormatType>(node, proxyContext);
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
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFieldDateTime val = (SPFieldDateTime)((target is SPFieldDateTime) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DateTimeCalendarType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DateTimeCalendarType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPCalendarType>(writer, val.CalendarType, proxyContext);
			break;
		case "DisplayFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPDateTimeFieldFormatType>(writer, val.DisplayFormat, proxyContext);
			break;
		case "FriendlyDisplayFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FriendlyDisplayFormat", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPDateTimeFieldFriendlyFormatType>(writer, val.FriendlyDisplayFormat, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SPFieldDateTime val = (SPFieldDateTime)((target is SPFieldDateTime) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DateTimeCalendarType", proxyContext);
			writer.WriteName("DateTimeCalendarType");
			proxyContext.BeginPerformanceMarker("DateTimeCalendarType");
			DataConverter.WriteEnum<SPCalendarType>(writer, val.CalendarType, proxyContext);
			proxyContext.EndPerformanceMarker("DateTimeCalendarType");
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			writer.WriteName("DisplayFormat");
			proxyContext.BeginPerformanceMarker("DisplayFormat");
			DataConverter.WriteEnum<SPDateTimeFieldFormatType>(writer, val.DisplayFormat, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayFormat");
			CheckBlockedGetProperty("FriendlyDisplayFormat", proxyContext);
			writer.WriteName("FriendlyDisplayFormat");
			proxyContext.BeginPerformanceMarker("FriendlyDisplayFormat");
			DataConverter.WriteEnum<SPDateTimeFieldFriendlyFormatType>(writer, val.FriendlyDisplayFormat, proxyContext);
			proxyContext.EndPerformanceMarker("FriendlyDisplayFormat");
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
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldDateTime val = (SPFieldDateTime)((target is SPFieldDateTime) ? target : null);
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
		case "DateTimeCalendarType":
			CheckBlockedSetProperty("DateTimeCalendarType", proxyContext);
			val.CalendarType = node.ConvertTo<SPCalendarType>();
			break;
		case "DisplayFormat":
			CheckBlockedSetProperty("DisplayFormat", proxyContext);
			val.DisplayFormat = node.ConvertTo<SPDateTimeFieldFormatType>();
			break;
		case "FriendlyDisplayFormat":
			CheckBlockedSetProperty("FriendlyDisplayFormat", proxyContext);
			val.FriendlyDisplayFormat = node.ConvertTo<SPDateTimeFieldFriendlyFormatType>();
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
			Name = "DateTimeCalendarType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCalendarType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPCalendarType)0,
			OriginalName = "CalendarType",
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
			PropertyType = typeof(SPDateTimeFieldFormatType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPDateTimeFieldFormatType)0,
			OriginalName = "DisplayFormat",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FriendlyDisplayFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPDateTimeFieldFriendlyFormatType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPDateTimeFieldFriendlyFormatType)0,
			OriginalName = "FriendlyDisplayFormat",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
