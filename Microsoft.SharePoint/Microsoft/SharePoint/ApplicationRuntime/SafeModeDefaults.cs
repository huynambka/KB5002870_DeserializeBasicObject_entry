using System;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC2 RID: 4034
	internal class SafeModeDefaults
	{
		// Token: 0x0600A3B8 RID: 41912 RVA: 0x004218F8 File Offset: 0x0041FAF8
		internal SafeModeDefaults(SafeModeConfiguration safeModeConfiguration)
		{
			this.m_allowPageLevelTrace = safeModeConfiguration.AllowPageLevelTrace;
			this.m_maxControls = safeModeConfiguration.MaxControls;
			this.m_directFileDependencies = safeModeConfiguration.DirectFileDependencies;
			this.m_totalFileDependencies = safeModeConfiguration.TotalFileDependencies;
			this.m_callStack = safeModeConfiguration.CallStack;
			this.m_controlCompatMode = safeModeConfiguration.ControlCompatMode;
		}

		// Token: 0x170031DF RID: 12767
		// (get) Token: 0x0600A3B9 RID: 41913 RVA: 0x00421953 File Offset: 0x0041FB53
		internal bool AllowPageLevelTrace
		{
			get
			{
				return this.m_allowPageLevelTrace;
			}
		}

		// Token: 0x170031E0 RID: 12768
		// (get) Token: 0x0600A3BA RID: 41914 RVA: 0x0042195B File Offset: 0x0041FB5B
		internal int MaxControls
		{
			get
			{
				return this.m_maxControls;
			}
		}

		// Token: 0x170031E1 RID: 12769
		// (get) Token: 0x0600A3BB RID: 41915 RVA: 0x00421963 File Offset: 0x0041FB63
		internal int DirectFileDependencies
		{
			get
			{
				return this.m_directFileDependencies;
			}
		}

		// Token: 0x170031E2 RID: 12770
		// (get) Token: 0x0600A3BC RID: 41916 RVA: 0x0042196B File Offset: 0x0041FB6B
		internal int TotalFileDependencies
		{
			get
			{
				return this.m_totalFileDependencies;
			}
		}

		// Token: 0x170031E3 RID: 12771
		// (get) Token: 0x0600A3BD RID: 41917 RVA: 0x00421973 File Offset: 0x0041FB73
		internal bool ControlCompatMode
		{
			get
			{
				return this.m_controlCompatMode;
			}
		}

		// Token: 0x170031E4 RID: 12772
		// (get) Token: 0x0600A3BE RID: 41918 RVA: 0x0042197B File Offset: 0x0041FB7B
		internal bool CallStack
		{
			get
			{
				return this.m_callStack;
			}
		}

		// Token: 0x170031E5 RID: 12773
		// (get) Token: 0x0600A3BF RID: 41919 RVA: 0x00421984 File Offset: 0x0041FB84
		internal string Hash
		{
			get
			{
				if (this.m_hash == null)
				{
					StringBuilder stringBuilder = new StringBuilder(20);
					stringBuilder.Append("m");
					stringBuilder.Append(this.MaxControls);
					stringBuilder.Append("d");
					stringBuilder.Append(this.DirectFileDependencies);
					stringBuilder.Append("t");
					stringBuilder.Append(this.TotalFileDependencies);
					stringBuilder.Append("P");
					stringBuilder.Append(this.AllowPageLevelTrace);
					this.m_hash = stringBuilder.ToString();
				}
				return this.m_hash;
			}
		}

		// Token: 0x04005E05 RID: 24069
		private bool m_allowPageLevelTrace;

		// Token: 0x04005E06 RID: 24070
		private int m_maxControls;

		// Token: 0x04005E07 RID: 24071
		private int m_directFileDependencies;

		// Token: 0x04005E08 RID: 24072
		private int m_totalFileDependencies;

		// Token: 0x04005E09 RID: 24073
		private bool m_controlCompatMode;

		// Token: 0x04005E0A RID: 24074
		private bool m_callStack;

		// Token: 0x04005E0B RID: 24075
		private string m_hash;
	}
}
