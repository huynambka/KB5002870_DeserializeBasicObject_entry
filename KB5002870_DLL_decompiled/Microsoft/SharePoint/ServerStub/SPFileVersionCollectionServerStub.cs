using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFileVersionCollection), TargetTypeId = "{3826e282-67a6-4861-88fb-474e8aac897b}")]
internal class SPFileVersionCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{3826e282-67a6-4861-88fb-474e8aac897b}");

	protected override Type TargetType => typeof(SPFileVersionCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FileVersionCollection";

	protected override Type CollectionChildItemType => typeof(SPFileVersion);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFileVersion GetById_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetVersionFromID(num);
	}

	private static void DeleteByID_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.DeleteByID(num);
	}

	private static void RecycleByID_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.RecycleByID(num);
	}

	private static void DeleteByLabel_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.DeleteByLabel(text);
	}

	private static void RecycleByLabel_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.RecycleByLabel(text);
	}

	private static void DeleteAll_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RestoreByLabel_MethodProxy(SPFileVersionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.RestoreByLabel(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersionCollection val = (SPFileVersionCollection)((target is SPFileVersionCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteByID":
			isVoid = true;
			CheckBlockedMethod("DeleteByID", proxyContext);
			DeleteByID_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RecycleByID":
			isVoid = true;
			CheckBlockedMethod("RecycleByID", proxyContext);
			RecycleByID_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteByLabel":
			isVoid = true;
			CheckBlockedMethod("DeleteByLabel", proxyContext);
			DeleteByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RecycleByLabel":
			isVoid = true;
			CheckBlockedMethod("RecycleByLabel", proxyContext);
			RecycleByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAll":
			isVoid = true;
			CheckBlockedMethod("DeleteAll", proxyContext);
			DeleteAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestoreByLabel":
			isVoid = true;
			CheckBlockedMethod("RestoreByLabel", proxyContext);
			RestoreByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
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

	private static SPFileVersion GetById_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetVersionFromID(num);
	}

	private static void DeleteByID_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		target.DeleteByID(num);
	}

	private static void RecycleByID_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		target.RecycleByID(num);
	}

	private static void DeleteByLabel_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.DeleteByLabel(text);
	}

	private static void RecycleByLabel_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.RecycleByLabel(text);
	}

	private static void DeleteAll_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RestoreByLabel_MethodProxy(SPFileVersionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.RestoreByLabel(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersionCollection val = (SPFileVersionCollection)((target is SPFileVersionCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteByID":
			isVoid = true;
			CheckBlockedMethod("DeleteByID", proxyContext);
			DeleteByID_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RecycleByID":
			isVoid = true;
			CheckBlockedMethod("RecycleByID", proxyContext);
			RecycleByID_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteByLabel":
			isVoid = true;
			CheckBlockedMethod("DeleteByLabel", proxyContext);
			DeleteByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RecycleByLabel":
			isVoid = true;
			CheckBlockedMethod("RecycleByLabel", proxyContext);
			RecycleByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAll":
			isVoid = true;
			CheckBlockedMethod("DeleteAll", proxyContext);
			DeleteAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestoreByLabel":
			isVoid = true;
			CheckBlockedMethod("RestoreByLabel", proxyContext);
			RestoreByLabel_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		yield return new MethodInformation
		{
			Name = "DeleteAll",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAll",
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
			Name = "DeleteByID",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteByID",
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
			Name = "vid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteByLabel",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteByLabel",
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
			Name = "versionlabel",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetVersionFromID",
			WildcardPath = false,
			ReturnType = typeof(SPFileVersion),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "versionid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RecycleByID",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RecycleByID",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "vid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RecycleByLabel",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RecycleByLabel",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "versionlabel",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RestoreByLabel",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RestoreByLabel",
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
			Name = "versionlabel",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
