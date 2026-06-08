namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum ApprovalScoreCriteria
{
	PassesTypeCriteria = 1,
	PassesProjectCriteria = 2,
	PassesResourceCriteria = 4,
	PassesAllCriteria = 7,
	PassesDelegationCriteria = 8,
	PassesAllDelegationCriteria = 15
}
