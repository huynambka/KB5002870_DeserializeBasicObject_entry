using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EngagementCreationInformation), TargetTypeId = "{52253f4e-712f-40c2-a9a3-a4f429affdf0}")]
internal class EngagementCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EngagementCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EngagementCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EngagementCreationInformation obj = new EngagementCreationInformation();
		return (EngagementCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EngagementCreationInformation engagementCreationInformation = target as EngagementCreationInformation;
		if (engagementCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						engagementCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Finish":
						engagementCreationInformation.Finish = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "Id":
						engagementCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "MaxUnits":
						engagementCreationInformation.MaxUnits = DataConverter.ToDouble(item, proxyContext);
						break;
					case "ResourceId":
						engagementCreationInformation.ResourceId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Start":
						engagementCreationInformation.Start = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "TimephasedPeriodData":
						engagementCreationInformation.TimephasedPeriodData = DataConverter.ToCollection<EngagementTimephasedPeriodCreationInformation>(item, proxyContext);
						break;
					case "Work":
						engagementCreationInformation.Work = DataConverter.ToString(item, proxyContext);
						break;
					case "WorkMilliseconds":
						engagementCreationInformation.WorkMilliseconds = DataConverter.ToInt64(item, proxyContext);
						break;
					case "WorkTimeSpan":
						engagementCreationInformation.WorkTimeSpan = DataConverter.ToTimeSpan(item, proxyContext);
						break;
					}
				}
			}
		}
		return engagementCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EngagementCreationInformation target = new EngagementCreationInformation();
		return (EngagementCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EngagementCreationInformation engagementCreationInformation))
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
			"Description" => engagementCreationInformation.Description, 
			"Finish" => engagementCreationInformation.Finish, 
			"Id" => engagementCreationInformation.Id, 
			"MaxUnits" => engagementCreationInformation.MaxUnits, 
			"ResourceId" => engagementCreationInformation.ResourceId, 
			"Start" => engagementCreationInformation.Start, 
			"TimephasedPeriodData" => engagementCreationInformation.TimephasedPeriodData, 
			"Work" => engagementCreationInformation.Work, 
			"WorkMilliseconds" => engagementCreationInformation.WorkMilliseconds, 
			"WorkTimeSpan" => engagementCreationInformation.WorkTimeSpan, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EngagementCreationInformation engagementCreationInformation))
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
		case "Description":
			engagementCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "Finish":
			engagementCreationInformation.Finish = propValue.ConvertTo<DateTime>();
			break;
		case "Id":
			engagementCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "MaxUnits":
			engagementCreationInformation.MaxUnits = propValue.ConvertTo<double>();
			break;
		case "ResourceId":
			engagementCreationInformation.ResourceId = propValue.ConvertTo<Guid>();
			break;
		case "Start":
			engagementCreationInformation.Start = propValue.ConvertTo<DateTime>();
			break;
		case "TimephasedPeriodData":
			engagementCreationInformation.TimephasedPeriodData = propValue.ConvertTo<Collection<EngagementTimephasedPeriodCreationInformation>>();
			break;
		case "Work":
			engagementCreationInformation.Work = propValue.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			engagementCreationInformation.WorkMilliseconds = propValue.ConvertTo<long>();
			break;
		case "WorkTimeSpan":
			engagementCreationInformation.WorkTimeSpan = propValue.ConvertTo<TimeSpan>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EngagementCreationInformation engagementCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, engagementCreationInformation.Description, proxyContext);
			writer.WriteName("Finish");
			DataConverter.WriteDateTime(writer, engagementCreationInformation.Finish, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, engagementCreationInformation.Id, proxyContext);
			writer.WriteName("MaxUnits");
			DataConverter.WriteDouble(writer, engagementCreationInformation.MaxUnits, proxyContext);
			writer.WriteName("ResourceId");
			DataConverter.WriteGuid(writer, engagementCreationInformation.ResourceId, proxyContext);
			writer.WriteName("Start");
			DataConverter.WriteDateTime(writer, engagementCreationInformation.Start, proxyContext);
			writer.WriteName("TimephasedPeriodData");
			DataConverter.WriteAsJsonArray(writer, engagementCreationInformation.TimephasedPeriodData, proxyContext);
			writer.WriteName("Work");
			DataConverter.WriteString(writer, engagementCreationInformation.Work, proxyContext);
			writer.WriteName("WorkMilliseconds");
			DataConverter.WriteInt64(writer, engagementCreationInformation.WorkMilliseconds, proxyContext);
			writer.WriteName("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, engagementCreationInformation.WorkTimeSpan, proxyContext);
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
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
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
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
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
			Name = "ResourceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ResourceId",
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
			Name = "TimephasedPeriodData",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<EngagementTimephasedPeriodCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimephasedPeriodData",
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
