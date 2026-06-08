using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026D3 RID: 9939
	[Guid("E48E680B-4DAE-44ec-9DEA-6BDDD137E2D0")]
	internal class LinkReplaceTimerJob : SPAllSitesJobDefinition
	{
		// Token: 0x06017F2E RID: 98094 RVA: 0x0090F5EB File Offset: 0x0090D7EB
		public LinkReplaceTimerJob()
		{
		}

		// Token: 0x06017F2F RID: 98095 RVA: 0x0090F5F3 File Offset: 0x0090D7F3
		public LinkReplaceTimerJob(string name, SPWebApplication webApp, Guid replaceId)
			: base(name, webApp)
		{
			this._replaceId = replaceId;
		}

		// Token: 0x170073C7 RID: 29639
		// (get) Token: 0x06017F30 RID: 98096 RVA: 0x0090F604 File Offset: 0x0090D804
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("LinkReplaceTimerJobName", new object[0]);
			}
		}

		// Token: 0x170073C8 RID: 29640
		// (get) Token: 0x06017F31 RID: 98097 RVA: 0x0090F616 File Offset: 0x0090D816
		public override string Description
		{
			get
			{
				return SPResource.GetString("LinkReplaceTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x06017F32 RID: 98098 RVA: 0x0090F628 File Offset: 0x0090D828
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			this._spReplace = (SharePointLinkReplace)SPFarm.Local.GetObject(this._replaceId);
			if (this._spReplace.ShouldSkipContentDatabase(contentDatabase))
			{
				return;
			}
			base.Execute(contentDatabase, jobState);
			string text = jobState["IsSiteCollectionLocked"] as string;
			if (string.Compare(text, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new SPException(SPResource.GetString("LinkReplaceSiteCollectionLocked", new object[0]));
			}
		}

		// Token: 0x06017F33 RID: 98099 RVA: 0x0090F69C File Offset: 0x0090D89C
		public override void ProcessSite(SPSite site, SPJobState jobState)
		{
			if (site == null)
			{
				return;
			}
			bool flag = true;
			try
			{
				if (site.ReadOnly)
				{
					jobState["IsSiteCollectionLocked"] = bool.TrueString;
					ULS.SendTraceTag(1685206836U, LinkReplaceTimerJob.UlsCategory, ULSTraceLevel.Medium, "Skipping Site Collection {0} since it is currently locked.", new object[] { site.Url });
				}
				flag = site.ReadOnly || this._spReplace.ShouldSkipSite(site);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1668428664U, LinkReplaceTimerJob.UlsCategory, ULSTraceLevel.Verbose, "Skipping site collection {0} due to insufficient permissions.", new object[] { site.Url });
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1681207925U, LinkReplaceTimerJob.UlsCategory, ULSTraceLevel.Verbose, "Skipping site collection {0} due to exception: {1}", new object[] { site.Url, ex.Message });
			}
			if (!flag)
			{
				this._spReplace.DoReplaceInternal(site);
			}
		}

		// Token: 0x06017F34 RID: 98100 RVA: 0x0090F798 File Offset: 0x0090D998
		public override void Delete()
		{
			if (this._spReplace != null)
			{
				this._spReplace.Delete();
			}
			base.Delete();
		}

		// Token: 0x0400F38A RID: 62346
		private const string IsSiteCollectionLocked = "IsSiteCollectionLocked";

		// Token: 0x0400F38B RID: 62347
		[Persisted]
		private Guid _replaceId;

		// Token: 0x0400F38C RID: 62348
		private SharePointLinkReplace _spReplace;

		// Token: 0x0400F38D RID: 62349
		private static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;
	}
}
