using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CamlHelper
{
	internal enum BuiltInOrderBy
	{
		None,
		ID,
		Path,
		NVPField
	}

	internal static string GetFieldXml(string fieldName, string displayName, SPFieldType fieldType, bool isRequired, bool isReadOnly, bool isSortable, bool isHidden, bool isSealed, bool isIndexed, int? numberOfLines, string otherFieldAttributes)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder(128);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Field Name=\"{0}\" StaticName=\"{0}\" DisplayName=\"{1}\" Type=\"{2}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" ", new object[3]
		{
			fieldName,
			displayName,
			((object)fieldType).ToString()
		});
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Required = \"{0}\" ReadOnly=\"{1}\" Sortable=\"{2}\" Hidden=\"{3}\" Sealed=\"{4}\" Indexed=\"{5}\" ", isRequired.ToString().ToUpperInvariant(), isReadOnly.ToString().ToUpperInvariant(), isSortable.ToString().ToUpperInvariant(), isHidden.ToString().ToUpperInvariant(), isSealed.ToString().ToUpperInvariant(), isIndexed.ToString().ToUpperInvariant());
		if (numberOfLines.HasValue)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "NumLines=\"{0}\" ", new object[1] { numberOfLines });
		}
		if (!string.IsNullOrEmpty(otherFieldAttributes))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, otherFieldAttributes);
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "></Field>");
		return stringBuilder.ToString();
	}

	internal static SPQuery GetCamlQuery(CamlQueryHelper.OperationType operationType, string fieldName, SPFieldType fieldType, string fieldValue)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetCamlQuery(operationType, fieldName, fieldType, fieldValue, BuiltInOrderBy.None);
	}

	internal static SPQuery GetCamlQuery(CamlQueryHelper.OperationType operationType, string fieldName, SPFieldType fieldType, string fieldValue, BuiltInOrderBy orderBy)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(operationType, fieldName, fieldType, fieldValue);
		camlQueryHelper.AddOrderByClause(orderBy);
		return camlQueryHelper.Query;
	}

	internal static SPQuery GetCamlQuery(CamlQueryHelper.OperationType operationType, string fieldName, SPFieldType fieldType, string fieldValue, string orderBy, bool sortAscending)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(operationType, fieldName, fieldType, fieldValue);
		if (!string.IsNullOrEmpty(orderBy))
		{
			camlQueryHelper.AddOrderByClause(orderBy, sortAscending);
		}
		return camlQueryHelper.Query;
	}
}
