using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPMigrationJobStatus), TargetTypeId = "{6f5420d8-0b1c-4212-9770-ad7a2e67b3c7}")]
internal class SPMigrationJobStatusServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "JobId", "JobState" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{6f5420d8-0b1c-4212-9770-ad7a2e67b3c7}");

	protected override Type TargetType => typeof(SPMigrationJobStatus);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SPMigrationJobStatus";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPMigrationJobStatus val = (SPMigrationJobStatus)((target is SPMigrationJobStatus) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "JobId":
			CheckBlockedGetProperty("JobId", proxyContext);
			return val.JobId;
		case "JobState":
			CheckBlockedGetProperty("JobState", proxyContext);
			return val.JobState;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPMigrationJobStatus val = (SPMigrationJobStatus)((target is SPMigrationJobStatus) ? target : null);
		if (val == null)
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
		case "JobId":
			CheckBlockedSetProperty("JobId", proxyContext);
			val.JobId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "JobState":
			CheckBlockedSetProperty("JobState", proxyContext);
			val.JobState = DataConverter.ToEnum<SPMigrationJobState>(node, proxyContext);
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPMigrationJobStatus val = (SPMigrationJobStatus)((target is SPMigrationJobStatus) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "JobId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JobId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.JobId, proxyContext);
			break;
		case "JobState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JobState", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPMigrationJobState>(writer, val.JobState, proxyContext);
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
		SPMigrationJobStatus val = (SPMigrationJobStatus)((target is SPMigrationJobStatus) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("JobId", proxyContext);
			writer.WriteName("JobId");
			proxyContext.BeginPerformanceMarker("JobId");
			DataConverter.WriteGuid(writer, val.JobId, proxyContext);
			proxyContext.EndPerformanceMarker("JobId");
			CheckBlockedGetProperty("JobState", proxyContext);
			writer.WriteName("JobState");
			proxyContext.BeginPerformanceMarker("JobState");
			DataConverter.WriteEnum<SPMigrationJobState>(writer, val.JobState, proxyContext);
			proxyContext.EndPerformanceMarker("JobState");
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
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPMigrationJobStatus val = (SPMigrationJobStatus)((target is SPMigrationJobStatus) ? target : null);
		if (val == null)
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
		case "JobId":
			CheckBlockedSetProperty("JobId", proxyContext);
			val.JobId = node.ConvertTo<Guid>();
			break;
		case "JobState":
			CheckBlockedSetProperty("JobState", proxyContext);
			val.JobState = node.ConvertTo<SPMigrationJobState>();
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
			Name = "JobId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "JobId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "JobState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPMigrationJobState),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPMigrationJobState)0,
			OriginalName = "JobState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
