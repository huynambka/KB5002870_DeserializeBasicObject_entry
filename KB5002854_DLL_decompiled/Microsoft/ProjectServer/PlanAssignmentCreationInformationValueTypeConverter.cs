using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(PlanAssignmentCreationInformation), TargetTypeId = "{defe6814-d00e-4ebf-b8ba-61b42701fba4}")]
internal class PlanAssignmentCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(PlanAssignmentCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.PlanAssignmentCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		PlanAssignmentCreationInformation obj = new PlanAssignmentCreationInformation();
		return (PlanAssignmentCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		PlanAssignmentCreationInformation planAssignmentCreationInformation = target as PlanAssignmentCreationInformation;
		if (planAssignmentCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "BookingType":
						planAssignmentCreationInformation.BookingType = DataConverter.ToEnum<BookingType>(item, proxyContext);
						break;
					case "Id":
						planAssignmentCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Intervals":
						planAssignmentCreationInformation.Intervals = DataConverter.ToReadOnlyCollection<PlanAssignmentIntervalCreationInformation>(item, proxyContext);
						break;
					case "ResourceId":
						planAssignmentCreationInformation.ResourceId = DataConverter.ToGuid(item, proxyContext);
						break;
					}
				}
			}
		}
		return planAssignmentCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		PlanAssignmentCreationInformation target = new PlanAssignmentCreationInformation();
		return (PlanAssignmentCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentCreationInformation planAssignmentCreationInformation))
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
			"BookingType" => planAssignmentCreationInformation.BookingType, 
			"Id" => planAssignmentCreationInformation.Id, 
			"Intervals" => planAssignmentCreationInformation.Intervals, 
			"ResourceId" => planAssignmentCreationInformation.ResourceId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentCreationInformation planAssignmentCreationInformation))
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
		case "BookingType":
			planAssignmentCreationInformation.BookingType = propValue.ConvertTo<BookingType>();
			break;
		case "Id":
			planAssignmentCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Intervals":
			planAssignmentCreationInformation.Intervals = propValue.ConvertTo<ReadOnlyCollection<PlanAssignmentIntervalCreationInformation>>();
			break;
		case "ResourceId":
			planAssignmentCreationInformation.ResourceId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PlanAssignmentCreationInformation planAssignmentCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("BookingType");
			DataConverter.WriteEnum(writer, planAssignmentCreationInformation.BookingType, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, planAssignmentCreationInformation.Id, proxyContext);
			writer.WriteName("Intervals");
			DataConverter.WriteAsJsonArray(writer, planAssignmentCreationInformation.Intervals, proxyContext);
			writer.WriteName("ResourceId");
			DataConverter.WriteGuid(writer, planAssignmentCreationInformation.ResourceId, proxyContext);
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
			Name = "BookingType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(BookingType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = BookingType.NotSpecified,
			OriginalName = "BookingType",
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
			Name = "Intervals",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<PlanAssignmentIntervalCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Intervals",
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
	}
}
