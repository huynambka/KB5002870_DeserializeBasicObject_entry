using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Utilities;

internal class SPAppStreamMonitoringWrapper : Stream, IDisposable
{
	private Stream wrappedStream;

	private long totalBytesRead;

	private long maxAllowedBytesRead;

	private long expectedSize;

	private SPApp reportApp;

	private long nextReportingThreshold;

	private SqlSession reportSession;

	public override bool CanRead => wrappedStream.CanRead;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => wrappedStream.Length;

	public override long Position
	{
		get
		{
			return wrappedStream.Position;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public SPAppStreamMonitoringWrapper(Stream wrappedStream, long maxAllowedBytesRead)
	{
		if (wrappedStream == null)
		{
			throw new ArgumentNullException("wrappedStream");
		}
		this.wrappedStream = wrappedStream;
		this.maxAllowedBytesRead = maxAllowedBytesRead;
		totalBytesRead = 0L;
	}

	public SPAppStreamMonitoringWrapper(Stream wrappedStream, long maxAllowedBytesRead, long expectedSize, SPApp reportApp, SqlSession reportSession)
		: this(wrappedStream, maxAllowedBytesRead)
	{
		this.reportSession = reportSession;
		this.reportApp = reportApp;
		this.expectedSize = expectedSize;
	}

	public override void Flush()
	{
		wrappedStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = wrappedStream.Read(buffer, offset, count);
		totalBytesRead += num;
		if (totalBytesRead > maxAllowedBytesRead)
		{
			ULS.SendTraceTag(787348u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Stream exceeded length limit of {0} bytes", maxAllowedBytesRead);
			throw new AppPackageSizeExceededException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_MaxStreamLengthExceeded", maxAllowedBytesRead));
		}
		if (reportSession != null && totalBytesRead >= nextReportingThreshold)
		{
			double num2 = (double)totalBytesRead / (double)expectedSize;
			SprocWrappers.UpdateDownloadProgress(reportSession, reportApp.GetFingerprint(), num2, reportApp.SiteId);
			nextReportingThreshold = (long)Math.Floor((num2 + 0.1) * (double)expectedSize);
		}
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			wrappedStream.Dispose();
		}
		base.Dispose(disposing);
	}
}
