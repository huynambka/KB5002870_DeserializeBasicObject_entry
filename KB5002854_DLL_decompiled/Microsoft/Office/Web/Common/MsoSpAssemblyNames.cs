using System;
using System.IO;

namespace Microsoft.Office.Web.Common;

public static class MsoSpAssemblyNames
{
	internal static class SharepointAdapterNames
	{
		internal const string EnvironmentInit = "Microsoft.Office.Web.Environment.Sharepoint.SharepointEnvironmentInitAdapter";

		internal const string Log = "Microsoft.Office.Web.Environment.Sharepoint.SharepointUlsLogAdapter";

		internal const string Assert = "Microsoft.Office.Web.Environment.Sharepoint.SharepointUlsLogAdapter";

		internal const string ExceptionReporting = "Microsoft.Office.Web.Environment.Sharepoint.SharepointExceptionReportingAdapter";

		internal const string EventLog = "Microsoft.Office.Web.Environment.Sharepoint.SharepointUlsEventLogAdapter";

		internal const string PerfCounter = "Microsoft.Office.Web.Environment.Sharepoint.SharepointPerfCounterAdapter";

		internal const string Config = "Microsoft.Office.Web.Environment.Sharepoint.SharepointConfigAdapter";

		internal const string Sqm = "Microsoft.Office.Web.Environment.Sharepoint.SharepointSqmAdapter";

		internal const string ServiceInstanceFinder = "Microsoft.Office.Web.Environment.Sharepoint.SharepointServiceInstanceFinderAdapter";

		internal const string CacheStorage = "Microsoft.Office.Web.Environment.Sharepoint.SharepointCacheStorage";

		internal const string MainStorage = "Microsoft.Office.Web.Environment.Sharepoint.SharepointMainStorage";

		internal const string User = "Microsoft.Office.Web.Environment.Sharepoint.SharepointUserAdapter";

		internal const string HealthReporting = "Microsoft.Office.Web.Environment.Sharepoint.SharepointHealthReportingAdapter";

		internal const string Publish = "Microsoft.Office.Web.Environment.Sharepoint.SharepointPublishAdapter";

		internal const string Imaging = "Microsoft.Office.Web.Environment.Sharepoint.SharepointImagingAdapter";

		internal const string Coauth = "Microsoft.Office.Web.Environment.Sharepoint.SharepointCoauthAdapter";

		internal const string CellStorage = "Microsoft.Office.Web.Environment.Sharepoint.SharepointCellStorageAdapter";
	}

	private const string placeHolder = "__place_holder_name__";

	private const string placeHolderStrongName = "__place_holder_name__, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string DatacenterAdapterAssemblyStrongName = "Microsoft.Office.Web.Environment.Datacenter, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string DevAdapterAssemblyStrongName = "Microsoft.Office.Web.Environment.Dev, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string SharepointAdapterAssemblyStrongName = "Microsoft.Office.Web.Environment.Sharepoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string ActivityGeneratorAssemblyStrongName = "Microsoft.Office.Web.ActivityGenerator, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string GraphCacheAssemblyStrongName = "Microsoft.Office.Web.GraphCache, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public const string DocumentSessionServiceCoreAssemblyStrongName = "Microsoft.Office.Web.DocumentSessionService.Core, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public static string GetStrongName(string name)
	{
		string newValue = name;
		string extension = Path.GetExtension(name);
		string text = ".dll";
		if (string.Compare(extension, ".exe", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(extension, text, StringComparison.OrdinalIgnoreCase) == 0)
		{
			newValue = name.Remove(checked(name.Length - text.Length));
		}
		return "__place_holder_name__, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c".Replace("__place_holder_name__", newValue);
	}
}
