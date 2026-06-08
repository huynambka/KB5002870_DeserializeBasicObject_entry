using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.AnalysisServices;

[CompilerGenerated]
internal class AmoSR
{
	[CompilerGenerated]
	public class Keys
	{
		public const string EmptyString = "EmptyString";

		private static ResourceManager resourceManager = new ResourceManager(typeof(AmoSR).FullName, typeof(AmoSR).Module.Assembly);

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

	public static string EmptyString => Keys.GetString("EmptyString");

	protected AmoSR()
	{
	}
}
