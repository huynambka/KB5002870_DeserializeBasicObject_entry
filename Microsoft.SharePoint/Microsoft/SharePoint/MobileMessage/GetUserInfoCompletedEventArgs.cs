using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001588 RID: 5512
	[GeneratedCode("wsdl", "3.5.21022.8")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	internal class GetUserInfoCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600E17F RID: 57727 RVA: 0x0058DD2A File Offset: 0x0058BF2A
		internal GetUserInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
			: base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170044CF RID: 17615
		// (get) Token: 0x0600E180 RID: 57728 RVA: 0x0058DD3D File Offset: 0x0058BF3D
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04008D93 RID: 36243
		private object[] results;
	}
}
