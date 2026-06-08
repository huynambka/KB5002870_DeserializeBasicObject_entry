using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C8 RID: 1224
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetHeaderInfoResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetHeaderInfoResponse : Response
	{
		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x001F6A2E File Offset: 0x001F4C2E
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x001F6A36 File Offset: 0x001F4C36
		[DataMember]
		public Context ContextHeader
		{
			get
			{
				return this.ContextHeaderField;
			}
			set
			{
				this.ContextHeaderField = value;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x001F6A3F File Offset: 0x001F4C3F
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x001F6A47 File Offset: 0x001F4C47
		[DataMember]
		public string ContextHeaderName
		{
			get
			{
				return this.ContextHeaderNameField;
			}
			set
			{
				this.ContextHeaderNameField = value;
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x001F6A50 File Offset: 0x001F4C50
		// (set) Token: 0x060031F1 RID: 12785 RVA: 0x001F6A58 File Offset: 0x001F4C58
		[DataMember]
		public ContractVersionHeader ContractVersionHeader
		{
			get
			{
				return this.ContractVersionHeaderField;
			}
			set
			{
				this.ContractVersionHeaderField = value;
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x001F6A61 File Offset: 0x001F4C61
		// (set) Token: 0x060031F3 RID: 12787 RVA: 0x001F6A69 File Offset: 0x001F4C69
		[DataMember]
		public string ContractVersionHeaderName
		{
			get
			{
				return this.ContractVersionHeaderNameField;
			}
			set
			{
				this.ContractVersionHeaderNameField = value;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x001F6A72 File Offset: 0x001F4C72
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x001F6A7A File Offset: 0x001F4C7A
		[DataMember]
		public string DiagnosticDataHeaderName
		{
			get
			{
				return this.DiagnosticDataHeaderNameField;
			}
			set
			{
				this.DiagnosticDataHeaderNameField = value;
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x001F6A83 File Offset: 0x001F4C83
		// (set) Token: 0x060031F7 RID: 12791 RVA: 0x001F6A8B File Offset: 0x001F4C8B
		[DataMember]
		public string DiagnosticHeaderName
		{
			get
			{
				return this.DiagnosticHeaderNameField;
			}
			set
			{
				this.DiagnosticHeaderNameField = value;
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x001F6A94 File Offset: 0x001F4C94
		// (set) Token: 0x060031F9 RID: 12793 RVA: 0x001F6A9C File Offset: 0x001F4C9C
		[DataMember]
		public string HeaderNameSpace
		{
			get
			{
				return this.HeaderNameSpaceField;
			}
			set
			{
				this.HeaderNameSpaceField = value;
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x001F6AA5 File Offset: 0x001F4CA5
		// (set) Token: 0x060031FB RID: 12795 RVA: 0x001F6AAD File Offset: 0x001F4CAD
		[DataMember]
		public string IdentityHeaderName
		{
			get
			{
				return this.IdentityHeaderNameField;
			}
			set
			{
				this.IdentityHeaderNameField = value;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x001F6AB6 File Offset: 0x001F4CB6
		// (set) Token: 0x060031FD RID: 12797 RVA: 0x001F6ABE File Offset: 0x001F4CBE
		[DataMember]
		public UserIdentityHeader ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060031FE RID: 12798 RVA: 0x001F6AC7 File Offset: 0x001F4CC7
		// (set) Token: 0x060031FF RID: 12799 RVA: 0x001F6ACF File Offset: 0x001F4CCF
		[DataMember]
		public ServerHeader ServerHeader
		{
			get
			{
				return this.ServerHeaderField;
			}
			set
			{
				this.ServerHeaderField = value;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x001F6AD8 File Offset: 0x001F4CD8
		// (set) Token: 0x06003201 RID: 12801 RVA: 0x001F6AE0 File Offset: 0x001F4CE0
		[DataMember]
		public string ServerHeaderName
		{
			get
			{
				return this.ServerHeaderNameField;
			}
			set
			{
				this.ServerHeaderNameField = value;
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x001F6AE9 File Offset: 0x001F4CE9
		// (set) Token: 0x06003203 RID: 12803 RVA: 0x001F6AF1 File Offset: 0x001F4CF1
		[DataMember]
		public TrackingHeader TrackingHeader
		{
			get
			{
				return this.TrackingHeaderField;
			}
			set
			{
				this.TrackingHeaderField = value;
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06003204 RID: 12804 RVA: 0x001F6AFA File Offset: 0x001F4CFA
		// (set) Token: 0x06003205 RID: 12805 RVA: 0x001F6B02 File Offset: 0x001F4D02
		[DataMember]
		public string TrackingHeaderName
		{
			get
			{
				return this.TrackingHeaderNameField;
			}
			set
			{
				this.TrackingHeaderNameField = value;
			}
		}

		// Token: 0x0400228A RID: 8842
		private Context ContextHeaderField;

		// Token: 0x0400228B RID: 8843
		private string ContextHeaderNameField;

		// Token: 0x0400228C RID: 8844
		private ContractVersionHeader ContractVersionHeaderField;

		// Token: 0x0400228D RID: 8845
		private string ContractVersionHeaderNameField;

		// Token: 0x0400228E RID: 8846
		private string DiagnosticDataHeaderNameField;

		// Token: 0x0400228F RID: 8847
		private string DiagnosticHeaderNameField;

		// Token: 0x04002290 RID: 8848
		private string HeaderNameSpaceField;

		// Token: 0x04002291 RID: 8849
		private string IdentityHeaderNameField;

		// Token: 0x04002292 RID: 8850
		private UserIdentityHeader ReturnValueField;

		// Token: 0x04002293 RID: 8851
		private ServerHeader ServerHeaderField;

		// Token: 0x04002294 RID: 8852
		private string ServerHeaderNameField;

		// Token: 0x04002295 RID: 8853
		private TrackingHeader TrackingHeaderField;

		// Token: 0x04002296 RID: 8854
		private string TrackingHeaderNameField;
	}
}
