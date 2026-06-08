using System;
using System.IO;
using Cobalt;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001453 RID: 5203
	internal class SPAlternateStreamStore
	{
		// Token: 0x0600D1AC RID: 53676 RVA: 0x00536098 File Offset: 0x00534298
		public static Stream GetAlternateStream(ISPFileStreamStoreDataSource fileStreamStoreDataSource, byte partition, ExtendedGuid streamId)
		{
			if (fileStreamStoreDataSource == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120214U, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
			}
			Stream stream;
			using (SPMonitoredScopeFactory.Create(1718105193U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.GetAlternateStream"))
			{
				try
				{
					using (SPFileStreamManager spfileStreamManager = new SPFileStreamManager(partition, fileStreamStoreDataSource.DatabaseId, null))
					{
						SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForFileStreamStoreHost(fileStreamStoreDataSource);
						SPFileStreamHostBlobStore spfileStreamHostBlobStore = new SPFileStreamHostBlobStore(spfileStreamStore, null);
						CobaltStream cobaltStream = new CobaltStream(spfileStreamHostBlobStore, SPUserEngagement.GetUserAgent(), streamId, false);
						stream = cobaltStream.GetStream();
					}
				}
				catch (ErrorException ex)
				{
					ULS.SendTraceTag(6038882U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetAlternateStreamFailed. {0}", new object[] { ex });
					switch (ex.Error.ErrorValue)
					{
					case ErrorValue.FileNotFound:
						throw new FileNotFoundException(ex.Message, ex);
					case ErrorValue.FileUnauthorizedAccess:
						throw new UnauthorizedAccessException(ex.Message, ex);
					default:
						throw;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6038883U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetAlternateStreamFailed. {0}", new object[] { ex2 });
					throw;
				}
			}
			return stream;
		}

		// Token: 0x0600D1AD RID: 53677 RVA: 0x00536200 File Offset: 0x00534400
		public static void PutAlternateStream(ISPFileStreamStoreDataSource fileStreamStoreDataSource, byte partition, ExtendedGuid streamId, Stream data)
		{
			if (fileStreamStoreDataSource == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120215U, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
			}
			using (SPMonitoredScopeFactory.Create(1634154872U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.PutAlternateStream"))
			{
				try
				{
					using (SPFileStreamManager spfileStreamManager = new SPFileStreamManager(partition, fileStreamStoreDataSource.DatabaseId, null))
					{
						SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForFileStreamStoreHost(fileStreamStoreDataSource);
						SPFileStreamHostBlobStore spfileStreamHostBlobStore = new SPFileStreamHostBlobStore(spfileStreamStore, null);
						using (CobaltStream cobaltStream = new CobaltStream(spfileStreamHostBlobStore, SPUserEngagement.GetUserAgent(), streamId, false))
						{
							data.Position = 0L;
							cobaltStream.CopyFromStream(data);
							cobaltStream.CommitChanges();
						}
					}
				}
				catch (ErrorException ex)
				{
					ULS.SendTraceTag(6038912U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.PutAlternateStreamFailed. {0}", new object[] { ex });
					switch (ex.Error.ErrorValue)
					{
					case ErrorValue.FileNotFound:
						throw new FileNotFoundException(ex.Message, ex);
					case ErrorValue.FileUnauthorizedAccess:
						throw new UnauthorizedAccessException(ex.Message, ex);
					default:
						throw;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6038913U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.PutAlternateStreamFailed. {0}", new object[] { ex2 });
					throw;
				}
			}
		}
	}
}
