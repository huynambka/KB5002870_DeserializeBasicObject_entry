using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Search;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("4199BD5D-C360-49BD-B526-0E46721B4B0E")]
internal abstract class DatabaseManager
{
	internal const string DatabaseScriptName = "SearchDB.sql";

	internal const string InsertErrorMessageWithErrorId = "INSERT INTO MSSCRAWLERRORLIST(ErrorId, hrResult, Errorlevel, ErrorMsg) values(";

	internal const string InsertErrorMessage = "INSERT INTO MSSCRAWLERRORLIST(hrResult, Errorlevel, ErrorMsg) values(";

	internal const string UpdateMarkDelete = "UPDATE MSSCRAWLERRORLIST SET MARKDELETE = 1 WHERE hrResult in (";

	private const string CleanupTableQuery = "DELETE FROM {0}";

	private SqlSession sqlSession;

	private SqlSession sourceSqlSession;

	private bool needsRestore;

	protected static string DefaultQPParametersScript = "\r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_HardErrors', 0x80070002, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_HardErrors', 0x80070079, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041602, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041605, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041606, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041607, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041619, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x8004161a, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80044101, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0x80041784, GETUTCDATE() ) \r\ninsert into MSSConfiguration (Name, Value, LastModified) Values( 'QP_SoftErrors', 0xc0041837, GETUTCDATE() ) \r\nGO\r\n";

	internal SqlSession SqlSession
	{
		get
		{
			return sqlSession;
		}
		private set
		{
			sqlSession = value;
		}
	}

	internal SqlSession SourceSqlSession
	{
		get
		{
			return sourceSqlSession;
		}
		set
		{
			sourceSqlSession = value;
		}
	}

	protected virtual string DatabaseScript => "SearchDB.sql";

	internal bool NeedsRestore
	{
		get
		{
			return needsRestore;
		}
		set
		{
			needsRestore = value;
		}
	}

	public DatabaseManager(SqlSession sqlSession)
	{
		SqlSession = sqlSession;
	}

	internal abstract void Install();

	internal abstract void InstallOOBData();

	internal StreamReader FetchDatabaseStream()
	{
		ULS.SendTraceTag(1684682341u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::FetchDatabaseScript - script name {0}", DatabaseScript);
		return GetStreamReader(DatabaseScript);
	}

	private static StreamReader GetStreamReader(string sqlScriptName)
	{
		return new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(sqlScriptName));
	}

	protected void Install(string script)
	{
		SqlSession.ExecuteScript(new StringReader(script), 0);
	}

	protected void InstallSqlSchemaFromResource(string sqlScriptName)
	{
		using TextReader textReader = GetStreamReader(sqlScriptName);
		SqlSession.ExecuteScript(textReader, 0);
	}

	protected void InstallCurrentBuildVersionIntoMSSConfiguration()
	{
		InstallCurrentBuildVersionIntoMSSConfiguration(Guid.Empty.ToString());
	}

