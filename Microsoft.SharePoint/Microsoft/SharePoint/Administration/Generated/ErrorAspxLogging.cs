using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000104 RID: 260
	internal class ErrorAspxLogging : BaseSlapiEvent
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0008CE94 File Offset: 0x0008B094
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x0008CE9C File Offset: 0x0008B09C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PUID { get; private set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x0008CEA5 File Offset: 0x0008B0A5
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x0008CEAD File Offset: 0x0008B0AD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Url { get; private set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0008CEB6 File Offset: 0x0008B0B6
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x0008CEBE File Offset: 0x0008B0BE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CallingFunction { get; private set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x0008CEC7 File Offset: 0x0008B0C7
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x0008CECF File Offset: 0x0008B0CF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CallStack { get; private set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0008CED8 File Offset: 0x0008B0D8
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0008CEE0 File Offset: 0x0008B0E0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DisplayTitle { get; private set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0008CEE9 File Offset: 0x0008B0E9
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x0008CEF1 File Offset: 0x0008B0F1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DisplayDescription { get; private set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0008CEFA File Offset: 0x0008B0FA
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0008CF02 File Offset: 0x0008B102
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string DisplayDetails { get; private set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0008CF0B File Offset: 0x0008B10B
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0008CF13 File Offset: 0x0008B113
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0008CF1C File Offset: 0x0008B11C
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0008CF24 File Offset: 0x0008B124
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsIncidentTriggered { get; private set; }

		// Token: 0x06000ABD RID: 2749 RVA: 0x0008CF30 File Offset: 0x0008B130
		public ErrorAspxLogging(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PUID", out obj))
			{
				this.PUID = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Url", out obj))
			{
				this.Url = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CallingFunction", out obj))
			{
				this.CallingFunction = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CallStack", out obj))
			{
				this.CallStack = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DisplayTitle", out obj))
			{
				this.DisplayTitle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DisplayDescription", out obj))
			{
				this.DisplayDescription = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DisplayDetails", out obj))
			{
				this.DisplayDetails = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsIncidentTriggered", out obj) && obj is bool)
			{
				this.IsIncidentTriggered = (bool)obj;
			}
		}
	}
}
