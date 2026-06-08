using System;
using System.Xml;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class JoinsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Join";

	internal JoinsCompiler()
		: base("Join")
	{
	}

	internal static bool ValidJoinCombinationTypes(Type leftJoinType, Type rightJoinType)
	{
		if (leftJoinType == rightJoinType)
		{
			return true;
		}
		if (leftJoinType == typeof(double))
		{
			return IsValidJoinTypeForOpposingDouble(rightJoinType);
		}
		if (rightJoinType == typeof(double))
		{
			return IsValidJoinTypeForOpposingDouble(leftJoinType);
		}
		return false;
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Left");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "LeftProperty");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Right");
		string axlAttribute4 = QueryUtilities.GetAxlAttribute(xmlReader, "RightProperty");
		string axlAttribute5 = QueryUtilities.GetAxlAttribute(xmlReader, "Type");
		if (string.IsNullOrEmpty(axlAttribute))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinLeftSourceName);
		}
		if (string.IsNullOrEmpty(axlAttribute2))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinLeftPropertyName);
		}
		if (string.IsNullOrEmpty(axlAttribute3))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinRightSourceName);
		}
		if (string.IsNullOrEmpty(axlAttribute4))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinRightPropertyName);
		}
		QueryObjectSource queryObjectSource = queryObject.Sources.Find(axlAttribute);
		if (queryObjectSource == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinLeftSourceName);
		}
		IObjectMetaData objectMetaData = context.MetaDataCache[queryObjectSource.Name];
		if (objectMetaData == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinLeftSourceName);
		}
		SchemaField schemaField = objectMetaData.Fields.FindByDisplayName(axlAttribute2);
		if (schemaField == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinLeftPropertyName);
		}
		QueryObjectSource queryObjectSource2 = queryObject.Sources.Find(axlAttribute3);
		if (queryObjectSource2 == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinRightSourceName);
		}
		IObjectMetaData objectMetaData2 = context.MetaDataCache[queryObjectSource2.Name];
		if (objectMetaData2 == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinRightSourceName);
		}
		SchemaField schemaField2 = objectMetaData2.Fields.FindByDisplayName(axlAttribute4);
		if (schemaField2 == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinRightPropertyName);
		}
		QueryObjectJoinType type;
		if (string.IsNullOrEmpty(axlAttribute5) || string.Equals(axlAttribute5, "Inner", StringComparison.OrdinalIgnoreCase))
		{
			type = QueryObjectJoinType.Inner;
		}
		else if (string.Equals(axlAttribute5, "Left Outer", StringComparison.OrdinalIgnoreCase))
		{
			type = QueryObjectJoinType.LeftOuter;
		}
		else
		{
			if (!string.Equals(axlAttribute5, "Right Outer", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1953854312u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "JoinsCompiler.ExecuteCompilation: Invalid join type '{0}'.", axlAttribute5);
				throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinType);
			}
			type = QueryObjectJoinType.RightOuter;
		}
		if (!ValidJoinCombination(schemaField, schemaField2))
		{
			ULS.SendTraceTag(1953854313u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "JoinsCompiler.ExecuteCompilation: Joins with field types '{0}' and '{1}' is not valid.", ((object)schemaField.Type).ToString(), ((object)schemaField2.Type).ToString());
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinPropertyType);
		}
		QueryObjectSourceField leftProperty = new QueryObjectSourceField(schemaField, queryObjectSource);
		QueryObjectSourceField rightProperty = new QueryObjectSourceField(schemaField2, queryObjectSource2);
		QueryObjectJoin queryObjectJoin = queryObject.Joins.FindJoinBySource(queryObjectSource, queryObjectSource2);
		if (queryObjectJoin != null)
		{
			ULS.SendTraceTag(1681026159u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Failing query compliation because multi-field joins are not permitted.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
		}
		if (queryObject.Joins.FindJoinBySource(queryObjectSource2, queryObjectSource) != null)
		{
			ULS.SendTraceTag(1681026160u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Failing query compliation because a multi-field join specified inconsistent join sides.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
		}
		queryObject.Joins.Add(new QueryObjectJoin(leftProperty, rightProperty, type));
	}

	private static bool IsValidJoinTypeForOpposingDouble(Type opposingType)
	{
		if (opposingType == typeof(int))
		{
			return true;
		}
		return false;
	}

	private static bool ValidJoinCombination(SchemaField leftJoinField, SchemaField rightJoinField)
	{
		if (!ValidJoinPropertyType(leftJoinField))
		{
			return false;
		}
		if (!ValidJoinPropertyType(rightJoinField))
		{
			return false;
		}
		Type typeFromSchemaField = DataUtilities.GetTypeFromSchemaField(leftJoinField);
		Type typeFromSchemaField2 = DataUtilities.GetTypeFromSchemaField(rightJoinField);
		return ValidJoinCombinationTypes(typeFromSchemaField, typeFromSchemaField2);
	}

	private static bool ValidJoinPropertyType(SchemaField sourceField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		SPFieldType type = sourceField.Type;
		switch (type - 1)
		{
		case 0:
		case 1:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 13:
		case 16:
			return true;
		default:
			return false;
		}
	}
}
