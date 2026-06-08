using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(TimeSheetWorkCreationInformation), TargetTypeId = "{af30dddc-cd0d-4c2f-a6cd-9b725e6d70d2}")]
internal class TimeSheetWorkCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TimeSheetWorkCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.TimeSheetWorkCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		TimeSheetWorkCreationInformation obj = new TimeSheetWorkCreationInformation();
		return (TimeSheetWorkCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		TimeSheetWorkCreationInformation timeSheetWorkCreationInformation = target as TimeSheetWorkCreationInformation;
		if (timeSheetWorkCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ActualWork":
						timeSheetWorkCreationInformation.ActualWork = DataConverter.ToString(item, proxyContext);
						break;
					case "Comment":
						timeSheetWorkCreationInformation.Comment = DataConverter.ToString(item, proxyContext);
						break;
					case "End":
						timeSheetWorkCreationInformation.End = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "NonBillableOvertimeWork":
						timeSheetWorkCreationInformation.NonBillableOvertimeWork = DataConverter.ToString(item, proxyContext);
						break;
					case "NonBillableWork":
						timeSheetWorkCreationInformation.NonBillableWork = DataConverter.ToString(item, proxyContext);
						break;
					case "OvertimeWork":
						timeSheetWorkCreationInformation.OvertimeWork = DataConverter.ToString(item, proxyContext);
						break;
					case "PlannedWork":
						timeSheetWorkCreationInformation.PlannedWork = DataConverter.ToString(item, proxyContext);
						break;
					case "Start":
						timeSheetWorkCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					}
				}
			}
		}
		return timeSheetWorkCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		TimeSheetWorkCreationInformation target = new TimeSheetWorkCreationInformation();
		return (TimeSheetWorkCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetWorkCreationInformation timeSheetWorkCreationInformation))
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
			"ActualWork" => timeSheetWorkCreationInformation.ActualWork, 
			"Comment" => timeSheetWorkCreationInformation.Comment, 
			"End" => timeSheetWorkCreationInformation.End, 
			"NonBillableOvertimeWork" => timeSheetWorkCreationInformation.NonBillableOvertimeWork, 
			"NonBillableWork" => timeSheetWorkCreationInformation.NonBillableWork, 
			"OvertimeWork" => timeSheetWorkCreationInformation.OvertimeWork, 
			"PlannedWork" => timeSheetWorkCreationInformation.PlannedWork, 
			"Start" => timeSheetWorkCreationInformation.Start, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetWorkCreationInformation timeSheetWorkCreationInformation))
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
		case "ActualWork":
			timeSheetWorkCreationInformation.ActualWork = propValue.ConvertTo<string>();
			break;
		case "Comment":
			timeSheetWorkCreationInformation.Comment = propValue.ConvertTo<string>();
			break;
		case "End":
			timeSheetWorkCreationInformation.End = propValue.ConvertTo<DateTime>();
			break;
		case "NonBillableOvertimeWork":
			timeSheetWorkCreationInformation.NonBillableOvertimeWork = propValue.ConvertTo<string>();
			break;
		case "NonBillableWork":
			timeSheetWorkCreationInformation.NonBillableWork = propValue.ConvertTo<string>();
			break;
		case "OvertimeWork":
			timeSheetWorkCreationInformation.OvertimeWork = propValue.ConvertTo<string>();
			break;
		case "PlannedWork":
			timeSheetWorkCreationInformation.PlannedWork = propValue.ConvertTo<string>();
			break;
		case "Start":
			timeSheetWorkCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TimeSheetWorkCreationInformation timeSheetWorkCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ActualWork");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.ActualWork, proxyContext);
			writer.WriteName("Comment");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.Comment, proxyContext);
			writer.WriteName("End");
			DataConverter.WriteDateTime(writer, timeSheetWorkCreationInformation.End, proxyContext);
			writer.WriteName("NonBillableOvertimeWork");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.NonBillableOvertimeWork, proxyContext);
			writer.WriteName("NonBillableWork");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.NonBillableWork, proxyContext);
			writer.WriteName("OvertimeWork");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.OvertimeWork, proxyContext);
			writer.WriteName("PlannedWork");
			DataConverter.WriteString(writer, timeSheetWorkCreationInformation.PlannedWork, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, timeSheetWorkCreationInformation.Start, proxyContext);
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
			Name = "ActualWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Comment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "End",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "End",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NonBillableOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NonBillableWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NonBillableWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlannedWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PlannedWork",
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
