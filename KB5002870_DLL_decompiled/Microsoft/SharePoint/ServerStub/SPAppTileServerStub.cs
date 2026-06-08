using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAppTile), TargetTypeId = "{c84b5b09-0ab8-43f0-8a01-6a7a2ec4c7b9}")]
internal class SPAppTileServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[19]
	{
		"AppId", "AppPrincipalId", "AppSource", "AppStatus", "AppType", "AssetId", "BaseTemplate", "ChildCount", "ContentMarket", "CustomSettingsUrl",
		"Description", "IsCorporateCatalogSite", "LastModified", "LastModifiedDate", "ProductId", "Target", "Thumbnail", "Title", "Version"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{c84b5b09-0ab8-43f0-8a01-6a7a2ec4c7b9}");

	protected override Type TargetType => typeof(SPAppTile);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppTile";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppTile val = (SPAppTile)((target is SPAppTile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppId":
			CheckBlockedGetProperty("AppId", proxyContext);
			return val.AppId;
		case "AppPrincipalId":
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			return val.AppPrincipalId;
		case "AppSource":
			CheckBlockedGetProperty("AppSource", proxyContext);
			return val.AppSource;
		case "AppStatus":
			CheckBlockedGetProperty("AppStatus", proxyContext);
			return val.AppStatus;
		case "AppType":
			CheckBlockedGetProperty("AppType", proxyContext);
			return val.AppType;
		case "AssetId":
			CheckBlockedGetProperty("AssetId", proxyContext);
			return val.AssetId;
		case "BaseTemplate":
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			return val.BaseTemplate;
		case "ChildCount":
			CheckBlockedGetProperty("ChildCount", proxyContext);
			return val.ChildCount;
		case "ContentMarket":
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			return val.ContentMarket;
		case "CustomSettingsUrl":
			CheckBlockedGetProperty("CustomSettingsUrl", proxyContext);
			return val.CustomSettingsUrl;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "IsCorporateCatalogSite":
			CheckBlockedGetProperty("IsCorporateCatalogSite", proxyContext);
			return val.IsCorporateCatalogSite;
		case "LastModified":
			CheckBlockedGetProperty("LastModified", proxyContext);
			return val.LastModified;
		case "LastModifiedDate":
			CheckBlockedGetProperty("LastModifiedDate", proxyContext);
			return val.LastModifiedDate;
		case "ProductId":
			CheckBlockedGetProperty("ProductId", proxyContext);
			return val.ProductId;
		case "Target":
			CheckBlockedGetProperty("Target", proxyContext);
			return val.Target;
		case "Thumbnail":
			CheckBlockedGetProperty("Thumbnail", proxyContext);
			return val.Thumbnail;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "Version":
			CheckBlockedGetProperty("Version", proxyContext);
			return val.Version;
		default:
			return base.GetProperty(target, propName, proxyContext);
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
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAppTile val = (SPAppTile)((target is SPAppTile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.AppId, proxyContext);
			break;
		case "AppPrincipalId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AppPrincipalId, proxyContext);
			break;
		case "AppSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppSource", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAppSource>(writer, val.AppSource, proxyContext);
			break;
		case "AppStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppStatus", proxyContext);
			flag = true;
			DataConverter.WriteEnum<AppStatus>(writer, val.AppStatus, proxyContext);
			break;
		case "AppType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<AppType>(writer, val.AppType, proxyContext);
			break;
		case "AssetId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssetId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AssetId, proxyContext);
			break;
		case "BaseTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.BaseTemplate, proxyContext);
			break;
		case "ChildCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ChildCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ChildCount, proxyContext);
			break;
		case "ContentMarket":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ContentMarket, proxyContext);
			break;
		case "CustomSettingsUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomSettingsUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomSettingsUrl, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "IsCorporateCatalogSite":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCorporateCatalogSite", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsCorporateCatalogSite, proxyContext);
			break;
		case "LastModified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastModified", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LastModified, proxyContext);
			break;
		case "LastModifiedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastModifiedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastModifiedDate, proxyContext);
			break;
		case "ProductId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProductId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ProductId, proxyContext);
			break;
		case "Target":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Target", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Target, proxyContext);
			break;
		case "Thumbnail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Thumbnail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Thumbnail, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "Version":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Version", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Version, proxyContext);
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
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		SPAppTile val = (SPAppTile)((target is SPAppTile) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppId", proxyContext);
			writer.WriteName("AppId");
			proxyContext.BeginPerformanceMarker("AppId");
			DataConverter.WriteGuid(writer, val.AppId, proxyContext);
			proxyContext.EndPerformanceMarker("AppId");
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			writer.WriteName("AppPrincipalId");
			proxyContext.BeginPerformanceMarker("AppPrincipalId");
			DataConverter.WriteString(writer, val.AppPrincipalId, proxyContext);
			proxyContext.EndPerformanceMarker("AppPrincipalId");
			CheckBlockedGetProperty("AppSource", proxyContext);
			writer.WriteName("AppSource");
			proxyContext.BeginPerformanceMarker("AppSource");
			DataConverter.WriteEnum<SPAppSource>(writer, val.AppSource, proxyContext);
			proxyContext.EndPerformanceMarker("AppSource");
			CheckBlockedGetProperty("AppStatus", proxyContext);
			writer.WriteName("AppStatus");
			proxyContext.BeginPerformanceMarker("AppStatus");
			DataConverter.WriteEnum<AppStatus>(writer, val.AppStatus, proxyContext);
			proxyContext.EndPerformanceMarker("AppStatus");
			CheckBlockedGetProperty("AppType", proxyContext);
			writer.WriteName("AppType");
			proxyContext.BeginPerformanceMarker("AppType");
			DataConverter.WriteEnum<AppType>(writer, val.AppType, proxyContext);
			proxyContext.EndPerformanceMarker("AppType");
			CheckBlockedGetProperty("AssetId", proxyContext);
			writer.WriteName("AssetId");
			proxyContext.BeginPerformanceMarker("AssetId");
			DataConverter.WriteString(writer, val.AssetId, proxyContext);
			proxyContext.EndPerformanceMarker("AssetId");
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			writer.WriteName("BaseTemplate");
			proxyContext.BeginPerformanceMarker("BaseTemplate");
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.BaseTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("BaseTemplate");
			CheckBlockedGetProperty("ChildCount", proxyContext);
			writer.WriteName("ChildCount");
			proxyContext.BeginPerformanceMarker("ChildCount");
			DataConverter.WriteInt32(writer, val.ChildCount, proxyContext);
			proxyContext.EndPerformanceMarker("ChildCount");
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			writer.WriteName("ContentMarket");
			proxyContext.BeginPerformanceMarker("ContentMarket");
			DataConverter.WriteString(writer, val.ContentMarket, proxyContext);
			proxyContext.EndPerformanceMarker("ContentMarket");
			CheckBlockedGetProperty("CustomSettingsUrl", proxyContext);
			writer.WriteName("CustomSettingsUrl");
			proxyContext.BeginPerformanceMarker("CustomSettingsUrl");
			DataConverter.WriteString(writer, val.CustomSettingsUrl, proxyContext);
			proxyContext.EndPerformanceMarker("CustomSettingsUrl");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("IsCorporateCatalogSite", proxyContext);
			writer.WriteName("IsCorporateCatalogSite");
			proxyContext.BeginPerformanceMarker("IsCorporateCatalogSite");
			DataConverter.WriteBoolean(writer, val.IsCorporateCatalogSite, proxyContext);
			proxyContext.EndPerformanceMarker("IsCorporateCatalogSite");
			CheckBlockedGetProperty("LastModified", proxyContext);
			writer.WriteName("LastModified");
			proxyContext.BeginPerformanceMarker("LastModified");
			DataConverter.WriteString(writer, val.LastModified, proxyContext);
			proxyContext.EndPerformanceMarker("LastModified");
			CheckBlockedGetProperty("LastModifiedDate", proxyContext);
			writer.WriteName("LastModifiedDate");
			proxyContext.BeginPerformanceMarker("LastModifiedDate");
			DataConverter.WriteDateTime(writer, val.LastModifiedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastModifiedDate");
			CheckBlockedGetProperty("ProductId", proxyContext);
			writer.WriteName("ProductId");
			proxyContext.BeginPerformanceMarker("ProductId");
			DataConverter.WriteGuid(writer, val.ProductId, proxyContext);
			proxyContext.EndPerformanceMarker("ProductId");
			CheckBlockedGetProperty("Target", proxyContext);
			writer.WriteName("Target");
			proxyContext.BeginPerformanceMarker("Target");
			DataConverter.WriteString(writer, val.Target, proxyContext);
			proxyContext.EndPerformanceMarker("Target");
			CheckBlockedGetProperty("Thumbnail", proxyContext);
			writer.WriteName("Thumbnail");
			proxyContext.BeginPerformanceMarker("Thumbnail");
			DataConverter.WriteString(writer, val.Thumbnail, proxyContext);
			proxyContext.EndPerformanceMarker("Thumbnail");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("Version", proxyContext);
			writer.WriteName("Version");
			proxyContext.BeginPerformanceMarker("Version");
			DataConverter.WriteString(writer, val.Version, proxyContext);
			proxyContext.EndPerformanceMarker("Version");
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
			Name = "AppId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AppId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppPrincipalId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppPrincipalId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppSource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppSource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAppSource)0,
			OriginalName = "AppSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(AppStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(AppStatus)0,
			OriginalName = "AppStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(AppType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(AppType)0,
			OriginalName = "AppType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AssetId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssetId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListTemplateType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPListTemplateType)0,
			OriginalName = "BaseTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ChildCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ChildCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentMarket",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentMarket",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomSettingsUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomSettingsUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCorporateCatalogSite",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCorporateCatalogSite",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastModified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LastModified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastModifiedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastModifiedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProductId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProductId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Target",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Target",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Thumbnail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Thumbnail",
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
			ReadOnly = true,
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
			Name = "Version",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Version",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
