using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPMountedFolderInfo), TargetTypeId = "{5f2bbb09-0544-46d4-b398-33bd3962d5bf}")]
internal class SPMountedFolderInfoServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "FolderUrl", "HasEditPermission", "ItemId", "ListTemplateType", "ListViewUrl", "WebUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{5f2bbb09-0544-46d4-b398-33bd3962d5bf}");

	protected override Type TargetType => typeof(SPMountedFolderInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.MountedFolderInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPMountedFolderInfo val = (SPMountedFolderInfo)((target is SPMountedFolderInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "FolderUrl":
			CheckBlockedGetProperty("FolderUrl", proxyContext);
			return val.FolderUrl;
		case "HasEditPermission":
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			return val.HasEditPermission;
		case "ItemId":
			CheckBlockedGetProperty("ItemId", proxyContext);
			return val.ItemId;
		case "ListTemplateType":
			CheckBlockedGetProperty("ListTemplateType", proxyContext);
			return val.ListTemplateType;
		case "ListViewUrl":
			CheckBlockedGetProperty("ListViewUrl", proxyContext);
			return val.ListViewUrl;
		case "WebUrl":
			CheckBlockedGetProperty("WebUrl", proxyContext);
			return val.WebUrl;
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPMountedFolderInfo val = (SPMountedFolderInfo)((target is SPMountedFolderInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "FolderUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FolderUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.FolderUrl, proxyContext);
			break;
		case "HasEditPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasEditPermission, proxyContext);
			break;
		case "ItemId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemId, proxyContext);
			break;
		case "ListTemplateType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListTemplateType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.ListTemplateType, proxyContext);
			break;
		case "ListViewUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListViewUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.ListViewUrl, proxyContext);
			break;
		case "WebUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.WebUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		SPMountedFolderInfo val = (SPMountedFolderInfo)((target is SPMountedFolderInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FolderUrl", proxyContext);
			writer.WriteName("FolderUrl");
			proxyContext.BeginPerformanceMarker("FolderUrl");
			DataConverter.WriteAsJson(writer, val.FolderUrl, proxyContext);
			proxyContext.EndPerformanceMarker("FolderUrl");
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			writer.WriteName("HasEditPermission");
			proxyContext.BeginPerformanceMarker("HasEditPermission");
			DataConverter.WriteBoolean(writer, val.HasEditPermission, proxyContext);
			proxyContext.EndPerformanceMarker("HasEditPermission");
			CheckBlockedGetProperty("ItemId", proxyContext);
			writer.WriteName("ItemId");
			proxyContext.BeginPerformanceMarker("ItemId");
			DataConverter.WriteInt32(writer, val.ItemId, proxyContext);
			proxyContext.EndPerformanceMarker("ItemId");
			CheckBlockedGetProperty("ListTemplateType", proxyContext);
			writer.WriteName("ListTemplateType");
			proxyContext.BeginPerformanceMarker("ListTemplateType");
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.ListTemplateType, proxyContext);
			proxyContext.EndPerformanceMarker("ListTemplateType");
			CheckBlockedGetProperty("ListViewUrl", proxyContext);
			writer.WriteName("ListViewUrl");
			proxyContext.BeginPerformanceMarker("ListViewUrl");
			DataConverter.WriteAsJson(writer, val.ListViewUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ListViewUrl");
			CheckBlockedGetProperty("WebUrl", proxyContext);
			writer.WriteName("WebUrl");
			proxyContext.BeginPerformanceMarker("WebUrl");
			DataConverter.WriteAsJson(writer, val.WebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("WebUrl");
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
			Name = "FolderUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FolderUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasEditPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasEditPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListTemplateType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListTemplateType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPListTemplateType)0,
			OriginalName = "ListTemplateType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListViewUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListViewUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
