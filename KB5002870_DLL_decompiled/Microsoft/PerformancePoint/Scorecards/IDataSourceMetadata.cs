using System;
using System.Data;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IDataSourceMetadata
{
	int GetServerVersion(bool logEvents);

	int GetServerVersion();

	string[] GetDatabaseNames();

	string[] GetCubeNames();

	NameInfoCollection GetCubeNameInfos();

	Cube GetCube();

	Cube GetCubeMetaData(bool extendedMetadata);

	string[] GetDimensionProperties(string hierarchyName);

	DimensionCollection GetDimensions();

	MemberCollection QueryDimensionRootMembers(string dimensionUniqueName);

	MemberCollection QueryChildMembers(string self);

	MemberCollection QueryChildMembers(string self, long start, long count);

	Member QueryRelatedMember(string memberUniqueName, MemberRelationship relationship);

	NamedSetCollection QueryNamedSets();

	MemberNodeCollection QueryNamedSetMembers(string namedSetExpression);

	MemberCollection QueryTimeIntelligenceMembers(DateTime currentTime, string formula);

	DateAggregationTypes GetTimeIntelligenceLevel(Member member);

	DataSet GetPreviewDataSet(int maxRecords);

	MemberCollection QueryTransformMembers(MemberCollection memberCollection, QueryTransformMembersType transformType);
}
