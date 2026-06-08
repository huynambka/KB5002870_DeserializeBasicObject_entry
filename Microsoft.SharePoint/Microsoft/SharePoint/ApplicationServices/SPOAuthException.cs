using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200100C RID: 4108
	[Serializable]
	internal class SPOAuthException : SPException
	{
		// Token: 0x0600A69F RID: 42655 RVA: 0x0043A188 File Offset: 0x00438388
		public SPOAuthException()
		{
		}

		// Token: 0x0600A6A0 RID: 42656 RVA: 0x0043A190 File Offset: 0x00438390
		public SPOAuthException(string errorMessage)
			: base(errorMessage)
		{
		}

		// Token: 0x0600A6A1 RID: 42657 RVA: 0x0043A199 File Offset: 0x00438399
		public SPOAuthException(string errorMessage, Exception innerException)
			: base(errorMessage, innerException)
		{
		}

		// Token: 0x0600A6A2 RID: 42658 RVA: 0x0043A1A3 File Offset: 0x004383A3
		public SPOAuthException(string category, SPOAuthErrorCode errorCode, string description, int httpStatusCode)
			: this(category, errorCode, description, httpStatusCode, null)
		{
		}

		// Token: 0x0600A6A3 RID: 42659 RVA: 0x0043A1B1 File Offset: 0x004383B1
		public SPOAuthException(SPOAuthErrorCode errorCode, string description, int httpStatusCode)
			: this(errorCode, description, httpStatusCode, null)
		{
		}

		// Token: 0x0600A6A4 RID: 42660 RVA: 0x0043A1BD File Offset: 0x004383BD
		public SPOAuthException(SPOAuthErrorCode errorCode, string description, int httpStatusCode, Exception innerException)
			: this(string.Empty, errorCode, description, httpStatusCode, innerException)
		{
		}

		// Token: 0x0600A6A5 RID: 42661 RVA: 0x0043A1CF File Offset: 0x004383CF
		public SPOAuthException(string category, SPOAuthErrorCode errorCode, string description, int httpStatusCode, Exception innerException)
			: base(description, innerException)
		{
			this.Category = category;
			base.ErrorCode = (int)errorCode;
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x0600A6A6 RID: 42662 RVA: 0x0043A1F0 File Offset: 0x004383F0
		protected SPOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x170032A0 RID: 12960
		// (get) Token: 0x0600A6A7 RID: 42663 RVA: 0x0043A1FA File Offset: 0x004383FA
		// (set) Token: 0x0600A6A8 RID: 42664 RVA: 0x0043A202 File Offset: 0x00438402
		public string Category { get; set; }

		// Token: 0x170032A1 RID: 12961
		// (get) Token: 0x0600A6A9 RID: 42665 RVA: 0x0043A20B File Offset: 0x0043840B
		// (set) Token: 0x0600A6AA RID: 42666 RVA: 0x0043A213 File Offset: 0x00438413
		public int HttpStatusCode { get; set; }

		// Token: 0x170032A2 RID: 12962
		// (get) Token: 0x0600A6AB RID: 42667 RVA: 0x0043A21C File Offset: 0x0043841C
		public string Description
		{
			get
			{
				return this.Message;
			}
		}

		// Token: 0x0600A6AC RID: 42668 RVA: 0x0043A224 File Offset: 0x00438424
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			si.AddValue("Category", this.Category);
			si.AddValue("HttpStatusCode", this.HttpStatusCode);
			si.AddValue("Description", this.Description);
		}

		// Token: 0x0600A6AD RID: 42669 RVA: 0x0043A27C File Offset: 0x0043847C
		public virtual SPOAuthExceptionSerializationData GetSerializationData()
		{
			SPOAuthExceptionSerializationData spoauthExceptionSerializationData = new SPOAuthExceptionSerializationData();
			Exception ex = this;
			if (base.InnerException != null)
			{
				ex = base.InnerException;
			}
			SPOAuthErrorResponseBody spoauthErrorResponseBody = new SPOAuthErrorResponseBody(ex);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPOAuthErrorResponseBody));
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					dataContractJsonSerializer.WriteObject(memoryStream, spoauthErrorResponseBody);
					spoauthExceptionSerializationData.ErrorResponseBody = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2360605U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while serializing ExceptionData.  Exception: {0}", new object[] { ex2.ToString() });
				throw;
			}
			SPOAuthErrorDiagnosticHeader spoauthErrorDiagnosticHeader = new SPOAuthErrorDiagnosticHeader(this);
			spoauthExceptionSerializationData.DiagnosticHeader = spoauthErrorDiagnosticHeader.Serialize();
			return spoauthExceptionSerializationData;
		}

		// Token: 0x04006014 RID: 24596
		private const string CategoryPrpertyName = "Category";

		// Token: 0x04006015 RID: 24597
		private const string HttpStatusCodePropertyName = "HttpStatusCode";

		// Token: 0x04006016 RID: 24598
		private const string DescriptionPropertyName = "Description";
	}
}
