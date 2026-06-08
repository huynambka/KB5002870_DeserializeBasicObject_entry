using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPPropertyValues), TargetTypeId = "{3973524d-2d5a-4683-aa39-38a2acc6e63c}")]
internal class SPPropertyValuesServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{3973524d-2d5a-4683-aa39-38a2acc6e63c}");

	protected override Type TargetType => typeof(SPPropertyValues);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.PropertyValues";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetFieldValue_MethodProxy(SPPropertyValues target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = DataConverter.ToObject(argument, proxyContext);
		target.SetFieldValue(text, obj);
	}

	private static object GetFieldValue_MethodProxy(SPPropertyValues target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFieldValue(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPropertyValues val = (SPPropertyValues)((target is SPPropertyValues) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetFieldValue", proxyContext);
			SetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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

	protected override string[] GetExpandoFieldNames(object target)
	{
		SPPropertyValues val = (SPPropertyValues)((target is SPPropertyValues) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.FieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		SPPropertyValues val = (SPPropertyValues)((target is SPPropertyValues) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.GetFieldValue(fieldName);
	}

	private static void SetFieldValue_MethodProxy(SPPropertyValues target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = argument.ConvertTo<object>();
		target.SetFieldValue(text, obj);
	}

	private static object GetFieldValue_MethodProxy(SPPropertyValues target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFieldValue(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPropertyValues val = (SPPropertyValues)((target is SPPropertyValues) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetFieldValue", proxyContext);
			SetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		MethodInformation item = new MethodInformation
		{
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetFieldValue",
			WildcardPath = false,
			ReturnType = typeof(object),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetFieldValue",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
