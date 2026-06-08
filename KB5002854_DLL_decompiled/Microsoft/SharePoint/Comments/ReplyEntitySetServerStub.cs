using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments;

[ServerStub(typeof(ReplyEntitySet), TargetTypeId = "{654cf8e5-c667-46b8-8779-af0d82828c65}")]
internal class ReplyEntitySetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{654cf8e5-c667-46b8-8779-af0d82828c65}");

	protected override Type TargetType => typeof(ReplyEntitySet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Comments.ReplyEntitySet";

	protected override Type CollectionChildItemType => typeof(CommentEntity);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionCreateEntityMethodName => "AddReply";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static CommentEntity AddReply_MethodProxy(ReplyEntitySet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		CommentInformation val = DataConverter.GetObject<CommentInformation>(argument, proxyContext);
		return target.AddReply(val);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ReplyEntitySet val = (ReplyEntitySet)((target is ReplyEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "AddReply")
		{
			isVoid = false;
			CheckBlockedMethod("AddReply", proxyContext);
			return AddReply_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		ReplyEntitySet val = (ReplyEntitySet)((target is ReplyEntitySet) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.UrlPath;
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

	private static CommentEntity AddReply_MethodProxy(ReplyEntitySet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		CommentInformation val = argument.ConvertTo<CommentInformation>();
		return target.AddReply(val);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ReplyEntitySet val = (ReplyEntitySet)((target is ReplyEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "AddReply")
		{
			isVoid = false;
			CheckBlockedMethod("AddReply", proxyContext);
			return AddReply_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "AddReply",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "AddReply",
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
	}

	protected override RESTfulQueryResult GetRESTfulQueryResult(object target, RESTfulQuery query_)
	{
		ReplyEntitySet val = (ReplyEntitySet)((target is ReplyEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		return val.GetCommentsQueryResult(query_);
	}
}
