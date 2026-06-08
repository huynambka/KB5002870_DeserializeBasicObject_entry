using System;
using System.Data.OleDb;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class ConditionalExpression : FilterExpression
{
	private ConditionalOperator conditionalOperator;

	private object conditionValue;

	private static readonly string equalToOperator = string.Format(CultureInfo.InvariantCulture, " = ");

	private static readonly string greaterThanOperator = string.Format(CultureInfo.InvariantCulture, " > ");

	private static readonly string notEqualToOperator = string.Format(CultureInfo.InvariantCulture, " <> ");

	private static readonly string greaterThanEqualToOperator = string.Format(CultureInfo.InvariantCulture, " >= ");

	private static readonly string lesserThanOperator = string.Format(CultureInfo.InvariantCulture, " < ");

	private static readonly string lesserThanEqualToOperator = string.Format(CultureInfo.InvariantCulture, " <= ");

	private static readonly string likeOperator = string.Format(CultureInfo.InvariantCulture, " LIKE ");

	private static readonly string notLikeOperator = string.Format(CultureInfo.InvariantCulture, " NOT LIKE ");

	public ConditionalOperator Operator
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return conditionalOperator;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			conditionalOperator = value;
		}
	}

	public object Value
	{
		get
		{
			return conditionValue;
		}
		set
		{
			conditionValue = value;
		}
	}

	public ConditionalExpression(ConditionalOperator conditionalOperator, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.conditionalOperator = conditionalOperator;
		conditionValue = value;
	}

	public ConditionalExpression()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		conditionalOperator = (ConditionalOperator)0;
	}

	internal override string GetMDXClause(IDataModelingColumn columnInterface)
	{
		throw new NotSupportedException("This method not supported. Please do not use it.");
	}

	internal override string GetSQLClause(IDataModelingColumn columnInterface, CommandParameters parameters)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		DataModelingColumn dataModelingColumn = columnInterface as DataModelingColumn;
		DataModelingTable table = dataModelingColumn.Table;
		DataModelingSandbox sandbox = table.Sandbox;
		string modelName = sandbox.ModelName;
		string name = table.Name;
		string name2 = dataModelingColumn.Name;
		StringBuilder sqlConditionBuilder = new StringBuilder();
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}].[${1}].[{2}]", modelName, name, SandboxNameValidators.EscapeSpecialCharacters(name2));
		if (conditionValue == null)
		{
			if ((int)conditionalOperator == 1)
			{
				sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0} IS NULL", text));
			}
			else
			{
				if ((int)conditionalOperator != 2)
				{
					throw new InvalidOperationException();
				}
				sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, "NOT({0} IS NULL)", text));
			}
		}
		else if ((int)conditionalOperator == 2)
		{
			string text2 = parameters.AddParameter(conditionValue);
			sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, "({0} IS NULL OR NOT({0} = @{1}))", text, text2));
		}
		else
		{
			sqlConditionBuilder.Append(text);
			AppendConditionalOperator(sqlConditionBuilder);
			PrepareConditionBuilder(dataModelingColumn.Name, ref sqlConditionBuilder, parameters);
		}
		return sqlConditionBuilder.ToString();
	}

	private void AppendConditionalOperator(StringBuilder sqlConditionBuilder)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected I4, but got Unknown
		ConditionalOperator val = conditionalOperator;
		switch ((int)val)
		{
		case 1:
			sqlConditionBuilder.Append(equalToOperator);
			break;
		case 2:
			sqlConditionBuilder.Append(notEqualToOperator);
			break;
		case 3:
			sqlConditionBuilder.Append(lesserThanOperator);
			break;
		case 4:
			sqlConditionBuilder.Append(lesserThanEqualToOperator);
			break;
		case 5:
			sqlConditionBuilder.Append(greaterThanOperator);
			break;
		case 6:
			sqlConditionBuilder.Append(greaterThanEqualToOperator);
			break;
		case 7:
			sqlConditionBuilder.Append(likeOperator);
			break;
		case 8:
			sqlConditionBuilder.Append(notLikeOperator);
			break;
		case 9:
			sqlConditionBuilder.Append(likeOperator);
			break;
		case 10:
			sqlConditionBuilder.Append(notLikeOperator);
			break;
		case 11:
			sqlConditionBuilder.Append(likeOperator);
			break;
		case 12:
			sqlConditionBuilder.Append(notLikeOperator);
			break;
		case 13:
			sqlConditionBuilder.Append(greaterThanOperator);
			break;
		case 14:
			sqlConditionBuilder.Append(greaterThanEqualToOperator);
			break;
		case 15:
			sqlConditionBuilder.Append(lesserThanOperator);
			break;
		case 16:
			sqlConditionBuilder.Append(lesserThanEqualToOperator);
			break;
		case 0:
			break;
		}
	}

	private void PrepareConditionBuilder(string name, ref StringBuilder sqlConditionBuilder, CommandParameters parameters)
	{
		string text = parameters.AddParameter(conditionValue);
		sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, "@{0}", text));
	}

	internal override string GetRDMSSQLClause(IDataModelingColumn column, RDMSCartridge cartridge)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		string identEndQuote = cartridge.IdentEndQuote;
		string identStartQuote = cartridge.IdentStartQuote;
		_ = cartridge.StringStartQuote;
		_ = cartridge.StringEndQuote;
		StringBuilder stringBuilder = new StringBuilder();
		if (conditionValue == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", identStartQuote, FixEscapeCharacter(column.Name, identEndQuote), identEndQuote);
			if (conditionValue == null)
			{
				if ((int)conditionalOperator == 1)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0} IS NULL", text));
				}
				else
				{
					if ((int)conditionalOperator != 2)
					{
						throw new InvalidOperationException();
					}
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0} IS NOT NULL", text));
				}
			}
		}
		else
		{
			stringBuilder.Append("(");
			if ((int)conditionalOperator == 2)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", identStartQuote, FixEscapeCharacter(column.Name, identEndQuote), identEndQuote);
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0} IS NULL OR", text2));
			}
			AppendConditionalColumnReference(column, stringBuilder, cartridge);
			AppendConditionalOperator(stringBuilder);
			AppendConditionalValue(column, stringBuilder, cartridge);
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}

	private void AppendConditionalColumnReference(IDataModelingColumn column, StringBuilder sqlConditionBuilder, RDMSCartridge cartridge)
	{
		switch (column.DataType)
		{
		case OleDbType.Date:
		case OleDbType.Filetime:
		case OleDbType.DBDate:
		case OleDbType.DBTime:
		case OleDbType.DBTimeStamp:
			sqlConditionBuilder.AppendFormat(CultureInfo.InvariantCulture, cartridge.DateColumnFormat, column.Name);
			break;
		default:
			sqlConditionBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", cartridge.IdentStartQuote, FixEscapeCharacter(column.Name, cartridge.IdentEndQuote), cartridge.IdentEndQuote);
			break;
		}
	}

	private void AppendConditionalValue(IDataModelingColumn column, StringBuilder sqlConditionBuilder, RDMSCartridge cartridge)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected I4, but got Unknown
		string stringStartQuote = cartridge.StringStartQuote;
		string stringEndQuote = cartridge.StringEndQuote;
		string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", stringStartQuote, FixEscapeCharacter(conditionValue, stringEndQuote), stringEndQuote);
		switch (column.DataType)
		{
		case OleDbType.Boolean:
			sqlConditionBuilder.Append(((bool)conditionValue) ? 1 : 0);
			break;
		case OleDbType.BSTR:
		case OleDbType.Guid:
		case OleDbType.Char:
		case OleDbType.WChar:
		case OleDbType.VarChar:
		case OleDbType.LongVarChar:
		case OleDbType.VarWChar:
		case OleDbType.LongVarWChar:
		{
			ConditionalOperator val = conditionalOperator;
			switch (val - 7)
			{
			case 0:
			case 1:
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}%{2}", stringStartQuote, FixEscapeCharacter(conditionValue, stringEndQuote), stringEndQuote);
				break;
			case 2:
			case 3:
				text = string.Format(CultureInfo.InvariantCulture, "{0}%{1}{2}", stringStartQuote, FixEscapeCharacter(conditionValue, stringEndQuote), stringEndQuote);
				break;
			case 4:
			case 5:
				text = string.Format(CultureInfo.InvariantCulture, "{0}%{1}%{2}", stringStartQuote, FixEscapeCharacter(conditionValue, stringEndQuote), stringEndQuote);
				break;
			}
			sqlConditionBuilder.Append(text);
			break;
		}
		case OleDbType.Date:
		case OleDbType.Filetime:
		case OleDbType.DBDate:
		case OleDbType.DBTime:
		case OleDbType.DBTimeStamp:
			sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, cartridge.DateValueFormat, conditionValue));
			break;
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.Single:
		case OleDbType.Double:
		case OleDbType.Currency:
		case OleDbType.Decimal:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
		case OleDbType.Numeric:
		case OleDbType.VarNumeric:
			sqlConditionBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}", conditionValue));
			break;
		default:
			sqlConditionBuilder.Append(text.ToString());
			break;
		}
	}

	private static string PrepareValueForQuery(object query)
	{
		string text = Convert.ToString(query, CultureInfo.InvariantCulture);
		return text.Replace("'", "''");
	}

	private static string FixEscapeCharacter(object query, string replaceCharacter)
	{
		string text = Convert.ToString(query, CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(replaceCharacter))
		{
			text = text.Replace(replaceCharacter, replaceCharacter + replaceCharacter);
		}
		return text;
	}

	internal override string GetDAXClause(IDataModelingColumn column)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		ConditionalOperator val = conditionalOperator;
		switch (val - 1)
		{
		case 0:
			if (conditionValue == null)
			{
				return string.Format(CultureInfo.InvariantCulture, "ISBLANK({0})", DAXColumn(column));
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}={1}", DAXColumn(column), DAXValue(column, Value));
		case 4:
		case 12:
			return string.Format(CultureInfo.InvariantCulture, "({0}>{1} && (NOT ISBLANK({0})))", DAXColumn(column), DAXValue(column, Value));
		case 5:
		case 13:
			return string.Format(CultureInfo.InvariantCulture, "({0}>={1} && (NOT ISBLANK({0})))", DAXColumn(column), DAXValue(column, Value));
		case 2:
		case 14:
			return string.Format(CultureInfo.InvariantCulture, "({0}<{1} && (NOT ISBLANK({0})))", DAXColumn(column), DAXValue(column, Value));
		case 3:
		case 15:
			return string.Format(CultureInfo.InvariantCulture, "({0}<={1} && (NOT ISBLANK({0})))", DAXColumn(column), DAXValue(column, Value));
		default:
			return string.Empty;
		}
	}

	private static string DAXColumn(IDataModelingColumn column)
	{
		DataModelingColumn dataModelingColumn = column as DataModelingColumn;
		if (column == null)
		{
			return string.Empty;
		}
		return "'" + dataModelingColumn.Table.Name + "'[" + SandboxNameValidators.EscapeSpecialCharacters(column.Name) + "]";
	}

	private static string DAXValue(IDataModelingColumn column, object conditionValue)
	{
		switch (column.DataType)
		{
		case OleDbType.Boolean:
			if (!(bool)conditionValue)
			{
				return "FALSE()";
			}
			return "TRUE()";
		case OleDbType.BSTR:
		case OleDbType.Guid:
		case OleDbType.Char:
		case OleDbType.WChar:
		case OleDbType.VarChar:
		case OleDbType.LongVarChar:
		case OleDbType.VarWChar:
		case OleDbType.LongVarWChar:
			return string.Format(CultureInfo.InvariantCulture, "\"{0}\"", conditionValue.ToString().Replace("\"", "\"\""));
		case OleDbType.Date:
		case OleDbType.Filetime:
		case OleDbType.DBDate:
		case OleDbType.DBTime:
		case OleDbType.DBTimeStamp:
		{
			DateTime dateTime = (DateTime)conditionValue;
			return string.Format(CultureInfo.InvariantCulture, "(DATE({0},{1},{2})+TIME({3},{4},{5}))", dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
		}
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.Single:
		case OleDbType.Double:
		case OleDbType.Currency:
		case OleDbType.Decimal:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
		case OleDbType.Numeric:
		case OleDbType.VarNumeric:
			return string.Format(CultureInfo.InvariantCulture, "{0}", conditionValue);
		default:
			return conditionValue.ToString();
		}
	}

	internal override bool IsCompatibleWithDataType(OleDbType type)
	{
		return CommandParameters.IsValueCompatibleWithDataType(conditionValue, type);
	}
}
