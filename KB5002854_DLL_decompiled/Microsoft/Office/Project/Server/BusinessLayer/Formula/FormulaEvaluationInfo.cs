using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal struct FormulaEvaluationInfo : IComparable<FormulaEvaluationInfo>
{
	private int order;

	private int entityId;

	private int fieldId;

	private Expression formula;

	private int visited;

	public int[] Successors;

	public int numAntecessors;

	public int Order
	{
		get
		{
			return order;
		}
		set
		{
			order = value;
		}
	}

	public Expression Formula
	{
		get
		{
			return formula;
		}
		set
		{
			formula = value;
		}
	}

	public int Visited
	{
		get
		{
			return visited;
		}
		set
		{
			visited = value;
		}
	}

	public int EntityId
	{
		get
		{
			return entityId;
		}
		set
		{
			entityId = value;
		}
	}

	public int FieldId
	{
		get
		{
			return fieldId;
		}
		set
		{
			fieldId = value;
		}
	}

	public FormulaEvaluationInfo(int entityId, int fieldId, Expression formula, int[] successors)
	{
		order = 0;
		this.entityId = entityId;
		this.fieldId = fieldId;
		this.formula = formula;
		Successors = successors;
		visited = 0;
		numAntecessors = 0;
	}

	public int CompareTo(FormulaEvaluationInfo evalInfo)
	{
		return Order - evalInfo.Order;
	}

	public bool Equals(FormulaEvaluationInfo evalInfo)
	{
		return Order == evalInfo.Order;
	}

	public static bool operator ==(FormulaEvaluationInfo evalInfo, FormulaEvaluationInfo evalInfo2)
	{
		return evalInfo2.Order == evalInfo.Order;
	}

	public static bool operator !=(FormulaEvaluationInfo evalInfo, FormulaEvaluationInfo evalInfo2)
	{
		return evalInfo2.Order != evalInfo.Order;
	}

	public override int GetHashCode()
	{
		return Order;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is FormulaEvaluationInfo formulaEvaluationInfo)
		{
			return formulaEvaluationInfo.Order == Order;
		}
		return false;
	}

	public override string ToString()
	{
		return "Order = " + Order + ", Successors = " + ((Successors != null) ? Successors.Length : 0);
	}
}
