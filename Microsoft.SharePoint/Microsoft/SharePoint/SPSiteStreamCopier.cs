using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001679 RID: 5753
	internal class SPSiteStreamCopier
	{
		// Token: 0x0600E999 RID: 59801 RVA: 0x005B54DD File Offset: 0x005B36DD
		public SPSiteStreamCopier(Guid newSiteId, SPContentDatabase sourceDatabase, SPContentDatabase destinationDatabase)
		{
			this._newSiteId = newSiteId;
			this._sourceDatabase = sourceDatabase;
			this._destinationDatabase = destinationDatabase;
		}

		// Token: 0x17004760 RID: 18272
		// (get) Token: 0x0600E99A RID: 59802 RVA: 0x005B54FA File Offset: 0x005B36FA
		internal SPContentDatabase SourceDatabase
		{
			get
			{
				return this._sourceDatabase;
			}
		}

		// Token: 0x17004761 RID: 18273
		// (get) Token: 0x0600E99B RID: 59803 RVA: 0x005B5502 File Offset: 0x005B3702
		internal SPContentDatabase DestinationDatabase
		{
			get
			{
				return this._destinationDatabase;
			}
		}

		// Token: 0x0600E99C RID: 59804 RVA: 0x005B550C File Offset: 0x005B370C
		internal void CopyFromReaderToDestinationDb(SqlDataReader dr, ContentStorage contentStorage, SPRbsCollectionId rbsCollectionId, bool overwriteStream)
		{
			SPDocumentStreamResult spdocumentStreamResult;
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(this._sourceDatabase.SqlSession, dr, true, out spdocumentStreamResult);
			spdocumentStreamResult.siteId = this._newSiteId;
			SPCoordinatedStreamBufferFactory.WriteStream(spcoordinatedStreamBuffer, this._destinationDatabase, spdocumentStreamResult, contentStorage, rbsCollectionId, overwriteStream);
		}

		// Token: 0x040092BD RID: 37565
		internal const int ChunkSize = 64320;

		// Token: 0x040092BE RID: 37566
		internal const int NumberOfChunksInBatch = 256;

		// Token: 0x040092BF RID: 37567
		internal const int MigrationPageSize = 10;

		// Token: 0x040092C0 RID: 37568
		private SPContentDatabase _sourceDatabase;

		// Token: 0x040092C1 RID: 37569
		private SPContentDatabase _destinationDatabase;

		// Token: 0x040092C2 RID: 37570
		private Guid _newSiteId;
	}
}
