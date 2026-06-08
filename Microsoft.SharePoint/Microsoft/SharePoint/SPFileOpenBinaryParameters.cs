using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001437 RID: 5175
	internal class SPFileOpenBinaryParameters
	{
		// Token: 0x17003F14 RID: 16148
		// (get) Token: 0x0600CFB5 RID: 53173 RVA: 0x0052B21A File Offset: 0x0052941A
		// (set) Token: 0x0600CFB6 RID: 53174 RVA: 0x0052B222 File Offset: 0x00529422
		internal OpenBinaryFlags OpenOptions { get; set; }

		// Token: 0x17003F15 RID: 16149
		// (get) Token: 0x0600CFB7 RID: 53175 RVA: 0x0052B22B File Offset: 0x0052942B
		// (set) Token: 0x0600CFB8 RID: 53176 RVA: 0x0052B233 File Offset: 0x00529433
		internal string ETagNotMatch { get; set; }

		// Token: 0x17003F16 RID: 16150
		// (get) Token: 0x0600CFB9 RID: 53177 RVA: 0x0052B23C File Offset: 0x0052943C
		// (set) Token: 0x0600CFBA RID: 53178 RVA: 0x0052B244 File Offset: 0x00529444
		internal SPFileRightsManagementSettings RightsManagementSettings { get; set; }

		// Token: 0x17003F17 RID: 16151
		// (get) Token: 0x0600CFBB RID: 53179 RVA: 0x0052B24D File Offset: 0x0052944D
		// (set) Token: 0x0600CFBC RID: 53180 RVA: 0x0052B255 File Offset: 0x00529455
		internal bool ThrowOnVirusFound { get; set; }

		// Token: 0x17003F18 RID: 16152
		// (get) Token: 0x0600CFBD RID: 53181 RVA: 0x0052B25E File Offset: 0x0052945E
		// (set) Token: 0x0600CFBE RID: 53182 RVA: 0x0052B266 File Offset: 0x00529466
		internal SPVirusCheckStatus VirusCheckStatus { get; set; }

		// Token: 0x17003F19 RID: 16153
		// (get) Token: 0x0600CFBF RID: 53183 RVA: 0x0052B26F File Offset: 0x0052946F
		// (set) Token: 0x0600CFC0 RID: 53184 RVA: 0x0052B277 File Offset: 0x00529477
		internal string VirusCheckMessage { get; set; }

		// Token: 0x17003F1A RID: 16154
		// (get) Token: 0x0600CFC1 RID: 53185 RVA: 0x0052B280 File Offset: 0x00529480
		// (set) Token: 0x0600CFC2 RID: 53186 RVA: 0x0052B288 File Offset: 0x00529488
		internal string ETagNew { get; set; }

		// Token: 0x17003F1B RID: 16155
		// (get) Token: 0x0600CFC3 RID: 53187 RVA: 0x0052B291 File Offset: 0x00529491
		// (set) Token: 0x0600CFC4 RID: 53188 RVA: 0x0052B299 File Offset: 0x00529499
		internal string ContentTagNew { get; set; }

		// Token: 0x17003F1C RID: 16156
		// (get) Token: 0x0600CFC5 RID: 53189 RVA: 0x0052B2A2 File Offset: 0x005294A2
		// (set) Token: 0x0600CFC6 RID: 53190 RVA: 0x0052B2AA File Offset: 0x005294AA
		internal SPFileInfo FileInfo { get; set; }
	}
}
