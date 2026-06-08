using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class DocumentPreviewSource : IDocumentPreviewSource
{
	private const string ULSPrefix = "DocumentPreviewSource::";

	private const string DocumentPreviewPartitionId = "74508fd7-9820-49b3-9c40-d4047c957104";

	public DocumentPreview GetDocumentPreview(EmailDigestDocument document)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("DocumentPreviewSource::GetDocumentPreview", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				SPSite val2 = new SPSite(document.Path);
				try
				{
					SPWeb val3 = val2.OpenWeb();
					try
					{
						SPFile file = val3.GetFile(document.Path);
						using Stream stream = file.OpenAlternateStream("74508fd7-9820-49b3-9c40-d4047c957104");
						if (stream != null && stream.Length > 0)
						{
							string mimeType = default(string);
							int num = default(int);
							int num2 = default(int);
							PreviewImageSource val4 = default(PreviewImageSource);
							Stream stream2 = SPDocumentPreviewData.ParseDocumentPreviewStream(stream, ref mimeType, ref num, ref num2, ref val4);
							ULS.SendTraceTag(7644062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DocumentPreviewSource::image stream length:{0}", stream2.Length);
							Guid guid = Guid.NewGuid();
							DocumentPreview documentPreview = new DocumentPreview();
							documentPreview.Data = stream2;
							documentPreview.Id = guid;
							documentPreview.MimeType = mimeType;
							documentPreview.Link = "cid:" + guid;
							DocumentPreview documentPreview2 = documentPreview;
							ULS.SendTraceTag(7644063u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DocumentPreviewSource::set document preview data of length:{0}", documentPreview2.Data.Length);
							return documentPreview2;
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644064u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewSource::AlternateStream Exception: {0}", ex.GetType());
		}
		return null;
	}
}
