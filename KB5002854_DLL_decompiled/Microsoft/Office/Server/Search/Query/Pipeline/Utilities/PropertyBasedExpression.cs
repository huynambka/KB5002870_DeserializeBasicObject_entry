using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class PropertyBasedExpression<TResultType> : Expression<TResultType>, IPropertyBasedExpression<TResultType>, IExpression<TResultType>
{
	private Dictionary<string, Type> ExpressionFields { get; set; }

	public PropertyBasedExpression(Dictionary<string, Type> expressionFields)
	{
		ExpressionFields = expressionFields;
	}

	private PropertyBasedExpression(PropertyBasedExpression<TResultType> master)
		: base((Expression<TResultType>)master)
	{
		ExpressionFields = master.ExpressionFields;
	}

	protected override IExpression<TResultType> CreateWorkerImpl()
	{
		return new PropertyBasedExpression<TResultType>(this);
	}

	internal void Compile(string expression)
	{
		Compile(expression, (ExpressionCompiler<TResultType>.GetFieldType)((string field) => GetFieldType(field, ExpressionFields)));
	}

	public TResultType Execute(IReadOnlyPropertyCollection properties)
	{
		TResultType val = default(TResultType);
		BuildCompatibleRecord(properties);
		return Execute();
	}

	private void BuildCompatibleRecord(IReadOnlyPropertyCollection properties)
	{
		CreateCompatibleRecord();
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)base.CompatibleRecDescr)
		{
			object value = null;
			properties.TryGetValue(item.Name, out value);
			if (value != null)
			{
				base.CompatibleRec[item.Position].Value = value;
			}
		}
	}

	internal static ITypeDescriptor GetFieldType(string field, Dictionary<string, Type> expressionFields)
	{
		KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties();
		Type value = null;
		ITypeDescriptor result = null;
		try
		{
			expressionFields?.TryGetValue(field, out value);
			if (value == null)
			{
				object value2 = null;
				keywordQueryProperties._Properties.TryGetValue(field, out value2);
				if (value2 != null)
				{
					value = value2.GetType();
				}
			}
			if (value == null)
			{
				return null;
			}
			if (value == typeof(string))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.StringType;
			}
			else if (value == typeof(int))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.Int32Type;
			}
			else if (value == typeof(DateTime))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.DateTimeType;
			}
			else if (value == typeof(Guid))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.GuidType;
			}
			else if (value == typeof(bool))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;
			}
			else if (value == typeof(double))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.DoubleType;
			}
			else if (value == typeof(decimal))
			{
				result = (ITypeDescriptor)(object)BuiltInTypes.DecimalType;
			}
			else
			{
				ULS.SendTraceTag(922561u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ContextCondition: Field {0} is of unsupported type {1}", field, value.FullName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(922562u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContextCondition: Exception while trying to evaluate type of '{0}': {1}", field, ex.ToString());
			return null;
		}
		return result;
	}
}
