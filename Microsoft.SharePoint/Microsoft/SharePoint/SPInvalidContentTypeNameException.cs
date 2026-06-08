using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001310 RID: 4880
	[Serializable]
	internal class SPInvalidContentTypeNameException : SPException
	{
		// Token: 0x0600C291 RID: 49809 RVA: 0x004EB5C0 File Offset: 0x004E97C0
		public SPInvalidContentTypeNameException(string ctName)
			: base(SPResource.GetString("InvalidContentTypeName", new object[] { ctName }))
		{
		}

		// Token: 0x0600C292 RID: 49810 RVA: 0x004EB5E9 File Offset: 0x004E97E9
		protected SPInvalidContentTypeNameException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
