using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace System.Web.UI.WebControls.WebParts;

[ServerStub(typeof(WebPart), TargetTypeId = "{612a6bd9-6c99-43c9-813a-8d7e19702118}")]
internal class WebPartServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[7] { "ExportMode", "Hidden", "IsClosed", "Subtitle", "Title", "TitleUrl", "ZoneIndex" };

	private static string[] s_refProperties = new string[1] { "Properties" };

	private static Guid s_targetTypeId = new Guid("{612a6bd9-6c99-43c9-813a-8d7e19702118}");

	protected override Type TargetType => typeof(WebPart);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.WebParts.WebPart";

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
		if (!(target is WebPart webPart))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ExportMode":
			CheckBlockedGetProperty("ExportMode", proxyContext);
			return webPart.ExportMode;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return webPart.Hidden;
		case "IsClosed":
			CheckBlockedGetProperty("IsClosed", proxyContext);
			return webPart.IsClosed;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return WebPartMetadata.CustomProperties(webPart);
		case "Subtitle":
			CheckBlockedGetProperty("Subtitle", proxyContext);
			return webPart.Subtitle;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return webPart.Title;
		case "TitleUrl":
			CheckBlockedGetProperty("TitleUrl", proxyContext);
			return webPart.TitleUrl;
		case "ZoneIndex":
			CheckBlockedGetProperty("ZoneIndex", proxyContext);
			return webPart.ZoneIndex;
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
		if (!(target is WebPart webPart))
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
		case "ExportMode":
			CheckBlockedSetProperty("ExportMode", proxyContext);
			webPart.ExportMode = DataConverter.ToEnum<WebPartExportMode>(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			webPart.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			webPart.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "TitleUrl":
			CheckBlockedSetProperty("TitleUrl", proxyContext);
			webPart.TitleUrl = DataConverter.ToString(node, proxyContext);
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
		if (!(target is WebPart webPart))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ExportMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExportMode", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, webPart.ExportMode, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, webPart.Hidden, proxyContext);
			break;
		case "IsClosed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsClosed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, webPart.IsClosed, proxyContext);
			break;
		case "Properties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			WriteQueryResult(writer, WebPartMetadata.CustomProperties(webPart), field.ObjectQuery, proxyContext);
			break;
		case "Subtitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Subtitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, webPart.Subtitle, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, webPart.Title, proxyContext);
			break;
		case "TitleUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TitleUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, webPart.TitleUrl, proxyContext);
			break;
		case "ZoneIndex":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ZoneIndex", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, webPart.ZoneIndex, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is WebPart webPart)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ExportMode", proxyContext);
			writer.WriteName("ExportMode");
			proxyContext.BeginPerformanceMarker("ExportMode");
			DataConverter.WriteEnum(writer, webPart.ExportMode, proxyContext);
			proxyContext.EndPerformanceMarker("ExportMode");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, webPart.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("IsClosed", proxyContext);
			writer.WriteName("IsClosed");
			proxyContext.BeginPerformanceMarker("IsClosed");
			DataConverter.WriteBoolean(writer, webPart.IsClosed, proxyContext);
			proxyContext.EndPerformanceMarker("IsClosed");
			CheckBlockedGetProperty("Subtitle", proxyContext);
			writer.WriteName("Subtitle");
			proxyContext.BeginPerformanceMarker("Subtitle");
			DataConverter.WriteString(writer, webPart.Subtitle, proxyContext);
			proxyContext.EndPerformanceMarker("Subtitle");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, webPart.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("TitleUrl", proxyContext);
			writer.WriteName("TitleUrl");
			proxyContext.BeginPerformanceMarker("TitleUrl");
			DataConverter.WriteString(writer, webPart.TitleUrl, proxyContext);
			proxyContext.EndPerformanceMarker("TitleUrl");
			CheckBlockedGetProperty("ZoneIndex", proxyContext);
			writer.WriteName("ZoneIndex");
			proxyContext.BeginPerformanceMarker("ZoneIndex");
			DataConverter.WriteInt32(writer, webPart.ZoneIndex, proxyContext);
			proxyContext.EndPerformanceMarker("ZoneIndex");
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
		if (!(target is WebPart webPart))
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
		case "ExportMode":
			CheckBlockedSetProperty("ExportMode", proxyContext);
			webPart.ExportMode = node.ConvertTo<WebPartExportMode>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			webPart.Hidden = node.ConvertTo<bool>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			webPart.Title = node.ConvertTo<string>();
			break;
		case "TitleUrl":
			CheckBlockedSetProperty("TitleUrl", proxyContext);
			webPart.TitleUrl = node.ConvertTo<string>();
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
			Name = "ExportMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(WebPartExportMode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = WebPartExportMode.None,
			OriginalName = "ExportMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsClosed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsClosed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Subtitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Subtitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TitleUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = "",
			OriginalName = "TitleUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ZoneIndex",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ZoneIndex",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
