using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFolderCollection), TargetTypeId = "{b6b425aa-9e17-4205-a4aa-b82c2c3f884d}")]
internal class SPFolderCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{b6b425aa-9e17-4205-a4aa-b82c2c3f884d}");

	protected override Type TargetType => typeof(SPFolderCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FolderCollection";

	protected override Type CollectionChildItemType => typeof(SPFolder);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByUrl";

	protected override string CollectionCreateEntityMethodName => "Create";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFolder GetByUrl_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetByUrl_Client(text);
	}

	private static SPFolder GetByPath_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetByPath_Client(val);
	}

	private static SPFolder Add_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.Add(text);
	}

	private static SPFolder AddUsingPath_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolderCreationInformation val2 = DataConverter.GetObject<SPFolderCreationInformation>(argument, proxyContext);
		return target.Add(val, val2);
	}

	private static SPFolder AddWithOverwrite_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.AddWithOverwrite(text, flag);
	}

	private static SPFolder Create_MethodProxy(SPFolderCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFolderEntityData val = DataConverter.GetObject<SPFolderEntityData>(argument, proxyContext);
		return target.Create_Client(val);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolderCollection val = (SPFolderCollection)((target is SPFolderCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByUrl":
			isVoid = false;
			CheckBlockedMethod("GetByUrl", proxyContext);
			return GetByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPath":
			isVoid = false;
			CheckBlockedMethod("GetByPath", proxyContext);
			return GetByPath_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddUsingPath", proxyContext);
			return AddUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "AddWithOverwrite":
			isVoid = false;
			CheckBlockedMethod("AddWithOverwrite", proxyContext);
			return AddWithOverwrite_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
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

	protected override void OnQuerying(object target, ClientQuery query, ClientQuery childItemQuery)
	{
		SPFolderCollection val = (SPFolderCollection)((target is SPFolderCollection) ? target : null);
		if (val != null)
		{
			val.OnQuerying(query, childItemQuery);
		}
	}

	protected override void OnRESTfulQuerying(object target, RESTfulQuery query)
	{
		SPFolderCollection val = (SPFolderCollection)((target is SPFolderCollection) ? target : null);
		if (val != null)
		{
			val.OnRESTfulQuerying(query);
		}
	}

	private static SPFolder GetByUrl_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetByUrl_Client(text);
	}

	private static SPFolder GetByPath_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetByPath_Client(val);
	}

	private static SPFolder Add_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.Add(text);
	}

	private static SPFolder AddUsingPath_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolderCreationInformation val2 = argument.ConvertTo<SPFolderCreationInformation>();
		return target.Add(val, val2);
	}

	private static SPFolder AddWithOverwrite_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return target.AddWithOverwrite(text, flag);
	}

	private static SPFolder Create_MethodProxy(SPFolderCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFolderEntityData val = argument.ConvertTo<SPFolderEntityData>();
		return target.Create_Client(val);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolderCollection val = (SPFolderCollection)((target is SPFolderCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByUrl":
			isVoid = false;
			CheckBlockedMethod("GetByUrl", proxyContext);
			return GetByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPath":
			isVoid = false;
			CheckBlockedMethod("GetByPath", proxyContext);
			return GetByPath_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddUsingPath", proxyContext);
			return AddUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "AddWithOverwrite":
			isVoid = false;
			CheckBlockedMethod("AddWithOverwrite", proxyContext);
			return AddWithOverwrite_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "Add",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Add",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Add",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPFolderCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddWithOverwrite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddWithOverwrite",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "overwrite",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Create",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Create_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolderEntityData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByPath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByPath_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByUrl_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
