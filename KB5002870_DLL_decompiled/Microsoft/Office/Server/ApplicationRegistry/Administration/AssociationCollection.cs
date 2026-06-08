using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AssociationCollection : IEnumerable<Association>, IEnumerable
{
	private const string SpGetAssociationsForEntityAndRoleWithCount = "proc_ar_GetAssociationsForEntityAndRoleWithCount";

	private const string ColNameId = "Id";

	private const string ColNameName = "Name";

	private const string ColNameIsCached = "IsCached";

	private const string ColNameMethodId = "MethodId";

	private const string ColNameMethodInstanceType = "Type";

	private const string ColNameReturnParameterId = "ReturnParameterId";

	private Entity entity;

	private byte entityRole;

	private IList<Association> associations;

	internal AssociationCollection(Entity entity, byte entityRole)
	{
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		this.entityRole = entityRole;
		if (this.entityRole != Association.EntityRoleDestination && this.entityRole != Association.EntityRoleSource)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8610), "entityRole");
		}
	}

	public IEnumerator<Association> GetEnumerator()
	{
		EnsureAssociations(entity, entityRole);
		return associations.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<MethodInstance>)this).GetEnumerator();
	}

	private void EnsureAssociations(Entity entity, byte entityRole)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationsForEntityAndRoleWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@entityId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@entityRole", entityRole);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			associations = new List<Association>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				associations.Add(new Association(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"])));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
