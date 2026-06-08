using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200158A RID: 5514
	[DesignerCategory("code")]
	[GeneratedCode("wsdl", "3.5.21022.8")]
	[DebuggerStepThrough]
	internal class DeliverXmsCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600E185 RID: 57733 RVA: 0x0058DD52 File Offset: 0x0058BF52
		internal DeliverXmsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
			: base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170044D0 RID: 17616
		// (get) Token: 0x0600E186 RID: 57734 RVA: 0x0058DD65 File Offset: 0x0058BF65
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04008D94 RID: 36244
		private object[] results;
	}
}
