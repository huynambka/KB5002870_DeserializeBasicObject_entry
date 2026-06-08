using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

internal static class RoutingConventionHelpers
{
	public static string SelectAction(this IEdmOperation operation, ILookup<string, HttpActionDescriptor> actionMap, bool isCollection)
	{
		if (operation == null)
		{
			return null;
		}
		IEdmOperationParameter val = operation.Parameters.FirstOrDefault();
		if (operation.IsBound && val != null)
		{
			IEdmEntityType val2 = null;
			if (!isCollection)
			{
				IEdmType definition = val.Type.Definition;
				val2 = (IEdmEntityType)(object)((definition is IEdmEntityType) ? definition : null);
			}
			else
			{
				IEdmType definition2 = val.Type.Definition;
				IEdmCollectionType val3 = (IEdmCollectionType)(object)((definition2 is IEdmCollectionType) ? definition2 : null);
				if (val3 != null)
				{
					IEdmType definition3 = val3.ElementType.Definition;
					val2 = (IEdmEntityType)(object)((definition3 is IEdmEntityType) ? definition3 : null);
				}
			}
			if (val2 == null)
			{
				return null;
			}
			string text = (isCollection ? (((IEdmNamedElement)operation).Name + "OnCollectionOf" + ((IEdmNamedElement)val2).Name) : (((IEdmNamedElement)operation).Name + "On" + ((IEdmNamedElement)val2).Name));
			return actionMap.FindMatchingAction(text, ((IEdmNamedElement)operation).Name);
		}
		return null;
	}

