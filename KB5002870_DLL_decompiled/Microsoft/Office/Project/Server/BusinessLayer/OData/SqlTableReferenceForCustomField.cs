using System;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlTableReferenceForCustomField : SqlTableReference
{
	private CfInfo cfInfo;

	public CfInfo CustomFieldInfo => cfInfo;

	private SqlTableReferenceForCustomField(string schema, CfInfo cfInfo, IProjectServerSqlSessionProvider sessionProvider)
		: base(schema, cfInfo.ValueTableName, cfInfo.ValueTableAlias, sessionProvider)
	{
		this.cfInfo = cfInfo;
	}

	public static SqlTableReference GetInstance(string schema, CfInfo cfInfo, IProjectServerSqlSessionProvider sessionProvider)
	{
		if (string.IsNullOrWhiteSpace(schema))
		{
			throw new ArgumentException("schema parameter must not be null or an emtpy string");
		}
		if (cfInfo == null)
		{
			throw new ArgumentNullException("cfInfo");
		}
		return new SqlTableReferenceForCustomField(schema, cfInfo, sessionProvider);
	}
}
