using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EngagementTimephasedPeriodCreationInformation), TargetTypeId = "{af0665d0-6c93-4a50-bbaa-0e970a188754}")]
internal class EngagementTimephasedPeriodCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EngagementTimephasedPeriodCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EngagementTimephasedPeriodCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EngagementTimephasedPeriodCreationInformation obj = new EngagementTimephasedPeriodCreationInformation();
		return (EngagementTimephasedPeriodCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EngagementTimephasedPeriodCreationInformation engagementTimephasedPeriodCreationInformation = target as EngagementTimephasedPeriodCreationInformation;
		if (engagementTimephasedPeriodCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "End":
						engagementTimephasedPeriodCreationInformation.End = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "MaxUnits":
						engagementTimephasedPeriodCreationInformation.MaxUnits = DataConverter.ToDouble(item, proxyContext);
						break;
					case "Start":
						engagementTimephasedPeriodCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Work":
						engagementTimephasedPeriodCreationInformation.Work = DataConverter.ToString(item, proxyContext);
						break;
					case "WorkMilliseconds":
						engagementTimephasedPeriodCreationInformation.WorkMilliseconds = DataConverter.ToInt64(item, proxyContext);
						break;
					case "WorkTimeSpan":
						engagementTimephasedPeriodCreationInformation.WorkTimeSpan = DataConverter.ToTimeSpan(item, proxyContext);
						break;
					}
				}
			}
		}
		return engagementTimephasedPeriodCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EngagementTimephasedPeriodCreationInformation target = new EngagementTimephasedPeriodCreationInformation();
		return (EngagementTimephasedPeriodCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EngagementTimephasedPeriodCreationInformation engagementTimephasedPeriodCreationInformation))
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
			"End" => engagementTimephasedPeriodCreationInformation.End, 
			"MaxUnits" => engagementTimephasedPeriodCreationInformation.MaxUnits, 
			"Start" => engagementTimephasedPeriodCreationInformation.Start, 
			"Work" => engagementTimephasedPeriodCreationInformation.Work, 
			"WorkMilliseconds" => engagementTimephasedPeriodCreationInformation.WorkMilliseconds, 
			"WorkTimeSpan" => engagementTimephasedPeriodCreationInformation.WorkTimeSpan, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EngagementTimephasedPeriodCreationInformation engagementTimephasedPeriodCreationInformation))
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
		case "End":
			engagementTimephasedPeriodCreationInformation.End = propValue.ConvertTo<DateTime>();
			break;
		case "MaxUnits":
			engagementTimephasedPeriodCreationInformation.MaxUnits = propValue.ConvertTo<double>();
			break;
		case "Start":
			engagementTimephasedPeriodCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "Work":
			engagementTimephasedPeriodCreationInformation.Work = propValue.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			engagementTimephasedPeriodCreationInformation.WorkMilliseconds = propValue.ConvertTo<long>();
			break;
		case "WorkTimeSpan":
			engagementTimephasedPeriodCreationInformation.WorkTimeSpan = propValue.ConvertTo<TimeSpan>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EngagementTimephasedPeriodCreationInformation engagementTimephasedPeriodCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("End");
			DataConverter.WriteDateTime(writer, engagementTimephasedPeriodCreationInformation.End, proxyContext);
			writer.WriteName("MaxUnits");
			DataConverter.WriteDouble(writer, engagementTimephasedPeriodCreationInformation.MaxUnits, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, engagementTimephasedPeriodCreationInformation.Start, proxyContext);
			writer.WriteName("Work");
			DataConverter.WriteString(writer, engagementTimephasedPeriodCreationInformation.Work, proxyContext);
			writer.WriteName("WorkMilliseconds");
			DataConverter.WriteInt64(writer, engagementTimephasedPeriodCreationInformation.WorkMilliseconds, proxyContext);
			writer.WriteName("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, engagementTimephasedPeriodCreationInformation.WorkTimeSpan, proxyContext);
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
			Name = "MaxUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "MaxUnits",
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
		yield return new PropertyInformation
		{
			Name = "Work",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Work",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "WorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "WorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
