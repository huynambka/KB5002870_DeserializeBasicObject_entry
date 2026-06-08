using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldMultiLineText), TargetTypeId = "{9ae17ecc-11a6-4433-8b51-7ecb865ffe05}")]
internal class SPFieldMultiLineTextServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[7] { "AllowHyperlink", "AppendOnly", "NumberOfLines", "RestrictedMode", "RichText", "UnlimitedLengthInDocumentLibrary", "WikiLinking" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{9ae17ecc-11a6-4433-8b51-7ecb865ffe05}");

	protected override Type TargetType => typeof(SPFieldMultiLineText);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldMultiLineText";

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
		SPFieldMultiLineText val = (SPFieldMultiLineText)((target is SPFieldMultiLineText) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowHyperlink":
			CheckBlockedGetProperty("AllowHyperlink", proxyContext);
			return val.AllowHyperlink;
		case "AppendOnly":
			CheckBlockedGetProperty("AppendOnly", proxyContext);
			return val.AppendOnly;
		case "NumberOfLines":
			CheckBlockedGetProperty("NumberOfLines", proxyContext);
			return val.NumberOfLines;
		case "RestrictedMode":
			CheckBlockedGetProperty("RestrictedMode", proxyContext);
			return val.RestrictedMode;
		case "RichText":
			CheckBlockedGetProperty("RichText", proxyContext);
			return val.RichText;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			return val.UnlimitedLengthInDocumentLibrary;
		case "WikiLinking":
			CheckBlockedGetProperty("WikiLinking", proxyContext);
			return val.WikiLinking;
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
		SPFieldMultiLineText val = (SPFieldMultiLineText)((target is SPFieldMultiLineText) ? target : null);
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
		case "AllowHyperlink":
			CheckBlockedSetProperty("AllowHyperlink", proxyContext);
			val.AllowHyperlink = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AppendOnly":
			CheckBlockedSetProperty("AppendOnly", proxyContext);
			val.AppendOnly = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "NumberOfLines":
			CheckBlockedSetProperty("NumberOfLines", proxyContext);
			val.NumberOfLines = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RestrictedMode":
			CheckBlockedSetProperty("RestrictedMode", proxyContext);
			val.RestrictedMode = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "RichText":
			CheckBlockedSetProperty("RichText", proxyContext);
			val.RichText = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedSetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			val.UnlimitedLengthInDocumentLibrary = DataConverter.ToBoolean(node, proxyContext);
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
		SPFieldMultiLineText val = (SPFieldMultiLineText)((target is SPFieldMultiLineText) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowHyperlink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowHyperlink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowHyperlink, proxyContext);
			break;
		case "AppendOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppendOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AppendOnly, proxyContext);
			break;
		case "NumberOfLines":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NumberOfLines", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.NumberOfLines, proxyContext);
			break;
		case "RestrictedMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RestrictedMode", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.RestrictedMode, proxyContext);
			break;
		case "RichText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RichText", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.RichText, proxyContext);
			break;
		case "UnlimitedLengthInDocumentLibrary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.UnlimitedLengthInDocumentLibrary, proxyContext);
			break;
		case "WikiLinking":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WikiLinking", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.WikiLinking, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldMultiLineText val = (SPFieldMultiLineText)((target is SPFieldMultiLineText) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowHyperlink", proxyContext);
			writer.WriteName("AllowHyperlink");
			proxyContext.BeginPerformanceMarker("AllowHyperlink");
			DataConverter.WriteBoolean(writer, val.AllowHyperlink, proxyContext);
			proxyContext.EndPerformanceMarker("AllowHyperlink");
			CheckBlockedGetProperty("AppendOnly", proxyContext);
			writer.WriteName("AppendOnly");
			proxyContext.BeginPerformanceMarker("AppendOnly");
			DataConverter.WriteBoolean(writer, val.AppendOnly, proxyContext);
			proxyContext.EndPerformanceMarker("AppendOnly");
			CheckBlockedGetProperty("NumberOfLines", proxyContext);
			writer.WriteName("NumberOfLines");
			proxyContext.BeginPerformanceMarker("NumberOfLines");
			DataConverter.WriteInt32(writer, val.NumberOfLines, proxyContext);
			proxyContext.EndPerformanceMarker("NumberOfLines");
			CheckBlockedGetProperty("RestrictedMode", proxyContext);
			writer.WriteName("RestrictedMode");
			proxyContext.BeginPerformanceMarker("RestrictedMode");
			DataConverter.WriteBoolean(writer, val.RestrictedMode, proxyContext);
			proxyContext.EndPerformanceMarker("RestrictedMode");
			CheckBlockedGetProperty("RichText", proxyContext);
			writer.WriteName("RichText");
			proxyContext.BeginPerformanceMarker("RichText");
			DataConverter.WriteBoolean(writer, val.RichText, proxyContext);
			proxyContext.EndPerformanceMarker("RichText");
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			writer.WriteName("UnlimitedLengthInDocumentLibrary");
			proxyContext.BeginPerformanceMarker("UnlimitedLengthInDocumentLibrary");
			DataConverter.WriteBoolean(writer, val.UnlimitedLengthInDocumentLibrary, proxyContext);
			proxyContext.EndPerformanceMarker("UnlimitedLengthInDocumentLibrary");
			CheckBlockedGetProperty("WikiLinking", proxyContext);
			writer.WriteName("WikiLinking");
			proxyContext.BeginPerformanceMarker("WikiLinking");
			DataConverter.WriteBoolean(writer, val.WikiLinking, proxyContext);
			proxyContext.EndPerformanceMarker("WikiLinking");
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
		SPFieldMultiLineText val = (SPFieldMultiLineText)((target is SPFieldMultiLineText) ? target : null);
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
		case "AllowHyperlink":
			CheckBlockedSetProperty("AllowHyperlink", proxyContext);
			val.AllowHyperlink = node.ConvertTo<bool>();
			break;
		case "AppendOnly":
			CheckBlockedSetProperty("AppendOnly", proxyContext);
			val.AppendOnly = node.ConvertTo<bool>();
			break;
		case "NumberOfLines":
			CheckBlockedSetProperty("NumberOfLines", proxyContext);
			val.NumberOfLines = node.ConvertTo<int>();
			break;
		case "RestrictedMode":
			CheckBlockedSetProperty("RestrictedMode", proxyContext);
			val.RestrictedMode = node.ConvertTo<bool>();
			break;
		case "RichText":
			CheckBlockedSetProperty("RichText", proxyContext);
			val.RichText = node.ConvertTo<bool>();
			break;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedSetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			val.UnlimitedLengthInDocumentLibrary = node.ConvertTo<bool>();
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
			Name = "AllowHyperlink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowHyperlink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppendOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AppendOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NumberOfLines",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "NumberOfLines",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RestrictedMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RestrictedMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RichText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RichText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UnlimitedLengthInDocumentLibrary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UnlimitedLengthInDocumentLibrary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WikiLinking",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "WikiLinking",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
