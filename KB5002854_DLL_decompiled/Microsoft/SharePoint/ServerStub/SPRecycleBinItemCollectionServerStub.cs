using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRecycleBinItemCollection), TargetTypeId = "{9bfb60cf-1aca-484c-a845-5f2d4ef20865}")]
internal class SPRecycleBinItemCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{9bfb60cf-1aca-484c-a845-5f2d4ef20865}");

	protected override Type TargetType => typeof(SPRecycleBinItemCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RecycleBinItemCollection";

	protected override Type CollectionChildItemType => typeof(SPRecycleBinItem);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPRecycleBinItem GetById_MethodProxy(SPRecycleBinItemCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetItemById(guid);
	}

	private static void MoveAllToSecondStage_MethodProxy(SPRecycleBinItemCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.MoveAllToSecondStage_Client();
	}

	private static void DeleteAll_MethodProxy(SPRecycleBinItemCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RestoreAll_MethodProxy(SPRecycleBinItemCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RestoreAll();
	}

	private static void DeleteAllSecondStageItems_MethodProxy(SPRecycleBinItemCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAllSecondStageItems();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinItemCollection val = (SPRecycleBinItemCollection)((target is SPRecycleBinItemCollection) ? target : null);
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
		case "MoveAllToSecondStage":
			isVoid = true;
			CheckBlockedMethod("MoveAllToSecondStage", proxyContext);
			MoveAllToSecondStage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAll":
			isVoid = true;
			CheckBlockedMethod("DeleteAll", proxyContext);
			DeleteAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestoreAll":
			isVoid = true;
			CheckBlockedMethod("RestoreAll", proxyContext);
			RestoreAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAllSecondStageItems":
			isVoid = true;
			CheckBlockedMethod("DeleteAllSecondStageItems", proxyContext);
			DeleteAllSecondStageItems_MethodProxy(val, xmlargs, proxyContext);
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

	private static SPRecycleBinItem GetById_MethodProxy(SPRecycleBinItemCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetItemById(guid);
	}

	private static void MoveAllToSecondStage_MethodProxy(SPRecycleBinItemCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.MoveAllToSecondStage_Client();
	}

	private static void DeleteAll_MethodProxy(SPRecycleBinItemCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RestoreAll_MethodProxy(SPRecycleBinItemCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RestoreAll();
	}

	private static void DeleteAllSecondStageItems_MethodProxy(SPRecycleBinItemCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAllSecondStageItems();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinItemCollection val = (SPRecycleBinItemCollection)((target is SPRecycleBinItemCollection) ? target : null);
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
		case "MoveAllToSecondStage":
			isVoid = true;
			CheckBlockedMethod("MoveAllToSecondStage", proxyContext);
			MoveAllToSecondStage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAll":
			isVoid = true;
			CheckBlockedMethod("DeleteAll", proxyContext);
			DeleteAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestoreAll":
			isVoid = true;
			CheckBlockedMethod("RestoreAll", proxyContext);
			RestoreAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteAllSecondStageItems":
			isVoid = true;
			CheckBlockedMethod("DeleteAllSecondStageItems", proxyContext);
			DeleteAllSecondStageItems_MethodProxy(val, xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "DeleteAllSecondStageItems",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAllSecondStageItems",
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
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetItemById",
			WildcardPath = false,
			ReturnType = typeof(SPRecycleBinItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "MoveAllToSecondStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveAllToSecondStage_Client",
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
			Name = "RestoreAll",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RestoreAll",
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
