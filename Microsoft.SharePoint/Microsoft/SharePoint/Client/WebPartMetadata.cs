using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x02002FFE RID: 12286
	[ClientCallableMetadataType(Name = "WebPart", ServerTypeId = "{612a6bd9-6c99-43c9-813a-8d7e19702118}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(WebPart))]
	internal class WebPartMetadata
	{
		// Token: 0x17009906 RID: 39174
		// (get) Token: 0x0601DC14 RID: 121876 RVA: 0x00A480B4 File Offset: 0x00A462B4
		// (set) Token: 0x0601DC15 RID: 121877 RVA: 0x00A480B7 File Offset: 0x00A462B7
		[ClientCallable]
		public string Title
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17009907 RID: 39175
		// (get) Token: 0x0601DC16 RID: 121878 RVA: 0x00A480B9 File Offset: 0x00A462B9
		[ClientCallable]
		public bool IsClosed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009908 RID: 39176
		// (get) Token: 0x0601DC17 RID: 121879 RVA: 0x00A480BC File Offset: 0x00A462BC
		[ClientCallable]
		public int ZoneIndex
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17009909 RID: 39177
		// (get) Token: 0x0601DC18 RID: 121880 RVA: 0x00A480BF File Offset: 0x00A462BF
		// (set) Token: 0x0601DC19 RID: 121881 RVA: 0x00A480C2 File Offset: 0x00A462C2
		[ClientCallable]
		public string TitleUrl
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700990A RID: 39178
		// (get) Token: 0x0601DC1A RID: 121882 RVA: 0x00A480C4 File Offset: 0x00A462C4
		[ClientCallable]
		public string Subtitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700990B RID: 39179
		// (get) Token: 0x0601DC1B RID: 121883 RVA: 0x00A480C7 File Offset: 0x00A462C7
		// (set) Token: 0x0601DC1C RID: 121884 RVA: 0x00A480CA File Offset: 0x00A462CA
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700990C RID: 39180
		// (get) Token: 0x0601DC1D RID: 121885 RVA: 0x00A480CC File Offset: 0x00A462CC
		// (set) Token: 0x0601DC1E RID: 121886 RVA: 0x00A480CF File Offset: 0x00A462CF
		[ClientCallable]
		public WebPartExportModeMetadata ExportMode
		{
			get
			{
				return WebPartExportModeMetadata.None;
			}
			set
			{
			}
		}

		// Token: 0x1700990D RID: 39181
		// (get) Token: 0x0601DC1F RID: 121887 RVA: 0x00A480D1 File Offset: 0x00A462D1
		[ClientCallableProperty(DelegateMethodName = "Microsoft.SharePoint.Client.WebPartMetadata.CustomProperties")]
		public SPPropertyValues Properties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0601DC20 RID: 121888 RVA: 0x00A480D4 File Offset: 0x00A462D4
		internal static SPPropertyValues CustomProperties(WebPart webpart)
		{
			return new SPWebPartPropertyValues(webpart);
		}
	}
}
