using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class LogicalExpression : FilterExpression
{
	private LogicalOperator logicalOperator;

	private List<FilterExpression> expressionList;

	private static readonly string andOperator = string.Format(CultureInfo.InvariantCulture, " AND ");

	private static readonly string orOperator = string.Format(CultureInfo.InvariantCulture, " OR ");

	private static readonly string notOperator = string.Format(CultureInfo.InvariantCulture, "NOT");

	public LogicalOperator Operator
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return logicalOperator;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			logicalOperator = value;
		}
	}

	public List<FilterExpression> ExpressionList
	{
		get
		{
			return expressionList;
		}
		set
		{
			expressionList = value;
		}
	}

	public LogicalExpression(LogicalOperator logicalOperator, List<FilterExpression> expressionList)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.logicalOperator = logicalOperator;
		this.expressionList = expressionList;
	}

	public LogicalExpression(LogicalOperator logicalOperator, FilterExpression expression1, FilterExpression expression2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.logicalOperator = logicalOperator;
		expressionList = new List<FilterExpression>();
		expressionList.Add(expression1);
		expressionList.Add(expression2);
	}

	public LogicalExpression()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		logicalOperator = (LogicalOperator)0;
	}

	internal override string GetMDXClause(IDataModelingColumn column)
	{
		throw new NotSupportedException("This method not supported. Please do not use it.");
	}

	internal override string GetSQLClause(IDataModelingColumn column, CommandParameters parameters)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		string empty = string.Empty;
		LogicalOperator val = logicalOperator;
		switch ((int)val)
		{
		case 1:
			empty = andOperator;
			break;
		case 2:
			empty = orOperator;
			break;
		case 3:
			empty = notOperator;
			break;
		case 0:
			return string.Empty;
		}
		StringBuilder stringBuilder = null;
		if (empty == andOperator || empty == orOperator)
		{
			stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "("));
			foreach (FilterExpression expression in expressionList)
			{
				stringBuilder.Append(expression.GetSQLClause(column, parameters));
				stringBuilder.Append(empty);
			}
			stringBuilder.Remove(stringBuilder.Length - empty.Length, empty.Length);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		else if (empty == notOperator)
		{
			stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "{0}(", notOperator));
			stringBuilder.Append(expressionList[0].GetSQLClause(column, parameters));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	internal override string GetRDMSSQLClause(IDataModelingColumn column, RDMSCartridge cartridge)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		string empty = string.Empty;
		LogicalOperator val = logicalOperator;
		switch ((int)val)
		{
		case 1:
			empty = andOperator;
			break;
		case 2:
			empty = orOperator;
			break;
		case 3:
			empty = notOperator;
			break;
		case 0:
			return string.Empty;
		}
		StringBuilder stringBuilder = null;
		if (empty == andOperator || empty == orOperator)
		{
			stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "("));
			foreach (FilterExpression expression in expressionList)
			{
				stringBuilder.Append(expression.GetRDMSSQLClause(column, cartridge));
				stringBuilder.Append(empty);
			}
			stringBuilder.Remove(stringBuilder.Length - empty.Length, empty.Length);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		else if (empty == notOperator)
		{
			stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "{0}(", notOperator));
			stringBuilder.Append(expressionList[0].GetRDMSSQLClause(column, cartridge));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ")"));
		}
		return Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
	}

	internal override string GetDAXClause(IDataModelingColumn column)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		LogicalOperator val = logicalOperator;
		return (val - 1) switch
		{
			0 => expressionList.Select((FilterExpression expr) => expr.GetDAXClause(column)).Aggregate((string result, string additional) => result + " && " + additional), 
			1 => expressionList.Select((FilterExpression expr) => expr.GetDAXClause(column)).Aggregate((string result, string additional) => result + " || " + additional), 
			2 => "NOT (" + expressionList.Single().GetDAXClause(column) + ")", 
			_ => string.Empty, 
		};
	}

	internal override bool IsCompatibleWithDataType(OleDbType type)
	{
		if (expressionList.Count != 0)
		{
			return expressionList.All((FilterExpression expression) => expression.IsCompatibleWithDataType(type));
		}
		return true;
	}
}
