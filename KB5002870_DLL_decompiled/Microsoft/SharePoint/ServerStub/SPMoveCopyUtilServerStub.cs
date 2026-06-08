using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPMoveCopyUtil), TargetTypeId = "{c668c5ca-bbdd-435f-8008-502f3180cf20}")]
internal class SPMoveCopyUtilServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{c668c5ca-bbdd-435f-8008-502f3180cf20}");

	protected override Type TargetType => typeof(SPMoveCopyUtil);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.MoveCopyUtil";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void MoveFile_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.MoveFile(text, text2, flag, val);
	}

	private static void MoveFileByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val3 = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.MoveFile(val, val2, flag, val3);
	}

	private static void CopyFile_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.CopyFile(text, text2, flag, val);
	}

	private static void CopyFileByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val3 = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.CopyFile(val, val2, flag, val3);
	}

	private static void MoveFolder_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.MoveFolder(text, text2, val);
	}

	private static void MoveFolderByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val3 = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.MoveFolder(val, val2, val3);
	}

	private static void CopyFolder_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.CopyFolder(text, text2, val);
	}

	private static void CopyFolderByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val3 = DataConverter.GetObject<SPMoveCopyOptions>(argument, proxyContext);
		SPMoveCopyUtil.CopyFolder(val, val2, val3);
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
		case "MoveFile":
			isVoid = true;
			CheckBlockedMethod("MoveFile", proxyContext);
			MoveFile_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFileByPath":
			isVoid = true;
			CheckBlockedMethod("MoveFileByPath", proxyContext);
			MoveFileByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFile":
			isVoid = true;
			CheckBlockedMethod("CopyFile", proxyContext);
			CopyFile_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFileByPath":
			isVoid = true;
			CheckBlockedMethod("CopyFileByPath", proxyContext);
			CopyFileByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFolder":
			isVoid = true;
			CheckBlockedMethod("MoveFolder", proxyContext);
			MoveFolder_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFolderByPath":
			isVoid = true;
			CheckBlockedMethod("MoveFolderByPath", proxyContext);
			MoveFolderByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFolder":
			isVoid = true;
			CheckBlockedMethod("CopyFolder", proxyContext);
			CopyFolder_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFolderByPath":
			isVoid = true;
			CheckBlockedMethod("CopyFolderByPath", proxyContext);
			CopyFolderByPath_MethodProxy(xmlargs, proxyContext);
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

	private static void MoveFile_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.MoveFile(text, text2, flag, val);
	}

	private static void MoveFileByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val3 = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.MoveFile(val, val2, flag, val3);
	}

	private static void CopyFile_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.CopyFile(text, text2, flag, val);
	}

	private static void CopyFileByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPMoveCopyOptions val3 = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.CopyFile(val, val2, flag, val3);
	}

	private static void MoveFolder_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.MoveFolder(text, text2, val);
	}

	private static void MoveFolderByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val3 = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.MoveFolder(val, val2, val3);
	}

	private static void CopyFolder_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.CopyFolder(text, text2, val);
	}

	private static void CopyFolderByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPMoveCopyOptions val3 = argument.ConvertTo<SPMoveCopyOptions>();
		SPMoveCopyUtil.CopyFolder(val, val2, val3);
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
		case "MoveFile":
			isVoid = true;
			CheckBlockedMethod("MoveFile", proxyContext);
			MoveFile_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFileByPath":
			isVoid = true;
			CheckBlockedMethod("MoveFileByPath", proxyContext);
			MoveFileByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFile":
			isVoid = true;
			CheckBlockedMethod("CopyFile", proxyContext);
			CopyFile_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFileByPath":
			isVoid = true;
			CheckBlockedMethod("CopyFileByPath", proxyContext);
			CopyFileByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFolder":
			isVoid = true;
			CheckBlockedMethod("MoveFolder", proxyContext);
			MoveFolder_MethodProxy(xmlargs, proxyContext);
			return null;
		case "MoveFolderByPath":
			isVoid = true;
			CheckBlockedMethod("MoveFolderByPath", proxyContext);
			MoveFolderByPath_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFolder":
			isVoid = true;
			CheckBlockedMethod("CopyFolder", proxyContext);
			CopyFolder_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CopyFolderByPath":
			isVoid = true;
			CheckBlockedMethod("CopyFolderByPath", proxyContext);
			CopyFolderByPath_MethodProxy(xmlargs, proxyContext);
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
			Name = "CopyFile",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyFile",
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
			Name = "srcUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destUrl",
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CopyFileByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyFile",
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
			Name = "srcPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CopyFolder",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyFolder",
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
			Name = "srcUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CopyFolderByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyFolder",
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
			Name = "srcPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveFile",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveFile",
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
			Name = "srcUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destUrl",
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveFileByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveFile",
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
			Name = "srcPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveFolder",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveFolder",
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
			Name = "srcUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveFolderByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveFolder",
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
			Name = "srcPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveCopyOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
	}
}
