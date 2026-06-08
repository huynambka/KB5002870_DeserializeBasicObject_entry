using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldRatingScale), TargetTypeId = "{66d84fdd-bdb2-4e21-bed0-67f3eab33de4}")]
internal class SPFieldRatingScaleServerStub : SPFieldMultiChoiceServerStub
{
	private static string[] s_valueProperties = new string[7] { "GridEndNumber", "GridNAOptionText", "GridStartNumber", "GridTextRangeAverage", "GridTextRangeHigh", "GridTextRangeLow", "RangeCount" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{66d84fdd-bdb2-4e21-bed0-67f3eab33de4}");

	protected override Type TargetType => typeof(SPFieldRatingScale);

	protected override Type TargetBaseType => typeof(SPFieldMultiChoice);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldRatingScale";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		SPFieldRatingScale val = (SPFieldRatingScale)((target is SPFieldRatingScale) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "GridEndNumber":
			CheckBlockedGetProperty("GridEndNumber", proxyContext);
			return val.GridEndNumber;
		case "GridNAOptionText":
			CheckBlockedGetProperty("GridNAOptionText", proxyContext);
			return val.GridNAOptionText;
		case "GridStartNumber":
			CheckBlockedGetProperty("GridStartNumber", proxyContext);
			return val.GridStartNumber;
		case "GridTextRangeAverage":
			CheckBlockedGetProperty("GridTextRangeAverage", proxyContext);
			return val.GridTextRangeAverage;
		case "GridTextRangeHigh":
			CheckBlockedGetProperty("GridTextRangeHigh", proxyContext);
			return val.GridTextRangeHigh;
		case "GridTextRangeLow":
			CheckBlockedGetProperty("GridTextRangeLow", proxyContext);
			return val.GridTextRangeLow;
		case "RangeCount":
			CheckBlockedGetProperty("RangeCount", proxyContext);
			return val.RangeCount;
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
		SPFieldRatingScale val = (SPFieldRatingScale)((target is SPFieldRatingScale) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "GridEndNumber":
			CheckBlockedSetProperty("GridEndNumber", proxyContext);
			val.GridEndNumber = DataConverter.ToInt32(node, proxyContext);
			break;
		case "GridNAOptionText":
			CheckBlockedSetProperty("GridNAOptionText", proxyContext);
			val.GridNAOptionText = DataConverter.ToString(node, proxyContext);
			break;
		case "GridStartNumber":
			CheckBlockedSetProperty("GridStartNumber", proxyContext);
			val.GridStartNumber = DataConverter.ToInt32(node, proxyContext);
			break;
		case "GridTextRangeAverage":
			CheckBlockedSetProperty("GridTextRangeAverage", proxyContext);
			val.GridTextRangeAverage = DataConverter.ToString(node, proxyContext);
			break;
		case "GridTextRangeHigh":
			CheckBlockedSetProperty("GridTextRangeHigh", proxyContext);
			val.GridTextRangeHigh = DataConverter.ToString(node, proxyContext);
			break;
		case "GridTextRangeLow":
			CheckBlockedSetProperty("GridTextRangeLow", proxyContext);
			val.GridTextRangeLow = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
		SPFieldRatingScale val = (SPFieldRatingScale)((target is SPFieldRatingScale) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "GridEndNumber":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridEndNumber", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.GridEndNumber, proxyContext);
			break;
		case "GridNAOptionText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridNAOptionText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GridNAOptionText, proxyContext);
			break;
		case "GridStartNumber":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridStartNumber", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.GridStartNumber, proxyContext);
			break;
		case "GridTextRangeAverage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridTextRangeAverage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GridTextRangeAverage, proxyContext);
			break;
		case "GridTextRangeHigh":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridTextRangeHigh", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GridTextRangeHigh, proxyContext);
			break;
		case "GridTextRangeLow":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GridTextRangeLow", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GridTextRangeLow, proxyContext);
			break;
		case "RangeCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RangeCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.RangeCount, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldRatingScale val = (SPFieldRatingScale)((target is SPFieldRatingScale) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("GridEndNumber", proxyContext);
			writer.WriteName("GridEndNumber");
			proxyContext.BeginPerformanceMarker("GridEndNumber");
			DataConverter.WriteInt32(writer, val.GridEndNumber, proxyContext);
			proxyContext.EndPerformanceMarker("GridEndNumber");
			CheckBlockedGetProperty("GridNAOptionText", proxyContext);
			writer.WriteName("GridNAOptionText");
			proxyContext.BeginPerformanceMarker("GridNAOptionText");
			DataConverter.WriteString(writer, val.GridNAOptionText, proxyContext);
			proxyContext.EndPerformanceMarker("GridNAOptionText");
			CheckBlockedGetProperty("GridStartNumber", proxyContext);
			writer.WriteName("GridStartNumber");
			proxyContext.BeginPerformanceMarker("GridStartNumber");
			DataConverter.WriteInt32(writer, val.GridStartNumber, proxyContext);
			proxyContext.EndPerformanceMarker("GridStartNumber");
			CheckBlockedGetProperty("GridTextRangeAverage", proxyContext);
			writer.WriteName("GridTextRangeAverage");
			proxyContext.BeginPerformanceMarker("GridTextRangeAverage");
			DataConverter.WriteString(writer, val.GridTextRangeAverage, proxyContext);
			proxyContext.EndPerformanceMarker("GridTextRangeAverage");
			CheckBlockedGetProperty("GridTextRangeHigh", proxyContext);
			writer.WriteName("GridTextRangeHigh");
			proxyContext.BeginPerformanceMarker("GridTextRangeHigh");
			DataConverter.WriteString(writer, val.GridTextRangeHigh, proxyContext);
			proxyContext.EndPerformanceMarker("GridTextRangeHigh");
			CheckBlockedGetProperty("GridTextRangeLow", proxyContext);
			writer.WriteName("GridTextRangeLow");
			proxyContext.BeginPerformanceMarker("GridTextRangeLow");
			DataConverter.WriteString(writer, val.GridTextRangeLow, proxyContext);
			proxyContext.EndPerformanceMarker("GridTextRangeLow");
			CheckBlockedGetProperty("RangeCount", proxyContext);
			writer.WriteName("RangeCount");
			proxyContext.BeginPerformanceMarker("RangeCount");
			DataConverter.WriteInt32(writer, val.RangeCount, proxyContext);
			proxyContext.EndPerformanceMarker("RangeCount");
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

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldRatingScale val = (SPFieldRatingScale)((target is SPFieldRatingScale) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "GridEndNumber":
			CheckBlockedSetProperty("GridEndNumber", proxyContext);
			val.GridEndNumber = node.ConvertTo<int>();
			break;
		case "GridNAOptionText":
			CheckBlockedSetProperty("GridNAOptionText", proxyContext);
			val.GridNAOptionText = node.ConvertTo<string>();
			break;
		case "GridStartNumber":
			CheckBlockedSetProperty("GridStartNumber", proxyContext);
			val.GridStartNumber = node.ConvertTo<int>();
			break;
		case "GridTextRangeAverage":
			CheckBlockedSetProperty("GridTextRangeAverage", proxyContext);
			val.GridTextRangeAverage = node.ConvertTo<string>();
			break;
		case "GridTextRangeHigh":
			CheckBlockedSetProperty("GridTextRangeHigh", proxyContext);
			val.GridTextRangeHigh = node.ConvertTo<string>();
			break;
		case "GridTextRangeLow":
			CheckBlockedSetProperty("GridTextRangeLow", proxyContext);
			val.GridTextRangeLow = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			Name = "GridEndNumber",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "GridEndNumber",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GridNAOptionText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GridNAOptionText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GridStartNumber",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "GridStartNumber",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GridTextRangeAverage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GridTextRangeAverage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GridTextRangeHigh",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GridTextRangeHigh",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GridTextRangeLow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GridTextRangeLow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RangeCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RangeCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
