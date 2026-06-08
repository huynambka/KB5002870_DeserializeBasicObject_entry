using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(UserPermissionCollection), TargetTypeId = "{021936c7-841f-4156-b122-11a02b7d092d}")]
internal class UserPermissionCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{021936c7-841f-4156-b122-11a02b7d092d}");

	protected override Type TargetType => typeof(UserPermissionCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.UserPermissionCollection";

	protected override Type CollectionChildItemType => typeof(UserPermission);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByName";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static UserPermission GetByName_MethodProxy(UserPermissionCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string name = DataConverter.ToString(argument, proxyContext);
		return target.GetByName(name);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is UserPermissionCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetByName")
		{
			isVoid = false;
			CheckBlockedMethod("GetByName", proxyContext);
			return GetByName_MethodProxy(target2, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is UserPermissionCollection userPermissionCollection))
		{
			return null;
		}
		return userPermissionCollection.UrlPath;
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

	private static UserPermission GetByName_MethodProxy(UserPermissionCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string name = argument.ConvertTo<string>();
		return target.GetByName(name);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is UserPermissionCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetByName")
		{
			isVoid = false;
			CheckBlockedMethod("GetByName", proxyContext);
			return GetByName_MethodProxy(target2, xmlargs, proxyContext);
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
		MethodInformation item = new MethodInformation
		{
			Name = "GetByName",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "GetByName",
			WildcardPath = false,
			ReturnType = typeof(UserPermission),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
