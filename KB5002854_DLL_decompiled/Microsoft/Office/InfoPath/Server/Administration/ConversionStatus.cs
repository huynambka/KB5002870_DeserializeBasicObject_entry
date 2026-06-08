using System.Reflection;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal enum ConversionStatus
{
	Normal,
	Pending,
	InProgress,
	Failed
}
