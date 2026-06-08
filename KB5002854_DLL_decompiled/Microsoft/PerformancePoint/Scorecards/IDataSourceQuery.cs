namespace Microsoft.PerformancePoint.Scorecards;

public interface IDataSourceQuery
{
	MemberCollection QueryMembers(string expression);

	MemberCollection QueryMemberAndParents(string expression);

	MemberCollection QueryMemberAndParents(string expression, bool getRemainingMembers);

	MemberCollection QueryMembersAndAscendants(string expression, bool getRemainingMembers);

	bool CheckFormula(string expression);
}
