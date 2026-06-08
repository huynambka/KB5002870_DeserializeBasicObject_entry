using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E9B RID: 3739
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class SerializedSecurityContextType
	{
		// Token: 0x17002FEE RID: 12270
		// (get) Token: 0x06009CFB RID: 40187 RVA: 0x0040BB84 File Offset: 0x00409D84
		// (set) Token: 0x06009CFC RID: 40188 RVA: 0x0040BB8C File Offset: 0x00409D8C
		[XmlElement(Order = 0)]
		public string UserSid
		{
			get
			{
				return this.userSidField;
			}
			set
			{
				this.userSidField = value;
			}
		}

		// Token: 0x17002FEF RID: 12271
		// (get) Token: 0x06009CFD RID: 40189 RVA: 0x0040BB95 File Offset: 0x00409D95
		// (set) Token: 0x06009CFE RID: 40190 RVA: 0x0040BB9D File Offset: 0x00409D9D
		[XmlArrayItem("GroupIdentifier", IsNullable = false)]
		[XmlArray(Order = 1)]
		public SidAndAttributesType[] GroupSids
		{
			get
			{
				return this.groupSidsField;
			}
			set
			{
				this.groupSidsField = value;
			}
		}

		// Token: 0x17002FF0 RID: 12272
		// (get) Token: 0x06009CFF RID: 40191 RVA: 0x0040BBA6 File Offset: 0x00409DA6
		// (set) Token: 0x06009D00 RID: 40192 RVA: 0x0040BBAE File Offset: 0x00409DAE
		[XmlArray(Order = 2)]
		[XmlArrayItem("RestrictedGroupIdentifier", IsNullable = false)]
		public SidAndAttributesType[] RestrictedGroupSids
		{
			get
			{
				return this.restrictedGroupSidsField;
			}
			set
			{
				this.restrictedGroupSidsField = value;
			}
		}

		// Token: 0x17002FF1 RID: 12273
		// (get) Token: 0x06009D01 RID: 40193 RVA: 0x0040BBB7 File Offset: 0x00409DB7
		// (set) Token: 0x06009D02 RID: 40194 RVA: 0x0040BBBF File Offset: 0x00409DBF
		[XmlElement(Order = 3)]
		public string PrimarySmtpAddress
		{
			get
			{
				return this.primarySmtpAddressField;
			}
			set
			{
				this.primarySmtpAddressField = value;
			}
		}

		// Token: 0x040059BC RID: 22972
		private string userSidField;

		// Token: 0x040059BD RID: 22973
		private SidAndAttributesType[] groupSidsField;

		// Token: 0x040059BE RID: 22974
		private SidAndAttributesType[] restrictedGroupSidsField;

		// Token: 0x040059BF RID: 22975
		private string primarySmtpAddressField;
	}
}
