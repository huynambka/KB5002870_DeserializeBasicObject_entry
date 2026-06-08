using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020013AC RID: 5036
	public class SPExceptionEventArgs : EventArgs
	{
		// Token: 0x0600C955 RID: 51541 RVA: 0x00507C01 File Offset: 0x00505E01
		public SPExceptionEventArgs(Exception exception)
		{
			this.m_exception = exception;
		}

		// Token: 0x17003CEF RID: 15599
		// (get) Token: 0x0600C956 RID: 51542 RVA: 0x00507C10 File Offset: 0x00505E10
		public Exception Exception
		{
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x04008217 RID: 33303
		private Exception m_exception;
	}
}
