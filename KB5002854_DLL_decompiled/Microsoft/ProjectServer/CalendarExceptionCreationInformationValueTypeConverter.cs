using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(CalendarExceptionCreationInformation), TargetTypeId = "{15a86477-a9f6-4e4d-9da9-1603b15d95c8}")]
internal class CalendarExceptionCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CalendarExceptionCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.CalendarExceptionCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		CalendarExceptionCreationInformation obj = new CalendarExceptionCreationInformation();
		return (CalendarExceptionCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CalendarExceptionCreationInformation calendarExceptionCreationInformation = target as CalendarExceptionCreationInformation;
		if (calendarExceptionCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Finish":
						calendarExceptionCreationInformation.Finish = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Name":
						calendarExceptionCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "RecurrenceDays":
						calendarExceptionCreationInformation.RecurrenceDays = DataConverter.ToEnum<CalendarRecurrenceDays>(item, proxyContext);
						break;
					case "RecurrenceFrequency":
						calendarExceptionCreationInformation.RecurrenceFrequency = DataConverter.ToInt32(item, proxyContext);
						break;
					case "RecurrenceMonth":
						calendarExceptionCreationInformation.RecurrenceMonth = DataConverter.ToInt32(item, proxyContext);
						break;
					case "RecurrenceMonthDay":
						calendarExceptionCreationInformation.RecurrenceMonthDay = DataConverter.ToInt32(item, proxyContext);
						break;
					case "RecurrenceType":
						calendarExceptionCreationInformation.RecurrenceType = DataConverter.ToEnum<CalendarConstants.CalendarRecurrenceType>(item, proxyContext);
						break;
					case "RecurrenceWeek":
						calendarExceptionCreationInformation.RecurrenceWeek = DataConverter.ToEnum<CalendarRecurrenceWeek>(item, proxyContext);
						break;
					case "Shift1Finish":
						calendarExceptionCreationInformation.Shift1Finish = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift1Start":
						calendarExceptionCreationInformation.Shift1Start = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift2Finish":
						calendarExceptionCreationInformation.Shift2Finish = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift2Start":
						calendarExceptionCreationInformation.Shift2Start = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift3Finish":
						calendarExceptionCreationInformation.Shift3Finish = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift3Start":
						calendarExceptionCreationInformation.Shift3Start = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift4Finish":
						calendarExceptionCreationInformation.Shift4Finish = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift4Start":
						calendarExceptionCreationInformation.Shift4Start = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift5Finish":
						calendarExceptionCreationInformation.Shift5Finish = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Shift5Start":
						calendarExceptionCreationInformation.Shift5Start = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Start":
						calendarExceptionCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					}
				}
			}
		}
		return calendarExceptionCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		CalendarExceptionCreationInformation target = new CalendarExceptionCreationInformation();
		return (CalendarExceptionCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CalendarExceptionCreationInformation calendarExceptionCreationInformation))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"Finish" => calendarExceptionCreationInformation.Finish, 
			"Name" => calendarExceptionCreationInformation.Name, 
			"RecurrenceDays" => calendarExceptionCreationInformation.RecurrenceDays, 
			"RecurrenceFrequency" => calendarExceptionCreationInformation.RecurrenceFrequency, 
			"RecurrenceMonth" => calendarExceptionCreationInformation.RecurrenceMonth, 
			"RecurrenceMonthDay" => calendarExceptionCreationInformation.RecurrenceMonthDay, 
			"RecurrenceType" => calendarExceptionCreationInformation.RecurrenceType, 
			"RecurrenceWeek" => calendarExceptionCreationInformation.RecurrenceWeek, 
			"Shift1Finish" => calendarExceptionCreationInformation.Shift1Finish, 
			"Shift1Start" => calendarExceptionCreationInformation.Shift1Start, 
			"Shift2Finish" => calendarExceptionCreationInformation.Shift2Finish, 
			"Shift2Start" => calendarExceptionCreationInformation.Shift2Start, 
			"Shift3Finish" => calendarExceptionCreationInformation.Shift3Finish, 
			"Shift3Start" => calendarExceptionCreationInformation.Shift3Start, 
			"Shift4Finish" => calendarExceptionCreationInformation.Shift4Finish, 
			"Shift4Start" => calendarExceptionCreationInformation.Shift4Start, 
			"Shift5Finish" => calendarExceptionCreationInformation.Shift5Finish, 
			"Shift5Start" => calendarExceptionCreationInformation.Shift5Start, 
			"Start" => calendarExceptionCreationInformation.Start, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CalendarExceptionCreationInformation calendarExceptionCreationInformation))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Finish":
			calendarExceptionCreationInformation.Finish = propValue.ConvertTo<DateTime>();
			break;
		case "Name":
			calendarExceptionCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "RecurrenceDays":
			calendarExceptionCreationInformation.RecurrenceDays = propValue.ConvertTo<CalendarRecurrenceDays>();
			break;
		case "RecurrenceFrequency":
			calendarExceptionCreationInformation.RecurrenceFrequency = propValue.ConvertTo<int>();
			break;
		case "RecurrenceMonth":
			calendarExceptionCreationInformation.RecurrenceMonth = propValue.ConvertTo<int>();
			break;
		case "RecurrenceMonthDay":
			calendarExceptionCreationInformation.RecurrenceMonthDay = propValue.ConvertTo<int>();
			break;
		case "RecurrenceType":
			calendarExceptionCreationInformation.RecurrenceType = propValue.ConvertTo<CalendarConstants.CalendarRecurrenceType>();
			break;
		case "RecurrenceWeek":
			calendarExceptionCreationInformation.RecurrenceWeek = propValue.ConvertTo<CalendarRecurrenceWeek>();
			break;
		case "Shift1Finish":
			calendarExceptionCreationInformation.Shift1Finish = propValue.ConvertTo<int>();
			break;
		case "Shift1Start":
			calendarExceptionCreationInformation.Shift1Start = propValue.ConvertTo<int>();
			break;
		case "Shift2Finish":
			calendarExceptionCreationInformation.Shift2Finish = propValue.ConvertTo<int>();
			break;
		case "Shift2Start":
			calendarExceptionCreationInformation.Shift2Start = propValue.ConvertTo<int>();
			break;
		case "Shift3Finish":
			calendarExceptionCreationInformation.Shift3Finish = propValue.ConvertTo<int>();
			break;
		case "Shift3Start":
			calendarExceptionCreationInformation.Shift3Start = propValue.ConvertTo<int>();
			break;
		case "Shift4Finish":
			calendarExceptionCreationInformation.Shift4Finish = propValue.ConvertTo<int>();
			break;
		case "Shift4Start":
			calendarExceptionCreationInformation.Shift4Start = propValue.ConvertTo<int>();
			break;
		case "Shift5Finish":
			calendarExceptionCreationInformation.Shift5Finish = propValue.ConvertTo<int>();
			break;
		case "Shift5Start":
			calendarExceptionCreationInformation.Shift5Start = propValue.ConvertTo<int>();
			break;
		case "Start":
			calendarExceptionCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is CalendarExceptionCreationInformation calendarExceptionCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Finish");
			DataConverter.WriteDateTime(writer, calendarExceptionCreationInformation.Finish, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, calendarExceptionCreationInformation.Name, proxyContext);
			writer.WriteName("RecurrenceDays");
			DataConverter.WriteEnum(writer, calendarExceptionCreationInformation.RecurrenceDays, proxyContext);
			writer.WriteName("RecurrenceFrequency");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.RecurrenceFrequency, proxyContext);
			writer.WriteName("RecurrenceMonth");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.RecurrenceMonth, proxyContext);
			writer.WriteName("RecurrenceMonthDay");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.RecurrenceMonthDay, proxyContext);
			writer.WriteName("RecurrenceType");
			DataConverter.WriteEnum(writer, calendarExceptionCreationInformation.RecurrenceType, proxyContext);
			writer.WriteName("RecurrenceWeek");
			DataConverter.WriteEnum(writer, calendarExceptionCreationInformation.RecurrenceWeek, proxyContext);
			writer.WriteName("Shift1Finish");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift1Finish, proxyContext);
			writer.WriteName("Shift1Start");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift1Start, proxyContext);
			writer.WriteName("Shift2Finish");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift2Finish, proxyContext);
			writer.WriteName("Shift2Start");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift2Start, proxyContext);
			writer.WriteName("Shift3Finish");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift3Finish, proxyContext);
			writer.WriteName("Shift3Start");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift3Start, proxyContext);
			writer.WriteName("Shift4Finish");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift4Finish, proxyContext);
			writer.WriteName("Shift4Start");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift4Start, proxyContext);
			writer.WriteName("Shift5Finish");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift5Finish, proxyContext);
			writer.WriteName("Shift5Start");
			DataConverter.WriteInt32(writer, calendarExceptionCreationInformation.Shift5Start, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, calendarExceptionCreationInformation.Start, proxyContext);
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
			Name = "Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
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
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
