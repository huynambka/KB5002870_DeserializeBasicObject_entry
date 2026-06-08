using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020001C1 RID: 449
	public static class BuildNumber
	{
		// Token: 0x060017C2 RID: 6082 RVA: 0x0019E0AC File Offset: 0x0019C2AC
		static BuildNumber()
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
			BuildNumber.RMJ = versionInfo.FileMajorPart.ToString("d", NumberFormatInfo.InvariantInfo);
			BuildNumber.RMM = versionInfo.FileMinorPart.ToString("d", NumberFormatInfo.InvariantInfo);
			BuildNumber.RUP = versionInfo.FileBuildPart.ToString("d", NumberFormatInfo.InvariantInfo);
			BuildNumber.RPR = versionInfo.FilePrivatePart.ToString("d", NumberFormatInfo.InvariantInfo);
			BuildNumber.FULL = versionInfo.FileVersion;
		}

		// Token: 0x0400113D RID: 4413
		public static readonly string RMJ;

		// Token: 0x0400113E RID: 4414
		public static readonly string RMM;

		// Token: 0x0400113F RID: 4415
		public static readonly string RUP;

		// Token: 0x04001140 RID: 4416
		public static readonly string RPR;

		// Token: 0x04001141 RID: 4417
		public static readonly string FULL;
	}
}
