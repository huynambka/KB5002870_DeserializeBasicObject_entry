using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal struct LobiClientInfo
{
	public Version DotNetVersion;

	public Version DotNetRuntimeVersion;

	public Version OfficeAssemblyVersion;

	public Version SqlCeVersion;
}
