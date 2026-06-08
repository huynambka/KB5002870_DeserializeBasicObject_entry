using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DFA RID: 11770
	[AttributeUsage(AttributeTargets.Property)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class HtmlDesignerAttribute : Attribute
	{
		// Token: 0x0601C885 RID: 116869 RVA: 0x009BEFE1 File Offset: 0x009BD1E1
		public HtmlDesignerAttribute(string url)
		{
			if (url != null)
			{
				this._builderUrl = url;
			}
		}

		// Token: 0x1700943F RID: 37951
		// (get) Token: 0x0601C886 RID: 116870 RVA: 0x009BF01F File Offset: 0x009BD21F
		public string BuilderUrl
		{
			get
			{
				return this._builderUrl;
			}
		}

		// Token: 0x17009440 RID: 37952
		// (get) Token: 0x0601C887 RID: 116871 RVA: 0x009BF027 File Offset: 0x009BD227
		// (set) Token: 0x0601C888 RID: 116872 RVA: 0x009BF02F File Offset: 0x009BD22F
		public string HtmlEditorBuilderType
		{
			get
			{
				return this._builderType;
			}
			set
			{
				if (value != null)
				{
					this._builderType = value;
				}
			}
		}

		// Token: 0x17009441 RID: 37953
		// (get) Token: 0x0601C889 RID: 116873 RVA: 0x009BF03B File Offset: 0x009BD23B
		// (set) Token: 0x0601C88A RID: 116874 RVA: 0x009BF043 File Offset: 0x009BD243
		public string BuilderArguments
		{
			get
			{
				return this._builderArguments;
			}
			set
			{
				if (value != null)
				{
					this._builderArguments = value;
				}
			}
		}

		// Token: 0x17009442 RID: 37954
		// (get) Token: 0x0601C88B RID: 116875 RVA: 0x009BF04F File Offset: 0x009BD24F
		// (set) Token: 0x0601C88C RID: 116876 RVA: 0x009BF057 File Offset: 0x009BD257
		public string DialogFeatures
		{
			get
			{
				return this._dialogArguments;
			}
			set
			{
				if (value != null)
				{
					this._dialogArguments = value;
				}
			}
		}

		// Token: 0x04017C7C RID: 97404
		private string _builderUrl = string.Empty;

		// Token: 0x04017C7D RID: 97405
		private string _builderType = string.Empty;

		// Token: 0x04017C7E RID: 97406
		private string _builderArguments = string.Empty;

		// Token: 0x04017C7F RID: 97407
		private string _dialogArguments = "dialogHeight:570px;dialogWidth:430px;help:no;status:no;resizable:yes";
	}
}
