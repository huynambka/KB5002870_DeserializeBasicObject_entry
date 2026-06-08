using System;
using System.IO;
using System.Net;
using System.Runtime.Remoting;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037BE RID: 14270
	internal class ThrottledWebResponse : WebResponse
	{
		// Token: 0x06021084 RID: 135300 RVA: 0x00B78880 File Offset: 0x00B76A80
		public ThrottledWebResponse(WebResponse response, ILobSystemInstance lobSystemInstance)
		{
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			ILoadController loadController = LoadController.GetLoadController(lobSystemInstance);
			this.response = response;
			this.stream = new ThottledStream(response.GetResponseStream(), loadController);
		}

		// Token: 0x06021085 RID: 135301 RVA: 0x00B788CF File Offset: 0x00B76ACF
		public override void Close()
		{
			this.response.Close();
		}

		// Token: 0x1700A7AB RID: 42923
		// (get) Token: 0x06021086 RID: 135302 RVA: 0x00B788DC File Offset: 0x00B76ADC
		// (set) Token: 0x06021087 RID: 135303 RVA: 0x00B788E9 File Offset: 0x00B76AE9
		public override long ContentLength
		{
			get
			{
				return this.response.ContentLength;
			}
			set
			{
				this.response.ContentLength = value;
			}
		}

		// Token: 0x1700A7AC RID: 42924
		// (get) Token: 0x06021088 RID: 135304 RVA: 0x00B788F7 File Offset: 0x00B76AF7
		// (set) Token: 0x06021089 RID: 135305 RVA: 0x00B78904 File Offset: 0x00B76B04
		public override string ContentType
		{
			get
			{
				return this.response.ContentType;
			}
			set
			{
				this.response.ContentType = value;
			}
		}

		// Token: 0x0602108A RID: 135306 RVA: 0x00B78912 File Offset: 0x00B76B12
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this.response.CreateObjRef(requestedType);
		}

		// Token: 0x0602108B RID: 135307 RVA: 0x00B78920 File Offset: 0x00B76B20
		public override bool Equals(object obj)
		{
			return this.response.Equals(obj);
		}

		// Token: 0x0602108C RID: 135308 RVA: 0x00B7892E File Offset: 0x00B76B2E
		public override int GetHashCode()
		{
			return this.response.GetHashCode();
		}

		// Token: 0x0602108D RID: 135309 RVA: 0x00B7893B File Offset: 0x00B76B3B
		public override Stream GetResponseStream()
		{
			return this.stream;
		}

		// Token: 0x1700A7AD RID: 42925
		// (get) Token: 0x0602108E RID: 135310 RVA: 0x00B78943 File Offset: 0x00B76B43
		public override WebHeaderCollection Headers
		{
			get
			{
				return this.response.Headers;
			}
		}

		// Token: 0x0602108F RID: 135311 RVA: 0x00B78950 File Offset: 0x00B76B50
		public override object InitializeLifetimeService()
		{
			return this.response.InitializeLifetimeService();
		}

		// Token: 0x1700A7AE RID: 42926
		// (get) Token: 0x06021090 RID: 135312 RVA: 0x00B7895D File Offset: 0x00B76B5D
		public override bool IsFromCache
		{
			get
			{
				return this.response.IsFromCache;
			}
		}

		// Token: 0x1700A7AF RID: 42927
		// (get) Token: 0x06021091 RID: 135313 RVA: 0x00B7896A File Offset: 0x00B76B6A
		public override bool IsMutuallyAuthenticated
		{
			get
			{
				return this.response.IsMutuallyAuthenticated;
			}
		}

		// Token: 0x1700A7B0 RID: 42928
		// (get) Token: 0x06021092 RID: 135314 RVA: 0x00B78977 File Offset: 0x00B76B77
		public override Uri ResponseUri
		{
			get
			{
				return this.response.ResponseUri;
			}
		}

		// Token: 0x06021093 RID: 135315 RVA: 0x00B78984 File Offset: 0x00B76B84
		public override string ToString()
		{
			return this.response.ToString();
		}

		// Token: 0x0401AC76 RID: 109686
		private WebResponse response;

		// Token: 0x0401AC77 RID: 109687
		private ThottledStream stream;
	}
}
