using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200158C RID: 5516
	[DesignerCategory("code")]
	[GeneratedCode("wsdl", "3.5.21022.8")]
	[DebuggerStepThrough]
	internal class DeliverXmsBatchCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600E18B RID: 57739 RVA: 0x0058DD7A File Offset: 0x0058BF7A
		internal DeliverXmsBatchCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
			: base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170044D1 RID: 17617
		// (get) Token: 0x0600E18C RID: 57740 RVA: 0x0058DD8D File Offset: 0x0058BF8D
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04008D95 RID: 36245
		private object[] results;
	}
}
