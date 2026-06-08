using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SharePointHomeServiceManager), TargetTypeId = "{f99172b0-755c-4c90-a30a-1a216dd51803}")]
internal class SharePointHomeServiceManagerServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{f99172b0-755c-4c90-a30a-1a216dd51803}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharePointHomeServiceManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SharePointHomeServiceManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static AcronymInformation[] GetAcronymsAndColors_MethodProxy(SharePointHomeServiceManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TextValueWithLanguage[] objectArray = DataConverter.GetObjectArray<TextValueWithLanguage>(argument, proxyContext);
		return target.GetAcronymsAndColors(objectArray);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharePointHomeServiceManager val = (SharePointHomeServiceManager)((target is SharePointHomeServiceManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetAcronymsAndColors")
		{
			isVoid = false;
			CheckBlockedMethod("GetAcronymsAndColors", proxyContext);
			return GetAcronymsAndColors_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static SharePointHomeServiceManager SharePointHomeServiceManager_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new SharePointHomeServiceManager();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SharePointHomeServiceManager_ConProxy(xmlargs, proxyContext);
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

	private static AcronymInformation[] GetAcronymsAndColors_MethodProxy(SharePointHomeServiceManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TextValueWithLanguage[] array = argument.ConvertTo<TextValueWithLanguage[]>();
		return target.GetAcronymsAndColors(array);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharePointHomeServiceManager val = (SharePointHomeServiceManager)((target is SharePointHomeServiceManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetAcronymsAndColors")
		{
			isVoid = false;
			CheckBlockedMethod("GetAcronymsAndColors", proxyContext);
			return GetAcronymsAndColors_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static SharePointHomeServiceManager SharePointHomeServiceManager_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new SharePointHomeServiceManager();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SharePointHomeServiceManager_ConProxy(xmlargs, proxyContext);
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
			Name = "GetAcronymsAndColors",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAcronymsAndColors",
			WildcardPath = false,
			ReturnType = typeof(AcronymInformation[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "labels",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TextValueWithLanguage[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
