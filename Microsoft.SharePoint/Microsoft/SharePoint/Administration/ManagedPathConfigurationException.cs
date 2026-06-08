using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088B RID: 2187
	public class ManagedPathConfigurationException : Exception
	{
		// Token: 0x060059B1 RID: 22961 RVA: 0x002B21A5 File Offset: 0x002B03A5
		public ManagedPathConfigurationException(string message)
			: base(message)
		{
		}

		// Token: 0x060059B2 RID: 22962 RVA: 0x002B21AE File Offset: 0x002B03AE
		protected ManagedPathConfigurationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
