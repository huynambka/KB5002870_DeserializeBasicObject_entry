using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(StatusAssignmentHistoryLine), TargetTypeId = "{849701b0-c41f-4de9-84e2-2d80978a037a}")]
internal class StatusAssignmentHistoryLineServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "Comment", "Decision", "Id", "Submitted", "UpdateType" };

	private static string[] s_refProperties = new string[1] { "Author" };

	private static Guid s_targetTypeId = new Guid("{849701b0-c41f-4de9-84e2-2d80978a037a}");

	protected override Type TargetType => typeof(StatusAssignmentHistoryLine);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.StatusAssignmentHistoryLine";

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
		if (!(target is StatusAssignmentHistoryLine statusAssignmentHistoryLine))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Author":
			CheckBlockedGetProperty("Author", proxyContext);
			return statusAssignmentHistoryLine.Author;
		case "Comment":
			CheckBlockedGetProperty("Comment", proxyContext);
			return statusAssignmentHistoryLine.Comment;
		case "Decision":
			CheckBlockedGetProperty("Decision", proxyContext);
			return statusAssignmentHistoryLine.Decision;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return statusAssignmentHistoryLine.Id;
		case "Submitted":
			CheckBlockedGetProperty("Submitted", proxyContext);
			return statusAssignmentHistoryLine.Submitted;
		case "UpdateType":
			CheckBlockedGetProperty("UpdateType", proxyContext);
			return statusAssignmentHistoryLine.UpdateType;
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
		if (!(target is StatusAssignmentHistoryLine statusAssignmentHistoryLine))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Author":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Author", proxyContext);
			flag = true;
			WriteQueryResult(writer, statusAssignmentHistoryLine.Author, field.ObjectQuery, proxyContext);
			break;
		case "Comment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, statusAssignmentHistoryLine.Comment, proxyContext);
			break;
		case "Decision":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Decision", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, statusAssignmentHistoryLine.Decision, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, statusAssignmentHistoryLine.Id, proxyContext);
			break;
		case "Submitted":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Submitted", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, statusAssignmentHistoryLine.Submitted, proxyContext);
			break;
		case "UpdateType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UpdateType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, statusAssignmentHistoryLine.UpdateType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is StatusAssignmentHistoryLine statusAssignmentHistoryLine)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Comment", proxyContext);
			writer.WriteName("Comment");
			proxyContext.BeginPerformanceMarker("Comment");
			DataConverter.WriteString(writer, statusAssignmentHistoryLine.Comment, proxyContext);
			proxyContext.EndPerformanceMarker("Comment");
			CheckBlockedGetProperty("Decision", proxyContext);
			writer.WriteName("Decision");
			proxyContext.BeginPerformanceMarker("Decision");
			DataConverter.WriteEnum(writer, statusAssignmentHistoryLine.Decision, proxyContext);
			proxyContext.EndPerformanceMarker("Decision");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, statusAssignmentHistoryLine.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Submitted", proxyContext);
			writer.WriteName("Submitted");
			proxyContext.BeginPerformanceMarker("Submitted");
			DataConverter.WriteDateTime(writer, statusAssignmentHistoryLine.Submitted, proxyContext);
			proxyContext.EndPerformanceMarker("Submitted");
			CheckBlockedGetProperty("UpdateType", proxyContext);
			writer.WriteName("UpdateType");
			proxyContext.BeginPerformanceMarker("UpdateType");
			DataConverter.WriteEnum(writer, statusAssignmentHistoryLine.UpdateType, proxyContext);
			proxyContext.EndPerformanceMarker("UpdateType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is StatusAssignmentHistoryLine statusAssignmentHistoryLine))
		{
			return null;
		}
		return "1169e510-7cea-4f33-b69b-4cd6e0a0ccdb:" + statusAssignmentHistoryLine.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is StatusAssignmentHistoryLine statusAssignmentHistoryLine))
		{
			return null;
		}
		return statusAssignmentHistoryLine.UrlPath;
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
			Name = "Author",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Author",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Comment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Decision",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskManagement.StatusApprovalType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = TaskManagement.StatusApprovalType.None,
			OriginalName = "Decision",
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
			Name = "Submitted",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Submitted",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UpdateType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StatusUpdateType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = StatusUpdateType.Update,
			OriginalName = "UpdateType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
