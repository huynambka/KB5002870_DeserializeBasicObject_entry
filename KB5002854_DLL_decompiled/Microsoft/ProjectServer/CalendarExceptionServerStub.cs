using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(CalendarException), TargetTypeId = "{f5c870df-3a46-4f7e-b38b-0f8f21f0ecff}")]
internal class CalendarExceptionServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[20]
	{
		"Finish", "Id", "Name", "RecurrenceDays", "RecurrenceFrequency", "RecurrenceMonth", "RecurrenceMonthDay", "RecurrenceType", "RecurrenceWeek", "Shift1Finish",
		"Shift1Start", "Shift2Finish", "Shift2Start", "Shift3Finish", "Shift3Start", "Shift4Finish", "Shift4Start", "Shift5Finish", "Shift5Start", "Start"
	};

	private static string[] s_refProperties = new string[1] { "Calendar" };

	private static Guid s_targetTypeId = new Guid("{f5c870df-3a46-4f7e-b38b-0f8f21f0ecff}");

	protected override Type TargetType => typeof(CalendarException);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.CalendarException";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(CalendarException target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(CalendarException target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CalendarException target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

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
		if (!(target is CalendarException ex))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Calendar":
			CheckBlockedGetProperty("Calendar", proxyContext);
			return ex.Calendar;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return ex.Finish;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return ex.Id;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return ex.Name;
		case "RecurrenceDays":
			CheckBlockedGetProperty("RecurrenceDays", proxyContext);
			return ex.RecurrenceDays;
		case "RecurrenceFrequency":
			CheckBlockedGetProperty("RecurrenceFrequency", proxyContext);
			return ex.RecurrenceFrequency;
		case "RecurrenceMonth":
			CheckBlockedGetProperty("RecurrenceMonth", proxyContext);
			return ex.RecurrenceMonth;
		case "RecurrenceMonthDay":
			CheckBlockedGetProperty("RecurrenceMonthDay", proxyContext);
			return ex.RecurrenceMonthDay;
		case "RecurrenceType":
			CheckBlockedGetProperty("RecurrenceType", proxyContext);
			return ex.RecurrenceType;
		case "RecurrenceWeek":
			CheckBlockedGetProperty("RecurrenceWeek", proxyContext);
			return ex.RecurrenceWeek;
		case "Shift1Finish":
			CheckBlockedGetProperty("Shift1Finish", proxyContext);
			return ex.Shift1Finish;
		case "Shift1Start":
			CheckBlockedGetProperty("Shift1Start", proxyContext);
			return ex.Shift1Start;
		case "Shift2Finish":
			CheckBlockedGetProperty("Shift2Finish", proxyContext);
			return ex.Shift2Finish;
		case "Shift2Start":
			CheckBlockedGetProperty("Shift2Start", proxyContext);
			return ex.Shift2Start;
		case "Shift3Finish":
			CheckBlockedGetProperty("Shift3Finish", proxyContext);
			return ex.Shift3Finish;
		case "Shift3Start":
			CheckBlockedGetProperty("Shift3Start", proxyContext);
			return ex.Shift3Start;
		case "Shift4Finish":
			CheckBlockedGetProperty("Shift4Finish", proxyContext);
			return ex.Shift4Finish;
		case "Shift4Start":
			CheckBlockedGetProperty("Shift4Start", proxyContext);
			return ex.Shift4Start;
		case "Shift5Finish":
			CheckBlockedGetProperty("Shift5Finish", proxyContext);
			return ex.Shift5Finish;
		case "Shift5Start":
			CheckBlockedGetProperty("Shift5Start", proxyContext);
			return ex.Shift5Start;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return ex.Start;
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
		if (!(target is CalendarException ex))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Id")
		{
			CheckBlockedSetProperty("Id", proxyContext);
			ex.Id = DataConverter.ToInt32(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
		if (!(target is CalendarException ex))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Calendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, ex.Calendar, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, ex.Finish, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Id, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, ex.Name, proxyContext);
			break;
		case "RecurrenceDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceDays", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, ex.RecurrenceDays, proxyContext);
			break;
		case "RecurrenceFrequency":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceFrequency", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.RecurrenceFrequency, proxyContext);
			break;
		case "RecurrenceMonth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceMonth", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.RecurrenceMonth, proxyContext);
			break;
		case "RecurrenceMonthDay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceMonthDay", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.RecurrenceMonthDay, proxyContext);
			break;
		case "RecurrenceType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, ex.RecurrenceType, proxyContext);
			break;
		case "RecurrenceWeek":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecurrenceWeek", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, ex.RecurrenceWeek, proxyContext);
			break;
		case "Shift1Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift1Finish", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift1Finish, proxyContext);
			break;
		case "Shift1Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift1Start", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift1Start, proxyContext);
			break;
		case "Shift2Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift2Finish", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift2Finish, proxyContext);
			break;
		case "Shift2Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift2Start", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift2Start, proxyContext);
			break;
		case "Shift3Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift3Finish", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift3Finish, proxyContext);
			break;
		case "Shift3Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift3Start", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift3Start, proxyContext);
			break;
		case "Shift4Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift4Finish", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift4Finish, proxyContext);
			break;
		case "Shift4Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift4Start", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift4Start, proxyContext);
			break;
		case "Shift5Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift5Finish", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift5Finish, proxyContext);
			break;
		case "Shift5Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Shift5Start", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ex.Shift5Start, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, ex.Start, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is CalendarException ex)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, ex.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, ex.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, ex.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("RecurrenceDays", proxyContext);
			writer.WriteName("RecurrenceDays");
			proxyContext.BeginPerformanceMarker("RecurrenceDays");
			DataConverter.WriteEnum(writer, ex.RecurrenceDays, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceDays");
			CheckBlockedGetProperty("RecurrenceFrequency", proxyContext);
			writer.WriteName("RecurrenceFrequency");
			proxyContext.BeginPerformanceMarker("RecurrenceFrequency");
			DataConverter.WriteInt32(writer, ex.RecurrenceFrequency, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceFrequency");
			CheckBlockedGetProperty("RecurrenceMonth", proxyContext);
			writer.WriteName("RecurrenceMonth");
			proxyContext.BeginPerformanceMarker("RecurrenceMonth");
			DataConverter.WriteInt32(writer, ex.RecurrenceMonth, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceMonth");
			CheckBlockedGetProperty("RecurrenceMonthDay", proxyContext);
			writer.WriteName("RecurrenceMonthDay");
			proxyContext.BeginPerformanceMarker("RecurrenceMonthDay");
			DataConverter.WriteInt32(writer, ex.RecurrenceMonthDay, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceMonthDay");
			CheckBlockedGetProperty("RecurrenceType", proxyContext);
			writer.WriteName("RecurrenceType");
			proxyContext.BeginPerformanceMarker("RecurrenceType");
			DataConverter.WriteEnum(writer, ex.RecurrenceType, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceType");
			CheckBlockedGetProperty("RecurrenceWeek", proxyContext);
			writer.WriteName("RecurrenceWeek");
			proxyContext.BeginPerformanceMarker("RecurrenceWeek");
			DataConverter.WriteEnum(writer, ex.RecurrenceWeek, proxyContext);
			proxyContext.EndPerformanceMarker("RecurrenceWeek");
			CheckBlockedGetProperty("Shift1Finish", proxyContext);
			writer.WriteName("Shift1Finish");
			proxyContext.BeginPerformanceMarker("Shift1Finish");
			DataConverter.WriteInt32(writer, ex.Shift1Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Shift1Finish");
			CheckBlockedGetProperty("Shift1Start", proxyContext);
			writer.WriteName("Shift1Start");
			proxyContext.BeginPerformanceMarker("Shift1Start");
			DataConverter.WriteInt32(writer, ex.Shift1Start, proxyContext);
			proxyContext.EndPerformanceMarker("Shift1Start");
			CheckBlockedGetProperty("Shift2Finish", proxyContext);
			writer.WriteName("Shift2Finish");
			proxyContext.BeginPerformanceMarker("Shift2Finish");
			DataConverter.WriteInt32(writer, ex.Shift2Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Shift2Finish");
			CheckBlockedGetProperty("Shift2Start", proxyContext);
			writer.WriteName("Shift2Start");
			proxyContext.BeginPerformanceMarker("Shift2Start");
			DataConverter.WriteInt32(writer, ex.Shift2Start, proxyContext);
			proxyContext.EndPerformanceMarker("Shift2Start");
			CheckBlockedGetProperty("Shift3Finish", proxyContext);
			writer.WriteName("Shift3Finish");
			proxyContext.BeginPerformanceMarker("Shift3Finish");
			DataConverter.WriteInt32(writer, ex.Shift3Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Shift3Finish");
			CheckBlockedGetProperty("Shift3Start", proxyContext);
			writer.WriteName("Shift3Start");
			proxyContext.BeginPerformanceMarker("Shift3Start");
			DataConverter.WriteInt32(writer, ex.Shift3Start, proxyContext);
			proxyContext.EndPerformanceMarker("Shift3Start");
			CheckBlockedGetProperty("Shift4Finish", proxyContext);
			writer.WriteName("Shift4Finish");
			proxyContext.BeginPerformanceMarker("Shift4Finish");
			DataConverter.WriteInt32(writer, ex.Shift4Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Shift4Finish");
			CheckBlockedGetProperty("Shift4Start", proxyContext);
			writer.WriteName("Shift4Start");
			proxyContext.BeginPerformanceMarker("Shift4Start");
			DataConverter.WriteInt32(writer, ex.Shift4Start, proxyContext);
			proxyContext.EndPerformanceMarker("Shift4Start");
			CheckBlockedGetProperty("Shift5Finish", proxyContext);
			writer.WriteName("Shift5Finish");
			proxyContext.BeginPerformanceMarker("Shift5Finish");
			DataConverter.WriteInt32(writer, ex.Shift5Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Shift5Finish");
			CheckBlockedGetProperty("Shift5Start", proxyContext);
			writer.WriteName("Shift5Start");
			proxyContext.BeginPerformanceMarker("Shift5Start");
			DataConverter.WriteInt32(writer, ex.Shift5Start, proxyContext);
			proxyContext.EndPerformanceMarker("Shift5Start");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, ex.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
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

	private static void Update_MethodProxy(CalendarException target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(CalendarException target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CalendarException target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CalendarException ex))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Id")
		{
			CheckBlockedSetProperty("Id", proxyContext);
			ex.Id = node.ConvertTo<int>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteObject",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "Calendar",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Calendar),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Calendar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CalendarRecurrenceDays),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CalendarRecurrenceDays.NotSpecified,
			OriginalName = "RecurrenceDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceFrequency",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RecurrenceFrequency",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceMonth",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RecurrenceMonth",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceMonthDay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RecurrenceMonthDay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CalendarConstants.CalendarRecurrenceType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CalendarConstants.CalendarRecurrenceType.Daily,
			OriginalName = "RecurrenceType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecurrenceWeek",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CalendarRecurrenceWeek),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CalendarRecurrenceWeek.NotSpecified,
			OriginalName = "RecurrenceWeek",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift1Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift1Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift1Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift1Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift2Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift2Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift2Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift2Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift3Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift3Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift3Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift3Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift4Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift4Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift4Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift4Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift5Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift5Finish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Shift5Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Shift5Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
