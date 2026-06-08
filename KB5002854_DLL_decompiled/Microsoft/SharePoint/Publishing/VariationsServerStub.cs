using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(Variations), TargetTypeId = "{1339cd8a-5dc8-4932-9bb3-32a5bc2c0d48}")]
internal class VariationsServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{1339cd8a-5dc8-4932-9bb3-32a5bc2c0d48}");

	protected override Type TargetType => typeof(Variations);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Variations";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static ReadOnlyCollection<VariationLabel> GetLabels_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return Variations.GetLabels();
	}

	private static string GetPeerUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return Variations.GetPeerUrl(text, text2);
	}

	private static void UpdateListItems_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		int[] array = DataConverter.ToInt32Array(argument, proxyContext);
		Variations.UpdateListItems(guid, array);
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
		case "GetLabels":
			isVoid = false;
			CheckBlockedMethod("GetLabels", proxyContext);
			return GetLabels_MethodProxy(xmlargs, proxyContext);
		case "GetPeerUrl":
			isVoid = false;
			CheckBlockedMethod("GetPeerUrl", proxyContext);
			return GetPeerUrl_MethodProxy(xmlargs, proxyContext);
		case "UpdateListItems":
			isVoid = true;
			CheckBlockedMethod("UpdateListItems", proxyContext);
			UpdateListItems_MethodProxy(xmlargs, proxyContext);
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

	private static ReadOnlyCollection<VariationLabel> GetLabels_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return Variations.GetLabels();
	}

	private static string GetPeerUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return Variations.GetPeerUrl(text, text2);
	}

	private static void UpdateListItems_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		int[] array = argument.ConvertTo<int[]>();
		Variations.UpdateListItems(guid, array);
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
		case "GetLabels":
			isVoid = false;
			CheckBlockedMethod("GetLabels", proxyContext);
			return GetLabels_MethodProxy(xmlargs, proxyContext);
		case "GetPeerUrl":
			isVoid = false;
			CheckBlockedMethod("GetPeerUrl", proxyContext);
			return GetPeerUrl_MethodProxy(xmlargs, proxyContext);
		case "UpdateListItems":
			isVoid = true;
			CheckBlockedMethod("UpdateListItems", proxyContext);
			UpdateListItems_MethodProxy(xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "GetLabels",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetLabels",
			WildcardPath = false,
			ReturnType = typeof(ReadOnlyCollection<VariationLabel>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetPeerUrl",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetPeerUrl",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "currentUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "labelTitle",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateListItems",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "UpdateListItems",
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
			Name = "listId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemIds",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
