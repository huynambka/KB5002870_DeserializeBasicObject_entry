using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001768 RID: 5992
	internal class ContentTypeObjectHelper : ObjectHelper
	{
		// Token: 0x0600F831 RID: 63537 RVA: 0x0060E77C File Offset: 0x0060C97C
		protected ContentTypeObjectHelper()
		{
		}

		// Token: 0x0600F832 RID: 63538 RVA: 0x0060E784 File Offset: 0x0060C984
		public ContentTypeObjectHelper(SPSite site, SqlSession sqlSession)
			: base(site, sqlSession)
		{
		}

		// Token: 0x0600F833 RID: 63539 RVA: 0x0060E78E File Offset: 0x0060C98E
		public override void RetrieveData(ExportObject exportObject)
		{
			if (!exportObject.IsDeleted)
			{
				this.RetrieveDataFromDatabase(exportObject);
			}
			exportObject.Type = typeof(SPContentType);
		}

		// Token: 0x0600F834 RID: 63540 RVA: 0x0060E7B0 File Offset: 0x0060C9B0
		protected override SqlCommand GetNextBatchQuery()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "exec proc_DeplGetContentTypeData @LastOrdinal ";
			sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
			sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastObjectOrdinal;
			return sqlCommand;
		}
	}
}