	protected virtual void InstallCurrentBuildVersionIntoMSSConfiguration(string buildVersionGuidString)
	{
		ULS.SendTraceTag(1684682342u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallCurrentBuildVersionIntoMSSConfiguration - Enter");
		SearchAdminUtils.SetStringProperty(SqlSession, buildVersionGuidString, SearchAdminUtils.CurrentBuildVersion.ToString());
		ULS.SendTraceTag(1684682343u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallCurrentBuildVersionIntoMSSConfiguration - Leave");
	}

	protected void InstallResultCodesWithExplicitErrorIds()
	{
		ULS.SendTraceTag(1684682344u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallResultCodesWithExplicitErrorIds - Enter");
		CultureInfo serverCulture = SearchAdminUtils.ServerCulture;
		StringBuilder stringBuilder = new StringBuilder(500);
		stringBuilder.AppendLine("SET IDENTITY_INSERT msscrawlerrorlist ON");
		stringBuilder.AppendLine("INSERT INTO MSSCRAWLERRORLIST(ErrorId, hrResult, Errorlevel, ErrorMsg) values(0,0,0,N'" + SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_DatabaseManage_Crawled)) + "')");
		int num = Context.HRESULT.SQLSuccessCodes.Length;
		for (int i = 0; i < num; i++)
		{
			int num2 = Context.HRESULT.SQLSuccessCodes[i];
			string text = StringResourceManager.GetStringWithCultureInfo(Context.HRESULT.SQLSuccessMessages[i], serverCulture).Replace("'", "''");
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}, 0x{2}, 0, N'{3}')", "INSERT INTO MSSCRAWLERRORLIST(ErrorId, hrResult, Errorlevel, ErrorMsg) values(", (i + 1).ToString(), num2.ToString("x"), text));
		}
		stringBuilder.AppendLine("INSERT INTO MSSCRAWLERRORLIST(ErrorId, hrResult, Errorlevel, ErrorMsg) values(2,1,1,N'" + SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_DatabaseManage_DeletedByGather)) + "')");
		int num3 = -2147156712;
		string original = StringResourceManager.GetString(LocStringId.Search_DatabaseManage_OutOfOrderUpdate);
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} 3, 0x{1}, 2, N'{2}')", new object[3]
		{
			"INSERT INTO MSSCRAWLERRORLIST(ErrorId, hrResult, Errorlevel, ErrorMsg) values(",
			num3.ToString("x", CultureInfo.InvariantCulture),
			SearchAdminUtils.GetSanitizedStringForSql(original)
		}));
		stringBuilder.AppendLine("SET IDENTITY_INSERT msscrawlerrorlist OFF");
		ULS.SendTraceTag(1684682345u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, stringBuilder.ToString());
		Install(stringBuilder.ToString());
		ULS.SendTraceTag(1684682346u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallResultCodesWithExplicitErrorIds - Leave");
	}

	protected void InstallCodes(int[] codes, LocStringId[] messages, int errorLevel)
	{
		ULS.SendTraceTag(1684682347u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallCodes - Enter");
		if (codes == null)
		{
			throw new ArgumentNullException("codes");
		}
		if (messages == null)
		{
			throw new ArgumentNullException("messages");
		}
		if (codes.Length != messages.Length)
		{
			throw new ArgumentException("codes.Length != messages.Length");
		}
		CultureInfo serverCulture = SearchAdminUtils.ServerCulture;
		StringBuilder stringBuilder = new StringBuilder(1000);
		int num = codes.Length;
		for (int i = 0; i < num; i++)
		{
			int num2 = codes[i];
			string text = StringResourceManager.GetStringWithCultureInfo(messages[i], serverCulture).Replace("'", "''");
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}0x{1}, {2}, N'{3}')", "INSERT INTO MSSCRAWLERRORLIST(hrResult, Errorlevel, ErrorMsg) values(", num2.ToString("x"), errorLevel.ToString(), text));
			if (i > 0 && i % 10 == 0)
			{
				ULS.SendTraceTag(1684682348u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, stringBuilder.ToString());
				Install(stringBuilder.ToString());
				stringBuilder.Remove(0, stringBuilder.Length);
			}
		}
		if (stringBuilder.Length > 0)
		{
			ULS.SendTraceTag(1684682349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, stringBuilder.ToString());
			Install(stringBuilder.ToString());
		}
		ULS.SendTraceTag(1684682350u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::InstallCodes - Leave");
	}

	protected void MarkDelete()
	{
		ULS.SendTraceTag(1684682351u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::MarkDelete - Enter");
		if (Context.HRESULT.SQLMarkDeleteCodes == null || Context.HRESULT.SQLMarkDeleteCodes.Length == 0)
		{
			ULS.SendTraceTag(1684682352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SQLMarkDeleteCodes is empty - There are no gatherer error codes associated with an item that will be marked for deletion");
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("UPDATE MSSCRAWLERRORLIST SET MARKDELETE = 1 WHERE hrResult in (".Length + 10 + 12 * Context.HRESULT.SQLMarkDeleteCodes.Length);
		string value = "0x";
		stringBuilder.Append("UPDATE MSSCRAWLERRORLIST SET MARKDELETE = 1 WHERE hrResult in (");
		int[] sQLMarkDeleteCodes = Context.HRESULT.SQLMarkDeleteCodes;
		foreach (int num in sQLMarkDeleteCodes)
		{
			stringBuilder.Append(value);
			value = ", 0x";
			stringBuilder.Append(num.ToString("x"));
		}
		stringBuilder.AppendLine(")");
		ULS.SendTraceTag(1684682353u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, stringBuilder.ToString());
		Install(stringBuilder.ToString());
		ULS.SendTraceTag(1684682354u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DatabaseManager::MarkDelete - Leave");
	}
}
