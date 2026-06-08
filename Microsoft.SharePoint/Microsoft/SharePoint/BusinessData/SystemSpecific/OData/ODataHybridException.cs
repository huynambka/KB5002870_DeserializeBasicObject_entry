using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003788 RID: 14216
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class ODataHybridException : Exception
	{
		// Token: 0x06020F10 RID: 134928 RVA: 0x00B682B4 File Offset: 0x00B664B4
		public ODataHybridException()
		{
		}

		// Token: 0x06020F11 RID: 134929 RVA: 0x00B682C7 File Offset: 0x00B664C7
		public ODataHybridException(string message)
			: base(message)
		{
		}

		// Token: 0x06020F12 RID: 134930 RVA: 0x00B682DB File Offset: 0x00B664DB
		public ODataHybridException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06020F13 RID: 134931 RVA: 0x00B682F0 File Offset: 0x00B664F0
		public ODataHybridException(Exception innerException)
			: base(string.Empty, innerException)
		{
		}

		// Token: 0x06020F14 RID: 134932 RVA: 0x00B6830C File Offset: 0x00B6650C
		protected ODataHybridException(SerializationInfo si, StreamingContext ctxt)
			: base(si, ctxt)
		{
			int @int = si.GetInt32("statuscode");
			this.statusCode = (HttpStatusCode)@int;
		}

		// Token: 0x06020F15 RID: 134933 RVA: 0x00B6833F File Offset: 0x00B6653F
		internal ODataHybridException(string message, HttpStatusCode statusCode)
			: base(message)
		{
			this.statusCode = statusCode;
		}

		// Token: 0x1700A786 RID: 42886
		// (get) Token: 0x06020F16 RID: 134934 RVA: 0x00B6835A File Offset: 0x00B6655A
		public HttpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
		}

		// Token: 0x06020F17 RID: 134935 RVA: 0x00B68364 File Offset: 0x00B66564
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			int num = (int)this.statusCode;
			info.AddValue("statuscode", num);
		}

		// Token: 0x0401AB8E RID: 109454
		private HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
	}
}
