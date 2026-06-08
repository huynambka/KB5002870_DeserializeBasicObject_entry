using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.Runtime;

[ServerStub(typeof(AbstractEntityInstance), TargetTypeId = "{c75b5d2d-1e0c-41e2-89d1-a3b6016ac9ce}")]
internal class AbstractEntityInstanceServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{c75b5d2d-1e0c-41e2-89d1-a3b6016ac9ce}");

	protected override Type TargetType => typeof(AbstractEntityInstance);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Runtime.EntityInstance";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetFieldValue_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = DataConverter.ToObject(argument, proxyContext);
		target.SetFieldValue_Client(text, obj);
	}

	private static void CreateInstance_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		target.CreateInstance_Client(text, text2);
	}

	private static void CreateCollectionInstance_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.CreateCollectionInstance_Client(text, num);
	}

	private static Identity GetIdentity_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentity();
	}

	private static void DeleteObject_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void FromXml_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		((AbstractInstance)target).FromXml(text);
	}

	private static string ToXml_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return ((AbstractInstance)target).ToXml();
	}

	private static object GetFieldValue_MethodProxy(AbstractEntityInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFieldValue_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AbstractEntityInstance val = (AbstractEntityInstance)((target is AbstractEntityInstance) ? target : null);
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
		case "CreateInstance":
			isVoid = true;
			CheckBlockedMethod("CreateInstance", proxyContext);
			CreateInstance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateCollectionInstance":
			isVoid = true;
			CheckBlockedMethod("CreateCollectionInstance", proxyContext);
			CreateCollectionInstance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetIdentity":
			isVoid = false;
			CheckBlockedMethod("GetIdentity", proxyContext);
			return GetIdentity_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "FromXml":
			isVoid = true;
			CheckBlockedMethod("FromXml", proxyContext);
			FromXml_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ToXml":
			isVoid = false;
			CheckBlockedMethod("ToXml", proxyContext);
			return ToXml_MethodProxy(val, xmlargs, proxyContext);
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		AbstractEntityInstance val = (AbstractEntityInstance)((target is AbstractEntityInstance) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "4da630b6-36c5-4f55-8e01-5cd40e96104d:" + val.CanonicalId;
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
		AbstractEntityInstance val = (AbstractEntityInstance)((target is AbstractEntityInstance) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.fieldNames_Client;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		AbstractEntityInstance val = (AbstractEntityInstance)((target is AbstractEntityInstance) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.GetFieldValue_Client(fieldName);
	}

	private static void SetFieldValue_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = argument.ConvertTo<object>();
		target.SetFieldValue_Client(text, obj);
	}

	private static void CreateInstance_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		target.CreateInstance_Client(text, text2);
	}

	private static void CreateCollectionInstance_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		target.CreateCollectionInstance_Client(text, num);
	}

	private static Identity GetIdentity_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentity();
	}

	private static void DeleteObject_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void FromXml_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		((AbstractInstance)target).FromXml(text);
	}

	private static string ToXml_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return ((AbstractInstance)target).ToXml();
	}

	private static object GetFieldValue_MethodProxy(AbstractEntityInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFieldValue_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AbstractEntityInstance val = (AbstractEntityInstance)((target is AbstractEntityInstance) ? target : null);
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
		case "CreateInstance":
			isVoid = true;
			CheckBlockedMethod("CreateInstance", proxyContext);
			CreateInstance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateCollectionInstance":
			isVoid = true;
			CheckBlockedMethod("CreateCollectionInstance", proxyContext);
			CreateCollectionInstance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetIdentity":
			isVoid = false;
			CheckBlockedMethod("GetIdentity", proxyContext);
			return GetIdentity_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "FromXml":
			isVoid = true;
			CheckBlockedMethod("FromXml", proxyContext);
			FromXml_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ToXml":
			isVoid = false;
			CheckBlockedMethod("ToXml", proxyContext);
			return ToXml_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "CreateCollectionInstance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateCollectionInstance_Client",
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
			Name = "fieldDotNotation",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "size",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateInstance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateInstance_Client",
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
			Name = "fieldInstanceDotNotation",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldDotNotation",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "FromXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FromXml",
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
			Name = "xml",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetFieldValue_Client",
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
			Name = "fieldDotNotation",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetIdentity",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetIdentity",
			WildcardPath = false,
			ReturnType = typeof(Identity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "SetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetFieldValue_Client",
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
			Name = "fieldDotNotation",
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
		yield return new MethodInformation
		{
			Name = "ToXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ToXml",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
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
			IsBeta = false
		};
	}
}
