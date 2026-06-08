using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRenderListDataParameters), TargetTypeId = "{ae2d69b3-12fa-4ecb-ba76-bba24d51e83d}")]
internal class SPRenderListDataParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRenderListDataParameters);

	protected override string TargetTypeScriptClientFullName => "SP.RenderListDataParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRenderListDataParameters obj = new SPRenderListDataParameters();
		return (object)(SPRenderListDataParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRenderListDataParameters val = (SPRenderListDataParameters)((target is SPRenderListDataParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AddRequiredFields":
						val.AddRequiredFields = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "AllowMultipleValueFilterForTaxonomyFields":
						val.AllowMultipleValueFilterForTaxonomyFields = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "DatesInUtc":
						val.DatesInUtc = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ExpandGroups":
						val.ExpandGroups = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "FirstGroupOnly":
						val.FirstGroupOnly = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "FolderServerRelativeUrl":
						val.FolderServerRelativeUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "ImageFieldsToTryRewriteToCdnUrls":
						val.ImageFieldsToTryRewriteToCdnUrls = DataConverter.ToString(item, proxyContext);
						break;
					case "OverrideViewXml":
						val.OverrideViewXml = DataConverter.ToString(item, proxyContext);
						break;
					case "Paging":
						val.Paging = DataConverter.ToString(item, proxyContext);
						break;
					case "RenderOptions":
						val.RenderOptions = DataConverter.ToEnum<SPRenderListDataOptions>(item, proxyContext);
						break;
					case "ReplaceGroup":
						val.ReplaceGroup = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ShowStubFiles":
						val.ShowStubFiles = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ViewXml":
						val.ViewXml = DataConverter.ToString(item, proxyContext);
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
		SPRenderListDataParameters target = new SPRenderListDataParameters();
		return (object)(SPRenderListDataParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListDataParameters val = (SPRenderListDataParameters)((target is SPRenderListDataParameters) ? target : null);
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
			"AddRequiredFields" => val.AddRequiredFields, 
			"AllowMultipleValueFilterForTaxonomyFields" => val.AllowMultipleValueFilterForTaxonomyFields, 
			"DatesInUtc" => val.DatesInUtc, 
			"ExpandGroups" => val.ExpandGroups, 
			"FirstGroupOnly" => val.FirstGroupOnly, 
			"FolderServerRelativeUrl" => val.FolderServerRelativeUrl, 
			"ImageFieldsToTryRewriteToCdnUrls" => val.ImageFieldsToTryRewriteToCdnUrls, 
			"OverrideViewXml" => val.OverrideViewXml, 
			"Paging" => val.Paging, 
			"RenderOptions" => val.RenderOptions, 
			"ReplaceGroup" => val.ReplaceGroup, 
			"ShowStubFiles" => val.ShowStubFiles, 
			"ViewXml" => val.ViewXml, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListDataParameters val = (SPRenderListDataParameters)((target is SPRenderListDataParameters) ? target : null);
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
		case "AddRequiredFields":
			val.AddRequiredFields = propValue.ConvertTo<bool>();
			break;
		case "AllowMultipleValueFilterForTaxonomyFields":
			val.AllowMultipleValueFilterForTaxonomyFields = propValue.ConvertTo<bool>();
			break;
		case "DatesInUtc":
			val.DatesInUtc = propValue.ConvertTo<bool>();
			break;
		case "ExpandGroups":
			val.ExpandGroups = propValue.ConvertTo<bool>();
			break;
		case "FirstGroupOnly":
			val.FirstGroupOnly = propValue.ConvertTo<bool>();
			break;
		case "FolderServerRelativeUrl":
			val.FolderServerRelativeUrl = propValue.ConvertTo<string>();
			break;
		case "ImageFieldsToTryRewriteToCdnUrls":
			val.ImageFieldsToTryRewriteToCdnUrls = propValue.ConvertTo<string>();
			break;
		case "OverrideViewXml":
			val.OverrideViewXml = propValue.ConvertTo<string>();
			break;
		case "Paging":
			val.Paging = propValue.ConvertTo<string>();
			break;
		case "RenderOptions":
			val.RenderOptions = propValue.ConvertTo<SPRenderListDataOptions>();
			break;
		case "ReplaceGroup":
			val.ReplaceGroup = propValue.ConvertTo<bool>();
			break;
		case "ShowStubFiles":
			val.ShowStubFiles = propValue.ConvertTo<bool>();
			break;
		case "ViewXml":
			val.ViewXml = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		SPRenderListDataParameters val = (SPRenderListDataParameters)((target is SPRenderListDataParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AddRequiredFields");
			DataConverter.WriteBoolean(writer, val.AddRequiredFields, proxyContext);
			writer.WriteName("AllowMultipleValueFilterForTaxonomyFields");
			DataConverter.WriteBoolean(writer, val.AllowMultipleValueFilterForTaxonomyFields, proxyContext);
			writer.WriteName("DatesInUtc");
			DataConverter.WriteBoolean(writer, val.DatesInUtc, proxyContext);
			writer.WriteName("ExpandGroups");
			DataConverter.WriteBoolean(writer, val.ExpandGroups, proxyContext);
			writer.WriteName("FirstGroupOnly");
			DataConverter.WriteBoolean(writer, val.FirstGroupOnly, proxyContext);
			writer.WriteName("FolderServerRelativeUrl");
			DataConverter.WriteString(writer, val.FolderServerRelativeUrl, proxyContext);
			writer.WriteName("ImageFieldsToTryRewriteToCdnUrls");
			DataConverter.WriteString(writer, val.ImageFieldsToTryRewriteToCdnUrls, proxyContext);
			writer.WriteName("OverrideViewXml");
			DataConverter.WriteString(writer, val.OverrideViewXml, proxyContext);
			writer.WriteName("Paging");
			DataConverter.WriteString(writer, val.Paging, proxyContext);
			writer.WriteName("RenderOptions");
			DataConverter.WriteEnum<SPRenderListDataOptions>(writer, val.RenderOptions, proxyContext);
			writer.WriteName("ReplaceGroup");
			DataConverter.WriteBoolean(writer, val.ReplaceGroup, proxyContext);
			writer.WriteName("ShowStubFiles");
			DataConverter.WriteBoolean(writer, val.ShowStubFiles, proxyContext);
			writer.WriteName("ViewXml");
			DataConverter.WriteString(writer, val.ViewXml, proxyContext);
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
			Name = "AddRequiredFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AddRequiredFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowMultipleValueFilterForTaxonomyFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMultipleValueFilterForTaxonomyFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DatesInUtc",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DatesInUtc",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExpandGroups",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExpandGroups",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FirstGroupOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "FirstGroupOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FolderServerRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FolderServerRelativeUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageFieldsToTryRewriteToCdnUrls",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageFieldsToTryRewriteToCdnUrls",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OverrideViewXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OverrideViewXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Paging",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Paging",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RenderOptions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRenderListDataOptions),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRenderListDataOptions)0,
			OriginalName = "RenderOptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReplaceGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReplaceGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowStubFiles",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowStubFiles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
