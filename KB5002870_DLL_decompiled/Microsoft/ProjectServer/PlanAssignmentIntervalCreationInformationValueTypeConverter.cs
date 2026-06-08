using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(PlanAssignmentIntervalCreationInformation), TargetTypeId = "{0937cc31-9893-4f00-a3d8-d072304a785a}")]
internal class PlanAssignmentIntervalCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(PlanAssignmentIntervalCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.PlanAssignmentIntervalCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		PlanAssignmentIntervalCreationInformation obj = new PlanAssignmentIntervalCreationInformation();
		return (PlanAssignmentIntervalCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		PlanAssignmentIntervalCreationInformation planAssignmentIntervalCreationInformation = target as PlanAssignmentIntervalCreationInformation;
		if (planAssignmentIntervalCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Duration":
						planAssignmentIntervalCreationInformation.Duration = DataConverter.ToString(item, proxyContext);
						break;
					case "Interval":
						planAssignmentIntervalCreationInformation.Interval = DataConverter.ToDateTime(item, proxyContext);
						break;
					}
				}
			}
		}
		return planAssignmentIntervalCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		PlanAssignmentIntervalCreationInformation target = new PlanAssignmentIntervalCreationInformation();
		return (PlanAssignmentIntervalCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentIntervalCreationInformation planAssignmentIntervalCreationInformation))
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
			"Duration" => planAssignmentIntervalCreationInformation.Duration, 
			"Interval" => planAssignmentIntervalCreationInformation.Interval, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentIntervalCreationInformation planAssignmentIntervalCreationInformation))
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
		case "Duration":
			planAssignmentIntervalCreationInformation.Duration = propValue.ConvertTo<string>();
			break;
		case "Interval":
			planAssignmentIntervalCreationInformation.Interval = propValue.ConvertTo<DateTime>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PlanAssignmentIntervalCreationInformation planAssignmentIntervalCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Duration");
			DataConverter.WriteString(writer, planAssignmentIntervalCreationInformation.Duration, proxyContext);
			writer.WriteName("Interval");
			DataConverter.WriteDateTime(writer, planAssignmentIntervalCreationInformation.Interval, proxyContext);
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
			Name = "Duration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Duration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Interval",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Interval",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
