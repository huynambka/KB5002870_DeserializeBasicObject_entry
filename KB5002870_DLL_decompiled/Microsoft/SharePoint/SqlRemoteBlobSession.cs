using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

internal class SqlRemoteBlobSession : SqlSession
{
	private class SPRbsWrapperStream : SPWrapperStream
	{
		private SqlRemoteBlobContext m_context;

		private SqlRemoteBlobSession m_session;

		internal SPRbsWrapperStream(Stream stream, SqlRemoteBlobContext context, SqlRemoteBlobSession session)
			: base(stream)
		{
			m_context = context;
			m_session = session;
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				m_session.CloseContext(m_context);
			}
		}
	}

	private const string m_owningApplicationName = "Microsoft.SharePoint";

	internal SqlRemoteBlobSession(SqlSession sessionInner)
		: base(sessionInner)
	{
	}

	internal static bool CanOpenStream()
	{
		return SqlRemoteBlobContext.CanCreate();
	}

	private SqlRemoteBlobContext OpenContext()
	{
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			return new SqlRemoteBlobContext(sqlConnection);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963262316u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown while creating SqlRemoteBlobContext: {0}", ex.ToString());
			CloseConnection(sqlConnection);
			throw;
		}
	}

	private void CloseContext(SqlRemoteBlobContext context)
	{
		if (context != null)
		{
			SqlConnection connection = context.Connection;
			context.Dispose();
			if (connection != null)
			{
				CloseConnection(connection);
			}
		}
	}

	internal int CreateRbsCollection()
	{
		SqlRemoteBlobContext sqlRemoteBlobContext = null;
		try
		{
			ConfigItemList configItemList = new ConfigItemList();
			configItemList.OwningApplication = "Microsoft.SharePoint";
			sqlRemoteBlobContext = OpenContext();
			SqlRemoteBlobCollectionManager sqlRemoteBlobCollectionManager = sqlRemoteBlobContext.CreateNewCollection(configItemList);
			return sqlRemoteBlobCollectionManager.CollectionId;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963262317u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown creating SqlRemoteBlobCollectionManager: {0}", ex.ToString());
			throw;
		}
		finally
		{
			CloseContext(sqlRemoteBlobContext);
		}
	}

	internal void DeleteRbsCollection(int collectionId, bool fDeferred)
	{
		SqlRemoteBlobContext sqlRemoteBlobContext = null;
		try
		{
			sqlRemoteBlobContext = OpenContext();
			SqlRemoteBlobCollectionManager sqlRemoteBlobCollectionManager = sqlRemoteBlobContext.OpenCollection(collectionId);
			sqlRemoteBlobCollectionManager.Delete(fDeferred);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963262318u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown deleting SqlRemoteBlobCollectionManager: {0}", ex.ToString());
			throw;
		}
		finally
		{
			CloseContext(sqlRemoteBlobContext);
		}
	}

	internal byte[] StoreStreamInBlob(int collectionId, string providerName, Stream stream)
	{
		SqlRemoteBlobContext sqlRemoteBlobContext = null;
		try
		{
			ConfigItemList configItemList = new ConfigItemList();
			configItemList.BlobStoreName = providerName;
			sqlRemoteBlobContext = OpenContext();
			using SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob(collectionId, configItemList);
			sqlRemoteBlob.WriteFromStream(stream);
			return sqlRemoteBlob.GetBlobId();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963262319u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception thrown storing stream in new SqlRemoteBlob: {0}", ex.ToString());
			throw;
		}
		finally
		{
			CloseContext(sqlRemoteBlobContext);
		}
	}

	internal Stream OpenBlobStream(byte[] blobid)
	{
		SqlRemoteBlobContext sqlRemoteBlobContext = null;
		try
		{
			sqlRemoteBlobContext = OpenContext();
			SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.OpenBlob(blobid);
			Stream stream = sqlRemoteBlob.AsStream();
			stream = new SPRbsWrapperStream(stream, sqlRemoteBlobContext, this);
			sqlRemoteBlobContext = null;
			return stream;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963262320u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown opening SqlRemoteBlob: {0}", ex.ToString());
			throw;
		}
		finally
		{
			CloseContext(sqlRemoteBlobContext);
		}
	}

	internal bool CheckRbsInstalled()
	{
		bool flag = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CheckRbsIntalled();
		ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue != 0;
	}

	internal bool Enable()
	{
		bool flag = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnableRbs();
		ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue == 0;
	}

	internal bool Disable()
	{
		bool flag = false;
		SPWin32Error sPWin32Error = SPWin32Error.ERROR_SUCCESS;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DisableRbs();
		ExecuteNonQuery(sPSqlCommand);
		sPWin32Error = (SPWin32Error)sPSqlCommand.ReturnValue;
		if (sPWin32Error == SPWin32Error.ERROR_DRIVE_LOCKED)
		{
			throw new InvalidOperationException(SPResource.GetString("SqlRBSInUse"));
		}
		return sPWin32Error == SPWin32Error.ERROR_SUCCESS;
	}

	internal IList<string> ListProviders()
	{
		List<string> list = new List<string>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ListRbsStores())
		{
			using SqlDataReader sqlDataReader = ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetString(0));
			}
		}
		return list.AsReadOnly();
	}

	internal Dictionary<string, int> ListProvidersWithIds()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_ListRbsStoresWithIds");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		using SqlDataReader sqlDataReader = ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string key = sqlDataReader.GetString(0);
			int @int = sqlDataReader.GetInt16(1);
			dictionary.Add(key, @int);
		}
		return dictionary;
	}
}
