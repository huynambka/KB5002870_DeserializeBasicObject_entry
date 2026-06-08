using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200123B RID: 4667
	internal sealed class SPUserSolutionDelayLoadInformation
	{
		// Token: 0x0600B8F8 RID: 47352 RVA: 0x004B21F3 File Offset: 0x004B03F3
		internal SPUserSolutionDelayLoadInformation(string name, string solutionHash, Guid? appInstanceId, SPUserSolutionStatus status, bool hasAssemblies, SPUserSolutionFlags solutionFlags)
		{
			this.m_name = name;
			this.m_solutionHash = solutionHash;
			this.m_appInstanceId = appInstanceId;
			this.m_status = status;
			this.m_hasAssemblies = hasAssemblies;
			this.m_solutionFlags = solutionFlags;
		}

		// Token: 0x17003760 RID: 14176
		// (get) Token: 0x0600B8F9 RID: 47353 RVA: 0x004B2228 File Offset: 0x004B0428
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17003761 RID: 14177
		// (get) Token: 0x0600B8FA RID: 47354 RVA: 0x004B2230 File Offset: 0x004B0430
		internal string SolutionHash
		{
			get
			{
				return this.m_solutionHash;
			}
		}

		// Token: 0x17003762 RID: 14178
		// (get) Token: 0x0600B8FB RID: 47355 RVA: 0x004B2238 File Offset: 0x004B0438
		internal Guid? AppInstanceId
		{
			get
			{
				return this.m_appInstanceId;
			}
		}

		// Token: 0x17003763 RID: 14179
		// (get) Token: 0x0600B8FC RID: 47356 RVA: 0x004B2240 File Offset: 0x004B0440
		internal SPUserSolutionStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x17003764 RID: 14180
		// (get) Token: 0x0600B8FD RID: 47357 RVA: 0x004B2248 File Offset: 0x004B0448
		internal bool HasAssemblies
		{
			get
			{
				return this.m_hasAssemblies;
			}
		}

		// Token: 0x17003765 RID: 14181
		// (get) Token: 0x0600B8FE RID: 47358 RVA: 0x004B2250 File Offset: 0x004B0450
		internal SPUserSolutionFlags SolutionFlags
		{
			get
			{
				return this.m_solutionFlags;
			}
		}

		// Token: 0x04006D6B RID: 28011
		private string m_name;

		// Token: 0x04006D6C RID: 28012
		private string m_solutionHash;

		// Token: 0x04006D6D RID: 28013
		private Guid? m_appInstanceId;

		// Token: 0x04006D6E RID: 28014
		private SPUserSolutionStatus m_status;

		// Token: 0x04006D6F RID: 28015
		private bool m_hasAssemblies;

		// Token: 0x04006D70 RID: 28016
		private SPUserSolutionFlags m_solutionFlags;
	}
}