	public static bool TryMatch(IDictionary<string, string> templateParameters, IDictionary<string, object> parameters, IDictionary<string, object> matches)
	{
		if (templateParameters.Count != parameters.Count)
		{
			return false;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, string> templateParameter in templateParameters)
		{
			string key = templateParameter.Key;
			if (!parameters.TryGetValue(key, out var value))
			{
				return false;
			}
			string value2 = templateParameter.Value;
			dictionary.Add(value2, value);
		}
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			matches[item.Key] = item.Value;
		}
		return true;
	}

	public static bool TryMatch(this KeySegment keySegment, IDictionary<string, string> mapping, IDictionary<string, object> values)
	{
		if (keySegment.Keys.Count() != mapping.Count)
		{
			return false;
		}
		IEdmType edmType = ((ODataPathSegment)keySegment).EdmType;
		IEdmEntityType val = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> key in keySegment.Keys)
		{
			KeyValuePair<string, object> keyValuePair = key;
			if (!mapping.TryGetValue(keyValuePair.Key, out var value))
			{
				return false;
			}
			IEdmTypeReference edmTypeReference;
			if (val != null)
			{
				IEdmStructuralProperty val2 = ExtensionMethods.Key(val).FirstOrDefault(delegate(IEdmStructuralProperty k)
				{
					string name2 = ((IEdmNamedElement)k).Name;
					KeyValuePair<string, object> keyValuePair4 = key;
					return name2 == keyValuePair4.Key;
				});
				if (val2 == null)
				{
					val2 = ExtensionMethods.Properties((IEdmStructuredType)(object)val).OfType<IEdmStructuralProperty>().FirstOrDefault(delegate(IEdmStructuralProperty p)
					{
						string name2 = ((IEdmNamedElement)p).Name;
						KeyValuePair<string, object> keyValuePair4 = key;
						return name2 == keyValuePair4.Key;
					});
				}
				edmTypeReference = ((IEdmProperty)val2).Type;
			}
			else
			{
				KeyValuePair<string, object> keyValuePair2 = key;
				edmTypeReference = (IEdmTypeReference)(object)EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(keyValuePair2.Value.GetType());
			}
			string name = value;
			KeyValuePair<string, object> keyValuePair3 = key;
			AddKeyValues(name, keyValuePair3.Value, edmTypeReference, dictionary, dictionary);
		}
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			values[item.Key] = item.Value;
		}
		return true;
	}

	public static void AddKeyValueToRouteData(this HttpControllerContext controllerContext, KeySegment segment, string keyName = "key")
	{
		IDictionary<string, object> routingConventionsStore = controllerContext.Request.ODataProperties().RoutingConventionsStore;
		IEdmType edmType = ((ODataPathSegment)segment).EdmType;
		IEdmEntityType val = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		int num = segment.Keys.Count();
		foreach (KeyValuePair<string, object> keyValuePair in segment.Keys)
		{
			bool flag = false;
			IEnumerable<IEdmStructuralProperty> source = ExtensionMethods.Key(val);
			Func<IEdmStructuralProperty, bool> predicate = delegate(IEdmStructuralProperty k)
			{
				string name2 = ((IEdmNamedElement)k).Name;
				KeyValuePair<string, object> keyValuePair4 = keyValuePair;
				return name2 == keyValuePair4.Key;
			};
			IEdmStructuralProperty val2 = source.FirstOrDefault(predicate);
			if (val2 == null)
			{
				val2 = ExtensionMethods.Properties((IEdmStructuredType)(object)val).OfType<IEdmStructuralProperty>().FirstOrDefault(delegate(IEdmStructuralProperty p)
				{
					string name2 = ((IEdmNamedElement)p).Name;
					KeyValuePair<string, object> keyValuePair4 = keyValuePair;
					return name2 == keyValuePair4.Key;
				});
				flag = true;
			}
			string text;
			if (flag || num > 1)
			{
				KeyValuePair<string, object> keyValuePair2 = keyValuePair;
				text = keyName + keyValuePair2.Key;
			}
			else
			{
				text = keyName;
			}
			string name = text;
			KeyValuePair<string, object> keyValuePair3 = keyValuePair;
			AddKeyValues(name, keyValuePair3.Value, ((IEdmProperty)val2).Type, controllerContext.RouteData.Values, routingConventionsStore);
		}
	}

	private static void AddKeyValues(string name, object value, IEdmTypeReference edmTypeReference, IDictionary<string, object> routeValues, IDictionary<string, object> odataValues)
	{
		object value2 = null;
		object value3 = null;
		ConstantNode val = (ConstantNode)((value is ConstantNode) ? value : null);
		if (val != null)
		{
			object value4 = val.Value;
			ODataEnumValue val2 = (ODataEnumValue)((value4 is ODataEnumValue) ? value4 : null);
			if (val2 != null)
			{
				value3 = new ODataParameterValue(val2, edmTypeReference);
				value2 = val2.Value;
			}
		}
		else
		{
			value3 = new ODataParameterValue(value, edmTypeReference);
			value2 = value;
		}
		routeValues[name] = value2;
		string key = "DF908045-6922-46A0-82F2-2F6E7F43D1B1_" + name;
		odataValues[key] = value3;
	}

	public static void AddFunctionParameterToRouteData(this HttpControllerContext controllerContext, OperationSegment functionSegment)
	{
		IDictionary<string, object> routingConventionsStore = controllerContext.Request.ODataProperties().RoutingConventionsStore;
		IEdmOperation obj = functionSegment.Operations.First();
		IEdmFunction val = (IEdmFunction)(object)((obj is IEdmFunction) ? obj : null);
		if (val == null)
		{
			return;
		}
		foreach (OperationSegmentParameter parameter in functionSegment.Parameters)
		{
			string name = parameter.Name;
			object parameterValue = functionSegment.GetParameterValue(name);
			AddFunctionParameters(val, name, parameterValue, controllerContext.RouteData.Values, routingConventionsStore, null);
		}
	}

	public static void AddFunctionParameters(IEdmFunction function, string paramName, object paramValue, IDictionary<string, object> routeData, IDictionary<string, object> values, IDictionary<string, string> paramMapping)
	{
		IEdmOperationParameter val = ((IEdmOperation)function).FindParameter(paramName);
		ODataParameterValue value = new ODataParameterValue(paramValue, val.Type);
		string text = paramName;
		if (paramMapping != null)
		{
			text = paramMapping[paramName];
		}
		string key = "DF908045-6922-46A0-82F2-2F6E7F43D1B1_" + text;
		values[key] = value;
		if (!routeData.ContainsKey(text))
		{
			routeData.Add(text, paramValue);
		}
		ODataNullValue val2 = (ODataNullValue)((paramValue is ODataNullValue) ? paramValue : null);
		if (val2 != null)
		{
			routeData[text] = null;
		}
		ODataEnumValue val3 = (ODataEnumValue)((paramValue is ODataEnumValue) ? paramValue : null);
		if (val3 != null)
		{
			routeData[text] = val3.Value;
		}
	}

	public static IDictionary<string, string> BuildParameterMappings(IEnumerable<OperationSegmentParameter> parameters, string segment)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (OperationSegmentParameter parameter in parameters)
		{
			string name = parameter.Name;
			string text = null;
			object value = parameter.Value;
			ConstantNode val = (ConstantNode)((value is ConstantNode) ? value : null);
			if (val != null)
			{
				object value2 = val.Value;
				UriTemplateExpression val2 = (UriTemplateExpression)((value2 is UriTemplateExpression) ? value2 : null);
				if (val2 != null)
				{
					text = val2.LiteralText.Trim();
				}
			}
			else
			{
				text = parameter.Value as string;
			}
			if (text == null || !IsRouteParameter(text))
			{
				throw new ODataException(Error.Format(SRResources.ParameterAliasMustBeInCurlyBraces, parameter.Value, segment));
			}
			text = text.Substring(1, text.Length - 2);
			if (string.IsNullOrEmpty(text))
			{
				throw new ODataException(Error.Format(SRResources.EmptyParameterAlias, parameter.Value, segment));
			}
			dictionary[name] = text;
		}
		return dictionary;
	}

	public static bool IsRouteParameter(string parameterName)
	{
		if (parameterName.StartsWith("{", StringComparison.Ordinal))
		{
			return parameterName.EndsWith("}", StringComparison.Ordinal);
		}
		return false;
	}
}
