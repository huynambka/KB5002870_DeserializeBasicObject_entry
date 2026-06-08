using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

[ServerStub(typeof(LikesAPI), TargetTypeId = "{c9cadcf1-90f6-4391-8977-ff2fdab3b67b}")]
internal class LikesAPIServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{c9cadcf1-90f6-4391-8977-ff2fdab3b67b}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(LikesAPI);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Likes.LikesAPI";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static LikeEntitySet likedBy_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		return LikesAPI.GetLikedBy(val);
	}

	private static void Like_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		LikesAPI.Like(val);
	}

	private static void Unlike_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		LikesAPI.Unlike(val);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "likedBy":
			isVoid = false;
			CheckBlockedMethod("likedBy", proxyContext);
			return likedBy_MethodProxy(xmlargs, proxyContext);
		case "Like":
			isVoid = true;
			CheckBlockedMethod("Like", proxyContext);
			Like_MethodProxy(xmlargs, proxyContext);
			return null;
		case "Unlike":
			isVoid = true;
			CheckBlockedMethod("Unlike", proxyContext);
			Unlike_MethodProxy(xmlargs, proxyContext);
			return null;
		default:
			throw new ArgumentOutOfRangeException(methodName);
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

	private static LikeEntitySet likedBy_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		return LikesAPI.GetLikedBy(val);
	}

	private static void Like_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		LikesAPI.Like(val);
	}

	private static void Unlike_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		LikesAPI.Unlike(val);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "likedBy":
			isVoid = false;
			CheckBlockedMethod("likedBy", proxyContext);
			return likedBy_MethodProxy(xmlargs, proxyContext);
		case "Like":
			isVoid = true;
			CheckBlockedMethod("Like", proxyContext);
			Like_MethodProxy(xmlargs, proxyContext);
			return null;
		case "Unlike":
			isVoid = true;
			CheckBlockedMethod("Unlike", proxyContext);
			Unlike_MethodProxy(xmlargs, proxyContext);
			return null;
		default:
			throw new ArgumentOutOfRangeException(methodName);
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
			Name = "Like",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Like",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "likedBy",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetLikedBy",
			WildcardPath = false,
			ReturnType = typeof(LikeEntitySet),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Unlike",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Unlike",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
