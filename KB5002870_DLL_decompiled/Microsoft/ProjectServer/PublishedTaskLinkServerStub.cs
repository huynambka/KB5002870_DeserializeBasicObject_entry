using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PublishedTaskLink), TargetTypeId = "{9d43e6cb-ea49-439d-9e78-4ccf47cef42f}")]
internal class PublishedTaskLinkServerStub : TaskLinkServerStub
{
	private static string[] s_valueProperties = new string[7] { "DependencyType", "LinkLag", "LinkLagDuration", "LinkLagFmt", "PredecessorTaskId", "ProjUid", "SuccessorTaskId" };

	private static string[] s_refProperties = new string[2] { "End", "Start" };

	private static Guid s_targetTypeId = new Guid("{9d43e6cb-ea49-439d-9e78-4ccf47cef42f}");

	protected override Type TargetType => typeof(PublishedTaskLink);

	protected override Type TargetBaseType => typeof(TaskLink);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PublishedTaskLink";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedTaskLink publishedTaskLink))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DependencyType":
			CheckBlockedGetProperty("DependencyType", proxyContext);
			return publishedTaskLink.DependencyType;
		case "End":
			CheckBlockedGetProperty("End", proxyContext);
			return publishedTaskLink.End;
		case "LinkLag":
			CheckBlockedGetProperty("LinkLag", proxyContext);
			return publishedTaskLink.LinkLag;
		case "LinkLagDuration":
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			return publishedTaskLink.LinkLagDuration;
		case "LinkLagFmt":
			CheckBlockedGetProperty("LinkLagFmt", proxyContext);
			return publishedTaskLink.LinkLagFmt;
		case "PredecessorTaskId":
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			return publishedTaskLink.PredecessorTaskId;
		case "ProjUid":
			CheckBlockedGetProperty("ProjUid", proxyContext);
			return publishedTaskLink.ProjUid;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return publishedTaskLink.Start;
		case "SuccessorTaskId":
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			return publishedTaskLink.SuccessorTaskId;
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
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is PublishedTaskLink publishedTaskLink))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DependencyType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DependencyType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<DependencyType>(writer, publishedTaskLink.DependencyType, proxyContext);
			break;
		case "End":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("End", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTaskLink.End, field.ObjectQuery, proxyContext);
			break;
		case "LinkLag":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkLag", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedTaskLink.LinkLag, proxyContext);
			break;
		case "LinkLagDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedTaskLink.LinkLagDuration, proxyContext);
			break;
		case "LinkLagFmt":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkLagFmt", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, publishedTaskLink.LinkLagFmt, proxyContext);
			break;
		case "PredecessorTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, publishedTaskLink.PredecessorTaskId, proxyContext);
			break;
		case "ProjUid":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjUid", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, publishedTaskLink.ProjUid, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedTaskLink.Start, field.ObjectQuery, proxyContext);
			break;
		case "SuccessorTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, publishedTaskLink.SuccessorTaskId, proxyContext);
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
		if (target is PublishedTaskLink publishedTaskLink)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DependencyType", proxyContext);
			writer.WriteName("DependencyType");
			proxyContext.BeginPerformanceMarker("DependencyType");
			DataConverter.WriteEnum<DependencyType>(writer, publishedTaskLink.DependencyType, proxyContext);
			proxyContext.EndPerformanceMarker("DependencyType");
			CheckBlockedGetProperty("LinkLag", proxyContext);
			writer.WriteName("LinkLag");
			proxyContext.BeginPerformanceMarker("LinkLag");
			DataConverter.WriteInt32(writer, publishedTaskLink.LinkLag, proxyContext);
			proxyContext.EndPerformanceMarker("LinkLag");
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			writer.WriteName("LinkLagDuration");
			proxyContext.BeginPerformanceMarker("LinkLagDuration");
			DataConverter.WriteString(writer, publishedTaskLink.LinkLagDuration, proxyContext);
			proxyContext.EndPerformanceMarker("LinkLagDuration");
			CheckBlockedGetProperty("LinkLagFmt", proxyContext);
			writer.WriteName("LinkLagFmt");
			proxyContext.BeginPerformanceMarker("LinkLagFmt");
			DataConverter.WriteInt16(writer, publishedTaskLink.LinkLagFmt, proxyContext);
			proxyContext.EndPerformanceMarker("LinkLagFmt");
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			writer.WriteName("PredecessorTaskId");
			proxyContext.BeginPerformanceMarker("PredecessorTaskId");
			DataConverter.WriteGuid(writer, publishedTaskLink.PredecessorTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("PredecessorTaskId");
			CheckBlockedGetProperty("ProjUid", proxyContext);
			writer.WriteName("ProjUid");
			proxyContext.BeginPerformanceMarker("ProjUid");
			DataConverter.WriteGuid(writer, publishedTaskLink.ProjUid, proxyContext);
			proxyContext.EndPerformanceMarker("ProjUid");
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			writer.WriteName("SuccessorTaskId");
			proxyContext.BeginPerformanceMarker("SuccessorTaskId");
			DataConverter.WriteGuid(writer, publishedTaskLink.SuccessorTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("SuccessorTaskId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PublishedTaskLink publishedTaskLink))
		{
			return null;
		}
		return "017dca4b-76ba-4736-8139-6ae04ca97eed:" + publishedTaskLink.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PublishedTaskLink publishedTaskLink))
		{
			return null;
		}
		return publishedTaskLink.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is PublishedTaskLink publishedTaskLink))
		{
			return null;
		}
		return publishedTaskLink.ObjectVersion;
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
			Name = "DependencyType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DependencyType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(DependencyType)0,
			OriginalName = "DependencyType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "End",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "End",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkLag",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "LinkLag",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkLagDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkLagDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkLagFmt",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "LinkLagFmt",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PredecessorTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "PredecessorTaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjUid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjUid",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SuccessorTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SuccessorTaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
