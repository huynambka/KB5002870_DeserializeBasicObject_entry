namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionQuery
{
	internal int Limit { get; set; }

	internal SPUserActionType Type { get; set; }

	internal string SkipToken { get; set; }

	internal SPUserActionQuerySortType SortType { get; set; }

	internal SPUserActionQuery()
	{
	}
}
