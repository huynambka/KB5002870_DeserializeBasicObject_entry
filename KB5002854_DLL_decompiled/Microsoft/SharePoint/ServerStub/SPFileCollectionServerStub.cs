using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFileCollection), TargetTypeId = "{d367b17c-170b-4691-a1e3-8bccf7686ce4}")]
internal class SPFileCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{d367b17c-170b-4691-a1e3-8bccf7686ce4}");

	protected override Type TargetType => typeof(SPFileCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FileCollection";

	protected override Type CollectionChildItemType => typeof(SPFile);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByUrl";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFile GetByUrl_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetByUrl(text);
	}

	private static SPFile GetByUrlOrAddStub_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetByUrlOrAddStub(text);
	}

	private static SPFile GetByPathOrAddStub_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetByPathOrAddStub(val);
	}

	private static SPFile AddStub_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.AddStub(text);
	}

	private static SPFile AddStubUsingPath_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFileCollectionAddParameters_Client val2 = DataConverter.GetObject<SPFileCollectionAddParameters_Client>(argument, proxyContext);
		return target.AddStubUsingPath(val, val2);
	}

	private static SPFile Add_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFileCreationInformation val = DataConverter.GetObject<SPFileCreationInformation>(argument, proxyContext);
		return target.Add(val);
	}

	private static SPFile AddTemplateFile_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTemplateFileType val = DataConverter.ToEnum<SPTemplateFileType>(argument, proxyContext);
		return target.Add(text, val);
	}

	private static SPFile AddUsingPath_MethodProxy(SPFileCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFileCollectionAddParameters_Client val2 = DataConverter.GetObject<SPFileCollectionAddParameters_Client>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.AddUsingPath(val, val2, stream);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileCollection val = (SPFileCollection)((target is SPFileCollection) ? target : null);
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
		case "GetByUrlOrAddStub":
			isVoid = false;
			CheckBlockedMethod("GetByUrlOrAddStub", proxyContext);
			return GetByUrlOrAddStub_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPathOrAddStub":
			isVoid = false;
			CheckBlockedMethod("GetByPathOrAddStub", proxyContext);
			return GetByPathOrAddStub_MethodProxy(val, xmlargs, proxyContext);
		case "AddStub":
			isVoid = false;
			CheckBlockedMethod("AddStub", proxyContext);
			return AddStub_MethodProxy(val, xmlargs, proxyContext);
		case "AddStubUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddStubUsingPath", proxyContext);
			return AddStubUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddTemplateFile":
			isVoid = false;
			CheckBlockedMethod("AddTemplateFile", proxyContext);
			return AddTemplateFile_MethodProxy(val, xmlargs, proxyContext);
		case "AddUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddUsingPath", proxyContext);
			return AddUsingPath_MethodProxy(val, xmlargs, proxyContext);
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

	private static SPFile GetByUrl_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetByUrl(text);
	}

	private static SPFile GetByUrlOrAddStub_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetByUrlOrAddStub(text);
	}

	private static SPFile GetByPathOrAddStub_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetByPathOrAddStub(val);
	}

	private static SPFile AddStub_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.AddStub(text);
	}

	private static SPFile AddStubUsingPath_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFileCollectionAddParameters_Client val2 = argument.ConvertTo<SPFileCollectionAddParameters_Client>();
		return target.AddStubUsingPath(val, val2);
	}

	private static SPFile Add_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFileCreationInformation val = argument.ConvertTo<SPFileCreationInformation>();
		return target.Add(val);
	}

	private static SPFile AddTemplateFile_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTemplateFileType val = argument.ConvertTo<SPTemplateFileType>();
		return target.Add(text, val);
	}

	private static SPFile AddUsingPath_MethodProxy(SPFileCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFileCollectionAddParameters_Client val2 = argument.ConvertTo<SPFileCollectionAddParameters_Client>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = argument.ConvertTo<Stream>();
		return target.AddUsingPath(val, val2, stream);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileCollection val = (SPFileCollection)((target is SPFileCollection) ? target : null);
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
		case "GetByUrlOrAddStub":
			isVoid = false;
			CheckBlockedMethod("GetByUrlOrAddStub", proxyContext);
			return GetByUrlOrAddStub_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPathOrAddStub":
			isVoid = false;
			CheckBlockedMethod("GetByPathOrAddStub", proxyContext);
			return GetByPathOrAddStub_MethodProxy(val, xmlargs, proxyContext);
		case "AddStub":
			isVoid = false;
			CheckBlockedMethod("AddStub", proxyContext);
			return AddStub_MethodProxy(val, xmlargs, proxyContext);
		case "AddStubUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddStubUsingPath", proxyContext);
			return AddStubUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddTemplateFile":
			isVoid = false;
			CheckBlockedMethod("AddTemplateFile", proxyContext);
			return AddTemplateFile_MethodProxy(val, xmlargs, proxyContext);
		case "AddUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddUsingPath", proxyContext);
			return AddUsingPath_MethodProxy(val, xmlargs, proxyContext);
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
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPFileCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddStub",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddStub",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "urlOfFile",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddStubUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddStubUsingPath",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pathOfFile",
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
			ParameterType = typeof(SPFileCollectionAddParameters_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddTemplateFile",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Add",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "urlOfFile",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateFileType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPTemplateFileType),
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
			OriginalName = "AddUsingPath",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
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
			ParameterType = typeof(SPFileCollectionAddParameters_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "contentStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByPathOrAddStub",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetByPathOrAddStub",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pathOfFile",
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
			OriginalName = "GetByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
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
			Name = "GetByUrlOrAddStub",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetByUrlOrAddStub",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "urlOfFile",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
