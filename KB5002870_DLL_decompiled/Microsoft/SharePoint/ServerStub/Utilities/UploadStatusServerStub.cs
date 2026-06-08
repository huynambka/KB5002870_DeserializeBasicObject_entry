using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(UploadStatus), TargetTypeId = "{b67bb458-2b47-4e3c-8a50-f7ae33a1d7d3}")]
internal class UploadStatusServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "ExpectedContentRange", "ExpirationDateTime", "UploadId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{b67bb458-2b47-4e3c-8a50-f7ae33a1d7d3}");

	protected override Type TargetType => typeof(UploadStatus);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.UploadStatus";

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
		UploadStatus val = (UploadStatus)((target is UploadStatus) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ExpectedContentRange":
			CheckBlockedGetProperty("ExpectedContentRange", proxyContext);
			return val.ExpectedContentRange;
		case "ExpirationDateTime":
			CheckBlockedGetProperty("ExpirationDateTime", proxyContext);
			return val.ExpirationDateTime;
		case "UploadId":
			CheckBlockedGetProperty("UploadId", proxyContext);
			return val.SessionId;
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
		UploadStatus val = (UploadStatus)((target is UploadStatus) ? target : null);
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
		case "ExpirationDateTime":
			CheckBlockedSetProperty("ExpirationDateTime", proxyContext);
			val.ExpirationDateTime = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "UploadId":
			CheckBlockedSetProperty("UploadId", proxyContext);
			val.SessionId = DataConverter.ToGuid(node, proxyContext);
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
		UploadStatus val = (UploadStatus)((target is UploadStatus) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ExpectedContentRange":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExpectedContentRange", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ExpectedContentRange, proxyContext);
			break;
		case "ExpirationDateTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExpirationDateTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.ExpirationDateTime, proxyContext);
			break;
		case "UploadId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UploadId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SessionId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		UploadStatus val = (UploadStatus)((target is UploadStatus) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ExpectedContentRange", proxyContext);
			writer.WriteName("ExpectedContentRange");
			proxyContext.BeginPerformanceMarker("ExpectedContentRange");
			DataConverter.WriteString(writer, val.ExpectedContentRange, proxyContext);
			proxyContext.EndPerformanceMarker("ExpectedContentRange");
			CheckBlockedGetProperty("ExpirationDateTime", proxyContext);
			writer.WriteName("ExpirationDateTime");
			proxyContext.BeginPerformanceMarker("ExpirationDateTime");
			DataConverter.WriteDateTime(writer, val.ExpirationDateTime, proxyContext);
			proxyContext.EndPerformanceMarker("ExpirationDateTime");
			CheckBlockedGetProperty("UploadId", proxyContext);
			writer.WriteName("UploadId");
			proxyContext.BeginPerformanceMarker("UploadId");
			DataConverter.WriteGuid(writer, val.SessionId, proxyContext);
			proxyContext.EndPerformanceMarker("UploadId");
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
		UploadStatus val = (UploadStatus)((target is UploadStatus) ? target : null);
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
		case "ExpirationDateTime":
			CheckBlockedSetProperty("ExpirationDateTime", proxyContext);
			val.ExpirationDateTime = node.ConvertTo<DateTime>();
			break;
		case "UploadId":
			CheckBlockedSetProperty("UploadId", proxyContext);
			val.SessionId = node.ConvertTo<Guid>();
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
			Name = "ExpectedContentRange",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ExpectedContentRange",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExpirationDateTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ExpirationDateTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UploadId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SessionId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
