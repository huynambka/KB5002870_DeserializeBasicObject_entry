using System;
using System.ServiceModel;
using Microsoft.Online.Administration.WebService;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200061F RID: 1567
	internal sealed class SPBECWebServiceOperationContext : IExtension<IContextChannel>
	{
		// Token: 0x06003E32 RID: 15922 RVA: 0x001FCC2E File Offset: 0x001FAE2E
		internal SPBECWebServiceOperationContext()
		{
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06003E33 RID: 15923 RVA: 0x001FCC36 File Offset: 0x001FAE36
		// (set) Token: 0x06003E34 RID: 15924 RVA: 0x001FCC3E File Offset: 0x001FAE3E
		internal Context ContextHeaderValue
		{
			get
			{
				return this.m_ContextHeaderValue;
			}
			set
			{
				this.m_ContextHeaderValue = value;
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06003E35 RID: 15925 RVA: 0x001FCC47 File Offset: 0x001FAE47
		// (set) Token: 0x06003E36 RID: 15926 RVA: 0x001FCC4F File Offset: 0x001FAE4F
		internal bool DiagnosticLoggingEnabled
		{
			get
			{
				return this.m_DiagnosticLoggingEnabled;
			}
			set
			{
				this.m_DiagnosticLoggingEnabled = value;
			}
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x001FCC58 File Offset: 0x001FAE58
		void IExtension<IContextChannel>.Attach(IContextChannel channel)
		{
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x001FCC5A File Offset: 0x001FAE5A
		void IExtension<IContextChannel>.Detach(IContextChannel channel)
		{
		}

		// Token: 0x040026E8 RID: 9960
		private Context m_ContextHeaderValue;

		// Token: 0x040026E9 RID: 9961
		private bool m_DiagnosticLoggingEnabled;
	}
}
