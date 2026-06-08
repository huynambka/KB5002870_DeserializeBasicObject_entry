using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008CD RID: 2253
	internal sealed class SPFilePostProcessorJobPayload : SPDocumentChangeProcessingWorkItemPayload
	{
		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06005D6A RID: 23914 RVA: 0x002CA6FC File Offset: 0x002C88FC
		// (set) Token: 0x06005D6B RID: 23915 RVA: 0x002CA704 File Offset: 0x002C8904
		internal string ForceReprocessExtensions { get; set; }

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06005D6C RID: 23916 RVA: 0x002CA70D File Offset: 0x002C890D
		internal bool ShouldIgnoreExistingCachedStream
		{
			get
			{
				return !string.IsNullOrEmpty(this.ForceReprocessExtensions) || (SPFilePostProcessorJob.ForceSPFilePostProcessingIgnoreExistingStream && !base.IsFolder);
			}
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x002CA730 File Offset: 0x002C8930
		public override string ToString()
		{
			return base.ToString() + string.Format(CultureInfo.InvariantCulture, "[ForceReprocessExtensions={0}]", new object[] { this.ForceReprocessExtensions ?? string.Empty });
		}
	}
}
