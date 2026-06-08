using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(EnterpriseResourceCostRate), TargetTypeId = "{91925b3f-d6e3-4a92-9f70-909cef4de6d8}")]
internal class EnterpriseResourceCostRateServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "CostPerUse", "EffectiveStarting", "EffectiveUntil", "OvertimeRate", "StandardRate" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{91925b3f-d6e3-4a92-9f70-909cef4de6d8}");

	protected override Type TargetType => typeof(EnterpriseResourceCostRate);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseResourceCostRate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "RestfulDelete";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static bool DeleteObject_MethodProxy(EnterpriseResourceCostRate target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	private static void RestfulDelete_MethodProxy(EnterpriseResourceCostRate target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RestfulDelete();
	}

	private static void RESTfulUpdate_MethodProxy(EnterpriseResourceCostRate target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCostRate target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
		case "RestfulDelete":
			isVoid = true;
			CheckBlockedMethod("RestfulDelete", proxyContext);
			RestfulDelete_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CostPerUse":
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			return enterpriseResourceCostRate.CostPerUse;
		case "EffectiveStarting":
			CheckBlockedGetProperty("EffectiveStarting", proxyContext);
			return enterpriseResourceCostRate.EffectiveStarting;
		case "EffectiveUntil":
			CheckBlockedGetProperty("EffectiveUntil", proxyContext);
			return enterpriseResourceCostRate.EffectiveUntil;
		case "OvertimeRate":
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			return enterpriseResourceCostRate.OvertimeRate;
		case "StandardRate":
			CheckBlockedGetProperty("StandardRate", proxyContext);
			return enterpriseResourceCostRate.StandardRate;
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
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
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
		case "CostPerUse":
			CheckBlockedSetProperty("CostPerUse", proxyContext);
			enterpriseResourceCostRate.CostPerUse = DataConverter.ToDouble(node, proxyContext);
			break;
		case "OvertimeRate":
			CheckBlockedSetProperty("OvertimeRate", proxyContext);
			enterpriseResourceCostRate.OvertimeRate = DataConverter.ToDouble(node, proxyContext);
			break;
		case "StandardRate":
			CheckBlockedSetProperty("StandardRate", proxyContext);
			enterpriseResourceCostRate.StandardRate = DataConverter.ToDouble(node, proxyContext);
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
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CostPerUse":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.CostPerUse, proxyContext);
			break;
		case "EffectiveStarting":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveStarting", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResourceCostRate.EffectiveStarting, proxyContext);
			break;
		case "EffectiveUntil":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveUntil", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResourceCostRate.EffectiveUntil, proxyContext);
			break;
		case "OvertimeRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.OvertimeRate, proxyContext);
			break;
		case "StandardRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StandardRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.StandardRate, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseResourceCostRate enterpriseResourceCostRate)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			writer.WriteName("CostPerUse");
			proxyContext.BeginPerformanceMarker("CostPerUse");
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.CostPerUse, proxyContext);
			proxyContext.EndPerformanceMarker("CostPerUse");
			CheckBlockedGetProperty("EffectiveStarting", proxyContext);
			writer.WriteName("EffectiveStarting");
			proxyContext.BeginPerformanceMarker("EffectiveStarting");
			DataConverter.WriteDateTime(writer, enterpriseResourceCostRate.EffectiveStarting, proxyContext);
			proxyContext.EndPerformanceMarker("EffectiveStarting");
			CheckBlockedGetProperty("EffectiveUntil", proxyContext);
			writer.WriteName("EffectiveUntil");
			proxyContext.BeginPerformanceMarker("EffectiveUntil");
			DataConverter.WriteDateTime(writer, enterpriseResourceCostRate.EffectiveUntil, proxyContext);
			proxyContext.EndPerformanceMarker("EffectiveUntil");
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			writer.WriteName("OvertimeRate");
			proxyContext.BeginPerformanceMarker("OvertimeRate");
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.OvertimeRate, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeRate");
			CheckBlockedGetProperty("StandardRate", proxyContext);
			writer.WriteName("StandardRate");
			proxyContext.BeginPerformanceMarker("StandardRate");
			DataConverter.WriteDouble(writer, enterpriseResourceCostRate.StandardRate, proxyContext);
			proxyContext.EndPerformanceMarker("StandardRate");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
		{
			return null;
		}
		return "19c72bdd-e9c4-4f58-adb1-ffba267954df:" + enterpriseResourceCostRate.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
		{
			return null;
		}
		return enterpriseResourceCostRate.UrlPath;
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

	private static bool DeleteObject_MethodProxy(EnterpriseResourceCostRate target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	private static void RestfulDelete_MethodProxy(EnterpriseResourceCostRate target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RestfulDelete();
	}

	private static void RESTfulUpdate_MethodProxy(EnterpriseResourceCostRate target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCostRate target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
		case "RestfulDelete":
			isVoid = true;
			CheckBlockedMethod("RestfulDelete", proxyContext);
			RestfulDelete_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is EnterpriseResourceCostRate enterpriseResourceCostRate))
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
		case "CostPerUse":
			CheckBlockedSetProperty("CostPerUse", proxyContext);
			enterpriseResourceCostRate.CostPerUse = node.ConvertTo<double>();
			break;
		case "OvertimeRate":
			CheckBlockedSetProperty("OvertimeRate", proxyContext);
			enterpriseResourceCostRate.OvertimeRate = node.ConvertTo<double>();
			break;
		case "StandardRate":
			CheckBlockedSetProperty("StandardRate", proxyContext);
			enterpriseResourceCostRate.StandardRate = node.ConvertTo<double>();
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
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "DeleteObject",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "RestfulDelete",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RestfulDelete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "RESTfulUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RESTfulUpdate",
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
			Name = "CostPerUse",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostPerUse",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveStarting",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "EffectiveStarting",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveUntil",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "EffectiveUntil",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "OvertimeRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StandardRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "StandardRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
