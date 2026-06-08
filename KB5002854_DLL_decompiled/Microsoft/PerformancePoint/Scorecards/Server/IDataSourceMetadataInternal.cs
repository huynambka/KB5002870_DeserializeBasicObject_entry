using System.Data;

namespace Microsoft.PerformancePoint.Scorecards.Server;

public interface IDataSourceMetadataInternal
{
	string[] GetDatabaseNamesFromDataSource(DataSource dataSource);

	DataSet GetPreviewDataSet(int maxRecords, DataSource dataSource);

	NameInfoCollection GetCubeNameInfos(DataSource dataSource);

	bool TestConnection(DataSource dataSource);

	DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation);

	Cube GetCubeMetaData(RepositoryLocation dataSourceLocation, bool extended);

	string[] GetDimensionProperties(RepositoryLocation dataSourceLocation, string hierarchyName);

	DimensionCollection GetDimensionsFromDataSource(DataSource dataSource);

	Cube GetCube(RepositoryLocation dataSourceLocation);

	Cube GetCubeFromDataSource(DataSource dataSource);

	MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName);

	MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName);

	MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType);

	MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName);

	MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName);

	MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count);

	Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship);

	Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship);

	Member GetCachedMember(DataSource dataSource, out string key, string memberUniqueName, MemberRelationship relationship);

	NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation);

	NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource);
}
