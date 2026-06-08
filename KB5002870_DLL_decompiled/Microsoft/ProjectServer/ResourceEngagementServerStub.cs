using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ResourceEngagement), TargetTypeId = "{2771f059-48ad-4278-85e6-c3af69f8756b}")]
internal class ResourceEngagementServerStub : EngagementServerStub
{
	private static string[] s_valueProperties = new string[12]
	{
		"ApprovedFinish", "ApprovedMaxUnits", "ApprovedStart", "ApprovedWork", "ApprovedWorkMilliseconds", "ApprovedWorkTimeSpan", "RequestedFinish", "RequestedMaxUnits", "RequestedStart", "RequestedWork",
		"RequestedWorkMilliseconds", "RequestedWorkTimeSpan"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{2771f059-48ad-4278-85e6-c3af69f8756b}");

	protected override Type TargetType => typeof(ResourceEngagement);

	protected override Type TargetBaseType => typeof(Engagement);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ResourceEngagement";

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void DeleteObject_MethodProxy(ResourceEngagement target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static ResourceEngagementTimephasedCollection GetTimephasedByUrl_MethodProxy(ResourceEngagement target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string start = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string scale = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 3);
		string contourType = DataConverter.ToString(argument, proxyContext);
		return target.GetTimephased(start, end, scale, contourType);
	}

	private static ResourceEngagementTimephasedCollection GetTimephased_MethodProxy(ResourceEngagement target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = DataConverter.ToDateTime(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = DataConverter.ToDateTime(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		TimeScaleClass.TimeScale timescale = DataConverter.ToEnum<TimeScaleClass.TimeScale>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 3);
		EngagementContourType contourType = DataConverter.ToEnum<EngagementContourType>(argument, proxyContext);
		return target.GetTimephased(start, end, timescale, contourType);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ResourceEngagement target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetTimephasedByUrl":
			isVoid = false;
			CheckBlockedMethod("GetTimephasedByUrl", proxyContext);
			return GetTimephasedByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetTimephased":
			isVoid = false;
			CheckBlockedMethod("GetTimephased", proxyContext);
			return GetTimephased_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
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
		if (!(target is ResourceEngagement resourceEngagement))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ApprovedFinish":
			CheckBlockedGetProperty("ApprovedFinish", proxyContext);
			return resourceEngagement.ApprovedFinish;
		case "ApprovedMaxUnits":
			CheckBlockedGetProperty("ApprovedMaxUnits", proxyContext);
			return resourceEngagement.ApprovedMaxUnits;
		case "ApprovedStart":
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			return resourceEngagement.ApprovedStart;
		case "ApprovedWork":
			CheckBlockedGetProperty("ApprovedWork", proxyContext);
			return resourceEngagement.ApprovedWork;
		case "ApprovedWorkMilliseconds":
			CheckBlockedGetProperty("ApprovedWorkMilliseconds", proxyContext);
			return resourceEngagement.ApprovedWorkMilliseconds;
		case "ApprovedWorkTimeSpan":
			CheckBlockedGetProperty("ApprovedWorkTimeSpan", proxyContext);
			return resourceEngagement.ApprovedWorkTimeSpan;
		case "RequestedFinish":
			CheckBlockedGetProperty("RequestedFinish", proxyContext);
			return resourceEngagement.RequestedFinish;
		case "RequestedMaxUnits":
			CheckBlockedGetProperty("RequestedMaxUnits", proxyContext);
			return resourceEngagement.RequestedMaxUnits;
		case "RequestedStart":
			CheckBlockedGetProperty("RequestedStart", proxyContext);
			return resourceEngagement.RequestedStart;
		case "RequestedWork":
			CheckBlockedGetProperty("RequestedWork", proxyContext);
			return resourceEngagement.RequestedWork;
		case "RequestedWorkMilliseconds":
			CheckBlockedGetProperty("RequestedWorkMilliseconds", proxyContext);
			return resourceEngagement.RequestedWorkMilliseconds;
		case "RequestedWorkTimeSpan":
			CheckBlockedGetProperty("RequestedWorkTimeSpan", proxyContext);
			return resourceEngagement.RequestedWorkTimeSpan;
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
		if (!(target is ResourceEngagement resourceEngagement))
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
		case "ApprovedFinish":
			CheckBlockedSetProperty("ApprovedFinish", proxyContext);
			resourceEngagement.ApprovedFinish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ApprovedMaxUnits":
			CheckBlockedSetProperty("ApprovedMaxUnits", proxyContext);
			resourceEngagement.ApprovedMaxUnits = DataConverter.ToDouble(node, proxyContext);
			break;
		case "ApprovedStart":
			CheckBlockedSetProperty("ApprovedStart", proxyContext);
			resourceEngagement.ApprovedStart = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ApprovedWork":
			CheckBlockedSetProperty("ApprovedWork", proxyContext);
			resourceEngagement.ApprovedWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ApprovedWorkMilliseconds":
			CheckBlockedSetProperty("ApprovedWorkMilliseconds", proxyContext);
			resourceEngagement.ApprovedWorkMilliseconds = DataConverter.ToInt64(node, proxyContext);
			break;
		case "ApprovedWorkTimeSpan":
			CheckBlockedSetProperty("ApprovedWorkTimeSpan", proxyContext);
			resourceEngagement.ApprovedWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		if (!(target is ResourceEngagement resourceEngagement))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ApprovedFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourceEngagement.ApprovedFinish, proxyContext);
			break;
		case "ApprovedMaxUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedMaxUnits", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, resourceEngagement.ApprovedMaxUnits, proxyContext);
			break;
		case "ApprovedStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourceEngagement.ApprovedStart, proxyContext);
			break;
		case "ApprovedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, resourceEngagement.ApprovedWork, proxyContext);
			break;
		case "ApprovedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, resourceEngagement.ApprovedWorkMilliseconds, proxyContext);
			break;
		case "ApprovedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, resourceEngagement.ApprovedWorkTimeSpan, proxyContext);
			break;
		case "RequestedFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourceEngagement.RequestedFinish, proxyContext);
			break;
		case "RequestedMaxUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedMaxUnits", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, resourceEngagement.RequestedMaxUnits, proxyContext);
			break;
		case "RequestedStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourceEngagement.RequestedStart, proxyContext);
			break;
		case "RequestedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, resourceEngagement.RequestedWork, proxyContext);
			break;
		case "RequestedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, resourceEngagement.RequestedWorkMilliseconds, proxyContext);
			break;
		case "RequestedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, resourceEngagement.RequestedWorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ResourceEngagement resourceEngagement)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ApprovedFinish", proxyContext);
			writer.WriteName("ApprovedFinish");
			proxyContext.BeginPerformanceMarker("ApprovedFinish");
			DataConverter.WriteDateTime(writer, resourceEngagement.ApprovedFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedFinish");
			CheckBlockedGetProperty("ApprovedMaxUnits", proxyContext);
			writer.WriteName("ApprovedMaxUnits");
			proxyContext.BeginPerformanceMarker("ApprovedMaxUnits");
			DataConverter.WriteDouble(writer, resourceEngagement.ApprovedMaxUnits, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedMaxUnits");
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			writer.WriteName("ApprovedStart");
			proxyContext.BeginPerformanceMarker("ApprovedStart");
			DataConverter.WriteDateTime(writer, resourceEngagement.ApprovedStart, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedStart");
			CheckBlockedGetProperty("ApprovedWork", proxyContext);
			writer.WriteName("ApprovedWork");
			proxyContext.BeginPerformanceMarker("ApprovedWork");
			DataConverter.WriteString(writer, resourceEngagement.ApprovedWork, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedWork");
			CheckBlockedGetProperty("ApprovedWorkMilliseconds", proxyContext);
			writer.WriteName("ApprovedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ApprovedWorkMilliseconds");
			DataConverter.WriteInt64(writer, resourceEngagement.ApprovedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedWorkMilliseconds");
			CheckBlockedGetProperty("ApprovedWorkTimeSpan", proxyContext);
			writer.WriteName("ApprovedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ApprovedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, resourceEngagement.ApprovedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedWorkTimeSpan");
			CheckBlockedGetProperty("RequestedFinish", proxyContext);
			writer.WriteName("RequestedFinish");
			proxyContext.BeginPerformanceMarker("RequestedFinish");
			DataConverter.WriteDateTime(writer, resourceEngagement.RequestedFinish, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedFinish");
			CheckBlockedGetProperty("RequestedMaxUnits", proxyContext);
			writer.WriteName("RequestedMaxUnits");
			proxyContext.BeginPerformanceMarker("RequestedMaxUnits");
			DataConverter.WriteDouble(writer, resourceEngagement.RequestedMaxUnits, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedMaxUnits");
			CheckBlockedGetProperty("RequestedStart", proxyContext);
			writer.WriteName("RequestedStart");
			proxyContext.BeginPerformanceMarker("RequestedStart");
			DataConverter.WriteDateTime(writer, resourceEngagement.RequestedStart, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedStart");
			CheckBlockedGetProperty("RequestedWork", proxyContext);
			writer.WriteName("RequestedWork");
			proxyContext.BeginPerformanceMarker("RequestedWork");
			DataConverter.WriteString(writer, resourceEngagement.RequestedWork, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedWork");
			CheckBlockedGetProperty("RequestedWorkMilliseconds", proxyContext);
			writer.WriteName("RequestedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RequestedWorkMilliseconds");
			DataConverter.WriteInt64(writer, resourceEngagement.RequestedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedWorkMilliseconds");
			CheckBlockedGetProperty("RequestedWorkTimeSpan", proxyContext);
			writer.WriteName("RequestedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RequestedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, resourceEngagement.RequestedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RequestedWorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ResourceEngagement resourceEngagement))
		{
			return null;
		}
		return "48ceba18-0a7f-43c8-84c2-dfa148926a05:" + resourceEngagement.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ResourceEngagement resourceEngagement))
		{
			return null;
		}
		return resourceEngagement.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is ResourceEngagement resourceEngagement))
		{
			return null;
		}
		return resourceEngagement.ObjectVersion;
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

	private static void DeleteObject_MethodProxy(ResourceEngagement target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static ResourceEngagementTimephasedCollection GetTimephasedByUrl_MethodProxy(ResourceEngagement target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string start = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string scale = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 3);
		string contourType = argument.ConvertTo<string>();
		return target.GetTimephased(start, end, scale, contourType);
	}

	private static ResourceEngagementTimephasedCollection GetTimephased_MethodProxy(ResourceEngagement target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = argument.ConvertTo<DateTime>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = argument.ConvertTo<DateTime>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		TimeScaleClass.TimeScale timescale = argument.ConvertTo<TimeScaleClass.TimeScale>();
		argument = ServerStub.GetArgument(xmlargs, 3);
		EngagementContourType contourType = argument.ConvertTo<EngagementContourType>();
		return target.GetTimephased(start, end, timescale, contourType);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ResourceEngagement target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetTimephasedByUrl":
			isVoid = false;
			CheckBlockedMethod("GetTimephasedByUrl", proxyContext);
			return GetTimephasedByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetTimephased":
			isVoid = false;
			CheckBlockedMethod("GetTimephased", proxyContext);
			return GetTimephased_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ResourceEngagement resourceEngagement))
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
		case "ApprovedFinish":
			CheckBlockedSetProperty("ApprovedFinish", proxyContext);
			resourceEngagement.ApprovedFinish = node.ConvertTo<DateTime>();
			break;
		case "ApprovedMaxUnits":
			CheckBlockedSetProperty("ApprovedMaxUnits", proxyContext);
			resourceEngagement.ApprovedMaxUnits = node.ConvertTo<double>();
			break;
		case "ApprovedStart":
			CheckBlockedSetProperty("ApprovedStart", proxyContext);
			resourceEngagement.ApprovedStart = node.ConvertTo<DateTime>();
			break;
		case "ApprovedWork":
			CheckBlockedSetProperty("ApprovedWork", proxyContext);
			resourceEngagement.ApprovedWork = node.ConvertTo<string>();
			break;
		case "ApprovedWorkMilliseconds":
			CheckBlockedSetProperty("ApprovedWorkMilliseconds", proxyContext);
			resourceEngagement.ApprovedWorkMilliseconds = node.ConvertTo<long>();
			break;
		case "ApprovedWorkTimeSpan":
			CheckBlockedSetProperty("ApprovedWorkTimeSpan", proxyContext);
			resourceEngagement.ApprovedWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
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
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteObject",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetTimephased",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTimephased",
			WildcardPath = false,
			ReturnType = typeof(ResourceEngagementTimephasedCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "timescale",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TimeScaleClass.TimeScale),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "contourType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EngagementContourType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetTimephasedByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "GetTimephased",
			WildcardPath = false,
			ReturnType = typeof(ResourceEngagementTimephasedCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scale",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "contourType",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
			Name = "ApprovedFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ApprovedFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedMaxUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ApprovedMaxUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ApprovedStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ApprovedWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "ApprovedWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ApprovedWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "RequestedFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedMaxUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "RequestedMaxUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "RequestedStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequestedWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "RequestedWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestedWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RequestedWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
