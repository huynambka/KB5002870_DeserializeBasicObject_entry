using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldCollection), TargetTypeId = "{d449d756-e113-4d27-a5e7-609cbc3eba7e}")]
internal class SPFieldCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[1] { "SchemaXml" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{d449d756-e113-4d27-a5e7-609cbc3eba7e}");

	protected override Type TargetType => typeof(SPFieldCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldCollection";

	protected override Type CollectionChildItemType => typeof(SPField);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Create";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPField Add_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPField val = DataConverter.GetObject<SPField>(argument, proxyContext);
		return target.Add_Client(val);
	}

	private static SPField AddField_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFieldCreationInformation val = DataConverter.GetObject<SPFieldCreationInformation>(argument, proxyContext);
		return target.Add_Rest(val);
	}

	private static SPField Create_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFieldEntityData val = DataConverter.GetObject<SPFieldEntityData>(argument, proxyContext);
		return target.Create_Rest(val);
	}

	private static SPField AddDependentLookup_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPField val = DataConverter.GetObject<SPField>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.AddDependentLookup_Client(text, val, text2);
	}

	private static SPField AddDependentLookupField_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.AddDependentLookup_Rest(text, guid, text2);
	}

	private static SPField AddFieldAsXml_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPAddFieldOptions val = DataConverter.ToEnum<SPAddFieldOptions>(argument, proxyContext);
		return target.AddFieldAsXml_Client(text, flag, val);
	}

	private static SPField CreateFieldAsXml_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPXmlSchemaFieldCreationInformation val = DataConverter.GetObject<SPXmlSchemaFieldCreationInformation>(argument, proxyContext);
		return target.AddFieldAsXml_Rest(val);
	}

	private static SPField GetByInternalNameOrTitle_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetField(text);
	}

	private static SPField GetByTitle_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target[text];
	}

	private static SPField GetById_MethodProxy(SPFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target[guid];
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCollection val = (SPFieldCollection)((target is SPFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddField":
			isVoid = false;
			CheckBlockedMethod("AddField", proxyContext);
			return AddField_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "AddDependentLookup":
			isVoid = false;
			CheckBlockedMethod("AddDependentLookup", proxyContext);
			return AddDependentLookup_MethodProxy(val, xmlargs, proxyContext);
		case "AddDependentLookupField":
			isVoid = false;
			CheckBlockedMethod("AddDependentLookupField", proxyContext);
			return AddDependentLookupField_MethodProxy(val, xmlargs, proxyContext);
		case "AddFieldAsXml":
			isVoid = false;
			CheckBlockedMethod("AddFieldAsXml", proxyContext);
			return AddFieldAsXml_MethodProxy(val, xmlargs, proxyContext);
		case "CreateFieldAsXml":
			isVoid = false;
			CheckBlockedMethod("CreateFieldAsXml", proxyContext);
			return CreateFieldAsXml_MethodProxy(val, xmlargs, proxyContext);
		case "GetByInternalNameOrTitle":
			isVoid = false;
			CheckBlockedMethod("GetByInternalNameOrTitle", proxyContext);
			return GetByInternalNameOrTitle_MethodProxy(val, xmlargs, proxyContext);
		case "GetByTitle":
			isVoid = false;
			CheckBlockedMethod("GetByTitle", proxyContext);
			return GetByTitle_MethodProxy(val, xmlargs, proxyContext);
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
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
		SPFieldCollection val = (SPFieldCollection)((target is SPFieldCollection) ? target : null);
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
		SPFieldCollection val = (SPFieldCollection)((target is SPFieldCollection) ? target : null);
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
		SPFieldCollection val = (SPFieldCollection)((target is SPFieldCollection) ? target : null);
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

	private static SPField Add_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPField val = argument.ConvertTo<SPField>();
		return target.Add_Client(val);
	}

	private static SPField AddField_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFieldCreationInformation val = argument.ConvertTo<SPFieldCreationInformation>();
		return target.Add_Rest(val);
	}

	private static SPField Create_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFieldEntityData val = argument.ConvertTo<SPFieldEntityData>();
		return target.Create_Rest(val);
	}

	private static SPField AddDependentLookup_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPField val = argument.ConvertTo<SPField>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return target.AddDependentLookup_Client(text, val, text2);
	}

	private static SPField AddDependentLookupField_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return target.AddDependentLookup_Rest(text, guid, text2);
	}

	private static SPField AddFieldAsXml_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPAddFieldOptions val = argument.ConvertTo<SPAddFieldOptions>();
		return target.AddFieldAsXml_Client(text, flag, val);
	}

	private static SPField CreateFieldAsXml_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPXmlSchemaFieldCreationInformation val = argument.ConvertTo<SPXmlSchemaFieldCreationInformation>();
		return target.AddFieldAsXml_Rest(val);
	}

	private static SPField GetByInternalNameOrTitle_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetField(text);
	}

	private static SPField GetByTitle_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target[text];
	}

	private static SPField GetById_MethodProxy(SPFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target[guid];
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCollection val = (SPFieldCollection)((target is SPFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(val, xmlargs, proxyContext);
		case "AddField":
			isVoid = false;
			CheckBlockedMethod("AddField", proxyContext);
			return AddField_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "AddDependentLookup":
			isVoid = false;
			CheckBlockedMethod("AddDependentLookup", proxyContext);
			return AddDependentLookup_MethodProxy(val, xmlargs, proxyContext);
		case "AddDependentLookupField":
			isVoid = false;
			CheckBlockedMethod("AddDependentLookupField", proxyContext);
			return AddDependentLookupField_MethodProxy(val, xmlargs, proxyContext);
		case "AddFieldAsXml":
			isVoid = false;
			CheckBlockedMethod("AddFieldAsXml", proxyContext);
			return AddFieldAsXml_MethodProxy(val, xmlargs, proxyContext);
		case "CreateFieldAsXml":
			isVoid = false;
			CheckBlockedMethod("CreateFieldAsXml", proxyContext);
			return CreateFieldAsXml_MethodProxy(val, xmlargs, proxyContext);
		case "GetByInternalNameOrTitle":
			isVoid = false;
			CheckBlockedMethod("GetByInternalNameOrTitle", proxyContext);
			return GetByInternalNameOrTitle_MethodProxy(val, xmlargs, proxyContext);
		case "GetByTitle":
			isVoid = false;
			CheckBlockedMethod("GetByTitle", proxyContext);
			return GetByTitle_MethodProxy(val, xmlargs, proxyContext);
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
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
			ReturnType = typeof(SPField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "field",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPField),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddDependentLookup",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "AddDependentLookup_Client",
			WildcardPath = false,
			ReturnType = typeof(SPField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "displayName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "primaryLookupField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPField),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lookupField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddDependentLookupField",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddDependentLookup_Rest",
			WildcardPath = false,
			ReturnType = typeof(SPField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "displayName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "primaryLookupFieldId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "showField",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddField",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Add_Rest",
			WildcardPath = false,
			ReturnType = typeof(SPField),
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
			ParameterType = typeof(SPFieldCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddFieldAsXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "AddFieldAsXml_Client",
			WildcardPath = false,
			ReturnType = typeof(SPField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "schemaXml",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "addToDefaultView",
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
			ParameterType = typeof(SPAddFieldOptions),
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
			OriginalName = "Create_Rest",
			WildcardPath = false,
			ReturnType = typeof(SPField),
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
			ParameterType = typeof(SPFieldEntityData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateFieldAsXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddFieldAsXml_Rest",
			WildcardPath = false,
			ReturnType = typeof(SPField),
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
			ParameterType = typeof(SPXmlSchemaFieldCreationInformation),
			ParameterODataType = ODataType.ComplexType,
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
			OriginalName = "get_Item",
			WildcardPath = false,
			ReturnType = typeof(SPField),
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
			Name = "GetByInternalNameOrTitle",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetField",
			WildcardPath = false,
			ReturnType = typeof(SPField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "strName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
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
			ReturnType = typeof(SPField),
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
