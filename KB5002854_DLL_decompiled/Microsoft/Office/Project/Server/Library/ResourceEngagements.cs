namespace Microsoft.Office.Project.Server.Library;

public class ResourceEngagements
{
	public enum Status
	{
		Committed,
		Proposed,
		Draft,
		Rejected
	}

	public enum UpdateError
	{
		None,
		DraftRevCounterMismatch,
		ProposedRevCounterMismatch,
		CommittedRevCounterMismatch,
		StateChangeConflict,
		InactivatedResourceConflict,
		DeletedResourceConflict,
		DeletedEngagementConflict,
		DeletedResourceAndEngagementConflict
	}

	public enum MigrateStatus
	{
		NotMigrated,
		Migrated
	}
}
