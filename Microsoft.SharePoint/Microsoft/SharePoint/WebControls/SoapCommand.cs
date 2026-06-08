using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200238C RID: 9100
	[ParseChildren(false)]
	internal class SoapCommand
	{
		// Token: 0x06016491 RID: 91281 RVA: 0x00888818 File Offset: 0x00886A18
		public SoapCommand()
		{
			this._url = (this._port = (this._serviceName = (this._action = (this._envelope = string.Empty))));
		}

		// Token: 0x17006A6D RID: 27245
		// (get) Token: 0x06016492 RID: 91282 RVA: 0x0088885A File Offset: 0x00886A5A
		// (set) Token: 0x06016493 RID: 91283 RVA: 0x00888862 File Offset: 0x00886A62
		public string Url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x17006A6E RID: 27246
		// (get) Token: 0x06016494 RID: 91284 RVA: 0x0088886B File Offset: 0x00886A6B
		// (set) Token: 0x06016495 RID: 91285 RVA: 0x00888873 File Offset: 0x00886A73
		public string Port
		{
			get
			{
				return this._port;
			}
			set
			{
				this._port = value;
			}
		}

		// Token: 0x17006A6F RID: 27247
		// (get) Token: 0x06016496 RID: 91286 RVA: 0x0088887C File Offset: 0x00886A7C
		// (set) Token: 0x06016497 RID: 91287 RVA: 0x00888884 File Offset: 0x00886A84
		public string ServiceName
		{
			get
			{
				return this._serviceName;
			}
			set
			{
				this._serviceName = value;
			}
		}

		// Token: 0x17006A70 RID: 27248
		// (get) Token: 0x06016498 RID: 91288 RVA: 0x0088888D File Offset: 0x00886A8D
		// (set) Token: 0x06016499 RID: 91289 RVA: 0x00888895 File Offset: 0x00886A95
		public string Action
		{
			get
			{
				return this._action;
			}
			set
			{
				this._action = value;
			}
		}

		// Token: 0x17006A71 RID: 27249
		// (get) Token: 0x0601649A RID: 91290 RVA: 0x0088889E File Offset: 0x00886A9E
		// (set) Token: 0x0601649B RID: 91291 RVA: 0x008888A6 File Offset: 0x00886AA6
		public string Envelope
		{
			get
			{
				return this._envelope;
			}
			set
			{
				this._envelope = value;
			}
		}

		// Token: 0x17006A72 RID: 27250
		// (get) Token: 0x0601649C RID: 91292 RVA: 0x008888AF File Offset: 0x00886AAF
		// (set) Token: 0x0601649D RID: 91293 RVA: 0x008888B7 File Offset: 0x00886AB7
		public ParameterCollection Parameters
		{
			get
			{
				return this._parameters;
			}
			set
			{
				this._parameters = value;
			}
		}

		// Token: 0x0400E3E4 RID: 58340
		private string _url;

		// Token: 0x0400E3E5 RID: 58341
		private string _port;

		// Token: 0x0400E3E6 RID: 58342
		private string _serviceName;

		// Token: 0x0400E3E7 RID: 58343
		private string _action;

		// Token: 0x0400E3E8 RID: 58344
		private string _envelope;

		// Token: 0x0400E3E9 RID: 58345
		private ParameterCollection _parameters;
	}
}
