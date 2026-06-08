using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ServerStub(typeof(SPAppInstanceErrorDetails), TargetTypeId = "{e1ee83cd-b0a5-4f57-a10c-5bcc11eb1c69}")]
internal class SPAppInstanceErrorDetailsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[7] { "CorrelationId", "ErrorDetail", "ErrorType", "ErrorTypeName", "ExceptionMessage", "Source", "SourceName" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{e1ee83cd-b0a5-4f57-a10c-5bcc11eb1c69}");

	protected override Type TargetType => typeof(SPAppInstanceErrorDetails);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppInstanceErrorDetails";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstanceErrorDetails val = (SPAppInstanceErrorDetails)((target is SPAppInstanceErrorDetails) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CorrelationId":
			CheckBlockedGetProperty("CorrelationId", proxyContext);
			return val.CorrelationId;
		case "ErrorDetail":
			CheckBlockedGetProperty("ErrorDetail", proxyContext);
			return val.ErrorDetail;
		case "ErrorType":
			CheckBlockedGetProperty("ErrorType", proxyContext);
			return val.ErrorType;
		case "ErrorTypeName":
			CheckBlockedGetProperty("ErrorTypeName", proxyContext);
			return val.ErrorTypeName;
		case "ExceptionMessage":
			CheckBlockedGetProperty("ExceptionMessage", proxyContext);
			return val.ExceptionMessage;
		case "Source":
			CheckBlockedGetProperty("Source", proxyContext);
			return val.Source;
		case "SourceName":
			CheckBlockedGetProperty("SourceName", proxyContext);
			return val.SourceName;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstanceErrorDetails val = (SPAppInstanceErrorDetails)((target is SPAppInstanceErrorDetails) ? target : null);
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
		case "CorrelationId":
			CheckBlockedSetProperty("CorrelationId", proxyContext);
			val.CorrelationId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "ErrorType":
			CheckBlockedSetProperty("ErrorType", proxyContext);
			val.ErrorType = DataConverter.ToEnum<SPAppInstanceErrorType>(node, proxyContext);
			break;
		case "Source":
			CheckBlockedSetProperty("Source", proxyContext);
			val.Source = DataConverter.ToEnum<SPAppInstanceErrorSource>(node, proxyContext);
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
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAppInstanceErrorDetails val = (SPAppInstanceErrorDetails)((target is SPAppInstanceErrorDetails) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CorrelationId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CorrelationId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.CorrelationId, proxyContext);
			break;
		case "ErrorDetail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorDetail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ErrorDetail, proxyContext);
			break;
		case "ErrorType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAppInstanceErrorType>(writer, val.ErrorType, proxyContext);
			break;
		case "ErrorTypeName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorTypeName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ErrorTypeName, proxyContext);
			break;
		case "ExceptionMessage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExceptionMessage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ExceptionMessage, proxyContext);
			break;
		case "Source":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Source", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAppInstanceErrorSource>(writer, val.Source, proxyContext);
			break;
		case "SourceName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SourceName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SourceName, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		SPAppInstanceErrorDetails val = (SPAppInstanceErrorDetails)((target is SPAppInstanceErrorDetails) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CorrelationId", proxyContext);
			writer.WriteName("CorrelationId");
			proxyContext.BeginPerformanceMarker("CorrelationId");
			DataConverter.WriteGuid(writer, val.CorrelationId, proxyContext);
			proxyContext.EndPerformanceMarker("CorrelationId");
			CheckBlockedGetProperty("ErrorDetail", proxyContext);
			writer.WriteName("ErrorDetail");
			proxyContext.BeginPerformanceMarker("ErrorDetail");
			DataConverter.WriteString(writer, val.ErrorDetail, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorDetail");
			CheckBlockedGetProperty("ErrorType", proxyContext);
			writer.WriteName("ErrorType");
			proxyContext.BeginPerformanceMarker("ErrorType");
			DataConverter.WriteEnum<SPAppInstanceErrorType>(writer, val.ErrorType, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorType");
			CheckBlockedGetProperty("ErrorTypeName", proxyContext);
			writer.WriteName("ErrorTypeName");
			proxyContext.BeginPerformanceMarker("ErrorTypeName");
			DataConverter.WriteString(writer, val.ErrorTypeName, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorTypeName");
			CheckBlockedGetProperty("ExceptionMessage", proxyContext);
			writer.WriteName("ExceptionMessage");
			proxyContext.BeginPerformanceMarker("ExceptionMessage");
			DataConverter.WriteString(writer, val.ExceptionMessage, proxyContext);
			proxyContext.EndPerformanceMarker("ExceptionMessage");
			CheckBlockedGetProperty("Source", proxyContext);
			writer.WriteName("Source");
			proxyContext.BeginPerformanceMarker("Source");
			DataConverter.WriteEnum<SPAppInstanceErrorSource>(writer, val.Source, proxyContext);
			proxyContext.EndPerformanceMarker("Source");
			CheckBlockedGetProperty("SourceName", proxyContext);
			writer.WriteName("SourceName");
			proxyContext.BeginPerformanceMarker("SourceName");
			DataConverter.WriteString(writer, val.SourceName, proxyContext);
			proxyContext.EndPerformanceMarker("SourceName");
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
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstanceErrorDetails val = (SPAppInstanceErrorDetails)((target is SPAppInstanceErrorDetails) ? target : null);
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
		case "CorrelationId":
			CheckBlockedSetProperty("CorrelationId", proxyContext);
			val.CorrelationId = node.ConvertTo<Guid>();
			break;
		case "ErrorType":
			CheckBlockedSetProperty("ErrorType", proxyContext);
			val.ErrorType = node.ConvertTo<SPAppInstanceErrorType>();
			break;
		case "Source":
			CheckBlockedSetProperty("Source", proxyContext);
			val.Source = node.ConvertTo<SPAppInstanceErrorSource>();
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
			Name = "CorrelationId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "CorrelationId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorDetail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ErrorDetail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppInstanceErrorType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAppInstanceErrorType)0,
			OriginalName = "ErrorType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorTypeName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ErrorTypeName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExceptionMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ExceptionMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Source",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppInstanceErrorSource),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAppInstanceErrorSource)0,
			OriginalName = "Source",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SourceName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SourceName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
