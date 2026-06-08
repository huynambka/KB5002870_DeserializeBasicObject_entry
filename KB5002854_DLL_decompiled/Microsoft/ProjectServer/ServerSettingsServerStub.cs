using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ServerSettings), TargetTypeId = "{03359783-8f0a-4cd2-aa8d-1b485ec7b740}")]
internal class ServerSettingsServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[7] { "AreManuallyScheduledTasksDefault", "AreManuallyScheduledTasksPublishedToTeamMember", "CanUsersOverrideScheduleMode", "DefaultCurrency", "Id", "IsAutoPublishOn", "ReportingTimephasedMode" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{03359783-8f0a-4cd2-aa8d-1b485ec7b740}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(ServerSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Settings";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "NotSupported";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.IntrinsicRESTful;

	private static void Update_MethodProxy(ServerSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void NotSupported_MethodProxy(ServerSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.NotSupported();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ServerSettings target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "NotSupported":
			isVoid = true;
			CheckBlockedMethod("NotSupported", proxyContext);
			NotSupported_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		if (!(target is ServerSettings serverSettings))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AreManuallyScheduledTasksDefault":
			CheckBlockedGetProperty("AreManuallyScheduledTasksDefault", proxyContext);
			return serverSettings.AreManuallyScheduledTasksDefault;
		case "AreManuallyScheduledTasksPublishedToTeamMember":
			CheckBlockedGetProperty("AreManuallyScheduledTasksPublishedToTeamMember", proxyContext);
			return serverSettings.AreManuallyScheduledTasksPublishedToTeamMember;
		case "CanUsersOverrideScheduleMode":
			CheckBlockedGetProperty("CanUsersOverrideScheduleMode", proxyContext);
			return serverSettings.CanUsersOverrideScheduleMode;
		case "DefaultCurrency":
			CheckBlockedGetProperty("DefaultCurrency", proxyContext);
			return serverSettings.DefaultCurrency;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return serverSettings.Id;
		case "IsAutoPublishOn":
			CheckBlockedGetProperty("IsAutoPublishOn", proxyContext);
			return serverSettings.IsAutoPublishOn;
		case "ReportingTimephasedMode":
			CheckBlockedGetProperty("ReportingTimephasedMode", proxyContext);
			return serverSettings.ReportingTimephasedMode;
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
		if (!(target is ServerSettings serverSettings))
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
		case "AreManuallyScheduledTasksDefault":
			CheckBlockedSetProperty("AreManuallyScheduledTasksDefault", proxyContext);
			serverSettings.AreManuallyScheduledTasksDefault = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AreManuallyScheduledTasksPublishedToTeamMember":
			CheckBlockedSetProperty("AreManuallyScheduledTasksPublishedToTeamMember", proxyContext);
			serverSettings.AreManuallyScheduledTasksPublishedToTeamMember = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "CanUsersOverrideScheduleMode":
			CheckBlockedSetProperty("CanUsersOverrideScheduleMode", proxyContext);
			serverSettings.CanUsersOverrideScheduleMode = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DefaultCurrency":
			CheckBlockedSetProperty("DefaultCurrency", proxyContext);
			serverSettings.DefaultCurrency = DataConverter.ToString(node, proxyContext);
			break;
		case "IsAutoPublishOn":
			CheckBlockedSetProperty("IsAutoPublishOn", proxyContext);
			serverSettings.IsAutoPublishOn = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ReportingTimephasedMode":
			CheckBlockedSetProperty("ReportingTimephasedMode", proxyContext);
			serverSettings.ReportingTimephasedMode = DataConverter.ToString(node, proxyContext);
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
		if (!(target is ServerSettings serverSettings))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AreManuallyScheduledTasksDefault":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AreManuallyScheduledTasksDefault", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, serverSettings.AreManuallyScheduledTasksDefault, proxyContext);
			break;
		case "AreManuallyScheduledTasksPublishedToTeamMember":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AreManuallyScheduledTasksPublishedToTeamMember", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, serverSettings.AreManuallyScheduledTasksPublishedToTeamMember, proxyContext);
			break;
		case "CanUsersOverrideScheduleMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanUsersOverrideScheduleMode", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, serverSettings.CanUsersOverrideScheduleMode, proxyContext);
			break;
		case "DefaultCurrency":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultCurrency", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, serverSettings.DefaultCurrency, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, serverSettings.Id, proxyContext);
			break;
		case "IsAutoPublishOn":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsAutoPublishOn", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, serverSettings.IsAutoPublishOn, proxyContext);
			break;
		case "ReportingTimephasedMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReportingTimephasedMode", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, serverSettings.ReportingTimephasedMode, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ServerSettings serverSettings)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AreManuallyScheduledTasksDefault", proxyContext);
			writer.WriteName("AreManuallyScheduledTasksDefault");
			proxyContext.BeginPerformanceMarker("AreManuallyScheduledTasksDefault");
			DataConverter.WriteBoolean(writer, serverSettings.AreManuallyScheduledTasksDefault, proxyContext);
			proxyContext.EndPerformanceMarker("AreManuallyScheduledTasksDefault");
			CheckBlockedGetProperty("AreManuallyScheduledTasksPublishedToTeamMember", proxyContext);
			writer.WriteName("AreManuallyScheduledTasksPublishedToTeamMember");
			proxyContext.BeginPerformanceMarker("AreManuallyScheduledTasksPublishedToTeamMember");
			DataConverter.WriteBoolean(writer, serverSettings.AreManuallyScheduledTasksPublishedToTeamMember, proxyContext);
			proxyContext.EndPerformanceMarker("AreManuallyScheduledTasksPublishedToTeamMember");
			CheckBlockedGetProperty("CanUsersOverrideScheduleMode", proxyContext);
			writer.WriteName("CanUsersOverrideScheduleMode");
			proxyContext.BeginPerformanceMarker("CanUsersOverrideScheduleMode");
			DataConverter.WriteBoolean(writer, serverSettings.CanUsersOverrideScheduleMode, proxyContext);
			proxyContext.EndPerformanceMarker("CanUsersOverrideScheduleMode");
			CheckBlockedGetProperty("DefaultCurrency", proxyContext);
			writer.WriteName("DefaultCurrency");
			proxyContext.BeginPerformanceMarker("DefaultCurrency");
			DataConverter.WriteString(writer, serverSettings.DefaultCurrency, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultCurrency");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, serverSettings.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsAutoPublishOn", proxyContext);
			writer.WriteName("IsAutoPublishOn");
			proxyContext.BeginPerformanceMarker("IsAutoPublishOn");
			DataConverter.WriteBoolean(writer, serverSettings.IsAutoPublishOn, proxyContext);
			proxyContext.EndPerformanceMarker("IsAutoPublishOn");
			CheckBlockedGetProperty("ReportingTimephasedMode", proxyContext);
			writer.WriteName("ReportingTimephasedMode");
			proxyContext.BeginPerformanceMarker("ReportingTimephasedMode");
			DataConverter.WriteString(writer, serverSettings.ReportingTimephasedMode, proxyContext);
			proxyContext.EndPerformanceMarker("ReportingTimephasedMode");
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

