using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRelatedField), TargetTypeId = "{a91deb1a-2f24-4ac5-a1a6-3b1e530c307f}")]
internal class SPRelatedFieldServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "FieldId", "ListId", "RelationshipDeleteBehavior", "WebId" };

	private static string[] s_refProperties = new string[1] { "LookupList" };

	private static Guid s_targetTypeId = new Guid("{a91deb1a-2f24-4ac5-a1a6-3b1e530c307f}");

	protected override Type TargetType => typeof(SPRelatedField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RelatedField";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRelatedField val = (SPRelatedField)((target is SPRelatedField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "FieldId":
			CheckBlockedGetProperty("FieldId", proxyContext);
			return val.FieldId;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "LookupList":
			CheckBlockedGetProperty("LookupList", proxyContext);
			return val.LookupList;
		case "RelationshipDeleteBehavior":
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			return val.RelationshipDeleteBehavior;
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPRelatedField val = (SPRelatedField)((target is SPRelatedField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "FieldId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.FieldId, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			break;
		case "LookupList":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupList", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.LookupList, field.ObjectQuery, proxyContext);
			break;
		case "RelationshipDeleteBehavior":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRelationshipDeleteBehavior>(writer, val.RelationshipDeleteBehavior, proxyContext);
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
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SPRelatedField val = (SPRelatedField)((target is SPRelatedField) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FieldId", proxyContext);
			writer.WriteName("FieldId");
			proxyContext.BeginPerformanceMarker("FieldId");
			DataConverter.WriteGuid(writer, val.FieldId, proxyContext);
			proxyContext.EndPerformanceMarker("FieldId");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			writer.WriteName("RelationshipDeleteBehavior");
			proxyContext.BeginPerformanceMarker("RelationshipDeleteBehavior");
			DataConverter.WriteEnum<SPRelationshipDeleteBehavior>(writer, val.RelationshipDeleteBehavior, proxyContext);
			proxyContext.EndPerformanceMarker("RelationshipDeleteBehavior");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPRelatedField val = (SPRelatedField)((target is SPRelatedField) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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
			Name = "FieldId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "FieldId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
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
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RelationshipDeleteBehavior",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRelationshipDeleteBehavior),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRelationshipDeleteBehavior)0,
			OriginalName = "RelationshipDeleteBehavior",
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
