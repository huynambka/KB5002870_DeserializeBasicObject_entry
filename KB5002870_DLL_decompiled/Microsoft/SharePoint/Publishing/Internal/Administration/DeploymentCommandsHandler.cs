using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class DeploymentCommandsHandler : PublishingCommandsHandlerBase
{
	internal class ParameterNames
	{
		internal const string JobName = "jobname";

		internal const string Wait = "wait";

		internal const string DeploySinceTime = "deploysincetime";

		internal const string Schedule = "schedule";

		internal const string PathName = "pathname";

		internal const string KeepTemporaryFiles = "keeptemporaryfiles";

		internal const string EnableEventReceivers = "enableeventreceivers";

		internal const string EnableCompression = "enablecompression";
	}

	internal class EnableEventReceiversParameterValues
	{
		internal const string Yes = "yes";

		internal const string No = "no";
	}

	internal class EnableCompressionParameterValues
	{
		internal const string Yes = "yes";

		internal const string No = "no";
	}

	public DeploymentCommandsHandler()
	{
		AddCommand(new ContentDeploymentCommandRunJob());
		AddCommand(new ContentDeploymentCommandSetSchedule());
		AddCommand(new ContentDeploymentCommandEditPath());
	}

	internal static string OutOfRangeHelpMessage(string parameterName)
	{
		return string.Format(CultureInfo.InvariantCulture, Resources.GetString("CmdErrorParamValueOutOfRange"), new object[1] { parameterName });
	}
}
