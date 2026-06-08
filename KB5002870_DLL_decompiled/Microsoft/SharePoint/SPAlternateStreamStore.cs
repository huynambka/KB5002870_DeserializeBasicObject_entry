using System;
using System.IO;
using Cobalt;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPAlternateStreamStore
{
	public static Stream GetAlternateStream(ISPFileStreamStoreDataSource fileStreamStoreDataSource, byte partition, ExtendedGuid streamId)
	{
		if (fileStreamStoreDataSource == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120214u, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
		}
		using (SPMonitoredScopeFactory.Create(1718105193u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.GetAlternateStream"))
		{
			try
			{
				using SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(partition, fileStreamStoreDataSource.DatabaseId);
				SPFileStreamStore spFileStreamStore = sPFileStreamManager.CreateStoreForFileStreamStoreHost(fileStreamStoreDataSource);
				SPFileStreamHostBlobStore hostBlobsStore = new SPFileStreamHostBlobStore(spFileStreamStore);
				CobaltStream cobaltStream = new CobaltStream(hostBlobsStore, SPUserEngagement.GetUserAgent(), streamId, wantPullCommit: false);
				return cobaltStream.GetStream();
			}
			catch (ErrorException ex)
			{
				ULS.SendTraceTag(6038882u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetAlternateStreamFailed. {0}", ex);
				switch (ex.Error.ErrorValue)
				{
				case ErrorValue.FileUnauthorizedAccess:
					throw new UnauthorizedAccessException(ex.Message, ex);
				case ErrorValue.FileNotFound:
					throw new FileNotFoundException(ex.Message, ex);
				default:
					throw;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6038883u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.GetAlternateStreamFailed. {0}", ex2);
				throw;
			}
		}
	}

	public static void PutAlternateStream(ISPFileStreamStoreDataSource fileStreamStoreDataSource, byte partition, ExtendedGuid streamId, Stream data)
	{
		if (fileStreamStoreDataSource == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120215u, ULSCat.msoulscat_WSS_Files, "fileStreamStoreDataSource", typeof(ArgumentNullException));
		}
		using (SPMonitoredScopeFactory.Create(1634154872u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile.PutAlternateStream"))
		{
			try
			{
				using SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(partition, fileStreamStoreDataSource.DatabaseId);
				SPFileStreamStore spFileStreamStore = sPFileStreamManager.CreateStoreForFileStreamStoreHost(fileStreamStoreDataSource);
				SPFileStreamHostBlobStore hostBlobsStore = new SPFileStreamHostBlobStore(spFileStreamStore);
				using CobaltStream cobaltStream = new CobaltStream(hostBlobsStore, SPUserEngagement.GetUserAgent(), streamId, wantPullCommit: false);
				data.Position = 0L;
				cobaltStream.CopyFromStream(data);
				cobaltStream.CommitChanges();
			}
			catch (ErrorException ex)
			{
				ULS.SendTraceTag(6038912u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.PutAlternateStreamFailed. {0}", ex);
				switch (ex.Error.ErrorValue)
				{
				case ErrorValue.FileUnauthorizedAccess:
					throw new UnauthorizedAccessException(ex.Message, ex);
				case ErrorValue.FileNotFound:
					throw new FileNotFoundException(ex.Message, ex);
				default:
					throw;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6038913u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.PutAlternateStreamFailed. {0}", ex2);
				throw;
			}
		}
	}
}
