using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class EntityLinkDal : EntityLinkDalBase
{
	private static readonly DataStoreEnum _entityLinksStore = DataStoreEnum.PublishedStore;

	internal EntityLinkDal(DAL dal)
		: base(dal, _entityLinksStore)
	{
	}

	[DAL.BuildVersionClassReference(typeof(EntityLinksToPlansDatabaseUpgrade))]
	public new DataSet ReadLinkCountsForEntities(ISet<Guid> entityUids)
	{
		if (EntityLinksToPlansDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ReadLinkCountsForEntities(entityUids);
		}
		DataSet result = new DataSet();
		result.Tables.Add();
		string sqlCommandString = "\r\n  SELECT ENTITY_UID, PROPERTY_TYPE, Count(ENTITY_LINK_UID) as ENTITY_LINK_COUNT\r\n  FROM pjpub.MSP_TVF_ENTITY_LINKS(@siteId) L\r\n    INNER JOIN @entity_uid_list uids on uids.Item=L.ENTITY_UID\r\n  GROUP BY L.ENTITY_UID, PROPERTY_TYPE\r\n";
		SqlCommand cmd = CreateSqlCommand(sqlCommandString, DataStoreEnum.PublishedStore);
		try
		{
			SqlParameter value = CreateStoredProcedureTableParameter("@entity_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(entityUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
			cmd.Parameters.Add(value);
			_dal.RunInActiveSession(delegate(IProjectServerSqlSession sess)
			{
				sess.FillDataTable(cmd, result.Tables[0]);
			});
		}
		finally
		{
			if (cmd != null)
			{
				((IDisposable)cmd).Dispose();
			}
		}
		return result;
	}
}
