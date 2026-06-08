using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200307B RID: 12411
	[Serializable]
	internal class SPDefaultConstructorException : SPUpgradeException
	{
		// Token: 0x0601E032 RID: 122930 RVA: 0x00A5FCC1 File Offset: 0x00A5DEC1
		public SPDefaultConstructorException()
		{
		}

		// Token: 0x0601E033 RID: 122931 RVA: 0x00A5FCC9 File Offset: 0x00A5DEC9
		public SPDefaultConstructorException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E034 RID: 122932 RVA: 0x00A5FCD2 File Offset: 0x00A5DED2
		public SPDefaultConstructorException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E035 RID: 122933 RVA: 0x00A5FCDC File Offset: 0x00A5DEDC
		protected SPDefaultConstructorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
