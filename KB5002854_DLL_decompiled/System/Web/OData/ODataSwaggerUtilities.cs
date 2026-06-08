using System.Linq;
using Microsoft.OData.Edm;
using Newtonsoft.Json.Linq;

namespace System.Web.OData;

internal static class ODataSwaggerUtilities
{
	public static JObject CreateSwaggerPathForEntitySet(IEdmNavigationSource navigationSource)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (val == null)
		{
			return new JObject();
		}
		JObject val2 = new JObject();
		val2.Add("get", (JToken)(object)Summary(new JObject(), "Get EntitySet " + ((IEdmNamedElement)val).Name).OperationId(((IEdmNamedElement)val).Name + "_Get").Description("Returns the EntitySet " + ((IEdmNamedElement)val).Name).Tags(((IEdmNamedElement)val).Name)
			.Parameters(Parameter(new JArray(), "$expand", "query", "Expand navigation property", "string").Parameter("$select", "query", "select structural property", "string").Parameter("$orderby", "query", "order by some property", "string").Parameter("$top", "query", "top elements", "integer")
				.Parameter("$skip", "query", "skip elements", "integer")
				.Parameter("$count", "query", "include count in response", "boolean"))
			.Responses(Response(new JObject(), "200", "EntitySet " + ((IEdmNamedElement)val).Name, (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)).DefaultErrorResponse()));
		val2.Add("post", (JToken)(object)Summary(new JObject(), "Post a new entity to EntitySet " + ((IEdmNamedElement)val).Name).OperationId(((IEdmNamedElement)val).Name + "_Post").Description("Post a new entity to EntitySet " + ((IEdmNamedElement)val).Name).Tags(((IEdmNamedElement)val).Name)
			.Parameters(Parameter(new JArray(), ((IEdmNamedElement)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)).Name, "body", "The entity to post", (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)))
			.Responses(Response(new JObject(), "200", "EntitySet " + ((IEdmNamedElement)val).Name, (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)).DefaultErrorResponse()));
		return val2;
	}

	public static JObject CreateSwaggerPathForEntity(IEdmNavigationSource navigationSource)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (val == null)
		{
			return new JObject();
		}
		JArray val2 = new JArray();
		foreach (IEdmStructuralProperty item in ExtensionMethods.Key(ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)))
		{
			IEdmType definition = ((IEdmProperty)item).Type.Definition;
			string format;
			string primitiveTypeAndFormat = GetPrimitiveTypeAndFormat((IEdmPrimitiveType)(object)((definition is IEdmPrimitiveType) ? definition : null), out format);
			val2.Parameter(((IEdmNamedElement)item).Name, "path", "key: " + ((IEdmNamedElement)item).Name, primitiveTypeAndFormat, format);
		}
		JObject val3 = new JObject();
		_003F val4 = val3;
		JObject obj = Summary(new JObject(), "Get entity from " + ((IEdmNamedElement)val).Name + " by key.").OperationId(((IEdmNamedElement)val).Name + "_GetById").Description("Returns the entity with the key from " + ((IEdmNamedElement)val).Name).Tags(((IEdmNamedElement)val).Name);
		JToken obj2 = ((JToken)val2).DeepClone();
		((JObject)val4).Add("get", (JToken)(object)obj.Parameters(((JArray)(object)((obj2 is JArray) ? obj2 : null)).Parameter("$select", "query", "description", "string")).Responses(Response(new JObject(), "200", "EntitySet " + ((IEdmNamedElement)val).Name, (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)).DefaultErrorResponse()));
		_003F val5 = val3;
		JObject obj3 = Summary(new JObject(), "Update entity in EntitySet " + ((IEdmNamedElement)val).Name).OperationId(((IEdmNamedElement)val).Name + "_PatchById").Description("Update entity in EntitySet " + ((IEdmNamedElement)val).Name).Tags(((IEdmNamedElement)val).Name);
		JToken obj4 = ((JToken)val2).DeepClone();
		((JObject)val5).Add("patch", (JToken)(object)obj3.Parameters(((JArray)(object)((obj4 is JArray) ? obj4 : null)).Parameter(((IEdmNamedElement)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)).Name, "body", "The entity to patch", (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val))).Responses(Response(new JObject(), "204", "Empty response").DefaultErrorResponse()));
		_003F val6 = val3;
		JObject obj5 = Summary(new JObject(), "Delete entity in EntitySet " + ((IEdmNamedElement)val).Name).OperationId(((IEdmNamedElement)val).Name + "_DeleteById").Description("Delete entity in EntitySet " + ((IEdmNamedElement)val).Name).Tags(((IEdmNamedElement)val).Name);
		JToken obj6 = ((JToken)val2).DeepClone();
		((JObject)val6).Add("delete", (JToken)(object)obj5.Parameters(((JArray)(object)((obj6 is JArray) ? obj6 : null)).Parameter("If-Match", "header", "If-Match header", "string")).Responses(Response(new JObject(), "204", "Empty response").DefaultErrorResponse()));
		return val3;
	}

	public static JObject CreateSwaggerPathForOperationImport(IEdmOperationImport operationImport)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		if (operationImport == null)
		{
			return new JObject();
		}
		bool flag = operationImport is IEdmFunctionImport;
		JArray val = new JArray();
		foreach (IEdmOperationParameter parameter in operationImport.Operation.Parameters)
		{
			val.Parameter(((IEdmNamedElement)parameter).Name, flag ? "path" : "body", "parameter: " + ((IEdmNamedElement)parameter).Name, parameter.Type.Definition);
		}
		JObject responses = new JObject();
		if (operationImport.Operation.ReturnType == null)
		{
			responses.Response("204", "Empty response");
		}
		else
		{
			responses.Response("200", "Response from " + ((IEdmNamedElement)operationImport).Name, operationImport.Operation.ReturnType.Definition);
		}
		JObject val2 = Summary(new JObject(), "Call operation import  " + ((IEdmNamedElement)operationImport).Name).OperationId(((IEdmNamedElement)operationImport).Name + (flag ? "_FunctionImportGet" : "_ActionImportPost")).Description("Call operation import  " + ((IEdmNamedElement)operationImport).Name).Tags(flag ? "Function Import" : "Action Import");
		if (((JContainer)val).Count > 0)
		{
			val2.Parameters(val);
		}
		val2.Responses(responses.DefaultErrorResponse());
		JObject val3 = new JObject();
		val3.Add(flag ? "get" : "post", (JToken)(object)val2);
		return val3;
	}

	public static JObject CreateSwaggerPathForOperationOfEntitySet(IEdmOperation operation, IEdmNavigationSource navigationSource)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (operation == null || val == null)
		{
			return new JObject();
		}
		bool flag = operation is IEdmFunction;
		JArray val2 = new JArray();
		foreach (IEdmOperationParameter item in operation.Parameters.Skip(1))
		{
			val2.Parameter(((IEdmNamedElement)item).Name, flag ? "path" : "body", "parameter: " + ((IEdmNamedElement)item).Name, item.Type.Definition);
		}
		JObject responses = new JObject();
		if (operation.ReturnType == null)
		{
			responses.Response("204", "Empty response");
		}
		else
		{
			responses.Response("200", "Response from " + ((IEdmNamedElement)operation).Name, operation.ReturnType.Definition);
		}
		JObject val3 = Summary(new JObject(), "Call operation  " + ((IEdmNamedElement)operation).Name).OperationId(((IEdmNamedElement)operation).Name + (flag ? "_FunctionGet" : "_ActionPost")).Description("Call operation  " + ((IEdmNamedElement)operation).Name).Tags(((IEdmNamedElement)val).Name, flag ? "Function" : "Action");
		if (((JContainer)val2).Count > 0)
		{
			val3.Parameters(val2);
		}
		val3.Responses(responses.DefaultErrorResponse());
		JObject val4 = new JObject();
		val4.Add(flag ? "get" : "post", (JToken)(object)val3);
		return val4;
	}

	public static JObject CreateSwaggerPathForOperationOfEntity(IEdmOperation operation, IEdmNavigationSource navigationSource)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (operation == null || val == null)
		{
			return new JObject();
		}
		bool flag = operation is IEdmFunction;
		JArray val2 = new JArray();
		foreach (IEdmStructuralProperty item in ExtensionMethods.Key(ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)))
		{
			IEdmType definition = ((IEdmProperty)item).Type.Definition;
			string format;
			string primitiveTypeAndFormat = GetPrimitiveTypeAndFormat((IEdmPrimitiveType)(object)((definition is IEdmPrimitiveType) ? definition : null), out format);
			val2.Parameter(((IEdmNamedElement)item).Name, "path", "key: " + ((IEdmNamedElement)item).Name, primitiveTypeAndFormat, format);
		}
		foreach (IEdmOperationParameter item2 in operation.Parameters.Skip(1))
		{
			val2.Parameter(((IEdmNamedElement)item2).Name, flag ? "path" : "body", "parameter: " + ((IEdmNamedElement)item2).Name, item2.Type.Definition);
		}
		JObject responses = new JObject();
		if (operation.ReturnType == null)
		{
			responses.Response("204", "Empty response");
		}
		else
		{
			responses.Response("200", "Response from " + ((IEdmNamedElement)operation).Name, operation.ReturnType.Definition);
		}
		JObject val3 = Summary(new JObject(), "Call operation  " + ((IEdmNamedElement)operation).Name).OperationId(((IEdmNamedElement)operation).Name + (flag ? "_FunctionGetById" : "_ActionPostById")).Description("Call operation  " + ((IEdmNamedElement)operation).Name).Tags(((IEdmNamedElement)val).Name, flag ? "Function" : "Action");
		if (((JContainer)val2).Count > 0)
		{
			val3.Parameters(val2);
		}
		val3.Responses(responses.DefaultErrorResponse());
		JObject val4 = new JObject();
		val4.Add(flag ? "get" : "post", (JToken)(object)val3);
		return val4;
	}

	public static string GetPathForEntity(IEdmNavigationSource navigationSource)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (val == null)
		{
			return string.Empty;
		}
		string text = "/" + ((IEdmNamedElement)val).Name + "(";
		foreach (IEdmStructuralProperty item in ExtensionMethods.Key(ExtensionMethods.EntityType((IEdmNavigationSource)(object)val)))
		{
			text = (((int)((IEdmProperty)item).Type.Definition.TypeKind != 1 || (int)((IEdmPrimitiveType)((IEdmProperty)item).Type.Definition).PrimitiveKind != 13) ? (text + "{" + ((IEdmNamedElement)item).Name + "}, ") : (text + "'{" + ((IEdmNamedElement)item).Name + "}', "));
		}
		text = text.Substring(0, text.Length - 2);
		return text + ")";
	}

	public static string GetPathForOperationImport(IEdmOperationImport operationImport)
	{
		if (operationImport == null)
		{
			return string.Empty;
		}
		string text = "/" + ((IEdmNamedElement)operationImport).Name + "(";
		if (ExtensionMethods.IsFunctionImport(operationImport))
		{
			foreach (IEdmOperationParameter parameter in operationImport.Operation.Parameters)
			{
				string text2 = text;
				text = text2 + ((IEdmNamedElement)parameter).Name + "={" + ((IEdmNamedElement)parameter).Name + "},";
			}
		}
		if (text.EndsWith(",", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + ")";
	}

	public static string GetPathForOperationOfEntitySet(IEdmOperation operation, IEdmNavigationSource navigationSource)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (operation == null || val == null)
		{
			return string.Empty;
		}
		string text = "/" + ((IEdmNamedElement)val).Name + "/" + ExtensionMethods.FullName((IEdmSchemaElement)(object)operation) + "(";
		if (ExtensionMethods.IsFunction(operation))
		{
			foreach (IEdmOperationParameter item in operation.Parameters.Skip(1))
			{
				if ((int)item.Type.Definition.TypeKind == 1 && (int)((IEdmPrimitiveType)item.Type.Definition).PrimitiveKind == 13)
				{
					string text2 = text;
					text = text2 + ((IEdmNamedElement)item).Name + "='{" + ((IEdmNamedElement)item).Name + "}',";
				}
				else
				{
					string text3 = text;
					text = text3 + ((IEdmNamedElement)item).Name + "={" + ((IEdmNamedElement)item).Name + "},";
				}
			}
		}
		if (text.EndsWith(",", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + ")";
	}

	public static string GetPathForOperationOfEntity(IEdmOperation operation, IEdmNavigationSource navigationSource)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (operation == null || val == null)
		{
			return string.Empty;
		}
		string text = GetPathForEntity((IEdmNavigationSource)(object)val) + "/" + ExtensionMethods.FullName((IEdmSchemaElement)(object)operation) + "(";
		if (ExtensionMethods.IsFunction(operation))
		{
			foreach (IEdmOperationParameter item in operation.Parameters.Skip(1))
			{
				if ((int)item.Type.Definition.TypeKind == 1 && (int)((IEdmPrimitiveType)item.Type.Definition).PrimitiveKind == 13)
				{
					string text2 = text;
					text = text2 + ((IEdmNamedElement)item).Name + "='{" + ((IEdmNamedElement)item).Name + "}',";
				}
				else
				{
					string text3 = text;
					text = text3 + ((IEdmNamedElement)item).Name + "={" + ((IEdmNamedElement)item).Name + "},";
				}
			}
		}
		if (text.EndsWith(",", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		return text + ")";
	}

	public static JObject CreateSwaggerTypeDefinitionForStructuredType(IEdmStructuredType edmType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (edmType == null)
		{
			return new JObject();
		}
		JObject val = new JObject();
		foreach (IEdmStructuralProperty item in ExtensionMethods.StructuralProperties(edmType))
		{
			JObject val2 = Description(new JObject(), ((IEdmNamedElement)item).Name);
			SetSwaggerType(val2, ((IEdmProperty)item).Type.Definition);
			val.Add(((IEdmNamedElement)item).Name, (JToken)(object)val2);
		}
		JObject val3 = new JObject();
		val3.Add("properties", (JToken)(object)val);
		return val3;
	}

	private static void SetSwaggerType(JObject obj, IEdmType edmType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		if ((int)edmType.TypeKind == 3 || (int)edmType.TypeKind == 2)
		{
			obj.Add("$ref", JToken.op_Implicit("#/definitions/" + ExtensionMethods.FullTypeName(edmType)));
		}
		else if ((int)edmType.TypeKind == 1)
		{
			string format;
			string primitiveTypeAndFormat = GetPrimitiveTypeAndFormat((IEdmPrimitiveType)edmType, out format);
			obj.Add("type", JToken.op_Implicit(primitiveTypeAndFormat));
			if (format != null)
			{
				obj.Add("format", JToken.op_Implicit(format));
			}
		}
		else if ((int)edmType.TypeKind == 6)
		{
			obj.Add("type", JToken.op_Implicit("string"));
		}
		else if ((int)edmType.TypeKind == 4)
		{
			IEdmType definition = ((IEdmCollectionType)edmType).ElementType.Definition;
			JObject val = new JObject();
			SetSwaggerType(val, definition);
			obj.Add("type", JToken.op_Implicit("array"));
			obj.Add("items", (JToken)(object)val);
		}
	}

	private static string GetPrimitiveTypeAndFormat(IEdmPrimitiveType primitiveType, out string format)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		format = null;
		EdmPrimitiveTypeKind primitiveKind = primitiveType.PrimitiveKind;
		switch (primitiveKind - 2)
		{
		default:
			if ((int)primitiveKind != 32)
			{
				break;
			}
			format = "date";
			return "string";
		case 11:
			return "string";
		case 6:
		case 7:
			format = "int32";
			return "integer";
		case 8:
			format = "int64";
			return "integer";
		case 0:
			return "boolean";
		case 1:
			format = "byte";
			return "string";
		case 2:
			format = "date-time";
			return "string";
		case 4:
			format = "double";
			return "number";
		case 10:
			format = "float";
			return "number";
		case 3:
		case 5:
		case 9:
			break;
		}
		return "string";
	}

	private static JObject Responses(this JObject obj, JObject responses)
	{
		obj.Add("responses", (JToken)(object)responses);
		return obj;
	}

	private static JObject ResponseRef(this JObject responses, string name, string description, string refType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("description", JToken.op_Implicit(description));
		JObject val2 = new JObject();
		val2.Add("$ref", JToken.op_Implicit(refType));
		val.Add("schema", (JToken)(object)val2);
		responses.Add(name, (JToken)(object)val);
		return responses;
	}

	private static JObject Response(this JObject responses, string name, string description, IEdmType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		JObject val = new JObject();
		SetSwaggerType(val, type);
		JObject val2 = new JObject();
		val2.Add("description", JToken.op_Implicit(description));
		val2.Add("schema", (JToken)(object)val);
		responses.Add(name, (JToken)(object)val2);
		return responses;
	}

	private static JObject DefaultErrorResponse(this JObject responses)
	{
		return responses.ResponseRef("default", "Unexpected error", "#/definitions/_Error");
	}

	private static JObject Response(this JObject responses, string name, string description)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("description", JToken.op_Implicit(description));
		responses.Add(name, (JToken)(object)val);
		return responses;
	}

	private static JObject Parameters(this JObject obj, JArray parameters)
	{
		obj.Add("parameters", (JToken)(object)parameters);
		return obj;
	}

	private static JArray Parameter(this JArray parameters, string name, string kind, string description, string type, string format = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("name", JToken.op_Implicit(name));
		val.Add("in", JToken.op_Implicit(kind));
		val.Add("description", JToken.op_Implicit(description));
		val.Add("type", JToken.op_Implicit(type));
		JObject val2 = val;
		if (!string.IsNullOrEmpty(format))
		{
			val2.Add("format", JToken.op_Implicit(format));
		}
		parameters.Add((JToken)(object)val2);
		return parameters;
	}

	private static JArray Parameter(this JArray parameters, string name, string kind, string description, IEdmType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("name", JToken.op_Implicit(name));
		val.Add("in", JToken.op_Implicit(kind));
		val.Add("description", JToken.op_Implicit(description));
		JObject val2 = val;
		if (kind != "body")
		{
			SetSwaggerType(val2, type);
		}
		else
		{
			JObject val3 = new JObject();
			SetSwaggerType(val3, type);
			val2.Add("schema", (JToken)(object)val3);
		}
		parameters.Add((JToken)(object)val2);
		return parameters;
	}

	private static JObject Tags(this JObject obj, params string[] tags)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		obj.Add("tags", (JToken)new JArray((object[])tags));
		return obj;
	}

	private static JObject Summary(this JObject obj, string summary)
	{
		obj.Add("summary", JToken.op_Implicit(summary));
		return obj;
	}

	private static JObject Description(this JObject obj, string description)
	{
		obj.Add("description", JToken.op_Implicit(description));
		return obj;
	}

	private static JObject OperationId(this JObject obj, string operationId)
	{
		obj.Add("operationId", JToken.op_Implicit(operationId));
		return obj;
	}
}
