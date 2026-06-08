using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E88 RID: 3720
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class GroupAttendeeConflictData : AttendeeConflictData
	{
		// Token: 0x17002FBC RID: 12220
		// (get) Token: 0x06009C86 RID: 40070 RVA: 0x0040B7AA File Offset: 0x004099AA
		// (set) Token: 0x06009C87 RID: 40071 RVA: 0x0040B7B2 File Offset: 0x004099B2
		[XmlElement(Order = 0)]
		public int NumberOfMembers
		{
			get
			{
				return this.numberOfMembersField;
			}
			set
			{
				this.numberOfMembersField = value;
			}
		}

		// Token: 0x17002FBD RID: 12221
		// (get) Token: 0x06009C88 RID: 40072 RVA: 0x0040B7BB File Offset: 0x004099BB
		// (set) Token: 0x06009C89 RID: 40073 RVA: 0x0040B7C3 File Offset: 0x004099C3
		[XmlElement(Order = 1)]
		public int NumberOfMembersAvailable
		{
			get
			{
				return this.numberOfMembersAvailableField;
			}
			set
			{
				this.numberOfMembersAvailableField = value;
			}
		}

		// Token: 0x17002FBE RID: 12222
		// (get) Token: 0x06009C8A RID: 40074 RVA: 0x0040B7CC File Offset: 0x004099CC
		// (set) Token: 0x06009C8B RID: 40075 RVA: 0x0040B7D4 File Offset: 0x004099D4
		[XmlElement(Order = 2)]
		public int NumberOfMembersWithConflict
		{
			get
			{
				return this.numberOfMembersWithConflictField;
			}
			set
			{
				this.numberOfMembersWithConflictField = value;
			}
		}

		// Token: 0x17002FBF RID: 12223
		// (get) Token: 0x06009C8C RID: 40076 RVA: 0x0040B7DD File Offset: 0x004099DD
		// (set) Token: 0x06009C8D RID: 40077 RVA: 0x0040B7E5 File Offset: 0x004099E5
		[XmlElement(Order = 3)]
		public int NumberOfMembersWithNoData
		{
			get
			{
				return this.numberOfMembersWithNoDataField;
			}
			set
			{
				this.numberOfMembersWithNoDataField = value;
			}
		}

		// Token: 0x0400597E RID: 22910
		private int numberOfMembersField;

		// Token: 0x0400597F RID: 22911
		private int numberOfMembersAvailableField;

		// Token: 0x04005980 RID: 22912
		private int numberOfMembersWithConflictField;

		// Token: 0x04005981 RID: 22913
		private int numberOfMembersWithNoDataField;
	}
}
