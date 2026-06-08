using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterDatabaseQuery : DataAdapter
{
	private sealed class DatabaseExecutionTimeoutState
	{
		internal OleDbCommand Command;

		internal bool HasTimedOut;

		internal DatabaseExecutionTimeoutState(OleDbCommand oleDbCommand)
		{
			Command = oleDbCommand;
		}
	}

	private const string _providerMSDataShape1 = "MSDataShape.1";

	private const string _providerMSDASQL = "MSDASQL";

	private const string _providerKey = "Provider";

	private const string _dataSource = "Data Source";

	private const string _dataProviderKey = "Data Provider";

	private const string _adoNamespaceUri = "http://schemas.microsoft.com/office/infopath/2003/ado/dataFields";

	private const string _connectionTimeout = "Connect Timeout";

	private const string _username = "User ID";

	private const string _password = "Password";

	private const string _integratedSecurity = "Integrated Security";

	private const string _trustedConnection = "Trusted_Connection";

	private const string _extendedProperties = "Extended Properties";

	private const string _adoDbq = "DBQ";

	private string _name;

	private string _connectionString;

	private string _commandText;

	private bool _queryOnLoad;

	private string _dataObjectName;

	private bool _queryAllowed;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	internal override string UdcType => "Database";

	internal string ConnectionString => _connectionString;

	internal string CommandText => _commandText;

	internal string DataObjectName => _dataObjectName;

	internal DataAdapterDatabaseQuery()
	{
	}

	internal DataAdapterDatabaseQuery(Solution solution, EnhancedBinaryReader reader)
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.Write(_connectionString);
		writer.Write(_commandText);
		writer.Write(_queryOnLoad);
		writer.WriteStringOrNull(_dataObjectName);
		writer.Write(_queryAllowed);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_connectionString = reader.ReadString();
		_commandText = reader.ReadString();
		_queryOnLoad = reader.ReadBoolean();
		_dataObjectName = reader.ReadStringOrNull();
		_queryAllowed = reader.ReadBoolean();
		BaseDeserialize(reader);
	}

	internal sealed override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		_connectionString = dataAdapterNode.GetAttribute("connectionString", string.Empty);
		_commandText = dataAdapterNode.GetAttribute("commandText", string.Empty);
		if (IsAccessDataSource(_connectionString))
		{
			_solution.ConverterLog.Add(ConverterLogId.UnsupportedDatabaseError, ConverterLogLocation.Manifest(dataAdapterNode));
		}
		XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode("../parent::*[local-name(.) = 'dataObject']", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_dataObjectName = xPathNavigator.GetAttribute("name", string.Empty);
			if (string.IsNullOrEmpty(_name))
			{
				_name = _dataObjectName;
			}
			_queryOnLoad = dataAdapterNode.GetAttribute("initOnLoad", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
		_queryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		ReadDclInformation(serverConfigNode, "xsf2:adoAdapterExtension", solutionNamespaceManager);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterDatabaseQuery(this, document);
	}

	internal bool SqlParserCallback_Shape(SqlCommandTextParser.SqlCommandTextToken token, string fragment, int length, int tokenStart, SqlParserCallbackStructure parserCallback)
	{
		if (token == SqlCommandTextParser.SqlCommandTextToken.SQL_SHAPE)
		{
			parserCallback._isShapeQuery = true;
			return false;
		}
		return true;
	}

	internal bool SqlParserCallback_Qbe(SqlCommandTextParser.SqlCommandTextToken token, string fragment, int length, int tokenStart, SqlParserCallbackStructure parserCallback)
	{
		switch (token)
		{
		case SqlCommandTextParser.SqlCommandTextToken.SQL_WHERE_EXPRESSION:
		case SqlCommandTextParser.SqlCommandTextToken.SQL_NO_WHERE:
		{
			parserCallback._commandTextWithQBE.Append(parserCallback._currentCommandText.Substring(parserCallback._lastWritten, tokenStart - parserCallback._lastWritten));
			parserCallback._lastWritten = tokenStart;
			if (parserCallback._qbeNodes == null || !parserCallback._qbeNodes.MoveNext())
			{
				break;
			}
			string value = BuildSqlFromXmlNodesInternal(parserCallback._qbeNodes.Current, parserCallback._currentCommandText, parserCallback._dbLiteralInfo, parserCallback.TopLevelSchemaElement);
			if (string.IsNullOrEmpty(value))
			{
				if (token == SqlCommandTextParser.SqlCommandTextToken.SQL_WHERE_EXPRESSION)
				{
					parserCallback._commandTextWithQBE.Append(fragment);
				}
			}
			else
			{
				if (token == SqlCommandTextParser.SqlCommandTextToken.SQL_WHERE_EXPRESSION)
				{
					parserCallback._commandTextWithQBE.Append("(");
					parserCallback._commandTextWithQBE.Append(fragment);
					parserCallback._commandTextWithQBE.Append(") AND ");
				}
				else
				{
					parserCallback._commandTextWithQBE.Append(" WHERE ");
				}
				parserCallback._commandTextWithQBE.Append(value);
			}
			parserCallback._lastWritten += length;
			break;
		}
		}
		return true;
	}

	private static bool IsAccessDataSource(string connectionString)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(connectionString))
		{
			ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
			if (connectionStringParser.ParseString())
			{
				string text = connectionStringParser.FindValue("Data Source");
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.LastIndexOf(".", StringComparison.OrdinalIgnoreCase);
					if (num != -1)
					{
						switch (text.Substring(num))
						{
						case ".mdb":
						case ".mde":
						case ".accdb":
						case ".accde":
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					string text2 = connectionStringParser.FindValue("Provider");
					if (!string.IsNullOrEmpty(text2) && text2.IndexOf("MSDASQL", StringComparison.OrdinalIgnoreCase) != -1)
					{
						flag = true;
					}
				}
			}
		}
		return flag;
	}

	internal void CheckDBMS(DbLiteralInfo dbLiteralInfo)
	{
		bool flag = false;
		if (dbLiteralInfo.IsSql)
		{
			flag = true;
		}
		if (!flag)
		{
			throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.UnsupportedDatabaseError, ULSEvent.eventIpfsDataAdapterQueryFailure);
		}
	}

	internal string FixConnectionString(string commandText, string connectionString, long connectionTimeoutInMilliseconds, DbLiteralInfo dbLiteralInfo)
	{
		SqlCommandTextParser sqlCommandTextParser = new SqlCommandTextParser();
		SqlCommandTextParser.ParserCallback callback = SqlParserCallback_Shape;
		SqlParserCallbackStructure sqlParserCallbackStructure = new SqlParserCallbackStructure();
		string result = connectionString;
		ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
		if (connectionStringParser.ParseString())
		{
			CheckDBMS(dbLiteralInfo);
			string text = connectionStringParser.FindValue("Provider");
			sqlCommandTextParser.Parse(commandText, callback, sqlParserCallbackStructure);
			if (sqlParserCallbackStructure._isShapeQuery && string.Compare(text, "MSDataShape.1", StringComparison.OrdinalIgnoreCase) != 0)
			{
				connectionStringParser.SetValue("Data Provider", text);
				connectionStringParser.SetValue("Provider", "MSDataShape.1");
				result = connectionStringParser.GetConnectionString();
			}
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			if (compareInfo.IndexOf(text, "JET", CompareOptions.IgnoreCase) == -1)
			{
				string value = connectionStringParser.FindValue("Connect Timeout");
				if (string.IsNullOrEmpty(value))
				{
					connectionStringParser.SetValue("Connect Timeout", ((int)(connectionTimeoutInMilliseconds / 1000)).ToString(CultureInfo.InvariantCulture));
					result = connectionStringParser.GetConnectionString();
				}
			}
		}
		return result;
	}

	internal static string FixupSqlCredentials(string connectionString, DataAdapterCredentials credentials)
	{
		string result = connectionString;
		ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
		if (connectionStringParser.ParseString() && credentials.CredentialTypeEnum == CredentialType.Sql)
		{
			connectionStringParser.SetValue("User ID", credentials.UserName);
			connectionStringParser.SetValue("Password", credentials.Password);
			if (connectionStringParser.FindValue("Integrated Security") != null)
			{
				connectionStringParser.RemoveKey("Integrated Security");
			}
			if (connectionStringParser.FindValue("Trusted_Connection") != null)
			{
				connectionStringParser.RemoveKey("Trusted_Connection");
			}
			result = connectionStringParser.GetConnectionString();
		}
		return result;
	}

	private void CheckEmbeddedSqlCredentialsAllowed(string connectionString, DataAdapterCredentials credentials)
	{
		if (!FormsServiceHelper.AllowEmbeddedSqlForDataConnections)
		{
			ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
			if (!connectionStringParser.ParseString())
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAllowEmbeddedSqlError);
				throw ex;
			}
			if (credentials.CredentialTypeEnum == CredentialType.Sql || !string.IsNullOrEmpty(ConnectionStringParser.ExtractUserId(connectionString)) || !string.IsNullOrEmpty(ConnectionStringParser.ExtractPassword(connectionString)))
			{
				DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAllowEmbeddedSqlError);
				throw ex2;
			}
		}
	}

	internal static string EscapeColumnValue(DbLiteralInfo dbLiteralInfo, XmlTypeCode columnDataType, string valueToEscape)
	{
		bool flag = false;
		string result = string.Empty;
		switch (columnDataType)
		{
		case XmlTypeCode.Item:
		case XmlTypeCode.Node:
		case XmlTypeCode.Document:
		case XmlTypeCode.Element:
		case XmlTypeCode.Attribute:
		case XmlTypeCode.Namespace:
		case XmlTypeCode.ProcessingInstruction:
		case XmlTypeCode.Comment:
		case XmlTypeCode.AnyAtomicType:
		case XmlTypeCode.UntypedAtomic:
		case XmlTypeCode.QName:
		case XmlTypeCode.Notation:
		case XmlTypeCode.NormalizedString:
		case XmlTypeCode.Token:
		case XmlTypeCode.Language:
		case XmlTypeCode.Name:
		case XmlTypeCode.NCName:
			return null;
		case XmlTypeCode.Text:
		case XmlTypeCode.String:
		case XmlTypeCode.AnyUri:
		case XmlTypeCode.NmToken:
		case XmlTypeCode.Id:
		case XmlTypeCode.Idref:
		case XmlTypeCode.Entity:
		{
			bool flag2 = false;
			if (dbLiteralInfo.IsSql && DatabaseHelper.ContainsUnicodeChar(valueToEscape))
			{
				flag2 = true;
			}
			StringBuilder stringBuilder3 = new StringBuilder(valueToEscape);
			stringBuilder3.Replace("'", "''");
			stringBuilder3.Insert(0, flag2 ? "N'" : "'");
			stringBuilder3.Append("'");
			result = stringBuilder3.ToString();
			break;
		}
		case XmlTypeCode.Boolean:
			result = ((!dbLiteralInfo.IsJet && !dbLiteralInfo.IsAccess) ? ((string.Compare(valueToEscape, "true", StringComparison.OrdinalIgnoreCase) != 0) ? "0" : "1") : valueToEscape);
			break;
		case XmlTypeCode.Decimal:
		case XmlTypeCode.Float:
		case XmlTypeCode.Double:
		case XmlTypeCode.Integer:
		case XmlTypeCode.NonPositiveInteger:
		case XmlTypeCode.NegativeInteger:
		case XmlTypeCode.Long:
		case XmlTypeCode.Int:
		case XmlTypeCode.Short:
		case XmlTypeCode.Byte:
		case XmlTypeCode.NonNegativeInteger:
		case XmlTypeCode.UnsignedLong:
		case XmlTypeCode.UnsignedInt:
		case XmlTypeCode.UnsignedShort:
		case XmlTypeCode.UnsignedByte:
		case XmlTypeCode.PositiveInteger:
			result = valueToEscape;
			break;
		case XmlTypeCode.Date:
		{
			StringBuilder stringBuilder2 = new StringBuilder(valueToEscape);
			if (flag)
			{
				stringBuilder2.Insert(0, "{d '");
				stringBuilder2.Append("'}");
			}
			else if (dbLiteralInfo.IsJet || dbLiteralInfo.IsAccess)
			{
				stringBuilder2.Insert(0, "#");
				stringBuilder2.Append("#");
			}
			else
			{
				stringBuilder2.Insert(0, "'");
				stringBuilder2.Append("'");
			}
			result = stringBuilder2.ToString();
			break;
		}
		case XmlTypeCode.Time:
		{
			StringBuilder stringBuilder4 = new StringBuilder(valueToEscape);
			int num3 = 0;
			for (num3 = 0; num3 < valueToEscape.Length; num3++)
			{
				char c2 = valueToEscape[num3];
				if (!char.IsDigit(c2) && c2 != ':' && c2 != '.')
				{
					break;
				}
			}
			stringBuilder4.Length = num3;
			if (flag)
			{
				stringBuilder4.Insert(0, "{t '");
				stringBuilder4.Append("'}");
			}
			else if (dbLiteralInfo.IsJet || dbLiteralInfo.IsAccess)
			{
				stringBuilder4.Insert(0, "#");
				stringBuilder4.Append("#");
			}
			else
			{
				stringBuilder4.Insert(0, "'");
				stringBuilder4.Append("'");
			}
			result = stringBuilder4.ToString();
			break;
		}
		case XmlTypeCode.DateTime:
		{
			int num = valueToEscape.IndexOf('T');
			StringBuilder stringBuilder;
			if (num != -1)
			{
				stringBuilder = new StringBuilder(valueToEscape, 0, num, num);
				int num2 = num + 1;
				int i;
				for (i = num2; i < valueToEscape.Length; i++)
				{
					char c = valueToEscape[i];
					if (!char.IsDigit(c) && c != ':' && c != '.')
					{
						break;
					}
				}
				stringBuilder.Append(" ");
				stringBuilder.Append(valueToEscape.Substring(num2, i - num2));
				if (flag)
				{
					stringBuilder.Insert(0, "{ts '");
					stringBuilder.Append("'}");
				}
				else if (dbLiteralInfo.IsJet || dbLiteralInfo.IsAccess)
				{
					stringBuilder.Insert(0, "#");
					stringBuilder.Append("#");
				}
				else
				{
					stringBuilder.Insert(0, "'");
					stringBuilder.Append("'");
				}
			}
			else
			{
				stringBuilder = new StringBuilder(valueToEscape);
				if (flag)
				{
					stringBuilder.Insert(0, "{d '");
					stringBuilder.Append("'}");
				}
				else if (dbLiteralInfo.IsJet || dbLiteralInfo.IsAccess)
				{
					stringBuilder.Insert(0, "#");
					stringBuilder.Append("#");
				}
				else
				{
					stringBuilder.Insert(0, "'");
					stringBuilder.Append("'");
				}
			}
			result = stringBuilder.ToString();
			break;
		}
		case XmlTypeCode.Duration:
		case XmlTypeCode.GYearMonth:
		case XmlTypeCode.GYear:
		case XmlTypeCode.GMonthDay:
		case XmlTypeCode.GDay:
		case XmlTypeCode.GMonth:
		case XmlTypeCode.YearMonthDuration:
		case XmlTypeCode.DayTimeDuration:
			result = valueToEscape;
			break;
		}
		return result;
	}

	internal void Execute(Document document, XPathNavigator input, XPathNavigator output, string connectionString, string commandText, long timeout, bool useDcl, DataAdapterCredentials credentials, out long auxDomSize)
	{
		if (!_queryAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterQueryNotAllowed);
			throw ex;
		}
		CheckEmbeddedSqlCredentialsAllowed(connectionString, credentials);
		PartialTrustExecutorHelper.DataConnectionSettingsForDatabaseSupported(this, credentials, connectionString);
		ProcessConnectionStringForDataSource(connectionString, document, useDcl);
		string text = commandText;
		SqlParserCallbackStructure sqlParserCallbackStructure = new SqlParserCallbackStructure();
		AdoConversionHelper adoConversionHelper = new AdoConversionHelper();
		adoConversionHelper.RetrieveAndFixUpSchemas("http://schemas.microsoft.com/office/infopath/2003/ado/dataFields", _solution, _dataObjectName);
		SqlCommandTextParser sqlCommandTextParser = new SqlCommandTextParser();
		SqlCommandTextParser.ParserCallback callback = SqlParserCallback_Qbe;
		connectionString = FixupSqlCredentials(connectionString, credentials);
		try
		{
			sqlParserCallbackStructure.Init(new StringBuilder(), text, connectionString, input, adoConversionHelper.OriginalSchemaNavigator, "http://schemas.microsoft.com/office/infopath/2003/ado/dataFields", this, credentials);
		}
		catch (InvalidOperationException innerException)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException, InfoPathResourceManager.Ids.DataAdapterWebServiceGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
			ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionDatabaseNotFound);
			throw ex2;
		}
		if (input != null && input.SelectSingleNode("//*[local-name() = 'queryFields']") != null && sqlCommandTextParser.Parse(commandText, callback, sqlParserCallbackStructure))
		{
			if (sqlParserCallbackStructure._lastWritten < sqlParserCallbackStructure._currentCommandText.Length)
			{
				sqlParserCallbackStructure._commandTextWithQBE.Append(sqlParserCallbackStructure._currentCommandText.Substring(sqlParserCallbackStructure._lastWritten, sqlParserCallbackStructure._currentCommandText.Length - sqlParserCallbackStructure._lastWritten));
			}
			text = sqlParserCallbackStructure._commandTextWithQBE.ToString();
		}
		if (timeout <= 0)
		{
			timeout = DatabaseHelper.GetAdminOMTimeout();
		}
		else if (timeout > DatabaseHelper.GetAdminOMMaxTimeout())
		{
			timeout = DatabaseHelper.GetAdminOMMaxTimeout();
		}
		string modifiedConnectionString = FixConnectionString(commandText, connectionString, timeout, sqlParserCallbackStructure._dbLiteralInfo);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.ReadXml(adoConversionHelper.ModifiedSchema.ReadSubtree(), XmlReadMode.ReadSchema);
		ProxyDatabaseOperationArgs databaseArgs = new ProxyDatabaseOperationArgs(typeof(DataAdapterDatabaseQuery), credentials, new DataAdapterInformation(Name, Kind, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType.DatabaseQuery), adoConversionHelper.FlattenedTables, dataSet, timeout, modifiedConnectionString, text);
		dataSet = ((!PartialTrustExecutorHelper.IsPartialTrustAppDomain) ? RunDataBaseQuery(base.Solution, databaseArgs) : ProxyExecutorHelper.InvokeDatabaseAdapterQuery(databaseArgs));
		DataAdapter.LogSsoAttempted(credentials);
		adoConversionHelper.FixUpDataSet(ref dataSet);
		SafeXmlDocument safeXmlDocument = null;
		using (SPChunkedStream sPChunkedStream = new SPChunkedStream())
		{
			dataSet.WriteXml(new DataAdapterCheckSizeStream(sPChunkedStream, this), XmlWriteMode.IgnoreSchema);
			sPChunkedStream.Seek(0L, SeekOrigin.Begin);
			auxDomSize = sPChunkedStream.Length;
			safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			safeXmlDocument.SafeLoad(sPChunkedStream);
		}
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator();
		xPathNavigator.MoveToFirstChild();
		adoConversionHelper.FixUpDataSetXml(dataSet, xPathNavigator);
		WebServiceHelper.ReplaceChildren(xPathNavigator, output, document);
	}

	internal static DataSet RunDataBaseQuery(Solution solution, ProxyDatabaseOperationArgs databaseArgs)
	{
		DataSet dataSet = databaseArgs.AdapterDataSet;
		DataAdapterCredentials credentials = databaseArgs.Credentials;
		long timeout = databaseArgs.TimeOut;
		using (OleDbConnection selectConnection = new OleDbConnection(databaseArgs.ModifiedConnectionString))
		{
			OleDbDataAdapter dataAdapter = new OleDbDataAdapter(databaseArgs.ModifiedCommandText, selectConnection);
			try
			{
				AdoConversionHelper.AddTableMappingsToDataAdapter(dataSet, dataAdapter, databaseArgs.TableMappingsHelper);
				DatabaseExecutionTimeoutState state = new DatabaseExecutionTimeoutState(dataAdapter.SelectCommand);
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				try
				{
					Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
					if (!string.IsNullOrEmpty(credentials.UserName) && credentials.CredentialTypeEnum != CredentialType.Sql)
					{
						DataAdapterUtil.Impersonate(databaseArgs.AdapterInfo, credentials.UserName, credentials.Password, delegate
						{
							using (SetCommandExecutionTimeout(solution, databaseArgs.AdapterInfo.Name, state, timeout))
							{
								dataAdapter.Fill(dataSet, dataSet.Tables[0].TableName);
							}
						});
					}
					else
					{
						using (SetCommandExecutionTimeout(solution, databaseArgs.AdapterInfo.Name, state, timeout))
						{
							dataAdapter.Fill(dataSet, dataSet.Tables[0].TableName);
						}
					}
				}
				catch (OleDbException oleDbException)
				{
					HandleDataBaseExceptions(databaseArgs, state, oleDbException);
				}
				catch (SystemException oleDbException2)
				{
					HandleDataBaseExceptions(databaseArgs, state, oleDbException2);
				}
				finally
				{
					Thread.CurrentThread.CurrentCulture = currentCulture;
				}
			}
			finally
			{
				if (dataAdapter != null)
				{
					((IDisposable)dataAdapter).Dispose();
				}
			}
		}
		return dataSet;
	}

	private static void HandleDataBaseExceptions(ProxyDatabaseOperationArgs databaseArgs, DatabaseExecutionTimeoutState state, Exception oleDbException)
	{
		InfoPathResourceManager.Ids ids = (state.HasTimedOut ? InfoPathResourceManager.Ids.DataAdapterDatabaseExecutionTimeout : InfoPathResourceManager.Ids.DatabaseQueryError);
		DataAdapterException ex = new DataAdapterException(databaseArgs.AdapterInfo, DataAdapterExceptionType.Internal, oleDbException, ids);
		ex.SafeUserMessage = InfoPathResourceManager.GetString(ids);
		throw ex;
	}

	internal string BuildSqlFromXmlNodes(XPathNavigator input, XPathNavigator output, string connectionString, string commandText)
	{
		DbLiteralInfo dbLiteralInfo = new DbLiteralInfo();
		dbLiteralInfo.Init(new DataAdapterInformation(Name, Kind), connectionString, null);
		SchemaNavigator schema = null;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942193u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering find schema element. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			schema = DatabaseHelper.FindSchemaElement(((IXPathNavigable)_solution.SchemaValidation).CreateNavigator() as SchemaNavigator, output.LocalName, output.NamespaceURI);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831942194u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Leaving find schema element. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
		return BuildSqlFromXmlNodesInternal(input, commandText, dbLiteralInfo, schema);
	}

	private string BuildSqlFromXmlNodesInternal(XPathNavigator input, string commandText, DbLiteralInfo dbLiteralInfo, SchemaNavigator schema)
	{
		XDDataSrcDefTable xDDataSrcDefTable = XDDataSrcDefTable.ParseSQL(dbLiteralInfo, commandText);
		SchemaNavigator schemaNavigator = schema.Clone() as SchemaNavigator;
		if (xDDataSrcDefTable == null)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterDatabaseQueryQbeIsLost);
			throw ex;
		}
		StringBuilder stringBuilder = new StringBuilder();
		schemaNavigator.MoveTo(schema);
		schemaNavigator.MoveToFirstChild();
		XDDataSrcDefTable xDDataSrcDefTable2 = xDDataSrcDefTable;
		while (xDDataSrcDefTable2 != null && !(xDDataSrcDefTable2.GetName() == input.LocalName) && !(xDDataSrcDefTable2.GetAlias() == input.LocalName) && !(xDDataSrcDefTable2.GetRelationshipAlias() == input.LocalName))
		{
			schemaNavigator.MoveToNext();
			xDDataSrcDefTable2 = xDDataSrcDefTable2.GetNext();
		}
		if (xDDataSrcDefTable2 == null)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterDatabaseQueryQbeMismatch, input.LocalName);
			throw ex2;
		}
		XPathNodeIterator xPathNodeIterator = input.Select("@*");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			if (string.IsNullOrEmpty(item.Value))
			{
				continue;
			}
			schemaNavigator.MoveTo(schema);
			ULS.SendTraceTag(1831942195u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering database helper find attribute type.");
			XmlTypeCode columnDataType;
			try
			{
				columnDataType = DatabaseHelper.FindAttributeDataType(schemaNavigator, item);
			}
			finally
			{
				ULS.SendTraceTag(1831942196u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Leaving database helper find attribute type.");
			}
			string value = EscapeColumnValue(dbLiteralInfo, columnDataType, item.Value);
			if (!string.IsNullOrEmpty(value))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("(");
				}
				else
				{
					stringBuilder.Append(" AND ");
				}
				string alias = xDDataSrcDefTable2.GetAlias();
				if (!string.IsNullOrEmpty(alias))
				{
					XDDataSrcDefTable.AppendEscapedToken(dbLiteralInfo, alias, stringBuilder2);
					stringBuilder2.Append(".");
				}
				XDDataSrcDefTable.XDDataSrcDefColumn xDDataSrcDefColumn = xDDataSrcDefTable2.GetFirstColumn();
				while (xDDataSrcDefColumn != null && !(item.LocalName == xDDataSrcDefColumn._name) && !(item.LocalName == xDDataSrcDefColumn._alias))
				{
					xDDataSrcDefColumn = xDDataSrcDefColumn._nextSibling;
				}
				if (xDDataSrcDefColumn == null)
				{
					DataAdapterException ex3 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterDatabaseQueryQbeMismatch, item.LocalName);
					throw ex3;
				}
				XDDataSrcDefTable.AppendEscapedToken(dbLiteralInfo, xDDataSrcDefColumn._name, stringBuilder2);
				stringBuilder2.Append("=");
				stringBuilder2.Append(value);
				stringBuilder.Append(stringBuilder2);
			}
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}

	private static Timer SetCommandExecutionTimeout(Solution solution, string dataObjectName, DatabaseExecutionTimeoutState timeoutState, long timeoutInMilliseconds)
	{
		return new Timer(delegate(object state)
		{
			DatabaseExecutionTimeoutState databaseExecutionTimeoutState = (DatabaseExecutionTimeoutState)state;
			databaseExecutionTimeoutState.HasTimedOut = true;
			databaseExecutionTimeoutState.Command.Cancel();
			databaseExecutionTimeoutState.Command.Connection.Close();
			if (solution != null)
			{
				Monitoring.LogEventTag(1831942197u, MonitoringEvent.IpfsDataConnectionTimeout, solution, dataObjectName);
			}
			else
			{
				Monitoring.LogEventTag(1831942199u, MonitoringEvent.IpfsDataConnectionTimeout, dataObjectName);
			}
		}, timeoutState, timeoutInMilliseconds, -1L);
	}

	private void ProcessConnectionStringForDataSource(string connectionString, Document document, bool useDcl)
	{
		string text = string.Empty;
		ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
		if (connectionStringParser.ParseString())
		{
			text = connectionStringParser.FindValue("Data Source");
			if (string.IsNullOrEmpty(text))
			{
				string text2 = connectionStringParser.FindValue("Extended Properties");
				if (!string.IsNullOrEmpty(text2))
				{
					ConnectionStringParser connectionStringParser2 = new ConnectionStringParser(text2);
					if (connectionStringParser2.ParseString())
					{
						text = connectionStringParser2.FindValue("DBQ");
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(text) && !text.StartsWith(".", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("(local)", StringComparison.OrdinalIgnoreCase))
		{
			string stringUri = text;
			if (!Uri.TryCreate(text, UriKind.Absolute, out var _))
			{
				text = "http://" + text;
			}
			try
			{
				DataAdapterUtil.GetDomainSafeUrl(this, document, text, useDcl);
			}
			catch (DataAdapterException ex)
			{
				ex.StringUri = stringUri;
				throw;
			}
		}
	}
}
