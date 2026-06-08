using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E81 RID: 3713
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class GetUserOofSettingsResponse
	{
		// Token: 0x17002FAF RID: 12207
		// (get) Token: 0x06009C67 RID: 40039 RVA: 0x0040B6A5 File Offset: 0x004098A5
		// (set) Token: 0x06009C68 RID: 40040 RVA: 0x0040B6AD File Offset: 0x004098AD
		[XmlElement(Order = 0)]
		public ResponseMessageType ResponseMessage
		{
			get
			{
				return this.responseMessageField;
			}
			set
			{
				this.responseMessageField = value;
			}
		}

		// Token: 0x17002FB0 RID: 12208
		// (get) Token: 0x06009C69 RID: 40041 RVA: 0x0040B6B6 File Offset: 0x004098B6
		// (set) Token: 0x06009C6A RID: 40042 RVA: 0x0040B6BE File Offset: 0x004098BE
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 1)]
		public UserOofSettings OofSettings
		{
			get
			{
				return this.oofSettingsField;
			}
			set
			{
				this.oofSettingsField = value;
			}
		}

		// Token: 0x17002FB1 RID: 12209
		// (get) Token: 0x06009C6B RID: 40043 RVA: 0x0040B6C7 File Offset: 0x004098C7
		// (set) Token: 0x06009C6C RID: 40044 RVA: 0x0040B6CF File Offset: 0x004098CF
		[XmlElement(Order = 2)]
		public ExternalAudience AllowExternalOof
		{
			get
			{
				return this.allowExternalOofField;
			}
			set
			{
				this.allowExternalOofField = value;
			}
		}

		// Token: 0x17002FB2 RID: 12210
		// (get) Token: 0x06009C6D RID: 40045 RVA: 0x0040B6D8 File Offset: 0x004098D8
		// (set) Token: 0x06009C6E RID: 40046 RVA: 0x0040B6E0 File Offset: 0x004098E0
		[XmlIgnore]
		public bool AllowExternalOofSpecified
		{
			get
			{
				return this.allowExternalOofFieldSpecified;
			}
			set
			{
				this.allowExternalOofFieldSpecified = value;
			}
		}

		// Token: 0x04005969 RID: 22889
		private ResponseMessageType responseMessageField;

		// Token: 0x0400596A RID: 22890
		private UserOofSettings oofSettingsField;

		// Token: 0x0400596B RID: 22891
		private ExternalAudience allowExternalOofField;

		// Token: 0x0400596C RID: 22892
		private bool allowExternalOofFieldSpecified;
	}
}
