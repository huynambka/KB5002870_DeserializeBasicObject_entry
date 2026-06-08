using System.Linq;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class ProfileDataQueryOptions
{
	internal const char Separator = ',';

	public const string ProfileDataExpandDirectOption = "direct";

	public const string ProfileDataExpandManagerOption = "manager";

	public const string ProfileDataExpandPrimaryOption = "primary";

	public string[] Expands { get; private set; }

	public bool IsFullProfile
	{
		get
		{
			if (Expands != null && Expands.Length == 3 && Expands.Contains("direct") && Expands.Contains("manager"))
			{
				return Expands.Contains("primary");
			}
			return false;
		}
	}

	public bool IsDirectOnly
	{
		get
		{
			if (Expands.Length == 1)
			{
				return Expands.First() == "direct";
			}
			return false;
		}
	}

	public ProfileDataQueryOptions(string options)
	{
		Expands = (string.IsNullOrEmpty(options) ? new string[0] : options.Split(','));
	}
}
