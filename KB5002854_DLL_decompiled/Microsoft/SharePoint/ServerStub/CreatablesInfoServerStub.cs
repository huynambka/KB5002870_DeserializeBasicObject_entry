using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(CreatablesInfo), TargetTypeId = "{9ec9b742-583b-4a15-b1e8-23c8e0d7b6df}")]
internal class CreatablesInfoServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "CanCreateFolders", "CanCreateItems", "CanUploadFiles", "CreatablesCollection" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{9ec9b742-583b-4a15-b1e8-23c8e0d7b6df}");

	protected override Type TargetType => typeof(CreatablesInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.CreatablesInfo";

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
		CreatablesInfo val = (CreatablesInfo)((target is CreatablesInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CanCreateFolders":
			CheckBlockedGetProperty("CanCreateFolders", proxyContext);
			return val.CanCreateFolders;
		case "CanCreateItems":
			CheckBlockedGetProperty("CanCreateItems", proxyContext);
			return val.CanCreateItems;
		case "CanUploadFiles":
			CheckBlockedGetProperty("CanUploadFiles", proxyContext);
			return val.CanUploadFiles;
		case "CreatablesCollection":
			CheckBlockedGetProperty("CreatablesCollection", proxyContext);
			return val.CreatablesCollection;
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
		bool flag = false;
		CreatablesInfo val = (CreatablesInfo)((target is CreatablesInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CanCreateFolders":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCreateFolders", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCreateFolders, proxyContext);
			break;
		case "CanCreateItems":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCreateItems", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCreateItems, proxyContext);
			break;
		case "CanUploadFiles":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanUploadFiles", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanUploadFiles, proxyContext);
			break;
		case "CreatablesCollection":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatablesCollection", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<CreatableItemInfoCollection>(writer, val.CreatablesCollection, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		CreatablesInfo val = (CreatablesInfo)((target is CreatablesInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CanCreateFolders", proxyContext);
			writer.WriteName("CanCreateFolders");
			proxyContext.BeginPerformanceMarker("CanCreateFolders");
			DataConverter.WriteBoolean(writer, val.CanCreateFolders, proxyContext);
			proxyContext.EndPerformanceMarker("CanCreateFolders");
			CheckBlockedGetProperty("CanCreateItems", proxyContext);
			writer.WriteName("CanCreateItems");
			proxyContext.BeginPerformanceMarker("CanCreateItems");
			DataConverter.WriteBoolean(writer, val.CanCreateItems, proxyContext);
			proxyContext.EndPerformanceMarker("CanCreateItems");
			CheckBlockedGetProperty("CanUploadFiles", proxyContext);
			writer.WriteName("CanUploadFiles");
			proxyContext.BeginPerformanceMarker("CanUploadFiles");
			DataConverter.WriteBoolean(writer, val.CanUploadFiles, proxyContext);
			proxyContext.EndPerformanceMarker("CanUploadFiles");
			CheckBlockedGetProperty("CreatablesCollection", proxyContext);
			writer.WriteName("CreatablesCollection");
			proxyContext.BeginPerformanceMarker("CreatablesCollection");
			DataConverter.WriteAsJson<CreatableItemInfoCollection>(writer, val.CreatablesCollection, proxyContext);
			proxyContext.EndPerformanceMarker("CreatablesCollection");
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
			Name = "CanCreateFolders",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCreateFolders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCreateItems",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCreateItems",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanUploadFiles",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanUploadFiles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatablesCollection",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CreatableItemInfoCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CreatablesCollection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
