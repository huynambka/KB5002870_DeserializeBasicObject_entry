using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008DE RID: 2270
	[Guid("AE9FF81E-2E5A-48AF-99CF-A4BE302FA881")]
	internal sealed class SPFileServiceKnownAppId : SPPersistedObject
	{
		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x06005DCB RID: 24011 RVA: 0x002CC991 File Offset: 0x002CAB91
		// (set) Token: 0x06005DCC RID: 24012 RVA: 0x002CC999 File Offset: 0x002CAB99
		public string AppId
		{
			get
			{
				return this.appId;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					throw new ArgumentException(null, value);
				}
				this.appId = value;
			}
		}

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x06005DCD RID: 24013 RVA: 0x002CC9B2 File Offset: 0x002CABB2
		// (set) Token: 0x06005DCE RID: 24014 RVA: 0x002CC9BA File Offset: 0x002CABBA
		public string AppScope
		{
			get
			{
				return this.appScope;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					throw new ArgumentException(null, value);
				}
				this.appScope = value;
			}
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x002CC9D4 File Offset: 0x002CABD4
		public SPFileServiceKnownAppId()
			: this(default(Guid).ToString())
		{
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x002CC9FE File Offset: 0x002CABFE
		public SPFileServiceKnownAppId(string appId)
			: this(appId, "wopi")
		{
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x002CCA0C File Offset: 0x002CAC0C
		public SPFileServiceKnownAppId(string appId, string appScope)
			: base(string.IsNullOrWhiteSpace(appScope) ? appId : string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[] { appId, appScope }), SPWebService.ContentService)
		{
			this.appId = appId;
			if (string.IsNullOrWhiteSpace(appScope))
			{
				throw new ArgumentNullException("appScope");
			}
			this.appScope = appScope;
		}

		// Token: 0x040038A2 RID: 14498
		internal const string AppScope_WOPI = "wopi";

		// Token: 0x040038A3 RID: 14499
		internal const string AppScope_FileAlternateStream = "fileStreams";

		// Token: 0x040038A4 RID: 14500
		[Persisted]
		private string appId;

		// Token: 0x040038A5 RID: 14501
		[Persisted]
		private string appScope;
	}
}
