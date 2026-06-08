using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq.Rules;

internal class AttachmentProcessor
{
	public static Expression Process(Expression e)
	{
		string entitySet = null;
		int itemId = 0;
		string name = null;
		if (!(e is MethodCallExpression { Method: var methodInfo } methodCallExpression))
		{
			return e;
		}
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = methodInfo.GetGenericMethodDefinition();
		}
		if (OpUtil.Q_Where != methodInfo)
		{
			return e;
		}
		if (!TryGetPrimaryKey(methodCallExpression.Arguments[1], ref entitySet, ref itemId, ref name))
		{
			return e;
		}
		if (!(methodCallExpression.Arguments[0] is MethodCallExpression { Method: var methodInfo2 } methodCallExpression2))
		{
			return e;
		}
		if (methodInfo2.IsGenericMethod)
		{
			methodInfo2 = methodInfo2.GetGenericMethodDefinition();
		}
		if (OpUtil.Q_Where != methodInfo2)
		{
			return e;
		}
		if (!TryGetPrimaryKey(methodCallExpression2.Arguments[1], ref entitySet, ref itemId, ref name))
		{
			return e;
		}
		if (!(methodCallExpression2.Arguments[0] is MethodCallExpression { Method: var methodInfo3 } methodCallExpression3))
		{
			return e;
		}
		if (methodInfo3.IsGenericMethod)
		{
			methodInfo3 = methodInfo3.GetGenericMethodDefinition();
		}
		if (OpUtil.Q_Where != methodInfo3)
		{
			return e;
		}
		if (!TryGetPrimaryKey(methodCallExpression3.Arguments[1], ref entitySet, ref itemId, ref name))
		{
			return e;
		}
		if (string.IsNullOrEmpty(entitySet) || itemId == 0 || string.IsNullOrEmpty(name))
		{
			return e;
		}
		if (!TryGetWeb(methodCallExpression3.Arguments[0], out var connection, out var resourceSetNameToList))
		{
			return e;
		}
		if (!resourceSetNameToList.TryGetValue(entitySet, out var value))
		{
			return e;
		}
		DataFile attachment = connection.GetAttachment(value.Name, itemId, name);
		if (attachment == null)
		{
			return e;
		}
		SPFile file = attachment.File;
		if (file == null || !file.Exists)
		{
			return e;
		}
		DataServiceEntity dataServiceEntity = new DataServiceEntity();
		dataServiceEntity.Token = "65D086F8-7D5C-404A-A6CF-12D869A59AF1";
		dataServiceEntity.Properties["EntitySet"] = entitySet;
		dataServiceEntity.Properties["ItemId"] = itemId;
		dataServiceEntity.Properties["Name"] = attachment;
		return Expression.Constant(new DataServiceEntity[1] { dataServiceEntity }, typeof(IEnumerable<DataServiceEntity>));
	}

	private static bool TryGetWeb(Expression e, out SPDataConnection connection, out IDictionary<string, SPDataList> resourceSetNameToList)
	{
		connection = null;
		resourceSetNameToList = null;
		if (!(e is MethodCallExpression { Method: var methodInfo } methodCallExpression))
		{
			return false;
		}
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = methodInfo.GetGenericMethodDefinition();
		}
		if (OpUtil.Q_AsQueryable != methodInfo)
		{
			return false;
		}
		if (!(methodCallExpression.Arguments[0] is MethodCallExpression { Method: var methodInfo2 } methodCallExpression2))
		{
			return false;
		}
		if (methodInfo2.IsGenericMethod)
		{
			methodInfo2 = methodInfo2.GetGenericMethodDefinition();
		}
		if (OpUtil.SPQ_SelectWithConnection != methodInfo2)
		{
			return false;
		}
		if (!(methodCallExpression2.Arguments[2] is ConstantExpression constantExpression))
		{
			return false;
		}
		connection = constantExpression.Value as SPDataConnection;
		if (connection == null)
		{
			return false;
		}
		if (!(methodCallExpression2.Arguments[3] is ConstantExpression constantExpression2))
		{
			return false;
		}
		resourceSetNameToList = constantExpression2.Value as IDictionary<string, SPDataList>;
		if (resourceSetNameToList == null)
		{
			return false;
		}
		return true;
	}

	private static bool TryGetPrimaryKey(Expression e, ref string entitySet, ref int itemId, ref string name)
	{
		if (!(e is UnaryExpression unaryExpression))
		{
			return false;
		}
		if (!(unaryExpression.Operand is LambdaExpression lambdaExpression))
		{
			return false;
		}
		if (!(lambdaExpression.Body is BinaryExpression binaryExpression) || ExpressionType.Equal != binaryExpression.NodeType)
		{
			return false;
		}
		ConstantExpression constantExpression = binaryExpression.Right as ConstantExpression;
		UnaryExpression unaryExpression2 = binaryExpression.Left as UnaryExpression;
		if (constantExpression == null || unaryExpression2 == null)
		{
			constantExpression = binaryExpression.Left as ConstantExpression;
			unaryExpression2 = binaryExpression.Right as UnaryExpression;
			if (constantExpression == null || unaryExpression2 == null)
			{
				return false;
			}
		}
		if (!(unaryExpression2.Operand is MethodCallExpression methodCallExpression) || !methodCallExpression.IsLateBoundGetValueExpression())
		{
			return false;
		}
		ConstantExpression constantExpression2 = (ConstantExpression)methodCallExpression.Arguments[1];
		string resourcePropertyName = DataServiceUtil.GetResourcePropertyName(constantExpression2.Value);
		if (string.Equals(resourcePropertyName, "EntitySet", StringComparison.OrdinalIgnoreCase))
		{
			entitySet = constantExpression.Value as string;
			if (entitySet == null)
			{
				return false;
			}
			return true;
		}
		if (string.Equals(resourcePropertyName, "ItemId", StringComparison.OrdinalIgnoreCase))
		{
			if (!(constantExpression.Value is int))
			{
				return false;
			}
			itemId = (int)constantExpression.Value;
			return true;
		}
		if (string.Equals(resourcePropertyName, "Name", StringComparison.OrdinalIgnoreCase))
		{
			name = constantExpression.Value as string;
			if (name == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
