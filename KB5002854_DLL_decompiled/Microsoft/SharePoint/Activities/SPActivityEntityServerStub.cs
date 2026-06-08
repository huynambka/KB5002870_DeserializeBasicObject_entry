using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Activities;

[ServerStub(typeof(SPActivityEntity), TargetTypeId = "{7f89078c-7720-4fde-ad25-2da924b164d7}")]
internal class SPActivityEntityServerStub : ActionFacetServerStub
{
	private static string[] s_valueProperties = new string[7] { "action", "actor", "isCoalesced", "docDetails", "id", "resource", "times" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7f89078c-7720-4fde-ad25-2da924b164d7}");

	protected override bool IgnoreNullPropertiesFromResponse => true;

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPActivityEntity);

	protected override Type TargetBaseType => typeof(ActionFacet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.SPActivityEntity";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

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
		SPActivityEntity val = (SPActivityEntity)((target is SPActivityEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "action":
			CheckBlockedGetProperty("action", proxyContext);
			return val.Action;
		case "actor":
			CheckBlockedGetProperty("actor", proxyContext);
			return val.Actor;
		case "isCoalesced":
			CheckBlockedGetProperty("isCoalesced", proxyContext);
			return val.Coalesced;
		case "docDetails":
			CheckBlockedGetProperty("docDetails", proxyContext);
			return val.DocDetails;
		case "id":
			CheckBlockedGetProperty("id", proxyContext);
			return val.Id;
		case "resource":
			CheckBlockedGetProperty("resource", proxyContext);
			return val.Resource;
		case "times":
			CheckBlockedGetProperty("times", proxyContext);
			return val.Times;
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
		SPActivityEntity val = (SPActivityEntity)((target is SPActivityEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "action":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("action", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<ActionFacet>(writer, val.Action, proxyContext);
			break;
		case "actor":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("actor", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<Principal>(writer, val.Actor, proxyContext);
			break;
		case "isCoalesced":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("isCoalesced", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<CoalescedFacet>(writer, val.Coalesced, proxyContext);
			break;
		case "docDetails":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("docDetails", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<InDocFacet>(writer, val.DocDetails, proxyContext);
			break;
		case "id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("id", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Id, proxyContext);
			break;
		case "resource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("resource", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<ResourceFacet>(writer, val.Resource, proxyContext);
			break;
		case "times":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("times", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<ActivityTimeFacet>(writer, val.Times, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPActivityEntity val = (SPActivityEntity)((target is SPActivityEntity) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("action", proxyContext);
			writer.WriteName("action");
			proxyContext.BeginPerformanceMarker("action");
			DataConverter.WriteAsJson<ActionFacet>(writer, val.Action, proxyContext);
			proxyContext.EndPerformanceMarker("action");
			CheckBlockedGetProperty("actor", proxyContext);
			writer.WriteName("actor");
			proxyContext.BeginPerformanceMarker("actor");
			DataConverter.WriteAsJson<Principal>(writer, val.Actor, proxyContext);
			proxyContext.EndPerformanceMarker("actor");
			CheckBlockedGetProperty("isCoalesced", proxyContext);
			writer.WriteName("isCoalesced");
			proxyContext.BeginPerformanceMarker("isCoalesced");
			DataConverter.WriteAsJson<CoalescedFacet>(writer, val.Coalesced, proxyContext);
			proxyContext.EndPerformanceMarker("isCoalesced");
			CheckBlockedGetProperty("docDetails", proxyContext);
			writer.WriteName("docDetails");
			proxyContext.BeginPerformanceMarker("docDetails");
			DataConverter.WriteAsJson<InDocFacet>(writer, val.DocDetails, proxyContext);
			proxyContext.EndPerformanceMarker("docDetails");
			CheckBlockedGetProperty("id", proxyContext);
			writer.WriteName("id");
			proxyContext.BeginPerformanceMarker("id");
			DataConverter.WriteString(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("id");
			CheckBlockedGetProperty("resource", proxyContext);
			writer.WriteName("resource");
			proxyContext.BeginPerformanceMarker("resource");
			DataConverter.WriteAsJson<ResourceFacet>(writer, val.Resource, proxyContext);
			proxyContext.EndPerformanceMarker("resource");
			CheckBlockedGetProperty("times", proxyContext);
			writer.WriteName("times");
			proxyContext.BeginPerformanceMarker("times");
			DataConverter.WriteAsJson<ActivityTimeFacet>(writer, val.Times, proxyContext);
			proxyContext.EndPerformanceMarker("times");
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
			Name = "action",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ActionFacet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Action",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "actor",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Principal),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Actor",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "isCoalesced",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CoalescedFacet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Coalesced",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "docDetails",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(InDocFacet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DocDetails",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "resource",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ResourceFacet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Resource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "times",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ActivityTimeFacet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Times",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
