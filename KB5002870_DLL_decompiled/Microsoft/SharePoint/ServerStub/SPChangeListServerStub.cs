using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPChangeList), TargetTypeId = "{d3ef3368-ff71-4de1-867c-19693c781587}")]
internal class SPChangeListServerStub : SPChangeServerStub
{
	private static string[] s_valueProperties = new string[7] { "BaseTemplate", "Editor", "Hidden", "ListId", "RootFolderUrl", "Title", "WebId" };

	private static string[] s_refProperties = new string[1] { "Creator" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "RootFolderUrl" };

	private static Guid s_targetTypeId = new Guid("{d3ef3368-ff71-4de1-867c-19693c781587}");

	protected override Type TargetType => typeof(SPChangeList);

	protected override Type TargetBaseType => typeof(SPChange);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ChangeList";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeList val = (SPChangeList)((target is SPChangeList) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "BaseTemplate":
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			return val.BaseTemplate;
		case "Creator":
			CheckBlockedGetProperty("Creator", proxyContext);
			return val.Creator;
		case "Editor":
			CheckBlockedGetProperty("Editor", proxyContext);
			return val.Editor;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.Id;
		case "RootFolderUrl":
			CheckBlockedGetProperty("RootFolderUrl", proxyContext);
			return val.RootFolderUrl;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPChangeList val = (SPChangeList)((target is SPChangeList) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "BaseTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.BaseTemplate, proxyContext);
			break;
		case "Creator":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Creator", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Creator, field.ObjectQuery, proxyContext);
			break;
		case "Editor":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Editor", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "RootFolderUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RootFolderUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RootFolderUrl, proxyContext);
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
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SPChangeList val = (SPChangeList)((target is SPChangeList) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			writer.WriteName("BaseTemplate");
			proxyContext.BeginPerformanceMarker("BaseTemplate");
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.BaseTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("BaseTemplate");
			CheckBlockedGetProperty("Editor", proxyContext);
			writer.WriteName("Editor");
			proxyContext.BeginPerformanceMarker("Editor");
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			proxyContext.EndPerformanceMarker("Editor");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Creator",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Creator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Editor",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Editor",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RootFolderUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RootFolderUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
