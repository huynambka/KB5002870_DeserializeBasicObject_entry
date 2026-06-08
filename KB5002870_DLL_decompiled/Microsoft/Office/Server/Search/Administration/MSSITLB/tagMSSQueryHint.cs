namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

public enum tagMSSQueryHint
{
	MSS_NoneHint = 0,
	MSS_OptimizeWithFullTextIndex = 1,
	MSS_OptimizeWithPropertyStore = 2,
	MSS_PropertySelectWithInClause = 3,
	MSS_PropertySelectWithTempTable = 4,
	MSS_UseSqlFirstJoinStrategy = 8,
	MSS_AvoidSqlOuterJoins = 16
}
