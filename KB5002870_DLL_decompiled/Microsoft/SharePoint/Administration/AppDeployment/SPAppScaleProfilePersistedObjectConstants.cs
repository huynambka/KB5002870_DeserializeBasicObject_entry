using System;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class SPAppScaleProfilePersistedObjectConstants
{
	internal const int MinRemoteWebSiteInstanceCount = 1;

	internal const int MaxRemoteWebSiteInstanceCount = 255;

	private static Guid scaleProfilePersistedObjectGuid = new Guid("F5F5E386-5D53-457E-A7E7-B579A42C7BC8");

	public static Guid Id => scaleProfilePersistedObjectGuid;

	public static string Name => "SPAppScaleProfile";
}
