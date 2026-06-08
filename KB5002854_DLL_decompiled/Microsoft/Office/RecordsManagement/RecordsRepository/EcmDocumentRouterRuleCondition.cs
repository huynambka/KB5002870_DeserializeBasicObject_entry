using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleCondition
{
	internal const string ColumnAttribute = "Column";

	internal const string OperatorAttribute = "Operator";

	internal const string ValueAttribute = "Value";

	private string columnName;

	private string op;

	private object matchValue;

	private SPFieldType columnType;

	private string columnTypeAsStringIfInvalid;

	internal string ColumnName => columnName;

	internal string Operator => op;

	internal object MatchValue => matchValue;

	internal SPFieldType ColumnType => columnType;

	internal string ColumnTypeAsStringIfInvalid => columnTypeAsStringIfInvalid;

	internal EcmDocumentRouterRuleCondition(string columnName, string op, string matchValue, SPFieldType columnType, string typeAsString)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		this.columnName = columnName;
		this.op = op;
		this.matchValue = matchValue;
		this.columnType = columnType;
		columnTypeAsStringIfInvalid = typeAsString;
	}

	internal static bool IsValidFieldForRuleConditions(SPField field)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (field == null)
		{
			return false;
		}
		SPFieldType type = field.Type;
		if ((int)type == 11 || (int)type == 17 || (int)type == 20)
		{
			return false;
		}
		return true;
	}
}
