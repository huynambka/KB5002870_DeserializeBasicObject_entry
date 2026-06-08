using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(QueueJob), TargetTypeId = "{0bd5c2ee-0707-4d67-bdcc-12be1d71316a}")]
internal class QueueJobServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "Id", "JobState", "MessageType", "PercentComplete", "WaitMilliseconds", "WaitTime" };

	private static string[] s_refProperties = new string[2] { "Project", "Submitter" };

	private static Guid s_targetTypeId = new Guid("{0bd5c2ee-0707-4d67-bdcc-12be1d71316a}");

	protected override Type TargetType => typeof(QueueJob);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.QueueJob";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Cancel_MethodProxy(QueueJob target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Cancel();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is QueueJob target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Cancel")
		{
			isVoid = true;
			CheckBlockedMethod("Cancel", proxyContext);
			Cancel_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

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
		if (!(target is QueueJob queueJob))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return queueJob.Id;
		case "JobState":
			CheckBlockedGetProperty("JobState", proxyContext);
			return queueJob.JobState;
		case "MessageType":
			CheckBlockedGetProperty("MessageType", proxyContext);
			return queueJob.MessageType;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return queueJob.PercentComplete;
		case "Project":
			CheckBlockedGetProperty("Project", proxyContext);
			return queueJob.Project;
		case "Submitter":
			CheckBlockedGetProperty("Submitter", proxyContext);
			return queueJob.Submitter;
		case "WaitMilliseconds":
			CheckBlockedGetProperty("WaitMilliseconds", proxyContext);
			return queueJob.WaitMilliseconds;
		case "WaitTime":
			CheckBlockedGetProperty("WaitTime", proxyContext);
			return queueJob.WaitTime;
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
		if (!(target is QueueJob queueJob))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, queueJob.Id, proxyContext);
			break;
		case "JobState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JobState", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, queueJob.JobState, proxyContext);
			break;
		case "MessageType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MessageType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, queueJob.MessageType, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, queueJob.PercentComplete, proxyContext);
			break;
		case "Project":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Project", proxyContext);
			flag = true;
			WriteQueryResult(writer, queueJob.Project, field.ObjectQuery, proxyContext);
			break;
		case "Submitter":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Submitter", proxyContext);
			flag = true;
			WriteQueryResult(writer, queueJob.Submitter, field.ObjectQuery, proxyContext);
			break;
		case "WaitMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WaitMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, queueJob.WaitMilliseconds, proxyContext);
			break;
		case "WaitTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WaitTime", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, queueJob.WaitTime, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is QueueJob queueJob)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, queueJob.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("JobState", proxyContext);
			writer.WriteName("JobState");
			proxyContext.BeginPerformanceMarker("JobState");
			DataConverter.WriteEnum(writer, queueJob.JobState, proxyContext);
			proxyContext.EndPerformanceMarker("JobState");
			CheckBlockedGetProperty("MessageType", proxyContext);
			writer.WriteName("MessageType");
			proxyContext.BeginPerformanceMarker("MessageType");
			DataConverter.WriteEnum(writer, queueJob.MessageType, proxyContext);
			proxyContext.EndPerformanceMarker("MessageType");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt32(writer, queueJob.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("WaitMilliseconds", proxyContext);
			writer.WriteName("WaitMilliseconds");
			proxyContext.BeginPerformanceMarker("WaitMilliseconds");
			DataConverter.WriteInt32(writer, queueJob.WaitMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WaitMilliseconds");
			CheckBlockedGetProperty("WaitTime", proxyContext);
			writer.WriteName("WaitTime");
			proxyContext.BeginPerformanceMarker("WaitTime");
			DataConverter.WriteTimeSpan(writer, queueJob.WaitTime, proxyContext);
			proxyContext.EndPerformanceMarker("WaitTime");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is QueueJob queueJob))
		{
			return null;
		}
		return "40bd1a29-59cf-4489-86c0-e7c685d52f4c:" + queueJob.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is QueueJob queueJob))
		{
			return null;
		}
		return queueJob.UrlPath;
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

	private static void Cancel_MethodProxy(QueueJob target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Cancel();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is QueueJob target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Cancel")
		{
			isVoid = true;
			CheckBlockedMethod("Cancel", proxyContext);
			Cancel_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		yield return new MethodInformation
		{
			Name = "Cancel",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Cancel",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "JobState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(QueueConstants.JobState),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = QueueConstants.JobState.Unknown,
			OriginalName = "JobState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MessageType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(QueueConstants.QueueMsgType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = QueueConstants.QueueMsgType.Unknown,
			OriginalName = "MessageType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PercentComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PercentComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Project",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Project),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Project",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Submitter",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Submitter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WaitMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WaitMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WaitTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "WaitTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
