using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[ServerStub(typeof(ExternalSubscriptionStore), TargetTypeId = "{b5d4dfa9-e948-4068-a32b-012eea5a1a61}")]
internal class ExternalSubscriptionStoreServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{b5d4dfa9-e948-4068-a32b-012eea5a1a61}");

	protected override Type TargetType => typeof(ExternalSubscriptionStore);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Infrastructure.ExternalSubscriptionStore";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void IndexStore_MethodProxy(ExternalSubscriptionStore target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.IndexStore();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ExternalSubscriptionStore val = (ExternalSubscriptionStore)((target is ExternalSubscriptionStore) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "IndexStore")
		{
			isVoid = true;
			CheckBlockedMethod("IndexStore", proxyContext);
			IndexStore_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static ExternalSubscriptionStore ExternalSubscriptionStore_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return new ExternalSubscriptionStore(val);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return ExternalSubscriptionStore_ConProxy(xmlargs, proxyContext);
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

	private static void IndexStore_MethodProxy(ExternalSubscriptionStore target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.IndexStore();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ExternalSubscriptionStore val = (ExternalSubscriptionStore)((target is ExternalSubscriptionStore) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "IndexStore")
		{
			isVoid = true;
			CheckBlockedMethod("IndexStore", proxyContext);
			IndexStore_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static ExternalSubscriptionStore ExternalSubscriptionStore_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return new ExternalSubscriptionStore(val);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return ExternalSubscriptionStore_ConProxy(xmlargs, proxyContext);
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
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "IndexStore",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IndexStore",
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
