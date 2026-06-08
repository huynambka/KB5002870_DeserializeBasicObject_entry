using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IdentifierCollection : IEnumerable<Identifier>, IEnumerable
{
	private const string SpGetIdentifiersForEntityId = "proc_ar_GetIdentifiersForEntityWithCount";

	private Entity entity;

	private IList<Identifier> identifiers;

	internal IdentifierCollection(Entity entity)
	{
		this.entity = entity;
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	public IEnumerator<Identifier> GetEnumerator()
	{
		EnsureIdentifiers();
		return identifiers.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Identifier>)this).GetEnumerator();
	}

	public Identifier Create(string name, bool isCached, string typeName)
	{
		FormDigestWrapper.ValidateFormDigest();
		return Identifier.Create(name, isCached, entity, typeName);
	}

	internal void EnsureIdentifiers()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetIdentifiersForEntityWithCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@entityId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			identifiers = new List<Identifier>((int)sqlDataReader[0]);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				try
				{
					identifiers.Add(new Identifier(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true), Convert.ToUInt32((int)sqlDataReader["EntityId"]), (byte)sqlDataReader["OrdinalNumber"]));
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
