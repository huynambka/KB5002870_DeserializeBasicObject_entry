using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityCollection : IEnumerable<Entity>, IEnumerable
{
	private const string SpGetEntitiesForSystemWithCount = "proc_ar_GetEntitiesForSystemWithCount";

	private const string SpGetEntitiesForSystemLikeNameWithCount = "proc_ar_GetEntitiesForSystemLikeNameWithCount";

	private const string SpGetEntitiesForAssociationAndRoleWithCount = "proc_ar_GetEntitiesForAssociationAndRoleWithCount";

	private LobSystem lobSystem;

	private Association association;

	private string searchLikeName;

	private IList<Entity> entities;

	internal EntityCollection(LobSystem lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		this.lobSystem = lobSystem;
	}

	internal EntityCollection(LobSystem lobSystem, string searchLikeName)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (searchLikeName == null)
		{
			throw new ArgumentNullException("searchLikeName");
		}
		if (searchLikeName != null && searchLikeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8672));
		}
		this.lobSystem = lobSystem;
		this.searchLikeName = searchLikeName;
	}

	internal EntityCollection(Association association)
	{
		this.association = association;
		if (this.association == null)
		{
			throw new ArgumentNullException("association");
		}
	}

	public IEnumerator<Entity> GetEnumerator()
	{
		if (lobSystem != null)
		{
			EnsureEntities(lobSystem, searchLikeName);
		}
		else if (association != null)
		{
			EnsureEntities(association);
		}
		return entities.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Entity>)this).GetEnumerator();
	}

	public Entity Create(string name, bool isCached)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Create(name, isCached, 10000u);
	}

	public Entity Create(string name, bool isCached, uint estimatedInstanceCount)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (lobSystem != null)
		{
			return Entity.Create(name, isCached, estimatedInstanceCount, lobSystem);
		}
		if (association != null)
		{
			return Entity.Create(name, isCached, estimatedInstanceCount, association.Method.Entity.LobSystem);
		}
		throw new InvalidProgramException();
	}

	private void EnsureEntities(LobSystem lobSystem, string searchLikeName)
	{
		SqlCommand sqlCommand = null;
		if (searchLikeName == null)
		{
			sqlCommand = new SqlCommand("proc_ar_GetEntitiesForSystemWithCount");
		}
		else
		{
			sqlCommand = new SqlCommand("proc_ar_GetEntitiesForSystemLikeNameWithCount");
			SqlParameter sqlParameter = new SqlParameter("@MetadataObjectName", (searchLikeName != null) ? ((IConvertible)searchLikeName.ToUpper(MetadataObject.MetadataObjectNameCultureInfo)) : ((IConvertible)DBNull.Value));
			sqlParameter.SqlDbType = SqlDbType.NVarChar;
			sqlCommand.Parameters.Add(sqlParameter);
		}
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter2 = new SqlParameter("@SystemId", this.lobSystem.Id);
		sqlParameter2.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			entities = new List<Entity>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				entities.Add(new Entity(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], string.Empty, Convert.ToUInt32((int)sqlDataReader["EstimatedInstanceCount"]), Convert.ToUInt32((int)sqlDataReader["SystemId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	private void EnsureEntities(Association association)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@associationId", association.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@entityRole", SqlDbType.Int);
		sqlParameter.Value = Association.EntityRoleSource;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			entities = new List<Entity>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			uint num = 0u;
			while (sqlDataReader.Read())
			{
				entities.Add(new Entity(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], string.Empty, Convert.ToUInt32((int)sqlDataReader["EstimatedInstanceCount"]), Convert.ToUInt32((int)sqlDataReader["SystemId"])));
				if (num == 0)
				{
					num = Convert.ToUInt32((int)sqlDataReader["SystemId"]);
				}
				else if (Convert.ToUInt32((int)sqlDataReader["SystemId"]) != num)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8673), Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], association.Name, association.Id), Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "SystemId", typeof(Entity));
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
