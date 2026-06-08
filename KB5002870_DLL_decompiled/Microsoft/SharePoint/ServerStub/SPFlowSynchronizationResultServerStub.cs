using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFlowSynchronizationResult), TargetTypeId = "{d9f77691-3136-41e7-8aac-0bfc7736d842}")]
internal class SPFlowSynchronizationResultServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "SynchronizationData", "SynchronizationStatus" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{d9f77691-3136-41e7-8aac-0bfc7736d842}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPFlowSynchronizationResult);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FlowSynchronizationResult";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFlowSynchronizationResult val = (SPFlowSynchronizationResult)((target is SPFlowSynchronizationResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "SynchronizationData":
			CheckBlockedGetProperty("SynchronizationData", proxyContext);
			return val.SynchronizationData;
		case "SynchronizationStatus":
			CheckBlockedGetProperty("SynchronizationStatus", proxyContext);
			return val.SynchronizationStatus;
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFlowSynchronizationResult val = (SPFlowSynchronizationResult)((target is SPFlowSynchronizationResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "SynchronizationData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SynchronizationData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SynchronizationData, proxyContext);
			break;
		case "SynchronizationStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SynchronizationStatus", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFlowSynchronizationStatus>(writer, val.SynchronizationStatus, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPFlowSynchronizationResult val = (SPFlowSynchronizationResult)((target is SPFlowSynchronizationResult) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("SynchronizationData", proxyContext);
			writer.WriteName("SynchronizationData");
			proxyContext.BeginPerformanceMarker("SynchronizationData");
			DataConverter.WriteString(writer, val.SynchronizationData, proxyContext);
			proxyContext.EndPerformanceMarker("SynchronizationData");
			CheckBlockedGetProperty("SynchronizationStatus", proxyContext);
			writer.WriteName("SynchronizationStatus");
			proxyContext.BeginPerformanceMarker("SynchronizationStatus");
			DataConverter.WriteEnum<SPFlowSynchronizationStatus>(writer, val.SynchronizationStatus, proxyContext);
			proxyContext.EndPerformanceMarker("SynchronizationStatus");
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
			Name = "SynchronizationData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SynchronizationData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SynchronizationStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFlowSynchronizationStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFlowSynchronizationStatus)0,
			OriginalName = "SynchronizationStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
