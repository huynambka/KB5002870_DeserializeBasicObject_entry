namespace Microsoft.Office.Web.Common.Util;

public static class DogfoodUtil
{
	public static bool IsDogfoodEnvironment()
	{
		bool value = false;
		if (Config.TryGetClusterSpecificValue<bool>("IsDogfood", out value))
		{
			return value;
		}
		return false;
	}
}
