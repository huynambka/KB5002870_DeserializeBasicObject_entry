using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Excel.Streaming;

[CompilerGenerated]
internal class SR
{
	[CompilerGenerated]
	public class Keys
	{
		public const string ServerPoolErrors_CannotInitializeMultipleTimes = "ServerPoolErrors_CannotInitializeMultipleTimes";

		public const string ServerPoolErrors_MissingServiceIdentifier = "ServerPoolErrors_MissingServiceIdentifier";

		public const string ServerPoolErrors_NotInitialized = "ServerPoolErrors_NotInitialized";

		public const string ServerPoolErrors_WrongServerModeFormat = "ServerPoolErrors_WrongServerModeFormat";

		private static ResourceManager resourceManager = new ResourceManager(typeof(SR).FullName, typeof(SR).Module.Assembly);

		private static CultureInfo _culture = null;

		public static CultureInfo Culture
		{
			get
			{
				return _culture;
			}
			set
			{
				_culture = value;
			}
		}

		private Keys()
		{
		}

		public static string GetString(string key)
		{
			return resourceManager.GetString(key, _culture);
		}

		public static string GetString(string key, object arg0, object arg1)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), new object[2] { arg0, arg1 });
		}
	}

	public static CultureInfo Culture
	{
		get
		{
			return Keys.Culture;
		}
		set
		{
			Keys.Culture = value;
		}
	}

	public static string ServerPoolErrors_CannotInitializeMultipleTimes => Keys.GetString("ServerPoolErrors_CannotInitializeMultipleTimes");

	public static string ServerPoolErrors_MissingServiceIdentifier => Keys.GetString("ServerPoolErrors_MissingServiceIdentifier");

	public static string ServerPoolErrors_NotInitialized => Keys.GetString("ServerPoolErrors_NotInitialized");

	protected SR()
	{
	}

	public static string ServerPoolErrors_WrongServerModeFormat(string expected, string actual)
	{
		return Keys.GetString("ServerPoolErrors_WrongServerModeFormat", expected, actual);
	}
}
