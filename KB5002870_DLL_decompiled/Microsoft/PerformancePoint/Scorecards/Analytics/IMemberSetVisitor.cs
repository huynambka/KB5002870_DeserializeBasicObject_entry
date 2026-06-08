namespace Microsoft.PerformancePoint.Scorecards.Analytics;

public interface IMemberSetVisitor
{
	void VisitAddChildrenSetOp(AddChildrenSetOp op);

	void VisitAddDefaultMemberOp(AddDefaultMemberSetOp op);

	void VisitAddDescendantsLeavesSetOp(AddDescendantsLeavesSetOp op);

	void VisitAddDescendantsSetOp(AddDescendantsSetOp op);

	void VisitAddDescendantsSubtreeSetOp(AddDescendantsSubtreeSetOp op);

	void VisitAddMemberSetOp(AddMemberSetOp op);

	void VisitAddCalcMemberSetOp(AddCalcMemberSetOp op);

	void VisitAddNamedSetSetOp(AddNamedSetSetOp op);

	void VisitAddParentSiblingsSetOp(AddParentSiblingsSetOp op);

	void VisitAddAllMembersSetOp(AddAllMembersSetOp op);

	void VisitEliminateDescendantsSetOp(EliminateDescendantsSetOp op);

	void VisitEliminateMemberSetOp(EliminateMemberSetOp op);

	void VisitMemberSet(MemberSetFormula set);

	void LeaveMemberSet(MemberSetFormula set);

	void VisitAddFilterSetOp(AddFilterSetOp op);

	void VisitAddFilterTopBottomSetOp(AddFilterTopBottomSetOp op);
}
