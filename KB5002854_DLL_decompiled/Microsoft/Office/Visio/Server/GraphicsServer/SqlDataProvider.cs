using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class SqlDataProvider : DataProvider, IDisposable
{
	private const string UserId = "User ID";

	private const string Password = "Password";

	private const string DefaultTableName = "Table";

	private SqlConnection connection;

	private SqlCommand command;

	internal SqlDataProvider(string providerId, DataProviderConnectionSettings connectionSettings)
		: base(providerId, connectionSettings)
	{
		base.ProviderType = (DataProviderType)2;
	}

	public override void Dispose()
	{
		base.Dispose();
		if (connection != null)
		{
			connection.Dispose();
		}
		if (command != null)
		{
			command.Dispose();
		}
	}

	internal override bool SupportBatchQuery()
	{
		return true;
	}

	internal override bool SupportAsynchronousQuery()
	{
		return true;
	}

	internal override string MakeConnectionStringWithCredentials(string connectionString, Credentials credentials)
	{
		ULS.SendTraceTag(1647601972u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering SqlDataProvider.MakeConnectionStringWithCredentials");
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		if (credentials == null)
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
			sqlConnectionStringBuilder.Remove("User ID");
			sqlConnectionStringBuilder.Remove("Password");
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = credentials.UserName;
			sqlConnectionStringBuilder.Password = StringUtility.MakeStringFromSecureString(credentials.Password);
		}
		return sqlConnectionStringBuilder.ToString();
	}

	internal override IAsyncResult BeginQuery()
	{
		ULS.SendTraceTag(1647601973u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering SqlDataProvider.BeginQuery");
		DataConnectionSettings activeConnectionSettings = base.ConnectionSettings.ActiveConnectionSettings;
		string connectionString = activeConnectionSettings.ConnectionString;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		sqlConnectionStringBuilder.AsynchronousProcessing = true;
		connectionString = sqlConnectionStringBuilder.ToString();
		Context context = Context.Create(activeConnectionSettings);
		if (DataProvider.DoesConnectionStringRequireCredentials(activeConnectionSettings.CredentialsMethod))
		{
			context.SetCredentials(delegate(Credentials credentials)
			{
				connectionString = MakeConnectionStringWithCredentials(connectionString, credentials);
			});
		}
		connection = new SqlConnection(connectionString);
		command = new SqlCommand(CoalesceQueries(activeConnectionSettings), connection);
		try
		{
			context.Execute(delegate
			{
				connection.Open();
			});
			return command.BeginExecuteReader(null, this, CommandBehavior.CloseConnection);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1634170931u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, ex.ToString());
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(base.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex.ToString());
			throw;
		}
		catch (Win32Exception ex2)
		{
			ULS.SendTraceTag(1681207928u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, ex2.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
		}
	}

	internal override void EndQuery(IAsyncResult result)
	{
		try
		{
			ULS.SendTraceTag(1647601974u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering SqlDataProvider.EndQuery");
			string[] array = new string[base.Queries.Count];
			for (int i = 0; i < base.Queries.Count; i = checked(i + 1))
			{
				array[i] = "Table" + Convert.ToString(i, CultureInfo.InvariantCulture);
			}
			try
			{
				using SqlDataReader reader = command.EndExecuteReader(result);
				base.QueryResults.Load(reader, LoadOption.OverwriteChanges, array);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1634170932u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, ex.ToString());
				ULSEvent.eventVsrvDataProviderConnectionFailed.Send(base.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex.ToString());
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
			}
			UpdateQueryState();
		}
		finally
		{
			connection.Close();
		}
	}
}
