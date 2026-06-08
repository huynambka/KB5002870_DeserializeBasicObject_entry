using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(CostRateCreationInformation), TargetTypeId = "{bc115e20-54ef-46e2-aabc-c67615dc9c93}")]
internal class CostRateCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CostRateCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.CostRateCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		CostRateCreationInformation obj = new CostRateCreationInformation();
		return (CostRateCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CostRateCreationInformation costRateCreationInformation = target as CostRateCreationInformation;
		if (costRateCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CostPerUse":
						costRateCreationInformation.CostPerUse = DataConverter.ToDouble(item, proxyContext);
						break;
					case "EffectiveDate":
						costRateCreationInformation.EffectiveDate = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "OvertimeRate":
						costRateCreationInformation.OvertimeRate = DataConverter.ToDouble(item, proxyContext);
						break;
					case "StandardRate":
						costRateCreationInformation.StandardRate = DataConverter.ToDouble(item, proxyContext);
						break;
					}
				}
			}
		}
		return costRateCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		CostRateCreationInformation target = new CostRateCreationInformation();
		return (CostRateCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CostRateCreationInformation costRateCreationInformation))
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
			"CostPerUse" => costRateCreationInformation.CostPerUse, 
			"EffectiveDate" => costRateCreationInformation.EffectiveDate, 
			"OvertimeRate" => costRateCreationInformation.OvertimeRate, 
			"StandardRate" => costRateCreationInformation.StandardRate, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CostRateCreationInformation costRateCreationInformation))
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
		case "CostPerUse":
			costRateCreationInformation.CostPerUse = propValue.ConvertTo<double>();
			break;
		case "EffectiveDate":
			costRateCreationInformation.EffectiveDate = propValue.ConvertTo<DateTime>();
			break;
		case "OvertimeRate":
			costRateCreationInformation.OvertimeRate = propValue.ConvertTo<double>();
			break;
		case "StandardRate":
			costRateCreationInformation.StandardRate = propValue.ConvertTo<double>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is CostRateCreationInformation costRateCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CostPerUse");
			DataConverter.WriteDouble(writer, costRateCreationInformation.CostPerUse, proxyContext);
			writer.WriteName("EffectiveDate");
			DataConverter.WriteDateTime(writer, costRateCreationInformation.EffectiveDate, proxyContext);
			writer.WriteName("OvertimeRate");
			DataConverter.WriteDouble(writer, costRateCreationInformation.OvertimeRate, proxyContext);
			writer.WriteName("StandardRate");
			DataConverter.WriteDouble(writer, costRateCreationInformation.StandardRate, proxyContext);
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
			Name = "CostPerUse",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostPerUse",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "EffectiveDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "OvertimeRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StandardRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "StandardRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
