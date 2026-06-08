using System;
using System.Data.SqlClient;
using System.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class SqlErrorConverter
{
	internal const string TermStoreExceptionIdentifier = "TermStoreEx:";

	internal const string AuthorizedAccessExceptionIdentifier = "AccessDeniedEx:";

	internal const string TermStoreErrorCodeExceptionIdentifier = "TermStoreErrorCodeEx:";

	private const string ErrorPrefix = "ECMTaxonomyError_";

	private const string StringIdPrefix = "SqlError_";

	private const string Delimiter = ".";

	private const int HomographTermSetError = 22;

	private const int HomographTermError = 23;

	private const int QuotaError = 28;

	private static string MapErrorMessage(int errorId, string message)
	{
		string text = "SqlError_" + errorId;
		string text2 = "";
		try
		{
			switch (errorId)
			{
			case 22:
			case 23:
				text2 = Resources.GetString(text);
				if (!string.IsNullOrEmpty(message))
				{
					message = message.Trim();
					if (message.StartsWith(";", StringComparison.Ordinal))
					{
						message = message.Substring(1);
					}
				}
				ULS.SendTraceTag(1714975341u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Sql exception readable message: " + text2 + " Those objects(name(Guid)) are: " + message);
				break;
			case 28:
			{
				if (int.TryParse(message, out var result))
				{
					switch (result)
					{
					case 1:
						text2 = Resources.GetString("SqlError_28_Term");
						break;
					case 2:
						text2 = Resources.GetString("SqlError_28_TermSet");
						break;
					case 3:
						text2 = Resources.GetString("SqlError_28_Group");
						break;
					case 6:
						text2 = Resources.GetString("SqlError_28_Label");
						break;
					case 7:
						text2 = Resources.GetString("SqlError_28_Property");
						break;
					case 4:
					case 5:
						break;
					}
				}
				else
				{
					ULS.SendTraceTag(1946711u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid sql quota error message {0}", message);
				}
				break;
			}
			default:
				text2 = Resources.GetString(text);
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(2020571748u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid sql error message Id: " + text);
					text2 = Resources.GetString("ErrorFailedToReadOrWriteDatabase");
				}
				ULS.SendTraceTag(2020571749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Sql exception readable message: " + text2);
				break;
			}
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(2020571752u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid sql error message Id: " + text);
		}
		catch (MissingManifestResourceException)
		{
			ULS.SendTraceTag(2020571753u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid sql error message Id: " + text);
		}
		return text2;
	}

	internal static string MapErrorMessage(string sqlErrorMessage)
	{
		int result = 0;
		if (string.IsNullOrEmpty(sqlErrorMessage))
		{
			return sqlErrorMessage;
		}
		string text = sqlErrorMessage.Trim();
		if (text.StartsWith("ECMTaxonomyError_", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text.Substring("ECMTaxonomyError_".Length);
			int num = text2.IndexOf(".", StringComparison.OrdinalIgnoreCase);
			string text3 = null;
			string message = null;
			if (num > 0)
			{
				text3 = text2.Substring(0, num);
				message = text2.Substring(checked(text3.Length + ".".Length));
			}
			else
			{
				text3 = text2;
			}
			if (int.TryParse(text3, out result))
			{
				text = MapErrorMessage(result, message);
			}
		}
		else
		{
			text = Resources.GetString("ErrorFailedToReadOrWriteDatabase");
		}
		if (result > 0)
		{
			return "TermStoreErrorCodeEx:" + text;
		}
		return "TermStoreEx:" + text;
	}

	internal static bool IsUnexpectedError(SqlException exception)
	{
		if (string.IsNullOrEmpty(exception.Message))
		{
			return false;
		}
		if (exception.Message.Trim().StartsWith("ECMTaxonomyError_", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int number = exception.Number;
		if (number == 2601 || number == 2627)
		{
			return false;
		}
		return true;
	}

	internal static bool IsPartitionReadOnlyError(SqlException exception)
	{
		return exception.Message.Trim().StartsWith("ECMTaxonomyError_29", StringComparison.OrdinalIgnoreCase);
	}
}
