using System;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200113D RID: 4413
	internal class SPSupplementalInstrumentation
	{
		// Token: 0x0600B0EF RID: 45295 RVA: 0x00473664 File Offset: 0x00471864
		public SPSupplementalInstrumentation(ConciseFileStateInfo targetFile, UserAgent userAgent, SPFileLevel? levelOverride)
		{
			if (targetFile == null)
			{
				throw new ArgumentNullException();
			}
			this.TargetFile = targetFile;
			this.UserAgent = (userAgent ?? PushUserAgent.PushedUserAgent) ?? UserAgent.NotSpecified;
			this.LevelOverride = levelOverride;
			this.TargetFileLengthBeforeExecute = this.CurrentTargetFileLength;
			SPInstrumentationScopeShared.LogTargetFile(targetFile);
		}

		// Token: 0x0600B0F0 RID: 45296 RVA: 0x004736B9 File Offset: 0x004718B9
		public SPSupplementalInstrumentation(SPFile targetFile, UserAgent userAgent, SPFileLevel? levelOverride)
			: this(new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content), userAgent, levelOverride)
		{
		}

		// Token: 0x17003536 RID: 13622
		// (get) Token: 0x0600B0F1 RID: 45297 RVA: 0x004736D3 File Offset: 0x004718D3
		// (set) Token: 0x0600B0F2 RID: 45298 RVA: 0x004736DB File Offset: 0x004718DB
		public ConciseFileStateInfo TargetFile { get; private set; }

		// Token: 0x17003537 RID: 13623
		// (get) Token: 0x0600B0F3 RID: 45299 RVA: 0x004736E4 File Offset: 0x004718E4
		public long CurrentTargetFileLength
		{
			get
			{
				long num;
				try
				{
					num = ((this.TargetFile != null && this.TargetFile.Exists) ? this.TargetFile.ContentLength : 0L);
				}
				catch (Exception ex)
				{
					Log.WriteTag(17364383U, ComponentId.SharePoint, Log.Level.Error, "Exception in CurrentLength: {0}", new object[] { ex.ToString() });
					num = 0L;
				}
				return num;
			}
		}

		// Token: 0x17003538 RID: 13624
		// (get) Token: 0x0600B0F4 RID: 45300 RVA: 0x00473758 File Offset: 0x00471958
		// (set) Token: 0x0600B0F5 RID: 45301 RVA: 0x00473760 File Offset: 0x00471960
		public long TargetFileLengthBeforeExecute { get; private set; }

		// Token: 0x17003539 RID: 13625
		// (get) Token: 0x0600B0F6 RID: 45302 RVA: 0x00473769 File Offset: 0x00471969
		// (set) Token: 0x0600B0F7 RID: 45303 RVA: 0x00473771 File Offset: 0x00471971
		public UserAgent UserAgent { get; private set; }

		// Token: 0x1700353A RID: 13626
		// (get) Token: 0x0600B0F8 RID: 45304 RVA: 0x0047377A File Offset: 0x0047197A
		// (set) Token: 0x0600B0F9 RID: 45305 RVA: 0x00473782 File Offset: 0x00471982
		public SPFileLevel? LevelOverride { get; private set; }

		// Token: 0x0600B0FA RID: 45306 RVA: 0x0047378C File Offset: 0x0047198C
		public static UserAgent GetCurrentUserAgent()
		{
			if (PushUserAgent.PushedUserAgent != null)
			{
				return PushUserAgent.PushedUserAgent;
			}
			string text = null;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null && SPServiceContext.Current != null)
			{
				text = spappRequestContext.GetAppPrincipalInfo(SPServiceContext.Current).Title;
			}
			string text2 = null;
			if (HttpContext.Current != null)
			{
				text2 = HttpContext.Current.Request.UserAgent;
			}
			return UserAgent.CreateFromHttpUserAgent(text2, text);
		}
	}
}
