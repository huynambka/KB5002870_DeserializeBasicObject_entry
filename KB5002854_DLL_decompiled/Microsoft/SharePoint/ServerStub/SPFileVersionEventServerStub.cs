using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFileVersionEvent), TargetTypeId = "{478a36fe-cd3d-4f97-99da-d373d2c2e6e4}")]
internal class SPFileVersionEventServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "Editor", "EditorEmail", "SharedByUser", "SharedWithUsers", "Time", "EventType" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{478a36fe-cd3d-4f97-99da-d373d2c2e6e4}");

	protected override Type TargetType => typeof(SPFileVersionEvent);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FileVersionEvent";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersionEvent val = (SPFileVersionEvent)((target is SPFileVersionEvent) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Editor":
			CheckBlockedGetProperty("Editor", proxyContext);
			return val.Editor;
		case "EditorEmail":
			CheckBlockedGetProperty("EditorEmail", proxyContext);
			return val.EditorEmail;
		case "SharedByUser":
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			return val.SharedByUser;
		case "SharedWithUsers":
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			return val.SharedWithUsers;
		case "Time":
			CheckBlockedGetProperty("Time", proxyContext);
			return val.Time;
		case "EventType":
			CheckBlockedGetProperty("EventType", proxyContext);
			return val.Type;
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
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFileVersionEvent val = (SPFileVersionEvent)((target is SPFileVersionEvent) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Editor":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Editor", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			break;
		case "EditorEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditorEmail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EditorEmail, proxyContext);
			break;
		case "SharedByUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SharedWithUser>(writer, val.SharedByUser, proxyContext);
			break;
		case "SharedWithUsers":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SharedWithUserCollection>(writer, val.SharedWithUsers, proxyContext);
			break;
		case "Time":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Time", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Time, proxyContext);
			break;
		case "EventType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFileVersionEventType>(writer, val.Type, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		SPFileVersionEvent val = (SPFileVersionEvent)((target is SPFileVersionEvent) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Editor", proxyContext);
			writer.WriteName("Editor");
			proxyContext.BeginPerformanceMarker("Editor");
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			proxyContext.EndPerformanceMarker("Editor");
			CheckBlockedGetProperty("EditorEmail", proxyContext);
			writer.WriteName("EditorEmail");
			proxyContext.BeginPerformanceMarker("EditorEmail");
			DataConverter.WriteString(writer, val.EditorEmail, proxyContext);
			proxyContext.EndPerformanceMarker("EditorEmail");
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			writer.WriteName("SharedByUser");
			proxyContext.BeginPerformanceMarker("SharedByUser");
			DataConverter.WriteAsJson<SharedWithUser>(writer, val.SharedByUser, proxyContext);
			proxyContext.EndPerformanceMarker("SharedByUser");
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			writer.WriteName("SharedWithUsers");
			proxyContext.BeginPerformanceMarker("SharedWithUsers");
			DataConverter.WriteAsJson<SharedWithUserCollection>(writer, val.SharedWithUsers, proxyContext);
			proxyContext.EndPerformanceMarker("SharedWithUsers");
			CheckBlockedGetProperty("Time", proxyContext);
			writer.WriteName("Time");
			proxyContext.BeginPerformanceMarker("Time");
			DataConverter.WriteDateTime(writer, val.Time, proxyContext);
			proxyContext.EndPerformanceMarker("Time");
			CheckBlockedGetProperty("EventType", proxyContext);
			writer.WriteName("EventType");
			proxyContext.BeginPerformanceMarker("EventType");
			DataConverter.WriteEnum<SPFileVersionEventType>(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("EventType");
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
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EditorEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EditorEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedByUser",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharedWithUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharedByUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedWithUsers",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharedWithUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharedWithUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Time",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Time",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EventType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileVersionEventType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileVersionEventType)0,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
