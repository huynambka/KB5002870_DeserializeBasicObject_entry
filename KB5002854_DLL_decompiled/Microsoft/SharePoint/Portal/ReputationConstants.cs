namespace Microsoft.SharePoint.Portal;

internal sealed class ReputationConstants
{
	internal sealed class PeopleReputationScores
	{
		public static readonly int NewPost = 10;

		public static readonly int Reply = 10;

		public static readonly int Like = 10;

		public static readonly int BestResponse = 100;

		private PeopleReputationScores()
		{
		}
	}

	internal sealed class ContentReputationScores
	{
		public static readonly int Reply = 5;

		public static readonly int Like = 1;

		public static readonly int BestResponse = 10;

		private ContentReputationScores()
		{
		}
	}

	private ReputationConstants()
	{
	}
}