	private static void Update_MethodProxy(ServerSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void NotSupported_MethodProxy(ServerSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.NotSupported();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ServerSettings target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "NotSupported":
			isVoid = true;
			CheckBlockedMethod("NotSupported", proxyContext);
			NotSupported_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		if (!(target is ServerSettings serverSettings))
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
		case "AreManuallyScheduledTasksDefault":
			CheckBlockedSetProperty("AreManuallyScheduledTasksDefault", proxyContext);
			serverSettings.AreManuallyScheduledTasksDefault = node.ConvertTo<bool>();
			break;
		case "AreManuallyScheduledTasksPublishedToTeamMember":
			CheckBlockedSetProperty("AreManuallyScheduledTasksPublishedToTeamMember", proxyContext);
			serverSettings.AreManuallyScheduledTasksPublishedToTeamMember = node.ConvertTo<bool>();
			break;
		case "CanUsersOverrideScheduleMode":
			CheckBlockedSetProperty("CanUsersOverrideScheduleMode", proxyContext);
			serverSettings.CanUsersOverrideScheduleMode = node.ConvertTo<bool>();
			break;
		case "DefaultCurrency":
			CheckBlockedSetProperty("DefaultCurrency", proxyContext);
			serverSettings.DefaultCurrency = node.ConvertTo<string>();
			break;
		case "IsAutoPublishOn":
			CheckBlockedSetProperty("IsAutoPublishOn", proxyContext);
			serverSettings.IsAutoPublishOn = node.ConvertTo<bool>();
			break;
		case "ReportingTimephasedMode":
			CheckBlockedSetProperty("ReportingTimephasedMode", proxyContext);
			serverSettings.ReportingTimephasedMode = node.ConvertTo<string>();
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
			Name = "NotSupported",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "NotSupported",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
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
			Name = "AreManuallyScheduledTasksDefault",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AreManuallyScheduledTasksDefault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AreManuallyScheduledTasksPublishedToTeamMember",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AreManuallyScheduledTasksPublishedToTeamMember",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanUsersOverrideScheduleMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanUsersOverrideScheduleMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultCurrency",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultCurrency",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "IsAutoPublishOn",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsAutoPublishOn",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReportingTimephasedMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ReportingTimephasedMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
