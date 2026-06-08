using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(RichSharing), TargetTypeId = "{8505b9a3-ad00-4f95-bb10-8ce96f2090f6}")]
internal class RichSharingServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{8505b9a3-ad00-4f95-bb10-8ce96f2090f6}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(RichSharing);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.RichSharing";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void SharePageByEmail_MethodProxy(RichSharing target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		target.SharePageByEmail(text, text2, array);
	}

	private static void ShareSiteByEmail_MethodProxy(RichSharing target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SiteSharingEmailContext val = DataConverter.GetObject<SiteSharingEmailContext>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		target.ShareSiteByEmail(val, array);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		RichSharing val = (RichSharing)((target is RichSharing) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SharePageByEmail":
			isVoid = true;
			CheckBlockedMethod("SharePageByEmail", proxyContext);
			SharePageByEmail_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ShareSiteByEmail":
			isVoid = true;
			CheckBlockedMethod("ShareSiteByEmail", proxyContext);
			ShareSiteByEmail_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static RichSharing RichSharing_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new RichSharing();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return RichSharing_ConProxy(xmlargs, proxyContext);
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

	private static void SharePageByEmail_MethodProxy(RichSharing target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string[] array = argument.ConvertTo<string[]>();
		target.SharePageByEmail(text, text2, array);
	}

	private static void ShareSiteByEmail_MethodProxy(RichSharing target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SiteSharingEmailContext val = argument.ConvertTo<SiteSharingEmailContext>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string[] array = argument.ConvertTo<string[]>();
		target.ShareSiteByEmail(val, array);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		RichSharing val = (RichSharing)((target is RichSharing) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SharePageByEmail":
			isVoid = true;
			CheckBlockedMethod("SharePageByEmail", proxyContext);
			SharePageByEmail_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ShareSiteByEmail":
			isVoid = true;
			CheckBlockedMethod("ShareSiteByEmail", proxyContext);
			ShareSiteByEmail_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static RichSharing RichSharing_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new RichSharing();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return RichSharing_ConProxy(xmlargs, proxyContext);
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
			Name = ".ctor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "SharePageByEmail",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SharePageByEmail",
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
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "message",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "recipientEmails",
			RESTfulParameterSource = RESTfulParameterSource.Body,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ShareSiteByEmail",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ShareSiteByEmail",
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
			Name = "siteSharingEmailContext",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SiteSharingEmailContext),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "recipientEmails",
			RESTfulParameterSource = RESTfulParameterSource.Body,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
