using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class VariationCommandsHandler : PublishingCommandsHandlerBase
{
	internal class ParameterNames
	{
		internal const string Url = "url";

		internal const string Scan = "scan";

		internal const string Recurse = "recurse";

		internal const string Fix = "fix";

		internal const string Spawn = "spawn";

		internal const string ShowRunningJobs = "showrunningjobs";

		internal const string Label = "label";

		private ParameterNames()
		{
		}
	}

	public VariationCommandsHandler()
	{
		AddCommand(new VariationCommandFixUpVariations());
	}

	internal static string OutOfRangeHelpMessage(string parameterName)
	{
		return string.Format(CultureInfo.InvariantCulture, Resources.GetString("CmdErrorParamValueOutOfRange"), new object[1] { parameterName });
	}
}
