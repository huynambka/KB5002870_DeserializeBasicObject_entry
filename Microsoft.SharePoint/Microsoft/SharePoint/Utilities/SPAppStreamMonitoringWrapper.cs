using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020006CC RID: 1740
	internal class SPAppStreamMonitoringWrapper : Stream, IDisposable
	{
		// Token: 0x06004421 RID: 17441 RVA: 0x0021AEF7 File Offset: 0x002190F7
		public SPAppStreamMonitoringWrapper(Stream wrappedStream, long maxAllowedBytesRead)
		{
			if (wrappedStream == null)
			{
				throw new ArgumentNullException("wrappedStream");
			}
			this.wrappedStream = wrappedStream;
			this.maxAllowedBytesRead = maxAllowedBytesRead;
			this.totalBytesRead = 0L;
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x0021AF23 File Offset: 0x00219123
		public SPAppStreamMonitoringWrapper(Stream wrappedStream, long maxAllowedBytesRead, long expectedSize, SPApp reportApp, SqlSession reportSession)
			: this(wrappedStream, maxAllowedBytesRead)
		{
			this.reportSession = reportSession;
			this.reportApp = reportApp;
			this.expectedSize = expectedSize;
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06004423 RID: 17443 RVA: 0x0021AF44 File Offset: 0x00219144
		public override bool CanRead
		{
			get
			{
				return this.wrappedStream.CanRead;
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x0021AF51 File Offset: 0x00219151
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06004425 RID: 17445 RVA: 0x0021AF54 File Offset: 0x00219154
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x0021AF57 File Offset: 0x00219157
		public override void Flush()
		{
			this.wrappedStream.Flush();
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06004427 RID: 17447 RVA: 0x0021AF64 File Offset: 0x00219164
		public override long Length
		{
			get
			{
				return this.wrappedStream.Length;
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x0021AF71 File Offset: 0x00219171
		// (set) Token: 0x06004429 RID: 17449 RVA: 0x0021AF7E File Offset: 0x0021917E
		public override long Position
		{
			get
			{
				return this.wrappedStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x0021AF88 File Offset: 0x00219188
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.wrappedStream.Read(buffer, offset, count);
			this.totalBytesRead += (long)num;
			if (this.totalBytesRead > this.maxAllowedBytesRead)
			{
				ULS.SendTraceTag(787348U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App Stream exceeded length limit of {0} bytes", new object[] { this.maxAllowedBytesRead });
				throw new AppPackageSizeExceededException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_MaxStreamLengthExceeded", new object[] { this.maxAllowedBytesRead }));
			}
			if (this.reportSession != null && this.totalBytesRead >= this.nextReportingThreshold)
			{
				double num2 = (double)this.totalBytesRead / (double)this.expectedSize;
				SprocWrappers.UpdateDownloadProgress(this.reportSession, this.reportApp.GetFingerprint(), num2, this.reportApp.SiteId);
				this.nextReportingThreshold = (long)Math.Floor((num2 + 0.1) * (double)this.expectedSize);
			}
			return num;
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0021B080 File Offset: 0x00219280
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x0021B087 File Offset: 0x00219287
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x0021B08E File Offset: 0x0021928E
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x0021B095 File Offset: 0x00219295
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.wrappedStream.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04002B58 RID: 11096
		private Stream wrappedStream;

		// Token: 0x04002B59 RID: 11097
		private long totalBytesRead;

		// Token: 0x04002B5A RID: 11098
		private long maxAllowedBytesRead;

		// Token: 0x04002B5B RID: 11099
		private long expectedSize;

		// Token: 0x04002B5C RID: 11100
		private SPApp reportApp;

		// Token: 0x04002B5D RID: 11101
		private long nextReportingThreshold;

		// Token: 0x04002B5E RID: 11102
		private SqlSession reportSession;
	}
}
