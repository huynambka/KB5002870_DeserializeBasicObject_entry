using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Client;

internal class RESTfulExpressionEvaluator
{
	private ProxyContext m_proxyContext;

	private ProxyContext ProxyContext => m_proxyContext;

	private ClientServiceHost ServiceHost => m_proxyContext.ServiceHost;

	internal RESTfulExpressionEvaluator(ProxyContext proxyContext)
	{
		m_proxyContext = proxyContext;
	}

	internal object EvaluateExpressionInternalNullIfNotHasValue(object contextObject, EdmParserNode node)
	{
		bool hasValue;
		object result = EvaluateExpressionInternal(contextObject, node, out hasValue);
		if (!hasValue)
		{
			return null;
		}
		return result;
	}

	internal object EvaluateExpressionInternal(object contextObject, EdmParserNode node, out bool hasValue)
	{
		if (contextObject == null)
		{
			throw new ArgumentNullException("contextObject");
		}
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		return EvaluateExpression(contextObject, node, out hasValue);
	}

	private object EvaluateExpression(object contextObject, EdmParserNode node, out bool hasValue)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		switch (node.NodeType)
		{
		case EdmParserNodeType.Literal:
			hasValue = true;
			return node.ValueObject;
		case EdmParserNodeType.Id:
			return EvaluateMember(contextObject, node.Value, out hasValue);
		case EdmParserNodeType.MemberAccess:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue);
			if (hasValue)
			{
				return EvaluateExpression(obj, node.Exp2, out hasValue);
			}
			hasValue = false;
			return obj;
		}
		case EdmParserNodeType.UnaryOp:
			if (node.TokenType == Tokens.Not)
			{
				object value = EvaluateExpression(contextObject, node.Exp1, out hasValue);
				if (!hasValue)
				{
					hasValue = true;
					return true;
				}
				bool flag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				hasValue = true;
				return !flag;
			}
			ServiceHost.SendTraceTag(6411785u, TraceLevel.Error, "Invalid expression {0}", node.Value);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", node.Value));
		case EdmParserNodeType.BinaryOp:
			return EvaluateBinaryExpression(contextObject, node, out hasValue);
		case EdmParserNodeType.MethodCall:
			return EvaluateFunctionCall(contextObject, node, out hasValue);
		default:
			ServiceHost.SendTraceTag(6411786u, TraceLevel.Error, "Invalid expression {0}", node.Value);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", node.Value));
		}
	}

	private object EvaluateMember(object contextObject, string id, out bool hasValue)
	{
		object obj = contextObject;
		string[] array = id.Split('/');
		foreach (string text in array)
		{
			if (obj == null)
			{
				hasValue = false;
				return null;
			}
			Type type = obj.GetType();
			ServerStub serverStub = ProxyMap.GetServerStub(type, ServiceHost);
			ValueTypeConverter valueTypeConverter = null;
			if (serverStub != null)
			{
				obj = ((!ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.ExpandoFieldQuery) || !serverStub.HasExpandoFields || serverStub.TryGetPropertyInfo(text, ProxyContext, out var _)) ? serverStub.GetProperty(obj, text, ProxyContext) : serverStub.GetExpandoFieldValue(obj, text));
				continue;
			}
			if ((valueTypeConverter = ProxyMap.GetValueTypeConverter(type, ServiceHost)) != null)
			{
				obj = valueTypeConverter.GetProperty(obj, text, ProxyContext);
				continue;
			}
			ServiceHost.SendTraceTag(6411787u, TraceLevel.Error, "Cannot find member {0} on type {1}", id, type.FullName);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", id));
		}
		hasValue = true;
		return obj;
	}

	private object EvaluateBinaryExpression(object contextObject, EdmParserNode node, out bool hasValue)
	{
		bool hasValue2;
		bool hasValue3;
		switch (node.TokenType)
		{
		case Tokens.And:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue2);
			if (!Convert.ToBoolean(obj, CultureInfo.InvariantCulture))
			{
				hasValue = true;
				return false;
			}
			object obj2 = EvaluateExpression(contextObject, node.Exp2, out hasValue3);
			bool flag = Convert.ToBoolean(obj2, CultureInfo.InvariantCulture);
			hasValue = true;
			return flag;
		}
		case Tokens.Or:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue2);
			if (Convert.ToBoolean(obj, CultureInfo.InvariantCulture))
			{
				hasValue = true;
				return true;
			}
			object obj2 = EvaluateExpression(contextObject, node.Exp2, out hasValue3);
			bool flag = Convert.ToBoolean(obj2, CultureInfo.InvariantCulture);
			hasValue = true;
			return flag;
		}
		case Tokens.Lt:
		case Tokens.Le:
		case Tokens.Gt:
		case Tokens.Ge:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue2);
			object obj2 = EvaluateExpression(contextObject, node.Exp2, out hasValue3);
			if (!hasValue2 || !hasValue3)
			{
				hasValue = true;
				return false;
			}
			int num = ObjectsCompare(obj, obj2);
			hasValue = true;
			return (node.TokenType == Tokens.Gt && num > 0) || (node.TokenType == Tokens.Ge && num >= 0) || (node.TokenType == Tokens.Lt && num < 0) || (node.TokenType == Tokens.Le && num <= 0);
		}
		case Tokens.Eq:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue2);
			object obj2 = EvaluateExpression(contextObject, node.Exp2, out hasValue3);
			if (!hasValue2 || !hasValue3)
			{
				hasValue = true;
				return false;
			}
			hasValue = true;
			return ObjectsEqual(obj, obj2);
		}
		case Tokens.Ne:
		{
			object obj = EvaluateExpression(contextObject, node.Exp1, out hasValue2);
			object obj2 = EvaluateExpression(contextObject, node.Exp2, out hasValue3);
			if (!hasValue2 || !hasValue3)
			{
				hasValue = true;
				return false;
			}
			hasValue = true;
			return !ObjectsEqual(obj, obj2);
		}
		default:
			ServiceHost.SendTraceTag(6411788u, TraceLevel.Error, "Invalid expression {0}", node.Value);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", node.Value));
		}
	}

	private object EvaluateFunctionCall(object contextObject, EdmParserNode node, out bool hasValue)
	{
		switch (node.Value)
		{
		case "startswith":
		{
			if (node.NodeList.Count != 2 || node.NodeList[1].NodeType != EdmParserNodeType.Literal || node.NodeList[1].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411789u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			object obj2 = EvaluateExpression(contextObject, node.NodeList[0], out hasValue);
			if (!hasValue || obj2 == null)
			{
				hasValue = true;
				return false;
			}
			if (!(obj2 is string text2))
			{
				ServiceHost.SendTraceTag(6411790u, TraceLevel.Error, "Invalid expression {0}. The objLeft {1} is not a string.", node.Value, obj2.ToString());
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			hasValue = true;
			return text2.StartsWith(node.NodeList[1].Value, StringComparison.Ordinal);
		}
		case "substringof":
		{
			if (node.NodeList.Count != 2 || node.NodeList[0].NodeType != EdmParserNodeType.Literal || node.NodeList[0].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411791u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			object obj = EvaluateExpression(contextObject, node.NodeList[1], out hasValue);
			if (!hasValue || obj == null)
			{
				hasValue = true;
				return false;
			}
			if (!(obj is string text))
			{
				ServiceHost.SendTraceTag(6411792u, TraceLevel.Error, "Invalid expression {0}, the objRight {1} is not a string.", node.Value, obj.ToString());
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			hasValue = true;
			return text.IndexOf(node.NodeList[0].Value, StringComparison.Ordinal) >= 0;
		}
		case "isof":
			return EvaluateTypeFunctionCall(contextObject, node, out hasValue);
		case "cast":
			return EvaluateTypeFunctionCall(contextObject, node, out hasValue);
		default:
			ServiceHost.SendTraceTag(6411793u, TraceLevel.Error, "Invalid expression {0}", node.Value);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
		}
	}

	private object EvaluateTypeFunctionCall(object contextObject, EdmParserNode node, out bool hasValue)
	{
		string value;
		object obj;
		if (node.NodeList.Count == 1)
		{
			if (node.NodeList[0].NodeType != EdmParserNodeType.Literal || node.NodeList[0].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411794u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			value = node.NodeList[0].Value;
			obj = contextObject;
			hasValue = true;
		}
		else
		{
			if (node.NodeList.Count != 2)
			{
				ServiceHost.SendTraceTag(6411796u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			if (node.NodeList[1].NodeType != EdmParserNodeType.Literal || node.NodeList[1].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411795u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			value = node.NodeList[1].Value;
			obj = EvaluateExpression(contextObject, node.NodeList[0], out hasValue);
		}
		Type isOfCastType = GetIsOfCastType(value);
		if (!hasValue)
		{
			return null;
		}
		if (node.Value == "isof")
		{
			if (obj == null)
			{
				hasValue = true;
				return false;
			}
			hasValue = true;
			return isOfCastType.IsAssignableFrom(obj.GetType());
		}
		return CastValue(obj, isOfCastType, out hasValue);
	}

	private Type GetIsOfCastType(string typeName)
	{
		if (!EdmTypeUtility.TryGetTypeFromEdmPrimitiveTypeName(typeName, out var type))
		{
			ValueTypeConverter valueTypeConverterForEdmTypeName = ProxyMap.GetValueTypeConverterForEdmTypeName(typeName, ServiceHost);
			if (valueTypeConverterForEdmTypeName == null)
			{
				ServerStub serverStubForEdmTypeName = ProxyMap.GetServerStubForEdmTypeName(typeName, ServiceHost);
				if (serverStubForEdmTypeName == null)
				{
					ServiceHost.SendTraceTag(6411797u, TraceLevel.Error, "Cannot find type for {0}", typeName);
					throw new InvalidClientQueryException(Resources.GetString("InvalidRequestUnknownEdmType", typeName));
				}
				return serverStubForEdmTypeName.TargetType;
			}
			return valueTypeConverterForEdmTypeName.TargetType;
		}
		return type;
	}

	private object CastValue(object obj, Type type, out bool hasValue)
	{
		if (obj == null)
		{
			hasValue = true;
			return null;
		}
		if (type.IsAssignableFrom(obj.GetType()))
		{
			hasValue = true;
			return obj;
		}
		if (CouldCastPrimitiveType(type) && CouldCastPrimitiveType(obj.GetType()))
		{
			ServiceHost.SendTraceTag(6411798u, TraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Cast {0} to type {1}", new object[2]
			{
				obj.ToString(),
				type.FullName
			}));
			hasValue = true;
			return Convert.ChangeType(obj, type, CultureInfo.InvariantCulture);
		}
		ServiceHost.SendTraceTag(6411799u, TraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Cannot cast {0} to type {1}, return null", new object[2]
		{
			obj.ToString(),
			type.FullName
		}));
		hasValue = false;
		return null;
	}

	private bool CouldCastPrimitiveType(Type type)
	{
		if (type.IsPrimitive || type == typeof(string))
		{
			return true;
		}
		return false;
	}

	internal Expression GetExpression(EdmParserNode node, Expression p)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		switch (node.NodeType)
		{
		case EdmParserNodeType.Literal:
			return Expression.Constant(node.ValueObject, node.ValueObject.GetType());
		case EdmParserNodeType.Id:
			return GetExpressionProperty(node, p);
		case EdmParserNodeType.MemberAccess:
		{
			Expression expression6 = GetExpression(node.Exp1, p);
			return GetExpression(node.Exp2, expression6);
		}
		case EdmParserNodeType.UnaryOp:
		{
			Expression expression5 = GetExpression(node.Exp1, p);
			return Expression.Not(expression5);
		}
		case EdmParserNodeType.BinaryOp:
		{
			Expression expression3 = GetExpression(node.Exp1, p);
			Expression expression4 = GetExpression(node.Exp2, p);
			return GetBinaryExpression(GetExpressionType(node.TokenType), expression3, expression4);
		}
		case EdmParserNodeType.MethodCall:
			if (node.Value == "startswith")
			{
				if (node.NodeList.Count != 2 || node.NodeList[1].NodeType != EdmParserNodeType.Literal || node.NodeList[1].TokenType != Tokens.String)
				{
					throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
				}
				Expression expression = Expression.Constant(node.NodeList[1].Value, typeof(string));
				MethodInfo method = typeof(string).GetMethod("StartsWith", new Type[1] { typeof(string) });
				Expression expression2 = GetExpression(node.NodeList[0], p);
				return Expression.Call(expression2, method, expression);
			}
			if (node.Value == "substringof")
			{
				if (node.NodeList.Count != 2 || node.NodeList[0].NodeType != EdmParserNodeType.Literal || node.NodeList[0].TokenType != Tokens.String)
				{
					throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
				}
				Expression expression = Expression.Constant(node.NodeList[0].Value, typeof(string));
				MethodInfo method = typeof(string).GetMethod("Contains", new Type[1] { typeof(string) });
				Expression expression2 = GetExpression(node.NodeList[1], p);
				return Expression.Call(expression2, method, expression);
			}
			if (node.Value == "isof" || node.Value == "cast")
			{
				return GetExpressionIsOfCast(node, p);
			}
			ServiceHost.SendTraceTag(6411800u, TraceLevel.Error, "Cannot handle the expression {0}, {1}", node.Value, node.NodeType);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
		default:
			ServiceHost.SendTraceTag(6411801u, TraceLevel.Error, "Cannot handle the expression {0}, {1}", node.Value, node.NodeType);
			throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", node.Value));
		}
	}

	private Expression GetExpressionProperty(EdmParserNode node, Expression p)
	{
		Expression expression = p;
		string[] array = node.Value.Split('/');
		foreach (string text in array)
		{
			bool flag = false;
			if (ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.ExpandoFieldQuery))
			{
				ServerStub serverStub = ProxyMap.GetServerStub(expression.Type, ServiceHost);
				if (serverStub != null && serverStub.HasExpandoFields && !serverStub.TryGetPropertyInfo(text, ProxyContext, out var _) && serverStub.TryGetMethodInfo("GetFieldValue", ProxyContext, out var method))
				{
					MethodInfo method2 = expression.Type.GetMethod(method.OriginalName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string) }, null);
					if (method2 != null)
					{
						expression = Expression.Call(expression, method2, Expression.Constant(text, typeof(string)));
						flag = true;
					}
				}
			}
			if (!flag)
			{
				PropertyInfo property2 = RequestProcessor.GetProperty(expression, text, ProxyContext);
				expression = Expression.MakeMemberAccess(expression, property2);
			}
		}
		return expression;
	}

	private Expression GetExpressionIsOfCast(EdmParserNode node, Expression p)
	{
		string value;
		Expression expression;
		if (node.NodeList.Count == 1)
		{
			if (node.NodeList[0].NodeType != EdmParserNodeType.Literal || node.NodeList[0].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411802u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			value = node.NodeList[0].Value;
			expression = p;
		}
		else
		{
			if (node.NodeList.Count != 2)
			{
				ServiceHost.SendTraceTag(6411804u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			if (node.NodeList[1].NodeType != EdmParserNodeType.Literal || node.NodeList[1].TokenType != Tokens.String)
			{
				ServiceHost.SendTraceTag(6411803u, TraceLevel.Error, "Invalid expression {0}", node.Value);
				throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidFunction", node.Value));
			}
			value = node.NodeList[1].Value;
			expression = GetExpression(node.NodeList[0], p);
		}
		Type isOfCastType = GetIsOfCastType(value);
		if (node.Value == "isof")
		{
			return Expression.TypeIs(expression, isOfCastType);
		}
		return Expression.Convert(expression, isOfCastType);
	}

	private ExpressionType GetExpressionType(Tokens op)
	{
		return op switch
		{
			Tokens.And => ExpressionType.AndAlso, 
			Tokens.Or => ExpressionType.OrElse, 
			Tokens.Gt => ExpressionType.GreaterThan, 
			Tokens.Ge => ExpressionType.GreaterThanOrEqual, 
			Tokens.Lt => ExpressionType.LessThan, 
			Tokens.Le => ExpressionType.LessThanOrEqual, 
			Tokens.Eq => ExpressionType.Equal, 
			Tokens.Ne => ExpressionType.NotEqual, 
			_ => throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", op.ToString())), 
		};
	}

	private Expression GetBinaryExpression(ExpressionType op, Expression left, Expression right)
	{
		if (left.Type.IsEnum && !right.Type.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(left.Type);
			left = Expression.Convert(left, underlyingType);
			if (right.Type != underlyingType)
			{
				right = Expression.Convert(right, underlyingType);
			}
		}
		else if (!left.Type.IsEnum && right.Type.IsEnum)
		{
			Type underlyingType2 = Enum.GetUnderlyingType(right.Type);
			right = Expression.Convert(right, underlyingType2);
			if (left.Type != underlyingType2)
			{
				left = Expression.Convert(left, underlyingType2);
			}
		}
		if (ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.ExpandoFieldQuery))
		{
			if (left.Type == typeof(object) && right.Type != typeof(object))
			{
				left = Expression.Convert(left, right.Type);
			}
			else if (left.Type != typeof(object) && right.Type == typeof(object))
			{
				right = Expression.Convert(right, left.Type);
			}
		}
		return Expression.MakeBinary(op, left, right);
	}

	private static int ObjectsCompare(object left, object right)
	{
		return RequestProcessor.ObjectsCompare(left, right);
	}

	private static bool ObjectsEqual(object obj1, object obj2)
	{
		return RequestProcessor.ObjectsEqual(obj1, obj2);
	}
}
