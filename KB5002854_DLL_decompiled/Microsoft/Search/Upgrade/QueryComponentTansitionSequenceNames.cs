namespace Microsoft.Search.Upgrade;

internal class QueryComponentTansitionSequenceNames
{
	internal const string CreateLocalFilesActionName = "create local files";

	internal const string CreatePropagationShareActionName = "create propagation share";

	internal const string PauseBigIndexFilesActionName = "pause big index files";

	internal const string CopyBigIndexFilesActionName = "copy big index files";

	internal const string PauseSmallIndexFilesActionName = "pause small index files";

	internal const string CopySmallIndexFilesActionName = "copy small index files";

	internal const string CopyCatalogActionName = "copy catalog";

	internal const string CancelPauseRequestActionName = "cancel pause request";

	internal const string CreateGathererApplicationActionName = "create gatherer application";

	internal const string DeleteGathererApplicationActionName = "delete gatherer application";

	internal const string ForceDeleteGathererApplicationActionName = "force delete gatherer application";

	internal const string DeletePropagationStateActionName = "delete propagation state";

	internal const string DeletePropagationShareActionName = "delete propagation share";

	internal const string DeleteLocalFilesActionName = "delete local files";

	internal const string DeleteSourceFilesActionName = "delete source files";

	internal const string CancelFileCopyActionName = "cancel file copy";

	internal const string SplitIndexesActionName = "split indexes";

	internal const string CopyRepartitionIndexesActionName = "copy repartition indexes";

	internal const string ImportNewIndexesActionName = "import new indexes";

	internal const string PublishNewAnchorIndexesActionName = "publish new anchor indexes";

	internal const string MergeNewPortalIndexesActionName = "merge new portal indexes";

	internal const string AbortIndexRepartitionActionName = "abort index repartition";

	internal const string MoveFilesAfterRestoreActionName = "move files after restore";

	internal const string InitializeWithEmptyCatalogTransitionName = "initialize with empty catalog";

	internal const string InitializeFromComponentTransitionName = "initialize from component";

	internal const string InitializeFromCatalogTransitionName = "initialize from catalog";

	internal const string InitializeFromRepartitioningTransitionName = "initialize from repartitioning";

	internal const string InitializeFromRestoreTransitionName = "initialize from restore";

	internal const string RecoverFromComponentTransitionName = "recover from component";

	internal const string RecoverFromCatalogTransitionName = "recover from catalog";

	internal const string DeleteTransitionName = "delete";

	internal const string SplitIndexesTransitionName = "split indexes transition";

	internal const string RevertTransitionName = "revert";

	internal const string RefreshTransitionName = "refresh";
}
