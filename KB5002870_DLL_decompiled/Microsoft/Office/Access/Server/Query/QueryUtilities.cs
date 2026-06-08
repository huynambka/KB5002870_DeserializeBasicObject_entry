using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryUtilities
{
	private static readonly char[] s_invalidObjectNameChars = new char[5] { '!', '`', '.', '[', ']' };

	private static readonly char[] s_fieldSeparators = new char[2] { '.', '!' };

	private static readonly Regex s_objectNameGrammar = new Regex("^[^\\p{Cc}\\s\\!\\`\\.\\[\\]][^\\p{Cc}\\!\\`\\.\\[\\]]{0,71}$");

	internal static bool IsNull(object value)
	{
		if (value != null)
		{
			return value == DBNull.Value;
		}
		return true;
	}

	internal static DateTime TranslateToDateTime(AbstractSyntaxTreeNode astNode)
	{
		bool flag = true;
		if (astNode.Children == null || (astNode.Children.Length != 3 && astNode.Children.Length != 6))
		{
			return DateTime.MinValue;
		}
		if (3 == astNode.Children.Length)
		{
			flag = false;
		}
		try
		{
			if (flag)
			{
				return new DateTime((int)astNode.Children[0].Value, (int)astNode.Children[1].Value, (int)astNode.Children[2].Value, (int)astNode.Children[3].Value, (int)astNode.Children[4].Value, (int)astNode.Children[5].Value, 0, DateTimeKind.Local);
			}
			return new DateTime((int)astNode.Children[0].Value, (int)astNode.Children[1].Value, (int)astNode.Children[2].Value);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1937272162u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryUtilities.TranslateToDateTime: Invalid DATE/DATETIME arguments in expression.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
		}
	}

	internal static string TranslateToISO8601DateTimeString(AbstractSyntaxTreeNode astNode)
	{
		DateTime dateTime = TranslateToDateTime(astNode);
		if (DateTime.MinValue == dateTime)
		{
			return null;
		}
		return DateTimeToISO8601DateTime(dateTime);
	}

	internal static string DateTimeToISO8601DateTime(DateTime dateTime)
	{
		return SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime);
	}

	internal static void FillInSchema(IObjectMetaData metaData, ExecutionPlan executionPlan)
	{
		if (executionPlan == null)
		{
			throw new ArgumentNullException("executionPlan");
		}
		foreach (SchemaField schemaField in executionPlan.SchemaFields)
		{
			metaData.Fields.Add(schemaField);
		}
	}

	internal static string GetAxlAttribute(XmlReader xmlReader, string name)
	{
		string attribute = xmlReader.GetAttribute(name, "http://schemas.microsoft.com/office/accessservices/2009/11/application");
		if (attribute != null)
		{
			return attribute;
		}
		return xmlReader.GetAttribute(name);
	}

	internal static bool ValidObjectName(string value)
	{
		if (value == null || value.Length > 72)
		{
			return false;
		}
		return s_objectNameGrammar.IsMatch(value);
	}

	internal static bool ValidQualifiedFieldName(string value)
	{
		if (value == null || value.Length > 64)
		{
			return false;
		}
		string[] array = value.Split('.');
		foreach (string input in array)
		{
			if (!s_objectNameGrammar.IsMatch(input))
			{
				return false;
			}
		}
		return true;
	}

	internal static string QualifyField(string sourceName, string fieldName)
	{
		if (string.IsNullOrEmpty(sourceName))
		{
			return fieldName;
		}
		return sourceName + "." + fieldName;
	}

	internal static string QualifyBracketField(string sourceName, string fieldName)
	{
		if (string.IsNullOrEmpty(sourceName))
		{
			return StringUtilities.Bracket(fieldName);
		}
		return StringUtilities.Bracket(sourceName) + "." + StringUtilities.Bracket(fieldName);
	}

	internal static bool ParseField(string field, out string sourceName, out string fieldName)
	{
		return StringUtilities.ParseObjectAndProperty(field, out sourceName, out fieldName);
	}

	internal static void ParseLikePattern(string pattern, out string value, out bool begins, out bool wildcards)
	{
		string[] array = pattern.Split('*');
		if (2 == array.Length)
		{
			value = array[0];
			begins = true;
			wildcards = true;
		}
		else if (1 == array.Length)
		{
			value = array[0];
			begins = false;
			wildcards = false;
		}
		else
		{
			value = array[1];
			begins = false;
			wildcards = true;
		}
	}

	internal static bool IsNumber(SPFieldType fieldType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between I4 and Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between I4 and Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between I4 and Unknown
		if (9 == (int)fieldType || 5 == (int)fieldType || 1 == (int)fieldType || 8 == (int)fieldType || 10 == (int)fieldType)
		{
			return true;
		}
		return false;
	}

	internal static void ResolveAstReferences(QueryReferenceResolver referenceResolver, AbstractSyntaxTreeNode astNode)
	{
		AbstractSyntaxTreeNode.AstOperation operation = astNode.Operation;
		if (operation == AbstractSyntaxTreeNode.AstOperation.Variable || operation == AbstractSyntaxTreeNode.AstOperation.Property)
		{
			string fieldName = (string)astNode.Value;
			astNode.ReplaceWithName(referenceResolver.Resolve(fieldName));
			return;
		}
		foreach (AbstractSyntaxTreeNode item in AstNodeChildrenWrapper(astNode))
		{
			ResolveAstReferences(referenceResolver, item);
		}
	}

	internal static IEnumerable<AbstractSyntaxTreeNode> AstNodeChildrenWrapper(AbstractSyntaxTreeNode astNode)
	{
		AbstractSyntaxTreeNode[] children = astNode.Children;
		if (children == null)
		{
			yield break;
		}
		try
		{
			AbstractSyntaxTreeNode[] array = children;
			for (int i = 0; i < array.Length; i++)
			{
				yield return array[i];
			}
		}
		finally
		{
		}
	}

	internal static bool CoerceValueToBool(object value, bool treatNullAsFalse, bool throwQueryExceptionOnCalcError)
	{
		try
		{
			if (treatNullAsFalse && value == null)
			{
				return false;
			}
			if (throwQueryExceptionOnCalcError && value is AbstractSyntaxTreeInternalError)
			{
				switch (((AbstractSyntaxTreeInternalError)value).ErrorCode)
				{
				case CalcAstErrorCodes.EvaluateDiv0:
					throw new QueryException(AccessServerMessageId.QueryException_FailedFilterEvaluation_DivZero);
				case CalcAstErrorCodes.EvaluateValue:
					throw new QueryException(AccessServerMessageId.QueryException_FailedFilterOperation);
				default:
					throw new QueryException(AccessServerMessageId.QueryException_FailedFilterEvaluation_CalcLibGeneral);
				}
			}
			return (bool)value;
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(1664121201u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "QueryUtilities.CoerceValueToBool: Cannot convert value '{0}'({1}) to bool. Exception: {{{2}}}", value, (value != null) ? value.GetType().Name : "null", ex);
			throw new QueryException(AccessServerMessageId.InternalError);
		}
	}

	internal static AstValueTypeInformation GetAstValueTypeFromSPFieldTypeForFixup(SPFieldType fieldType, bool isMultiValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		switch (fieldType - 6)
		{
		default:
			if ((int)fieldType != 11 && (int)fieldType != 15)
			{
				break;
			}
			goto case 0;
		case 0:
			return AstValueTypeInformation.String;
		case 1:
			if (isMultiValue)
			{
				return AstValueTypeInformation.String;
			}
			break;
		}
		return GetAstValueTypeFromSPFieldType(fieldType);
	}

	internal static AstValueTypeInformation GetAstValueTypeFromSPFieldType(SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		switch (fieldType - 1)
		{
		default:
			if ((int)fieldType != 29)
			{
				break;
			}
			goto case 7;
		case 1:
		case 2:
			return AstValueTypeInformation.String;
		case 3:
			return AstValueTypeInformation.Date;
		case 0:
		case 4:
		case 6:
		case 8:
		case 9:
			return AstValueTypeInformation.Number;
		case 7:
		case 18:
		case 20:
		case 21:
			return AstValueTypeInformation.Boolean;
		case 5:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 19:
			break;
		}
		ULS.SendTraceTag(1718188598u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "QueryUtilities.GetAstValueTypeFromSPFieldType: Unknown field type '{0}'.", fieldType);
		return AstValueTypeInformation.Undefined;
	}
}
