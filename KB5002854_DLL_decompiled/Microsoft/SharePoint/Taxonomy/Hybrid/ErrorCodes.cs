namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal static class ErrorCodes
{
	public const int CannotFindLocalTermStoreError = -1;

	public const int TaxonomyOnlineServiceUnavailableError = -2;

	public const int GroupDoesNotExistError = -3;

	public const int MigrationGroupContainsSpecialTermSetError = -4;

	public const int MigrationGroupNameOrIdAlreadyExistsError = -5;

	public const int MigrationLanguageMismatchError = -6;

	public const int ReplicationLanguageMismatchError = -7;

	public const int ReplicationTargetGroupIdsEmptyError = -8;

	public const int ReplicationTargetGroupIdsContainSpecialGroupError = -9;

	public const int ReplicationSameGroupNamesWithDifferentIdsError = -10;

	public const int ReplicationRemoteTermStoreIsChangingError = -11;
}
