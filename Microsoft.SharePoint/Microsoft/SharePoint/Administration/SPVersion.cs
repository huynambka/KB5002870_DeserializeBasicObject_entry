using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020026F0 RID: 9968
	internal class SPVersion
	{
		// Token: 0x06018014 RID: 98324 RVA: 0x0091463F File Offset: 0x0091283F
		private SPVersion()
		{
		}

		// Token: 0x0400F479 RID: 62585
		public const int MajorBuildVersion = 16;

		// Token: 0x0400F47A RID: 62586
		public const int PreviousMajorBuildVersion = 14;

		// Token: 0x0400F47B RID: 62587
		public const int MaxCompatibilityLevel = 15;

		// Token: 0x0400F47C RID: 62588
		public const string MajorVersion = "16";

		// Token: 0x0400F47D RID: 62589
		public const string PreviousVersion = "14";

		// Token: 0x0400F47E RID: 62590
		public const string MaxCompatibility = "15";

		// Token: 0x0400F47F RID: 62591
		public const string MajorVersionDotZero = "16.0";

		// Token: 0x0400F480 RID: 62592
		public const string PreviousVersionDotZero = "14.0";

		// Token: 0x0400F481 RID: 62593
		public const string AssemblyVersion = "16.0.0.0";

		// Token: 0x0400F482 RID: 62594
		public const string WssMajorVersion = "4";

		// Token: 0x0400F483 RID: 62595
		public const string WebServerExtensionsRegistryRoot = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

		// Token: 0x0400F484 RID: 62596
		public const string WebServerExtensionsVersionRegistryRoot = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

		// Token: 0x0400F485 RID: 62597
		public const string WssRegistryRoot = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

		// Token: 0x0400F486 RID: 62598
		public const string PublicKeyToken = "71e9bce111e9429c";

		// Token: 0x0400F487 RID: 62599
		public const string AssemblyFullyQualifiedName = ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x0400F488 RID: 62600
		public static readonly string FullBuildVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion ?? "0.0.0.0";

		// Token: 0x0400F489 RID: 62601
		public static readonly string FullBuildBase = new Version(SPVersion.FullBuildVersion).ToString(3) + ".0";
	}
}
