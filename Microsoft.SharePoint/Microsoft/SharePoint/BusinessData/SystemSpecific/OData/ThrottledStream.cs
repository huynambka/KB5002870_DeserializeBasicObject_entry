using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003782 RID: 14210
	internal class ThrottledStream : Stream
	{
		// Token: 0x06020EC1 RID: 134849 RVA: 0x00B65CCE File Offset: 0x00B63ECE
		public ThrottledStream(Stream stream, int maxResponseSize, ODataOperation operation)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.throttle = maxResponseSize > 0;
			if (this.throttle)
			{
				this.throttleLevel = maxResponseSize;
			}
			this.operation = operation;
		}

		// Token: 0x06020EC2 RID: 134850 RVA: 0x00B65D0C File Offset: 0x00B63F0C
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.stream.Read(buffer, offset, count);
			this.bytesRead += num;
			this.ValidateBytesRead(this.bytesRead);
			return num;
		}

		// Token: 0x06020EC3 RID: 134851 RVA: 0x00B65D44 File Offset: 0x00B63F44
		public override int ReadByte()
		{
			int num = this.stream.ReadByte();
			if (num != -1)
			{
				this.bytesRead++;
			}
			this.ValidateBytesRead(this.bytesRead);
			return num;
		}

		// Token: 0x06020EC4 RID: 134852 RVA: 0x00B65D7C File Offset: 0x00B63F7C
		private void ValidateBytesRead(int nrBytesRead)
		{
			if (this.throttle && nrBytesRead > this.throttleLevel)
			{
				ULS.SendTraceTag(647495U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData service response throttled. Maximum amount of data that can be read through OData Service system utility is '{0}' bytes. Response from OData Service contains data more than '{0}' bytes.", new object[] { this.throttleLevel });
				string text = string.Empty;
				if (this.operation == ODataOperation.Metadata)
				{
					text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[] { this.throttleLevel });
				}
				else if (this.operation == ODataOperation.Service)
				{
					text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingODataResponse"), new object[] { this.throttleLevel });
				}
				throw new ExceededLimitException(text);
			}
		}

		// Token: 0x06020EC5 RID: 134853 RVA: 0x00B65E4C File Offset: 0x00B6404C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06020EC6 RID: 134854 RVA: 0x00B65E60 File Offset: 0x00B64060
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x1700A77E RID: 42878
		// (get) Token: 0x06020EC7 RID: 134855 RVA: 0x00B65E74 File Offset: 0x00B64074
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x1700A77F RID: 42879
		// (get) Token: 0x06020EC8 RID: 134856 RVA: 0x00B65E81 File Offset: 0x00B64081
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x1700A780 RID: 42880
		// (get) Token: 0x06020EC9 RID: 134857 RVA: 0x00B65E8E File Offset: 0x00B6408E
		public override bool CanTimeout
		{
			get
			{
				return this.stream.CanTimeout;
			}
		}

		// Token: 0x1700A781 RID: 42881
		// (get) Token: 0x06020ECA RID: 134858 RVA: 0x00B65E9B File Offset: 0x00B6409B
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x06020ECB RID: 134859 RVA: 0x00B65EA8 File Offset: 0x00B640A8
		public override void Close()
		{
			base.Close();
			this.stream.Close();
		}

		// Token: 0x06020ECC RID: 134860 RVA: 0x00B65EBB File Offset: 0x00B640BB
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this.stream.CreateObjRef(requestedType);
		}

		// Token: 0x06020ECD RID: 134861 RVA: 0x00B65EC9 File Offset: 0x00B640C9
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06020ECE RID: 134862 RVA: 0x00B65ED2 File Offset: 0x00B640D2
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x06020ECF RID: 134863 RVA: 0x00B65EE0 File Offset: 0x00B640E0
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x06020ED0 RID: 134864 RVA: 0x00B65EEE File Offset: 0x00B640EE
		public override bool Equals(object obj)
		{
			return this.stream.Equals(obj);
		}

		// Token: 0x06020ED1 RID: 134865 RVA: 0x00B65EFC File Offset: 0x00B640FC
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06020ED2 RID: 134866 RVA: 0x00B65F09 File Offset: 0x00B64109
		public override int GetHashCode()
		{
			return this.stream.GetHashCode();
		}

		// Token: 0x06020ED3 RID: 134867 RVA: 0x00B65F16 File Offset: 0x00B64116
		public override object InitializeLifetimeService()
		{
			return this.stream.InitializeLifetimeService();
		}

		// Token: 0x1700A782 RID: 42882
		// (get) Token: 0x06020ED4 RID: 134868 RVA: 0x00B65F23 File Offset: 0x00B64123
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x1700A783 RID: 42883
		// (get) Token: 0x06020ED5 RID: 134869 RVA: 0x00B65F30 File Offset: 0x00B64130
		// (set) Token: 0x06020ED6 RID: 134870 RVA: 0x00B65F3D File Offset: 0x00B6413D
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

		// Token: 0x06020ED7 RID: 134871 RVA: 0x00B65F4B File Offset: 0x00B6414B
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06020ED8 RID: 134872 RVA: 0x00B65F5A File Offset: 0x00B6415A
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x06020ED9 RID: 134873 RVA: 0x00B65F68 File Offset: 0x00B64168
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x0401AB74 RID: 109428
		private Stream stream;

		// Token: 0x0401AB75 RID: 109429
		private int bytesRead;

		// Token: 0x0401AB76 RID: 109430
		private int throttleLevel;

		// Token: 0x0401AB77 RID: 109431
		private bool throttle;

		// Token: 0x0401AB78 RID: 109432
		private ODataOperation operation;
	}
}
