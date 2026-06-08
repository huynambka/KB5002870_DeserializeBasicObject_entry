namespace Microsoft.SharePoint.Portal;

internal struct ItemCache
{
	private object author;

	private int likesCount;

	private string ratings;

	internal object Author => author;

	internal int LikesCount => likesCount;

	internal string Ratings => ratings;

	internal ItemCache(object author, int likesCount, string ratings)
	{
		this.author = author;
		this.likesCount = likesCount;
		this.ratings = ratings;
	}
}
