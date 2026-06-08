using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AccessConstraintExceptionMap : AccessSqlExceptionMap
{
	private const string Check = "CHECK";

	private const string ForeignKey = "FOREIGN KEY";

	private const string ForeignKeySameTable = "FOREIGN KEY SAME TABLE";

	private const string Reference = "REFERENCE";

	private const string SameTableReference = "SAME TABLE REFERENCE";

	private const string Insert = "INSERT";

	private const string Update = "UPDATE";

	private const string Delete = "DELETE";

	private const string sqlError547 = "The (.+) statement conflicted with the (.+) constraint \"(.+)\". The conflict occurred in database \"(.+)\", table \"(.+)\"(.*)\\.";

	internal AccessConstraintExceptionMap(bool designTime)
		: base(designTime)
	{
	}

	internal override AccessServerMessageId GetAccessExceptionId(int errorNumber, string errorMessage, out IList<string> parameters)
	{
		IList<string> parameters2 = new List<string>();
		if (!new Regex("The (.+) statement conflicted with the (.+) constraint \"(.+)\". The conflict occurred in database \"(.+)\", table \"(.+)\"(.*)\\.").IsMatch(errorMessage) || !AccessExceptionMap.ExtractParameters("The (.+) statement conflicted with the (.+) constraint \"(.+)\". The conflict occurred in database \"(.+)\", table \"(.+)\"(.*)\\.", errorMessage, out parameters2))
		{
			parameters = null;
			return AccessServerMessageId.AccessSqlException_GenericError;
		}
		switch (parameters2[1])
		{
		case "CHECK":
			return ProcessCheckConstraintViolation(out parameters, parameters2[2], parameters2[4]);
		case "FOREIGN KEY":
		case "FOREIGN KEY SAME TABLE":
		case "REFERENCE":
		case "SAME TABLE REFERENCE":
			return ProcessForeignKeyViolation(out parameters, parameters2[4], parameters2[0]);
		default:
			parameters = null;
			ULS.SendTraceTag(1337564u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessConstraintExceptionHandlerMap.GetAccessExceptionId: '{0}' is not a CHECK or FOREIGN KEY constraint.", parameters2[1]);
			return AccessServerMessageId.AccessSqlException_GenericError;
		}
	}

	private AccessServerMessageId ProcessCheckConstraintViolation(out IList<string> outParameters, string constraintName, string tableName)
	{
		outParameters = new List<string>();
		TryProcessCheckConstraintDefinition(constraintName, tableName, out var columnName, out var validationMessage);
		if (base.DesignTime)
		{
			if (string.IsNullOrEmpty(columnName))
			{
				outParameters.Add(tableName);
				return AccessServerMessageId.AccessSqlException_SqlError547_CheckConstraint_Design_Table;
			}
			outParameters.Add(columnName);
			return AccessServerMessageId.AccessSqlException_SqlError547_CheckConstraint_Design_Column;
		}
		if (!string.IsNullOrEmpty(validationMessage))
		{
			outParameters.Add(validationMessage);
			return AccessServerMessageId.AccessSqlException_ErrorMessage;
		}
		if (string.IsNullOrEmpty(columnName))
		{
			outParameters.Add(tableName);
		}
		else
		{
			outParameters.Add(columnName);
		}
		return AccessServerMessageId.AccessSqlException_SqlError547_CheckConstraint_Runtime;
	}

	private static void TryProcessCheckConstraintDefinition(string constraintName, string tableName, out string columnName, out string validationMessage)
	{
		columnName = string.Empty;
		validationMessage = string.Empty;
		try
		{
			string objectDefinition = AccessObject.GetObjectDefinition(tableName, 100);
			IEnumerable<XElement> source = XElement.Parse(objectDefinition).Descendants(TableDefinition.CheckConstraintElement);
			XElement xElement = source.FirstOrDefault((XElement check) => check.Attribute(TableDefinition.AxlNameAttribute).Value.Equals(constraintName, StringComparison.Ordinal));
			if (xElement != null)
			{
				XElement xElement2 = xElement.Element(TableDefinition.AxlPropertyRefElement);
				if (xElement2 != null)
				{
					columnName = xElement2.Attribute(TableDefinition.NameAttribute).Value;
				}
				XAttribute xAttribute = xElement.Attribute(TableDefinition.AxlMessageAttribute);
				if (xAttribute != null)
				{
					validationMessage = xElement.Attribute(TableDefinition.AxlMessageAttribute).Value;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is SqlException || ex is XmlException)
			{
				ULS.SendTraceTag(1337565u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessConstraintExceptionHandlerMap.TryProcessCheckConstraintDefinition: Exception thrown {{{0}}}.", ex);
			}
			else
			{
				ULS.SendExceptionTag(1605658u, ULSCat.msoulscat_ACCSRV_Data, ex, "AccessConstraintExceptionHandlerMap.TryProcessCheckConstraintDefinition: Unexpected exception thrown.");
			}
		}
	}

	private AccessServerMessageId ProcessForeignKeyViolation(out IList<string> outParameters, string tableName, string action)
	{
		outParameters = new List<string>();
		outParameters.Add(tableName);
		if (base.DesignTime)
		{
			return AccessServerMessageId.AccessSqlException_SqlError547_ForeignKey_Design;
		}
		switch (action)
		{
		case "INSERT":
		case "UPDATE":
			return AccessServerMessageId.AccessSqlException_SqlError547_ForeignKey_RuntimeInsertUpdate;
		case "DELETE":
			return AccessServerMessageId.AccessSqlException_SqlError547_ForeignKey_RuntimeDelete;
		default:
			ULS.SendTraceTag(1337566u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessConstraintExceptionHandlerMap.ProcessForeignKeyViolation: '{0}' is not INSERT, DELETE, or UPDATE action.", action);
			return AccessServerMessageId.AccessSqlException_GenericError;
		}
	}
}
