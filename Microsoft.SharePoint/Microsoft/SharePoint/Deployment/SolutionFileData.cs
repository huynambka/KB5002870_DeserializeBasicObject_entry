using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018A9 RID: 6313
	internal class SolutionFileData
	{
		// Token: 0x0600FFCD RID: 65485 RVA: 0x0064A385 File Offset: 0x00648585
		internal SolutionFileData(string contentFileMapping, string solutionFilePath, SPUserSolutionFileFlags flags, DateTime lastModifiedTime, Guid? featureId)
		{
			this.m_contentFileMapping = contentFileMapping;
			this.m_solutionFilePath = solutionFilePath;
			this.m_flags = flags;
			this.m_lastModifiedTime = lastModifiedTime;
			this.m_featureId = featureId;
		}

		// Token: 0x17004E6E RID: 20078
		// (get) Token: 0x0600FFCE RID: 65486 RVA: 0x0064A3B2 File Offset: 0x006485B2
		internal string ContentFileMapping
		{
			get
			{
				return this.m_contentFileMapping;
			}
		}

		// Token: 0x17004E6F RID: 20079
		// (get) Token: 0x0600FFCF RID: 65487 RVA: 0x0064A3BA File Offset: 0x006485BA
		internal string SolutionFilePath
		{
			get
			{
				return this.m_solutionFilePath;
			}
		}

		// Token: 0x17004E70 RID: 20080
		// (get) Token: 0x0600FFD0 RID: 65488 RVA: 0x0064A3C2 File Offset: 0x006485C2
		internal SPUserSolutionFileFlags Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x17004E71 RID: 20081
		// (get) Token: 0x0600FFD1 RID: 65489 RVA: 0x0064A3CA File Offset: 0x006485CA
		internal DateTime LastModifiedTime
		{
			get
			{
				return this.m_lastModifiedTime;
			}
		}

		// Token: 0x17004E72 RID: 20082
		// (get) Token: 0x0600FFD2 RID: 65490 RVA: 0x0064A3D2 File Offset: 0x006485D2
		internal Guid? FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x0400A0CA RID: 41162
		private string m_contentFileMapping;

		// Token: 0x0400A0CB RID: 41163
		private string m_solutionFilePath;

		// Token: 0x0400A0CC RID: 41164
		private SPUserSolutionFileFlags m_flags;

		// Token: 0x0400A0CD RID: 41165
		private DateTime m_lastModifiedTime;

		// Token: 0x0400A0CE RID: 41166
		private Guid? m_featureId;
	}
}
