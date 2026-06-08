namespace Microsoft.SharePoint.Portal;

internal struct PeopleReputationScores
{
	internal int NewPost;

	internal int Reply;

	internal int VotedUp;

	internal int Bested;

	internal PeopleReputationScores(int newPost, int reply, int votedUp, int bested)
	{
		NewPost = newPost;
		Reply = reply;
		VotedUp = votedUp;
		Bested = bested;
	}
}
