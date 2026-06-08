using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PlanAssignmentInterval), TargetTypeId = "{5b910c05-3979-4777-be8b-32caef97537c}")]
internal class PlanAssignmentIntervalServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "Duration", "DurationMilliseconds", "DurationTimeSpan", "End", "Name", "Start" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{5b910c05-3979-4777-be8b-32caef97537c}");

	protected override Type TargetType => typeof(PlanAssignmentInterval);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PlanAssignmentInterval";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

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
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Duration":
			CheckBlockedGetProperty("Duration", proxyContext);
			return planAssignmentInterval.Duration;
		case "DurationMilliseconds":
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			return planAssignmentInterval.DurationMilliseconds;
		case "DurationTimeSpan":
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			return planAssignmentInterval.DurationTimeSpan;
		case "End":
			CheckBlockedGetProperty("End", proxyContext);
			return planAssignmentInterval.End;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return planAssignmentInterval.Name;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return planAssignmentInterval.Start;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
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
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			planAssignmentInterval.Duration = DataConverter.ToString(node, proxyContext);
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			planAssignmentInterval.DurationMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			planAssignmentInterval.DurationTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		bool flag = false;
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Duration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Duration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, planAssignmentInterval.Duration, proxyContext);
			break;
		case "DurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, planAssignmentInterval.DurationMilliseconds, proxyContext);
			break;
		case "DurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, planAssignmentInterval.DurationTimeSpan, proxyContext);
			break;
		case "End":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("End", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, planAssignmentInterval.End, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, planAssignmentInterval.Name, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, planAssignmentInterval.Start, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PlanAssignmentInterval planAssignmentInterval)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Duration", proxyContext);
			writer.WriteName("Duration");
			proxyContext.BeginPerformanceMarker("Duration");
			DataConverter.WriteString(writer, planAssignmentInterval.Duration, proxyContext);
			proxyContext.EndPerformanceMarker("Duration");
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			writer.WriteName("DurationMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationMilliseconds");
			DataConverter.WriteInt32(writer, planAssignmentInterval.DurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationMilliseconds");
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			writer.WriteName("DurationTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, planAssignmentInterval.DurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationTimeSpan");
			CheckBlockedGetProperty("End", proxyContext);
			writer.WriteName("End");
			proxyContext.BeginPerformanceMarker("End");
			DataConverter.WriteDateTime(writer, planAssignmentInterval.End, proxyContext);
			proxyContext.EndPerformanceMarker("End");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, planAssignmentInterval.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, planAssignmentInterval.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
		{
			return null;
		}
		return "2edfc4cc-eb1a-4d3b-92d4-b3eafa35e08d:" + planAssignmentInterval.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
		{
			return null;
		}
		return planAssignmentInterval.UrlPath;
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
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PlanAssignmentInterval planAssignmentInterval))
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
		case "Duration":
			CheckBlockedSetProperty("Duration", proxyContext);
			planAssignmentInterval.Duration = node.ConvertTo<string>();
			break;
		case "DurationMilliseconds":
			CheckBlockedSetProperty("DurationMilliseconds", proxyContext);
			planAssignmentInterval.DurationMilliseconds = node.ConvertTo<int>();
			break;
		case "DurationTimeSpan":
			CheckBlockedSetProperty("DurationTimeSpan", proxyContext);
			planAssignmentInterval.DurationTimeSpan = node.ConvertTo<TimeSpan>();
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
			Name = "Duration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Duration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "DurationTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "End",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "End",
			RESTfulPropertyType = null,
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
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
