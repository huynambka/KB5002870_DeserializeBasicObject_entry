using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPUserCollection), TargetTypeId = "{e090781e-8899-4672-9b3d-a78f49fad19d}")]
internal class SPUserCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{e090781e-8899-4672-9b3d-a78f49fad19d}");

	protected override Type TargetType => typeof(SPUserCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.UserCollection";

	protected override Type CollectionChildItemType => typeof(SPUser);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByLoginName";

	protected override string CollectionCreateEntityMethodName => "Create";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPUser GetById_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetByID(num);
	}

	private static SPUser GetByEmail_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetByEmail(text);
	}

	private static void RemoveByLoginName_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Remove(text);
	}

	private static void RemoveById_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.RemoveByID(num);
	}

	private static void Remove_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUser val = DataConverter.GetObject<SPUser>(argument, proxyContext);
		target.Remove(val);
	}

	private static SPUser Add_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUserCreationInformation val = DataConverter.GetObject<SPUserCreationInformation>(argument, proxyContext);
		return target.Add(val);
	}

	private static SPUser AddUser_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUser val = DataConverter.GetObject<SPUser>(argument, proxyContext);
		return target.AddUser_Client(val);
	}

	private static SPUser Create_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUserEntityData val = DataConverter.GetObject<SPUserEntityData>(argument, proxyContext);
		return target.CreateUser_Client(val);
	}

	private static SPUser GetByLoginName_MethodProxy(SPUserCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target[text];
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCollection val = (SPUserCollection)((target is SPUserCollection) ? target : null);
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
		case "GetByEmail":
			isVoid = false;
			CheckBlockedMethod("GetByEmail", proxyContext);
			return GetByEmail_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveByLoginName":
			isVoid = true;
			CheckBlockedMethod("RemoveByLoginName", proxyContext);
			RemoveByLoginName_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveById":
			isVoid = true;
			CheckBlockedMethod("RemoveById", proxyContext);
			RemoveById_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddUser":
			isVoid = false;
			CheckBlockedMethod("AddUser", proxyContext);
			return AddUser_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "GetByLoginName":
			isVoid = false;
			CheckBlockedMethod("GetByLoginName", proxyContext);
			return GetByLoginName_MethodProxy(val, xmlargs, proxyContext);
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

	private static SPUser GetById_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetByID(num);
	}

	private static SPUser GetByEmail_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetByEmail(text);
	}

	private static void RemoveByLoginName_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Remove(text);
	}

	private static void RemoveById_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		target.RemoveByID(num);
	}

	private static void Remove_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUser val = argument.ConvertTo<SPUser>();
		target.Remove(val);
	}

	private static SPUser Add_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUserCreationInformation val = argument.ConvertTo<SPUserCreationInformation>();
		return target.Add(val);
	}

	private static SPUser AddUser_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUser val = argument.ConvertTo<SPUser>();
		return target.AddUser_Client(val);
	}

	private static SPUser Create_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPUserEntityData val = argument.ConvertTo<SPUserEntityData>();
		return target.CreateUser_Client(val);
	}

	private static SPUser GetByLoginName_MethodProxy(SPUserCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target[text];
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCollection val = (SPUserCollection)((target is SPUserCollection) ? target : null);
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
		case "GetByEmail":
			isVoid = false;
			CheckBlockedMethod("GetByEmail", proxyContext);
			return GetByEmail_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveByLoginName":
			isVoid = true;
			CheckBlockedMethod("RemoveByLoginName", proxyContext);
			RemoveByLoginName_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveById":
			isVoid = true;
			CheckBlockedMethod("RemoveById", proxyContext);
			RemoveById_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddUser":
			isVoid = false;
			CheckBlockedMethod("AddUser", proxyContext);
			return AddUser_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "GetByLoginName":
			isVoid = false;
			CheckBlockedMethod("GetByLoginName", proxyContext);
			return GetByLoginName_MethodProxy(val, xmlargs, proxyContext);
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
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Add",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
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
			ParameterType = typeof(SPUserCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddUser",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "AddUser_Client",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "user",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPUser),
			ParameterODataType = ODataType.Invalid,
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
			OriginalName = "CreateUser_Client",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userEntityData",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPUserEntityData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByEmail",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByEmail",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "emailAddress",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByID",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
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
		item = new MethodInformation
		{
			Name = "GetByLoginName",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "get_Item",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "loginName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Remove",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Remove",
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
			Name = "user",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPUser),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveById",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RemoveByID",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveByLoginName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Remove",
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
			Name = "loginName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
