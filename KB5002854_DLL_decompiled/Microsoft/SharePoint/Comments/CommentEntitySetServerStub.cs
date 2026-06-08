using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments;

[ServerStub(typeof(CommentEntitySet), TargetTypeId = "{cd5f0978-e82f-4c1e-80fa-e23ecc819c17}")]
internal class CommentEntitySetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{cd5f0978-e82f-4c1e-80fa-e23ecc819c17}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(CommentEntitySet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Comments.CommentEntitySet";

	protected override Type CollectionChildItemType => typeof(CommentEntity);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "AddComment";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static CommentEntity GetById_MethodProxy(CommentEntitySet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetById(num);
	}

	private static CommentEntity AddComment_MethodProxy(CommentEntitySet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		CommentInformation val = DataConverter.GetObject<CommentInformation>(argument, proxyContext);
		return target.AddComment(val);
	}

	private static bool DeleteAll_MethodProxy(CommentEntitySet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteAll();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommentEntitySet val = (CommentEntitySet)((target is CommentEntitySet) ? target : null);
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
		case "AddComment":
			isVoid = false;
			CheckBlockedMethod("AddComment", proxyContext);
			return AddComment_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAll":
			isVoid = false;
			CheckBlockedMethod("DeleteAll", proxyContext);
			return DeleteAll_MethodProxy(val, xmlargs, proxyContext);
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

	private static CommentEntity GetById_MethodProxy(CommentEntitySet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetById(num);
	}

	private static CommentEntity AddComment_MethodProxy(CommentEntitySet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		CommentInformation val = argument.ConvertTo<CommentInformation>();
		return target.AddComment(val);
	}

	private static bool DeleteAll_MethodProxy(CommentEntitySet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteAll();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommentEntitySet val = (CommentEntitySet)((target is CommentEntitySet) ? target : null);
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
		case "AddComment":
			isVoid = false;
			CheckBlockedMethod("AddComment", proxyContext);
			return AddComment_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAll":
			isVoid = false;
			CheckBlockedMethod("DeleteAll", proxyContext);
			return DeleteAll_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "AddComment",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "AddComment",
			WildcardPath = false,
			ReturnType = typeof(CommentEntity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "commentInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(CommentInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteAll",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteAll",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "GetById",
			WildcardPath = false,
			ReturnType = typeof(CommentEntity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}

	protected override RESTfulQueryResult GetRESTfulQueryResult(object target, RESTfulQuery query_)
	{
		CommentEntitySet val = (CommentEntitySet)((target is CommentEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		return val.GetCommentsQueryResult(query_);
	}
}
