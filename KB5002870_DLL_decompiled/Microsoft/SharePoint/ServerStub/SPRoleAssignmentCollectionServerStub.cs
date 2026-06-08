using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRoleAssignmentCollection), TargetTypeId = "{2690207a-e174-4d49-b2ca-cff663225dc1}")]
internal class SPRoleAssignmentCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[0];

	private static string[] s_refProperties = new string[1] { "Groups" };

	private static Guid s_targetTypeId = new Guid("{2690207a-e174-4d49-b2ca-cff663225dc1}");

	protected override Type TargetType => typeof(SPRoleAssignmentCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RoleAssignmentCollection";

	protected override Type CollectionChildItemType => typeof(SPRoleAssignment);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByPrincipalId";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPRoleAssignment GetByPrincipal_MethodProxy(SPRoleAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPrincipal val = DataConverter.GetObject<SPPrincipal>(argument, proxyContext);
		return target.GetAssignmentByPrincipal(val);
	}

	private static SPRoleAssignment GetByPrincipalId_MethodProxy(SPRoleAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetByPrincipalId(num);
	}

	private static SPRoleAssignment Add_MethodProxy(SPRoleAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPrincipal val = DataConverter.GetObject<SPPrincipal>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRoleDefinitionBindingCollection val2 = DataConverter.GetObject<SPRoleDefinitionBindingCollection>(argument, proxyContext);
		return target.Add_Client(val, val2);
	}

	private static void AddRoleAssignment_MethodProxy(SPRoleAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		target.Add_Rest(num, num2);
	}

	private static void RemoveRoleAssignment_MethodProxy(SPRoleAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		target.Remove_Rest(num, num2);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRoleAssignmentCollection val = (SPRoleAssignmentCollection)((target is SPRoleAssignmentCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByPrincipal":
			isVoid = false;
			CheckBlockedMethod("GetByPrincipal", proxyContext);
			return GetByPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPrincipalId":
			isVoid = false;
			CheckBlockedMethod("GetByPrincipalId", proxyContext);
			return GetByPrincipalId_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddRoleAssignment":
			isVoid = true;
			CheckBlockedMethod("AddRoleAssignment", proxyContext);
			AddRoleAssignment_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveRoleAssignment":
			isVoid = true;
			CheckBlockedMethod("RemoveRoleAssignment", proxyContext);
			RemoveRoleAssignment_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRoleAssignmentCollection val = (SPRoleAssignmentCollection)((target is SPRoleAssignmentCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Groups")
		{
			CheckBlockedGetProperty("Groups", proxyContext);
			return val.Groups;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPRoleAssignmentCollection val = (SPRoleAssignmentCollection)((target is SPRoleAssignmentCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "Groups")
		{
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Groups", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Groups, field.ObjectQuery, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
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

	private static SPRoleAssignment GetByPrincipal_MethodProxy(SPRoleAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPrincipal val = argument.ConvertTo<SPPrincipal>();
		return target.GetAssignmentByPrincipal(val);
	}

	private static SPRoleAssignment GetByPrincipalId_MethodProxy(SPRoleAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetByPrincipalId(num);
	}

	private static SPRoleAssignment Add_MethodProxy(SPRoleAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPrincipal val = argument.ConvertTo<SPPrincipal>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRoleDefinitionBindingCollection val2 = argument.ConvertTo<SPRoleDefinitionBindingCollection>();
		return target.Add_Client(val, val2);
	}

	private static void AddRoleAssignment_MethodProxy(SPRoleAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = argument.ConvertTo<int>();
		target.Add_Rest(num, num2);
	}

	private static void RemoveRoleAssignment_MethodProxy(SPRoleAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = argument.ConvertTo<int>();
		target.Remove_Rest(num, num2);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRoleAssignmentCollection val = (SPRoleAssignmentCollection)((target is SPRoleAssignmentCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByPrincipal":
			isVoid = false;
			CheckBlockedMethod("GetByPrincipal", proxyContext);
			return GetByPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "GetByPrincipalId":
			isVoid = false;
			CheckBlockedMethod("GetByPrincipalId", proxyContext);
			return GetByPrincipalId_MethodProxy(val, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddRoleAssignment":
			isVoid = true;
			CheckBlockedMethod("AddRoleAssignment", proxyContext);
			AddRoleAssignment_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveRoleAssignment":
			isVoid = true;
			CheckBlockedMethod("RemoveRoleAssignment", proxyContext);
			RemoveRoleAssignment_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
			OriginalName = "Add_Client",
			WildcardPath = false,
			ReturnType = typeof(SPRoleAssignment),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "principal",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "roleBindings",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRoleDefinitionBindingCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddRoleAssignment",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Add_Rest",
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
			Name = "principalId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "roleDefId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByPrincipal",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAssignmentByPrincipal",
			WildcardPath = false,
			ReturnType = typeof(SPRoleAssignment),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "principalToFind",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByPrincipalId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByPrincipalId",
			WildcardPath = false,
			ReturnType = typeof(SPRoleAssignment),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "principalId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveRoleAssignment",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Remove_Rest",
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
			Name = "principalId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "roleDefId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "Groups",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroupCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Groups",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
