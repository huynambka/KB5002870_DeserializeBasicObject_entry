using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class SqlExceptionExtensions
{
	private const string defaultConstraintViolationExceptionTemplate = "The (?<{0}>.+) statement conflicted with the (?<{1}>.+) constraint \"(?<{2}>.+)\". The conflict occurred in database \"(?<{3}>.+)\", table \"(?<{4}>.+)\", (?<{5}>.+).";

	private const string gnOperationType = "operationtype";

	private const string gnConstraintType = "constrainttype";

	private const string gnConstraintName = "constraintname";

	private const string gnDatabaseName = "databasename";

	private const string gnTableName = "tablename";

	private const string gnObjectName = "objectname";

	private const string CheckConstraint = "CHECK";

	private const string ForeignKeyConstraint = "FOREIGN KEY";

	private const string ForeignKeySameTableConstraint = "FOREIGN KEY SAME TABLE";

	private const string ReferenceConstraint = "REFERENCE";

	private const string SameTableReferenceConstraint = "SAME TABLE REFERENCE";

	private static HashSet<int> _communicationErrors = new HashSet<int> { -2, 53, 233, 10054, 10053, 40197, 40501 };

	private static string ConstraintType(this SqlException ex)
	{
		string constraintType = string.Empty;
		try
		{
			string expected = string.Format(CultureInfo.InvariantCulture, "The (?<{0}>.+) statement conflicted with the (?<{1}>.+) constraint \"(?<{2}>.+)\". The conflict occurred in database \"(?<{3}>.+)\", table \"(?<{4}>.+)\", (?<{5}>.+).", "operationtype", "constrainttype", "constraintname", "databasename", "tablename", "objectname");
			ExtractConstraintDataFromMessage(ex.Message, expected, out var _, out constraintType, out var _, out var _, out var _, out var _);
		}
		catch (Exception)
		{
		}
		return constraintType;
	}

	private static bool ExtractConstraintDataFromMessage(string message, string expected, out string operationType, out string constraintType, out string constraintName, out string databaseName, out string tableName, out string objectFullName)
	{
		Regex regex = new Regex(expected);
		Match match = regex.Match(message);
		operationType = (constraintType = (constraintName = (databaseName = (tableName = (objectFullName = string.Empty)))));
		if (match.Success)
		{
			string[] groupNames = regex.GetGroupNames();
			foreach (string text in groupNames)
			{
				switch (text)
				{
				case "operationtype":
					operationType = match.Groups[text].Value;
					break;
				case "constrainttype":
					constraintType = match.Groups[text].Value;
					break;
				case "constraintname":
					constraintName = match.Groups[text].Value;
					break;
				case "databasename":
					databaseName = match.Groups[text].Value;
					break;
				case "tablename":
					tableName = match.Groups[text].Value;
					break;
				case "objectname":
					objectFullName = match.Groups[text].Value;
					break;
				}
			}
			return true;
		}
		return false;
	}

	internal static bool IsMonitorableCommunicationException(this SqlException exception)
	{
		return exception.Number == 121;
	}

	internal static bool IsCommunicationException(this SqlException exception)
	{
		if (!_communicationErrors.Contains(exception.Number))
		{
			return exception.IsMonitorableCommunicationException();
		}
		return true;
	}

	internal static bool IsMismatchedDatabaseVersionException(this SqlException exception)
	{
		if (exception.Number != 2812)
		{
			return exception.Number == 207;
		}
		return true;
	}

	internal static bool IsReadOnlyException(this SqlException exception)
	{
		return exception.Number == 3906;
	}

	internal static bool IsPrimaryKeyException(this SqlException exception)
	{
		return exception.Number == 2627;
	}

	internal static bool IsUniqueConstraintViolation(this SqlException exception)
	{
		return exception.Number == 2601;
	}

	internal static bool PossiblyDueToStaleConnectionString(this SqlException ex)
	{
		if (ex.Number != 2 && ex.Number != 4060 && ex.Number != 53)
		{
			return ex.Number == 10060;
		}
		return true;
	}

	internal static bool IsForeignKeyConstraintViolation(this SqlException exception)
	{
		string text = exception.ConstraintType();
		if (exception.Number == 547)
		{
			switch (text)
			{
			default:
				return text == string.Empty;
			case "FOREIGN KEY":
			case "FOREIGN KEY SAME TABLE":
			case "REFERENCE":
			case "SAME TABLE REFERENCE":
				return true;
			}
		}
		return false;
	}

	internal static bool IsCheckConstraintViolation(this SqlException exception)
	{
		if (exception.Number == 547)
		{
			return exception.ConstraintType() == "CHECK";
		}
		return false;
	}

	internal static bool IsUnknownConstraintViolation(this SqlException exception)
	{
		if (exception.Number == 547)
		{
			return exception.ConstraintType() == string.Empty;
		}
		return false;
	}

	internal static bool IsConnectionDroppedError(this SqlException ex)
	{
		if (ex.Number != 233 && ex.Number != 10054 && ex.Number != 10053 && ex.Number != 40197 && ex.Number != 40501 && ex.Number != 4060)
		{
			return ex.Number == 18456;
		}
		return true;
	}

	internal static bool IsDeadlockError(this SqlException ex)
	{
		foreach (SqlError error in ex.Errors)
		{
			if (error.Number == 1205)
			{
				return true;
			}
		}
		return false;
	}
}
