using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001586 RID: 5510
	[DesignerCategory("code")]
	[GeneratedCode("wsdl", "3.5.21022.8")]
	[DebuggerStepThrough]
	internal class GetServiceInfoCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600E179 RID: 57721 RVA: 0x0058DD02 File Offset: 0x0058BF02
		internal GetServiceInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
			: base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170044CE RID: 17614
		// (get) Token: 0x0600E17A RID: 57722 RVA: 0x0058DD15 File Offset: 0x0058BF15
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04008D92 RID: 36242
		private object[] results;
	}
}
