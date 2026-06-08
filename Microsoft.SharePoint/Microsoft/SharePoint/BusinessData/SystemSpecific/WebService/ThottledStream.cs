using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037BF RID: 14271
	internal class ThottledStream : Stream
	{
		// Token: 0x06021094 RID: 135316 RVA: 0x00B78994 File Offset: 0x00B76B94
		public ThottledStream(Stream stream, ILoadController loadController)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.throttle = loadController.IsThrottleRuleEnabled(ThrottleScope.WebService, ThrottleType.Size);
			if (this.throttle)
			{
				this.throttleLevel = loadController.GetThrottleRuleDefault(ThrottleScope.WebService, ThrottleType.Size);
			}
		}

		// Token: 0x06021095 RID: 135317 RVA: 0x00B789E0 File Offset: 0x00B76BE0
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.stream.Read(buffer, offset, count);
			this.bytesRead += num;
			if (this.throttle && this.bytesRead > this.throttleLevel)
			{
				ULS.SendTraceTag(1651079223U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web service response throttled. Maximum amount of data that can be read through Webservice system utility is '{0}' bytes. Response from webservice contains data more than '{0}' bytes.", new object[] { this.throttleLevel });
				string text = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponse"));
				throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, text, new object[] { this.throttleLevel }));
			}
			return num;
		}

		// Token: 0x06021096 RID: 135318 RVA: 0x00B78AAC File Offset: 0x00B76CAC
		public override int ReadByte()
		{
			int num = this.stream.ReadByte();
			if (num != -1)
			{
				this.bytesRead++;
			}
			if (this.throttle && this.bytesRead > this.throttleLevel)
			{
				ULS.SendTraceTag(1651079224U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web service response throttled. Maximum amount of data that can be read through Webservice system utility is '{0}' bytes. Response from webservice contains data more than '{0}' bytes.", new object[] { this.throttleLevel });
				string text = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponse"));
				throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, text, new object[] { this.throttleLevel }));
			}
			return num;
		}

		// Token: 0x06021097 RID: 135319 RVA: 0x00B78B76 File Offset: 0x00B76D76
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06021098 RID: 135320 RVA: 0x00B78B8A File Offset: 0x00B76D8A
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x1700A7B1 RID: 42929
		// (get) Token: 0x06021099 RID: 135321 RVA: 0x00B78B9E File Offset: 0x00B76D9E
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x1700A7B2 RID: 42930
		// (get) Token: 0x0602109A RID: 135322 RVA: 0x00B78BAB File Offset: 0x00B76DAB
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x1700A7B3 RID: 42931
		// (get) Token: 0x0602109B RID: 135323 RVA: 0x00B78BB8 File Offset: 0x00B76DB8
		public override bool CanTimeout
		{
			get
			{
				return this.stream.CanTimeout;
			}
		}

		// Token: 0x1700A7B4 RID: 42932
		// (get) Token: 0x0602109C RID: 135324 RVA: 0x00B78BC5 File Offset: 0x00B76DC5
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x0602109D RID: 135325 RVA: 0x00B78BD2 File Offset: 0x00B76DD2
		public override void Close()
		{
			base.Close();
			this.stream.Close();
		}

		// Token: 0x0602109E RID: 135326 RVA: 0x00B78BE5 File Offset: 0x00B76DE5
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this.stream.CreateObjRef(requestedType);
		}

		// Token: 0x0602109F RID: 135327 RVA: 0x00B78BF3 File Offset: 0x00B76DF3
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060210A0 RID: 135328 RVA: 0x00B78BFC File Offset: 0x00B76DFC
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x060210A1 RID: 135329 RVA: 0x00B78C0A File Offset: 0x00B76E0A
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x060210A2 RID: 135330 RVA: 0x00B78C18 File Offset: 0x00B76E18
		public override bool Equals(object obj)
		{
			return this.stream.Equals(obj);
		}

		// Token: 0x060210A3 RID: 135331 RVA: 0x00B78C26 File Offset: 0x00B76E26
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060210A4 RID: 135332 RVA: 0x00B78C33 File Offset: 0x00B76E33
		public override int GetHashCode()
		{
			return this.stream.GetHashCode();
		}

		// Token: 0x060210A5 RID: 135333 RVA: 0x00B78C40 File Offset: 0x00B76E40
		public override object InitializeLifetimeService()
		{
			return this.stream.InitializeLifetimeService();
		}

		// Token: 0x1700A7B5 RID: 42933
		// (get) Token: 0x060210A6 RID: 135334 RVA: 0x00B78C4D File Offset: 0x00B76E4D
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x1700A7B6 RID: 42934
		// (get) Token: 0x060210A7 RID: 135335 RVA: 0x00B78C5A File Offset: 0x00B76E5A
		// (set) Token: 0x060210A8 RID: 135336 RVA: 0x00B78C67 File Offset: 0x00B76E67
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x060210A9 RID: 135337 RVA: 0x00B78C75 File Offset: 0x00B76E75
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060210AA RID: 135338 RVA: 0x00B78C84 File Offset: 0x00B76E84
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x060210AB RID: 135339 RVA: 0x00B78C92 File Offset: 0x00B76E92
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x0401AC78 RID: 109688
		private Stream stream;

		// Token: 0x0401AC79 RID: 109689
		private int bytesRead;

		// Token: 0x0401AC7A RID: 109690
		private int throttleLevel;

		// Token: 0x0401AC7B RID: 109691
		private bool throttle;
	}
}
