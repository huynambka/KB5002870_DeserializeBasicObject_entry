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

namespace Microsoft.SharePoint.Utilities;

internal sealed class PrefetchRequest
{
	internal const int DefaultSingleBufferSize = 8192;

	private long m_length;

	private SPWeb m_web;

	public void DownloadAspxStream(HttpContext currentHttpContext, HttpRequest request)
	{
		Stream strmFile = null;
		try
		{
			using (SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(currentHttpContext))
			{
				if (sPSharingLinkHandler.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(25048597u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "PrefetchRequest : This is a valid ShareByLink request");
					if (sPSharingLinkHandler.ValidateForOpen() && sPSharingLinkHandler.IsDownloadSupported && sPSharingLinkHandler.FileOrFolderObjectAsUser is SPFile { Item: not null } sPFile)
					{
						m_web = sPSharingLinkHandler.WebAsUser;
						m_length = sPFile.Length;
						strmFile = FetchStreamInternal(sPFile);
					}
				}
				else
				{
					ULS.SendTraceTag(25048598u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "PrefetchRequest : This is not a ShareByLink request.");
					string value = SPRequestParameterUtility.GetValue<string>(request, "SourceUrl");
					if (!string.IsNullOrEmpty(value))
					{
						strmFile = FetchStream(value, currentHttpContext);
					}
					else
					{
						string value2 = SPRequestParameterUtility.GetValue<string>(request, "UniqueId");
						if (!string.IsNullOrEmpty(value2))
						{
							Guid uniqueId = new Guid(value2);
							strmFile = FetchStream(uniqueId, currentHttpContext);
						}
					}
				}
			}
			if (strmFile == null)
			{
				return;
			}
			int capacity = (int)(m_length / 8192) + 1;
			BlockingProducerConsumerStream bbs = new BlockingProducerConsumerStream(capacity, m_length);
			Task.Run(delegate
			{
				try
				{
					strmFile.CopyTo(bbs, 8192);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25274328u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "DownloadAspxStream: Prefetch failed to copy to stream with exception: {0}", ex2.ToString());
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
			currentHttpContext.Items.Add("prefetchStream", bbs);
			currentHttpContext.Items.Add("prefetchStreamToDispose", strmFile);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25274329u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "DownloadAspxStream: Prefetch failed: {0}", ex.ToString());
		}
	}

	private Stream FetchStream(Guid uniqueId, HttpContext context)
	{
		SPWeb sPWeb = GetSPWeb(context);
		if (sPWeb != null)
		{
			SPFile file = sPWeb.GetFile(uniqueId);
			return FetchStreamInternal(file);
		}
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	private Stream FetchStream(string sourceUrl, HttpContext context)
	{
		SPWeb sPWeb = GetSPWeb(context);
		if (sPWeb != null)
		{
			SPFile file = ((SPKillSwitch.IsActivated(new Guid("B865B370-BA83-4A8E-B011-C65F638B43F2"), "10/25/2016", "Use SPResourcePath KillSwitch") || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash)) ? sPWeb.GetFile(sourceUrl) : sPWeb.GetFile(SPResourcePath.FromDecodedUrl(sourceUrl)));
			if (SPKillSwitch.IsActivated(new Guid("48D647B2-02C2-49E4-ACFE-2335462F77EE"), "10/25/2016", "Don't canonicalize Download sourceUrl KillSwitch"))
			{
				sourceUrl = Utility.CanonicalizeFullOrRelativeUrl(sourceUrl, includeQueryString: false);
			}
			return FetchStreamInternal(file);
		}
		return null;
	}

	private Stream FetchStreamInternal(SPFile file)
	{
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl))
		{
			m_length = file.Length;
			SPFileOpenBinaryParameters sPFileOpenBinaryParameters = new SPFileOpenBinaryParameters();
			sPFileOpenBinaryParameters.ThrowOnVirusFound = true;
			SPFileOpenBinaryParameters param = sPFileOpenBinaryParameters;
			return file.OpenBinaryStream(param);
		}
	}

	private SPWeb GetSPWeb(HttpContext context)
	{
		if (m_web == null)
		{
			SPContext sPContext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
			if (sPContext != null)
			{
				m_web = sPContext.Web;
			}
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(context);
			}
		}
		return m_web;
	}
}
