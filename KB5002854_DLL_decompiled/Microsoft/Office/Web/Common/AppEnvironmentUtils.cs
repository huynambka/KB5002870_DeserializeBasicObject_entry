namespace Microsoft.Office.Web.Common;

public static class AppEnvironmentUtils
{
	public static AppEnvironment GetAppEnvironment(bool isInDogfood)
	{
		if (isInDogfood)
		{
			return (AppEnvironment)1;
		}
		return (AppEnvironment)2;
	}
}
