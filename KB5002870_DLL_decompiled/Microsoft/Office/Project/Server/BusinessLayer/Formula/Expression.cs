using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal abstract class Expression
{
	protected ExpressionType expressionType;

	private FieldExpression[] dependentFields = new FieldExpression[0];

	public abstract string Name { get; }

	public ExpressionType ExpressionType => expressionType;

	protected Expression(ExpressionType expressionType)
	{
		this.expressionType = expressionType;
	}

	public abstract object Evaluate(IFieldEvaluator context, Guid nodeId);

	public virtual FieldExpression[] GetDependentFields()
	{
		return dependentFields;
	}

	protected void InitDependentFields(FieldExpression[] dependentFields)
	{
		this.dependentFields = dependentFields;
	}

	protected static FieldExpression[] Merge(Expression[] expressions)
	{
		if (expressions == null)
		{
			return new FieldExpression[0];
		}
		int num = 0;
		FieldExpression[][] array = new FieldExpression[expressions.Length][];
		for (int i = 0; i < expressions.Length; i++)
		{
			array[i] = expressions[i].GetDependentFields();
			num += array[i].Length;
		}
		FieldExpression[] array2 = new FieldExpression[num];
		int num2 = 0;
		for (int j = 0; j < expressions.Length; j++)
		{
			array[j].CopyTo(array2, num2);
			num2 += array[j].Length;
		}
		return array2;
	}

	protected static FieldExpression[] Merge(FieldExpression[] fields1, FieldExpression[] fields2)
	{
		if (fields1 == null)
		{
			return fields2;
		}
		if (fields2 == null)
		{
			return fields1;
		}
		FieldExpression[] array = new FieldExpression[fields1.Length + fields2.Length];
		fields1.CopyTo(array, 0);
		fields2.CopyTo(array, fields1.Length);
		return array;
	}

	protected static FieldExpression[] Merge(FieldExpression[] fields1, FieldExpression[] fields2, FieldExpression[] fields3)
	{
		if (fields1 == null)
		{
			return Merge(fields2, fields3);
		}
		if (fields2 == null)
		{
			return Merge(fields1, fields3);
		}
		if (fields3 == null)
		{
			return Merge(fields1, fields2);
		}
		FieldExpression[] array = new FieldExpression[fields1.Length + fields2.Length + fields3.Length];
		fields1.CopyTo(array, 0);
		fields2.CopyTo(array, fields1.Length);
		fields3.CopyTo(array, fields1.Length + fields2.Length);
		return array;
	}

	public override string ToString()
	{
		return Name;
	}
}
