using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPSiteStreamCopier
{
	internal const int ChunkSize = 64320;

	internal const int NumberOfChunksInBatch = 256;

	internal const int MigrationPageSize = 10;

	private SPContentDatabase _sourceDatabase;

	private SPContentDatabase _destinationDatabase;

	private Guid _newSiteId;

	internal SPContentDatabase SourceDatabase => _sourceDatabase;

	internal SPContentDatabase DestinationDatabase => _destinationDatabase;

	public SPSiteStreamCopier(Guid newSiteId, SPContentDatabase sourceDatabase, SPContentDatabase destinationDatabase)
	{
		_newSiteId = newSiteId;
		_sourceDatabase = sourceDatabase;
		_destinationDatabase = destinationDatabase;
	}

	internal void CopyFromReaderToDestinationDb(SqlDataReader dr, ContentStorage contentStorage, SPRbsCollectionId rbsCollectionId, bool overwriteStream)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SPDocumentStreamResult stmResult;
		SPCoordinatedStreamBuffer csb = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(_sourceDatabase.SqlSession, dr, startFilling: true, out stmResult);
		stmResult.siteId = _newSiteId;
		SPCoordinatedStreamBufferFactory.WriteStream(csb, _destinationDatabase, stmResult, contentStorage, rbsCollectionId, overwriteStream);
	}
}
