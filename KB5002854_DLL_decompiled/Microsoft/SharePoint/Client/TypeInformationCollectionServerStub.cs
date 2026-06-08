using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ServerStub(typeof(TypeInformationCollection), TargetTypeId = "{96723ea8-45d5-47b6-909b-8f0a9f6dc98c}")]
internal class TypeInformationCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{96723ea8-45d5-47b6-909b-8f0a9f6dc98c}");

	protected internal override Type TargetType => typeof(TypeInformationCollection);

	protected internal override Guid TargetTypeId => s_targetTypeId;

	protected internal override string TargetTypeScriptClientFullName => "SP.TypeInformationCollection";

	protected internal override Type CollectionChildItemType => typeof(TypeInformation);

	protected internal override bool IsClientObjectCollection => true;

	protected internal override string CollectionIndexerMethodName => "GetByName";

	protected internal override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static TypeInformation GetByName_MethodProxy(TypeInformationCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string name = DataConverter.ToString(argument, proxyContext);
		return target.GetByName(name);
	}

	protected internal override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TypeInformationCollection target2))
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

	private static TypeInformation GetByName_MethodProxy(TypeInformationCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string name = argument.ConvertTo<string>();
		return target.GetByName(name);
	}

	protected internal override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TypeInformationCollection target2))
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
			ReturnType = typeof(TypeInformation),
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
