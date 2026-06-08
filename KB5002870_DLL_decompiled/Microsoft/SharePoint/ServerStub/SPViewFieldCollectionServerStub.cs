using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPViewFieldCollection), TargetTypeId = "{af975f76-8a94-4e6d-8325-bd1e20b7c301}")]
internal class SPViewFieldCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[1] { "SchemaXml" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{af975f76-8a94-4e6d-8325-bd1e20b7c301}");

	protected override Type TargetType => typeof(SPViewFieldCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ViewFieldCollection";

	protected override Type CollectionChildItemType => typeof(string);

	protected override bool IsClientObjectCollection => false;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void MoveFieldTo_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.MoveFieldTo(text, num);
	}

	private static void MoveViewFieldTo_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.MoveFieldTo_Client(text, num);
	}

	private static void Add_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Add(text);
	}

	private static void AddViewField_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Add_Client(text);
	}

	private static void Remove_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Delete(text);
	}

	private static void RemoveViewField_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.RemoveViewField(text);
	}

	private static void RemoveAll_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RemoveAllViewFields_MethodProxy(SPViewFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll_Client();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPViewFieldCollection val = (SPViewFieldCollection)((target is SPViewFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MoveFieldTo":
			isVoid = true;
			CheckBlockedMethod("MoveFieldTo", proxyContext);
			MoveFieldTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveViewFieldTo":
			isVoid = true;
			CheckBlockedMethod("MoveViewFieldTo", proxyContext);
			MoveViewFieldTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Add":
			isVoid = true;
			CheckBlockedMethod("Add", proxyContext);
			Add_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddViewField":
			isVoid = true;
			CheckBlockedMethod("AddViewField", proxyContext);
			AddViewField_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveViewField":
			isVoid = true;
			CheckBlockedMethod("RemoveViewField", proxyContext);
			RemoveViewField_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveAll":
			isVoid = true;
			CheckBlockedMethod("RemoveAll", proxyContext);
			RemoveAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveAllViewFields":
			isVoid = true;
			CheckBlockedMethod("RemoveAllViewFields", proxyContext);
			RemoveAllViewFields_MethodProxy(val, xmlargs, proxyContext);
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
		SPViewFieldCollection val = (SPViewFieldCollection)((target is SPViewFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "SchemaXml")
		{
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			return val.SchemaXml;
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
		SPViewFieldCollection val = (SPViewFieldCollection)((target is SPViewFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "SchemaXml")
		{
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SchemaXml, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPViewFieldCollection val = (SPViewFieldCollection)((target is SPViewFieldCollection) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			writer.WriteName("SchemaXml");
			proxyContext.BeginPerformanceMarker("SchemaXml");
			DataConverter.WriteString(writer, val.SchemaXml, proxyContext);
			proxyContext.EndPerformanceMarker("SchemaXml");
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

	private static void MoveFieldTo_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		target.MoveFieldTo(text, num);
	}

	private static void MoveViewFieldTo_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		target.MoveFieldTo_Client(text, num);
	}

	private static void Add_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Add(text);
	}

	private static void AddViewField_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Add_Client(text);
	}

	private static void Remove_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Delete(text);
	}

	private static void RemoveViewField_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.RemoveViewField(text);
	}

	private static void RemoveAll_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll();
	}

	private static void RemoveAllViewFields_MethodProxy(SPViewFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteAll_Client();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPViewFieldCollection val = (SPViewFieldCollection)((target is SPViewFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MoveFieldTo":
			isVoid = true;
			CheckBlockedMethod("MoveFieldTo", proxyContext);
			MoveFieldTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveViewFieldTo":
			isVoid = true;
			CheckBlockedMethod("MoveViewFieldTo", proxyContext);
			MoveViewFieldTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Add":
			isVoid = true;
			CheckBlockedMethod("Add", proxyContext);
			Add_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddViewField":
			isVoid = true;
			CheckBlockedMethod("AddViewField", proxyContext);
			AddViewField_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveViewField":
			isVoid = true;
			CheckBlockedMethod("RemoveViewField", proxyContext);
			RemoveViewField_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveAll":
			isVoid = true;
			CheckBlockedMethod("RemoveAll", proxyContext);
			RemoveAll_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveAllViewFields":
			isVoid = true;
			CheckBlockedMethod("RemoveAllViewFields", proxyContext);
			RemoveAllViewFields_MethodProxy(val, xmlargs, proxyContext);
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
			OriginalName = "Add",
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
			Name = "strField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddViewField",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Add_Client",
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
			Name = "strField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveFieldTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "MoveFieldTo",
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
			Name = "field",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "index",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveViewFieldTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "MoveFieldTo_Client",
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
			Name = "field",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "index",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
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
			OriginalName = "Delete",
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
			Name = "strField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "RemoveAll",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "DeleteAll",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "RemoveAllViewFields",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteAll_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "RemoveViewField",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RemoveViewField",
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
			Name = "strField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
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
			Name = "SchemaXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SchemaXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
