using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPWebTemplate), TargetTypeId = "{2be10268-4be1-4b5a-850d-d06b137a9c40}")]
internal class SPWebTemplateServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[10] { "Description", "DisplayCategory", "Id", "ImageUrl", "IsHidden", "IsRootWebOnly", "IsSubWebOnly", "Lcid", "Name", "Title" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{2be10268-4be1-4b5a-850d-d06b137a9c40}");

	protected override Type TargetType => typeof(SPWebTemplate);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.WebTemplate";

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
		SPWebTemplate val = (SPWebTemplate)((target is SPWebTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DisplayCategory":
			CheckBlockedGetProperty("DisplayCategory", proxyContext);
			return val.DisplayCategory;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "IsHidden":
			CheckBlockedGetProperty("IsHidden", proxyContext);
			return val.IsHidden;
		case "IsRootWebOnly":
			CheckBlockedGetProperty("IsRootWebOnly", proxyContext);
			return val.IsRootWebOnly;
		case "IsSubWebOnly":
			CheckBlockedGetProperty("IsSubWebOnly", proxyContext);
			return val.IsSubWebOnly;
		case "Lcid":
			CheckBlockedGetProperty("Lcid", proxyContext);
			return val.Lcid;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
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
		SPWebTemplate val = (SPWebTemplate)((target is SPWebTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "DisplayCategory":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayCategory", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayCategory, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			break;
		case "IsHidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsHidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsHidden, proxyContext);
			break;
		case "IsRootWebOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRootWebOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsRootWebOnly, proxyContext);
			break;
		case "IsSubWebOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSubWebOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSubWebOnly, proxyContext);
			break;
		case "Lcid":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Lcid", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.Lcid, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWebTemplate val = (SPWebTemplate)((target is SPWebTemplate) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("DisplayCategory", proxyContext);
			writer.WriteName("DisplayCategory");
			proxyContext.BeginPerformanceMarker("DisplayCategory");
			DataConverter.WriteString(writer, val.DisplayCategory, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayCategory");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("IsHidden", proxyContext);
			writer.WriteName("IsHidden");
			proxyContext.BeginPerformanceMarker("IsHidden");
			DataConverter.WriteBoolean(writer, val.IsHidden, proxyContext);
			proxyContext.EndPerformanceMarker("IsHidden");
			CheckBlockedGetProperty("IsRootWebOnly", proxyContext);
			writer.WriteName("IsRootWebOnly");
			proxyContext.BeginPerformanceMarker("IsRootWebOnly");
			DataConverter.WriteBoolean(writer, val.IsRootWebOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsRootWebOnly");
			CheckBlockedGetProperty("IsSubWebOnly", proxyContext);
			writer.WriteName("IsSubWebOnly");
			proxyContext.BeginPerformanceMarker("IsSubWebOnly");
			DataConverter.WriteBoolean(writer, val.IsSubWebOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsSubWebOnly");
			CheckBlockedGetProperty("Lcid", proxyContext);
			writer.WriteName("Lcid");
			proxyContext.BeginPerformanceMarker("Lcid");
			DataConverter.WriteUInt32(writer, val.Lcid, proxyContext);
			proxyContext.EndPerformanceMarker("Lcid");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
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
			Name = "DisplayCategory",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayCategory",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsHidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsHidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRootWebOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRootWebOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSubWebOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSubWebOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Lcid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "Lcid",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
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
	}
}
