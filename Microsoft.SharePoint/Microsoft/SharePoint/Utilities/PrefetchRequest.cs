using System;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FBE RID: 8126
	internal sealed class PrefetchRequest
	{
		// Token: 0x060140CB RID: 82123 RVA: 0x007C3E54 File Offset: 0x007C2054
		public void DownloadAspxStream(HttpContext currentHttpContext, HttpRequest request)
		{
			Stream strmFile = null;
			try
			{
				using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(currentHttpContext))
				{
					if (spsharingLinkHandler.IsShareByLinkRequest)
					{
						ULS.SendTraceTag(25048597U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "PrefetchRequest : This is a valid ShareByLink request");
						if (spsharingLinkHandler.ValidateForOpen(false) && spsharingLinkHandler.IsDownloadSupported)
						{
							SPFile spfile = spsharingLinkHandler.FileOrFolderObjectAsUser as SPFile;
							if (spfile != null && spfile.Item != null)
							{
								this.m_web = spsharingLinkHandler.WebAsUser;
								this.m_length = spfile.Length;
								strmFile = this.FetchStreamInternal(spfile);
							}
						}
					}
					else
					{
						ULS.SendTraceTag(25048598U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "PrefetchRequest : This is not a ShareByLink request.");
						string value = SPRequestParameterUtility.GetValue<string>(request, "SourceUrl");
						if (!string.IsNullOrEmpty(value))
						{
							strmFile = this.FetchStream(value, currentHttpContext);
						}
						else
						{
							string value2 = SPRequestParameterUtility.GetValue<string>(request, "UniqueId");
							if (!string.IsNullOrEmpty(value2))
							{
								Guid guid = new Guid(value2);
								strmFile = this.FetchStream(guid, currentHttpContext);
							}
						}
					}
				}
				if (strmFile != null)
				{
					int num = (int)(this.m_length / 8192L) + 1;
					BlockingProducerConsumerStream bbs = new BlockingProducerConsumerStream(num, this.m_length);
					Task.Run(delegate
					{
						try
						{
							strmFile.CopyTo(bbs, 8192);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(25274328U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "DownloadAspxStream: Prefetch failed to copy to stream with exception: {0}", new object[] { ex2.ToString() });
						}
					}).ConfigureAwait(false);
					currentHttpContext.Items.Add("prefetchStream", bbs);
					currentHttpContext.Items.Add("prefetchStreamToDispose", strmFile);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25274329U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "DownloadAspxStream: Prefetch failed: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060140CC RID: 82124 RVA: 0x007C4050 File Offset: 0x007C2250
		private Stream FetchStream(Guid uniqueId, HttpContext context)
		{
			SPWeb spweb = this.GetSPWeb(context);
			if (spweb != null)
			{
				SPFile file = spweb.GetFile(uniqueId);
				return this.FetchStreamInternal(file);
			}
			return null;
		}

		// Token: 0x060140CD RID: 82125 RVA: 0x007C407C File Offset: 0x007C227C
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
		private Stream FetchStream(string sourceUrl, HttpContext context)
		{
			SPWeb spweb = this.GetSPWeb(context);
			if (spweb != null)
			{
				SPFile spfile;
				if (!SPKillSwitch.IsActivated(new Guid("B865B370-BA83-4A8E-B011-C65F638B43F2"), "10/25/2016", "Use SPResourcePath KillSwitch") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
				{
					spfile = spweb.GetFile(SPResourcePath.FromDecodedUrl(sourceUrl));
				}
				else
				{
					spfile = spweb.GetFile(sourceUrl);
				}
				if (SPKillSwitch.IsActivated(new Guid("48D647B2-02C2-49E4-ACFE-2335462F77EE"), "10/25/2016", "Don't canonicalize Download sourceUrl KillSwitch"))
				{
					sourceUrl = Utility.CanonicalizeFullOrRelativeUrl(sourceUrl, false);
				}
				return this.FetchStreamInternal(spfile);
			}
			return null;
		}

		// Token: 0x060140CE RID: 82126 RVA: 0x007C4108 File Offset: 0x007C2308
		private Stream FetchStreamInternal(SPFile file)
		{
			Stream stream;
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl))
			{
				this.m_length = file.Length;
				SPFileOpenBinaryParameters spfileOpenBinaryParameters = new SPFileOpenBinaryParameters
				{
					ThrowOnVirusFound = true
				};
				stream = file.OpenBinaryStream(spfileOpenBinaryParameters);
			}
			return stream;
		}

		// Token: 0x060140CF RID: 82127 RVA: 0x007C4164 File Offset: 0x007C2364
		private SPWeb GetSPWeb(HttpContext context)
		{
			if (this.m_web == null)
			{
				SPContext spcontext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
				if (spcontext != null)
				{
					this.m_web = spcontext.Web;
				}
				if (this.m_web == null)
				{
					this.m_web = SPControl.GetContextWeb(context);
				}
			}
			return this.m_web;
		}

		// Token: 0x0400D216 RID: 53782
		internal const int DefaultSingleBufferSize = 8192;

		// Token: 0x0400D217 RID: 53783
		private long m_length;

		// Token: 0x0400D218 RID: 53784
		private SPWeb m_web;
	}
}
