using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02003548 RID: 13640
	internal class SqlRemoteBlobSession : SqlSession
	{
		// Token: 0x0601FBFD RID: 130045 RVA: 0x00AFF750 File Offset: 0x00AFD950
		internal SqlRemoteBlobSession(SqlSession sessionInner)
			: base(sessionInner)
		{
		}

		// Token: 0x0601FBFE RID: 130046 RVA: 0x00AFF759 File Offset: 0x00AFD959
		internal static bool CanOpenStream()
		{
			return SqlRemoteBlobContext.CanCreate();
		}

		// Token: 0x0601FBFF RID: 130047 RVA: 0x00AFF760 File Offset: 0x00AFD960
		private SqlRemoteBlobContext OpenContext()
		{
			SqlConnection sqlConnection = this.OpenConnection();
			SqlRemoteBlobContext sqlRemoteBlobContext;
			try
			{
				sqlRemoteBlobContext = new SqlRemoteBlobContext(sqlConnection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963262316U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown while creating SqlRemoteBlobContext: {0}", new object[] { ex.ToString() });
				this.CloseConnection(sqlConnection);
				throw;
			}
			return sqlRemoteBlobContext;
		}

		// Token: 0x0601FC00 RID: 130048 RVA: 0x00AFF7C0 File Offset: 0x00AFD9C0
		private void CloseContext(SqlRemoteBlobContext context)
		{
			if (context != null)
			{
				SqlConnection connection = context.Connection;
				context.Dispose();
				if (connection != null)
				{
					this.CloseConnection(connection);
				}
			}
		}

		// Token: 0x0601FC01 RID: 130049 RVA: 0x00AFF7E8 File Offset: 0x00AFD9E8
		internal int CreateRbsCollection()
		{
			SqlRemoteBlobContext sqlRemoteBlobContext = null;
			int collectionId;
			try
			{
				ConfigItemList configItemList = new ConfigItemList();
				configItemList.OwningApplication = "Microsoft.SharePoint";
				sqlRemoteBlobContext = this.OpenContext();
				SqlRemoteBlobCollectionManager sqlRemoteBlobCollectionManager = sqlRemoteBlobContext.CreateNewCollection(configItemList);
				collectionId = sqlRemoteBlobCollectionManager.CollectionId;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963262317U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown creating SqlRemoteBlobCollectionManager: {0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				this.CloseContext(sqlRemoteBlobContext);
			}
			return collectionId;
		}

		// Token: 0x0601FC02 RID: 130050 RVA: 0x00AFF874 File Offset: 0x00AFDA74
		internal void DeleteRbsCollection(int collectionId, bool fDeferred)
		{
			SqlRemoteBlobContext sqlRemoteBlobContext = null;
			try
			{
				sqlRemoteBlobContext = this.OpenContext();
				SqlRemoteBlobCollectionManager sqlRemoteBlobCollectionManager = sqlRemoteBlobContext.OpenCollection(collectionId);
				sqlRemoteBlobCollectionManager.Delete(fDeferred);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963262318U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown deleting SqlRemoteBlobCollectionManager: {0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				this.CloseContext(sqlRemoteBlobContext);
			}
		}

		// Token: 0x0601FC03 RID: 130051 RVA: 0x00AFF8EC File Offset: 0x00AFDAEC
		internal byte[] StoreStreamInBlob(int collectionId, string providerName, Stream stream)
		{
			SqlRemoteBlobContext sqlRemoteBlobContext = null;
			byte[] blobId;
			try
			{
				ConfigItemList configItemList = new ConfigItemList();
				configItemList.BlobStoreName = providerName;
				sqlRemoteBlobContext = this.OpenContext();
				using (SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob(collectionId, configItemList))
				{
					sqlRemoteBlob.WriteFromStream(stream);
					blobId = sqlRemoteBlob.GetBlobId();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963262319U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception thrown storing stream in new SqlRemoteBlob: {0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				this.CloseContext(sqlRemoteBlobContext);
			}
			return blobId;
		}

		// Token: 0x0601FC04 RID: 130052 RVA: 0x00AFF994 File Offset: 0x00AFDB94
		internal Stream OpenBlobStream(byte[] blobid)
		{
			SqlRemoteBlobContext sqlRemoteBlobContext = null;
			Stream stream2;
			try
			{
				sqlRemoteBlobContext = this.OpenContext();
				SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.OpenBlob(blobid);
				Stream stream = sqlRemoteBlob.AsStream();
				stream = new SqlRemoteBlobSession.SPRbsWrapperStream(stream, sqlRemoteBlobContext, this);
				sqlRemoteBlobContext = null;
				stream2 = stream;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963262320U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Exception thrown opening SqlRemoteBlob: {0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				this.CloseContext(sqlRemoteBlobContext);
			}
			return stream2;
		}

		// Token: 0x0601FC05 RID: 130053 RVA: 0x00AFFA1C File Offset: 0x00AFDC1C
		internal bool CheckRbsInstalled()
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CheckRbsIntalled())
			{
				base.ExecuteNonQuery(spsqlCommand);
				flag = spsqlCommand.ReturnValue != 0;
			}
			return flag;
		}

		// Token: 0x0601FC06 RID: 130054 RVA: 0x00AFFA68 File Offset: 0x00AFDC68
		internal bool Enable()
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnableRbs())
			{
				base.ExecuteNonQuery(spsqlCommand);
				flag = spsqlCommand.ReturnValue == 0;
			}
			return flag;
		}

		// Token: 0x0601FC07 RID: 130055 RVA: 0x00AFFAB4 File Offset: 0x00AFDCB4
		internal bool Disable()
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DisableRbs())
			{
				base.ExecuteNonQuery(spsqlCommand);
				SPWin32Error returnValue = (SPWin32Error)spsqlCommand.ReturnValue;
				if (returnValue == SPWin32Error.ERROR_DRIVE_LOCKED)
				{
					throw new InvalidOperationException(SPResource.GetString("SqlRBSInUse", new object[0]));
				}
				flag = returnValue == SPWin32Error.ERROR_SUCCESS;
			}
			return flag;
		}

		// Token: 0x0601FC08 RID: 130056 RVA: 0x00AFFB1C File Offset: 0x00AFDD1C
		internal IList<string> ListProviders()
		{
			List<string> list = new List<string>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ListRbsStores())
			{
				using (SqlDataReader sqlDataReader = base.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetString(0));
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0601FC09 RID: 130057 RVA: 0x00AFFB94 File Offset: 0x00AFDD94
		internal Dictionary<string, int> ListProvidersWithIds()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_ListRbsStoresWithIds"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				using (SqlDataReader sqlDataReader = base.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						int @int = (int)sqlDataReader.GetInt16(1);
						dictionary.Add(@string, @int);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x04019F1A RID: 106266
		private const string m_owningApplicationName = "Microsoft.SharePoint";

		// Token: 0x02003549 RID: 13641
		private class SPRbsWrapperStream : SPWrapperStream
		{
			// Token: 0x0601FC0A RID: 130058 RVA: 0x00AFFC38 File Offset: 0x00AFDE38
			internal SPRbsWrapperStream(Stream stream, SqlRemoteBlobContext context, SqlRemoteBlobSession session)
				: base(stream)
			{
				this.m_context = context;
				this.m_session = session;
			}

			// Token: 0x0601FC0B RID: 130059 RVA: 0x00AFFC4F File Offset: 0x00AFDE4F
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				if (disposing)
				{
					this.m_session.CloseContext(this.m_context);
				}
			}

			// Token: 0x04019F1B RID: 106267
			private SqlRemoteBlobContext m_context;

			// Token: 0x04019F1C RID: 106268
			private SqlRemoteBlobSession m_session;
		}
	}
}
