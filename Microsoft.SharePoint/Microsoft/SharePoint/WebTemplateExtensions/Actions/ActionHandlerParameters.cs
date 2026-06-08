using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E6 RID: 14566
	internal class ActionHandlerParameters
	{
		// Token: 0x1700A96E RID: 43374
		// (get) Token: 0x06021BBB RID: 138171 RVA: 0x00BC04E0 File Offset: 0x00BBE6E0
		// (set) Token: 0x06021BBC RID: 138172 RVA: 0x00BC04E8 File Offset: 0x00BBE6E8
		internal CultureInfo UICulture { get; private set; }

		// Token: 0x1700A96F RID: 43375
		// (get) Token: 0x06021BBD RID: 138173 RVA: 0x00BC04F1 File Offset: 0x00BBE6F1
		// (set) Token: 0x06021BBE RID: 138174 RVA: 0x00BC04F9 File Offset: 0x00BBE6F9
		internal string WebUrl { get; private set; }

		// Token: 0x1700A970 RID: 43376
		// (get) Token: 0x06021BBF RID: 138175 RVA: 0x00BC0502 File Offset: 0x00BBE702
		// (set) Token: 0x06021BC0 RID: 138176 RVA: 0x00BC050A File Offset: 0x00BBE70A
		internal ActionTrigger Trigger { get; private set; }

		// Token: 0x06021BC1 RID: 138177 RVA: 0x00BC0513 File Offset: 0x00BBE713
		internal ActionHandlerParameters(string webUrl, CultureInfo uiCulture, ActionTrigger trigger)
		{
			this.WebUrl = webUrl;
			this.UICulture = uiCulture;
			this.Trigger = trigger;
		}
	}
}
