using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPCheckedOutFile), TargetTypeId = "{f1ab6895-066d-4b51-86bc-afdda92e5a8c}")]
internal class SPCheckedOutFileServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "CheckedOutById", "ServerRelativePath" };

	private static string[] s_refProperties = new string[1] { "CheckedOutBy" };

	private static Guid s_targetTypeId = new Guid("{f1ab6895-066d-4b51-86bc-afdda92e5a8c}");

	protected override Type TargetType => typeof(SPCheckedOutFile);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.CheckedOutFile";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void TakeOverCheckOut_MethodProxy(SPCheckedOutFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.TakeOverCheckOut();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "TakeOverCheckOut")
		{
			isVoid = true;
			CheckBlockedMethod("TakeOverCheckOut", proxyContext);
			TakeOverCheckOut_MethodProxy(val, xmlargs, proxyContext);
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
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CheckedOutBy":
			CheckBlockedGetProperty("CheckedOutBy", proxyContext);
			return val.CheckedOutBy;
		case "CheckedOutById":
			CheckBlockedGetProperty("CheckedOutById", proxyContext);
			return val.CheckedOutById;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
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
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CheckedOutBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckedOutBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CheckedOutBy, field.ObjectQuery, proxyContext);
			break;
		case "CheckedOutById":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckedOutById", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.CheckedOutById, proxyContext);
			break;
		case "ServerRelativePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CheckedOutById", proxyContext);
			writer.WriteName("CheckedOutById");
			proxyContext.BeginPerformanceMarker("CheckedOutById");
			DataConverter.WriteInt32(writer, val.CheckedOutById, proxyContext);
			proxyContext.EndPerformanceMarker("CheckedOutById");
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			writer.WriteName("ServerRelativePath");
			proxyContext.BeginPerformanceMarker("ServerRelativePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativePath");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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

	private static void TakeOverCheckOut_MethodProxy(SPCheckedOutFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.TakeOverCheckOut();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCheckedOutFile val = (SPCheckedOutFile)((target is SPCheckedOutFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "TakeOverCheckOut")
		{
			isVoid = true;
			CheckBlockedMethod("TakeOverCheckOut", proxyContext);
			TakeOverCheckOut_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "TakeOverCheckOut",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "TakeOverCheckOut",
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
			Name = "CheckedOutBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckedOutBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckedOutById",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CheckedOutById",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
