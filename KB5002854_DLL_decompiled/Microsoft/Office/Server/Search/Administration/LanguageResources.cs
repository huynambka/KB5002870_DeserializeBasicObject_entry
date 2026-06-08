using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class LanguageResources
{
	internal static void InstallLanguageResources(SqlSession session, string databaseManager)
	{
		ULS.SendTraceTag(17106502u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}::InstallOOBData - LanguageResources.InstallLanguageResources - Enter", databaseManager);
		string cmdText = "DELETE FROM MSSLanguageResources WHERE Author = N'SYSTEM'";
		using (SqlCommand command = new SqlCommand(cmdText))
		{
			session.ExecuteNonQuery(command);
		}
		string text = "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Office Server\\16.0\\Search\\Setup";
		string text2 = "InstallDirectory";
		object value = Registry.GetValue(text, text2, string.Empty);
		if (value == null)
		{
			throw new IOException(string.Format(CultureInfo.InvariantCulture, "Registry value {0} not found at {1}", new object[2] { text2, text }));
		}
		if (!(value is string))
		{
			throw new IOException(string.Format(CultureInfo.InvariantCulture, "Registry value {0} at {1} has wrong type (string type expected)", new object[2] { text2, text }));
		}
		string text3 = (string)value;
		if (text3 == string.Empty)
		{
			throw new IOException(string.Format(CultureInfo.InvariantCulture, "Registry value {0} at {1} is empty", new object[2] { text2, text }));
		}
		string path = Path.Combine(text3, "Bin\\languageresources.txt");
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Phrase", typeof(string));
		dataTable.Columns.Add("Mapping", typeof(string));
		dataTable.Columns.Add("Type", typeof(string));
		dataTable.Columns.Add("Locale", typeof(string));
		dataTable.Columns.Add("Author", typeof(string));
		dataTable.Columns.Add("Created", typeof(DateTime));
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (TextReader textReader = new StreamReader(path, Encoding.Unicode))
		{
			if (textReader.Peek() == -1)
			{
				ULS.SendTraceTag(17106503u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}::InstallOOBData - InstallLanguageResources - Empty File", databaseManager);
				return;
			}
			while (true)
			{
				string text4 = textReader.ReadLine();
				if (text4 != null)
				{
					try
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow.ItemArray = text4.Split('\t');
						dataTable.Rows.Add(dataRow);
					}
					catch (ArgumentException ex)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "{0}::InstallOOBData - InstallLanguageResources - ArgumentException \"{1}\" while trying to read line \"{2}\" from languageresources.txt", new object[3] { databaseManager, ex.Message, text4 });
						throw new IOException(message, ex);
					}
					catch (DataException ex2)
					{
						string message2 = string.Format(CultureInfo.InvariantCulture, "{0}::InstallOOBData - InstallLanguageResources - DataException \"{1}\" while trying to read line \"{2}\" from languageresources.txt", new object[3] { databaseManager, ex2.Message, text4 });
						throw new IOException(message2, ex2);
					}
					continue;
				}
				break;
			}
		}
		try
		{
			session.ExecuteBulkCopy(dataTable, "MSSLanguageResources", null, setIdentityInsertOn: false);
		}
		catch (SqlException ex3)
		{
			if (ex3.Number == 2601)
			{
				ULS.SendTraceTag(17106504u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "{0}::InstallOOBData - LanguageResources.InstallLanguageResources.InstallLanguageResources - Got a duplicate row", databaseManager);
			}
			throw;
		}
		ULS.SendTraceTag(17106505u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}::InstallOOBData - LanguageResources.InstallLanguageResources.InstallLanguageResources - Leave", databaseManager);
	}
}
