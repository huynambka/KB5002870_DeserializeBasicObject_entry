using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPListCollection), TargetTypeId = "{1e78b736-61f0-441c-a785-10fc25387c8d}")]
internal class SPListCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{1e78b736-61f0-441c-a785-10fc25387c8d}");

	protected override Type TargetType => typeof(SPListCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ListCollection";

	protected override Type CollectionChildItemType => typeof(SPList);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Create";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override bool TryGetObjectFromUrlPathSegment(object value, string pathSegment, ProxyContext proxyContext, out object result)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		SPListCollection val = (SPListCollection)((value is SPListCollection) ? value : null);
		if (val == null)
		{
			result = null;
			return false;
		}
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			foreach (SPList item in (SPBaseCollection)val)
			{
				SPList val3 = item;
				try
				{
					if (string.Compare(pathSegment, val3.EntityTypeName, StringComparison.OrdinalIgnoreCase) == 0)
					{
						result = val3;
						return true;
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(1106833u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Access denied when try to get list EntityTypeName. Exception={0}.", new object[1] { ex.ToString() });
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		result = null;
		return false;
	}

	private static SPList GetById_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetById(guid);
	}

	private static SPList Add_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListCreationInformation val = DataConverter.GetObject<SPListCreationInformation>(argument, proxyContext);
		return target.Add_Client(val);
	}

	private static SPList Create_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListEntityData val = DataConverter.GetObject<SPListEntityData>(argument, proxyContext);
		return target.Create_Client(val);
	}

	private static SPList EnsureSitePagesLibrary_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureSitePagesLibrary();
	}

	private static SPList EnsureClientRenderedSitePagesLibrary_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureClientRenderedSitePagesLibrary();
	}

	private static SPList EnsureEventsList_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureEventsList();
	}

	private static SPList EnsureSiteAssetsLibrary_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureSiteAssetsLibrary();
	}

	private static SPList GetByTitle_MethodProxy(SPListCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		SPListCollection val = (SPListCollection)((target is SPListCollection) ? target : null);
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
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureSitePagesLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureSitePagesLibrary", proxyContext);
			return EnsureSitePagesLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureClientRenderedSitePagesLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureClientRenderedSitePagesLibrary", proxyContext);
			return EnsureClientRenderedSitePagesLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureEventsList":
			isVoid = false;
			CheckBlockedMethod("EnsureEventsList", proxyContext);
			return EnsureEventsList_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureSiteAssetsLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureSiteAssetsLibrary", proxyContext);
			return EnsureSiteAssetsLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "GetByTitle":
			isVoid = false;
			CheckBlockedMethod("GetByTitle", proxyContext);
			return GetByTitle_MethodProxy(val, xmlargs, proxyContext);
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

	private static SPList GetById_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetById(guid);
	}

	private static SPList Add_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListCreationInformation val = argument.ConvertTo<SPListCreationInformation>();
		return target.Add_Client(val);
	}

	private static SPList Create_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListEntityData val = argument.ConvertTo<SPListEntityData>();
		return target.Create_Client(val);
	}

	private static SPList EnsureSitePagesLibrary_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureSitePagesLibrary();
	}

	private static SPList EnsureClientRenderedSitePagesLibrary_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureClientRenderedSitePagesLibrary();
	}

	private static SPList EnsureEventsList_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureEventsList();
	}

	private static SPList EnsureSiteAssetsLibrary_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.EnsureSiteAssetsLibrary();
	}

	private static SPList GetByTitle_MethodProxy(SPListCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		SPListCollection val = (SPListCollection)((target is SPListCollection) ? target : null);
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
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureSitePagesLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureSitePagesLibrary", proxyContext);
			return EnsureSitePagesLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureClientRenderedSitePagesLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureClientRenderedSitePagesLibrary", proxyContext);
			return EnsureClientRenderedSitePagesLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureEventsList":
			isVoid = false;
			CheckBlockedMethod("EnsureEventsList", proxyContext);
			return EnsureEventsList_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureSiteAssetsLibrary":
			isVoid = false;
			CheckBlockedMethod("EnsureSiteAssetsLibrary", proxyContext);
			return EnsureSiteAssetsLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "GetByTitle":
			isVoid = false;
			CheckBlockedMethod("GetByTitle", proxyContext);
			return GetByTitle_MethodProxy(val, xmlargs, proxyContext);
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
			OriginalName = "Add_Client",
			WildcardPath = false,
			ReturnType = typeof(SPList),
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
			ParameterType = typeof(SPListCreationInformation),
			ParameterODataType = ODataType.ComplexType,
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
			ReturnType = typeof(SPList),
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
			ParameterType = typeof(SPListEntityData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "EnsureClientRenderedSitePagesLibrary",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EnsureClientRenderedSitePagesLibrary",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "EnsureEventsList",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "EnsureEventsList",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "EnsureSiteAssetsLibrary",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EnsureSiteAssetsLibrary",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "EnsureSitePagesLibrary",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EnsureSitePagesLibrary",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetById",
			WildcardPath = false,
			ReturnType = typeof(SPList),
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
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByTitle",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "get_Item",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "title",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
