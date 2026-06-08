using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPVisualization), TargetTypeId = "{e19fe976-fcf7-4e2b-a738-ae521f941767}")]
internal class SPVisualizationValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPVisualization);

	protected override string TargetTypeScriptClientFullName => "SP.Visualization";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPVisualization obj = new SPVisualization();
		return (object)(SPVisualization)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPVisualization val = (SPVisualization)((target is SPVisualization) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "DefaultScreen":
						val.DefaultScreen = DataConverter.GetObject<SPVisualizationStyleSet>(item, proxyContext);
						break;
					case "DetailView":
						val.DetailView = DataConverter.GetObject<SPVisualizationStyleSet>(item, proxyContext);
						break;
					case "MediumScreen":
						val.MediumScreen = DataConverter.GetObject<SPVisualizationStyleSet>(item, proxyContext);
						break;
					case "SmallScreen":
						val.SmallScreen = DataConverter.GetObject<SPVisualizationStyleSet>(item, proxyContext);
						break;
					case "VisualizationAppInfo":
						val.VisualizationAppInfo = DataConverter.GetObject<SPVisualizationAppInfo>(item, proxyContext);
						break;
					case "VisualizationType":
						val.VisualizationType = DataConverter.ToEnum<SPVisualizationType>(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPVisualization target = new SPVisualization();
		return (object)(SPVisualization)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPVisualization val = (SPVisualization)((target is SPVisualization) ? target : null);
		if (val == null)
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
			"DefaultScreen" => val.DefaultScreen, 
			"DetailView" => val.DetailView, 
			"MediumScreen" => val.MediumScreen, 
			"SmallScreen" => val.SmallScreen, 
			"VisualizationAppInfo" => val.VisualizationAppInfo, 
			"VisualizationType" => val.VisualizationType, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPVisualization val = (SPVisualization)((target is SPVisualization) ? target : null);
		if (val == null)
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
		case "DefaultScreen":
			val.DefaultScreen = propValue.ConvertTo<SPVisualizationStyleSet>();
			break;
		case "DetailView":
			val.DetailView = propValue.ConvertTo<SPVisualizationStyleSet>();
			break;
		case "MediumScreen":
			val.MediumScreen = propValue.ConvertTo<SPVisualizationStyleSet>();
			break;
		case "SmallScreen":
			val.SmallScreen = propValue.ConvertTo<SPVisualizationStyleSet>();
			break;
		case "VisualizationAppInfo":
			val.VisualizationAppInfo = propValue.ConvertTo<SPVisualizationAppInfo>();
			break;
		case "VisualizationType":
			val.VisualizationType = propValue.ConvertTo<SPVisualizationType>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SPVisualization val = (SPVisualization)((target is SPVisualization) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("DefaultScreen");
			DataConverter.WriteAsJson<SPVisualizationStyleSet>(writer, val.DefaultScreen, proxyContext);
			writer.WriteName("DetailView");
			DataConverter.WriteAsJson<SPVisualizationStyleSet>(writer, val.DetailView, proxyContext);
			writer.WriteName("MediumScreen");
			DataConverter.WriteAsJson<SPVisualizationStyleSet>(writer, val.MediumScreen, proxyContext);
			writer.WriteName("SmallScreen");
			DataConverter.WriteAsJson<SPVisualizationStyleSet>(writer, val.SmallScreen, proxyContext);
			writer.WriteName("VisualizationAppInfo");
			DataConverter.WriteAsJson<SPVisualizationAppInfo>(writer, val.VisualizationAppInfo, proxyContext);
			writer.WriteName("VisualizationType");
			DataConverter.WriteEnum<SPVisualizationType>(writer, val.VisualizationType, proxyContext);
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
			Name = "DefaultScreen",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationStyleSet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultScreen",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DetailView",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationStyleSet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DetailView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MediumScreen",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationStyleSet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MediumScreen",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SmallScreen",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationStyleSet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SmallScreen",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VisualizationAppInfo",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationAppInfo),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VisualizationAppInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VisualizationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualizationType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPVisualizationType)0,
			OriginalName = "VisualizationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
