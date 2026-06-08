using System;

namespace Microsoft.Office.Project.Server.Library;

[Obsolete("The VersionConstants class is deprecated.  The information within is available by using the AssemblyName class.")]
public sealed class VersionConstants
{
	public const string VerMajor = "14";

	public const string VerMinor = "0";

	public const string VerRegistry = "14.0";

	private VersionConstants()
	{
	}
}
