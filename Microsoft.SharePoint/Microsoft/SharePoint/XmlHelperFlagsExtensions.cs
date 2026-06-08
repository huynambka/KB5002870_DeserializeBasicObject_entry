using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001519 RID: 5401
	internal static class XmlHelperFlagsExtensions
	{
		// Token: 0x0600DC42 RID: 56386 RVA: 0x00569866 File Offset: 0x00567A66
		public static XmlHelperFlags SetFlag(this XmlHelperFlags target, XmlHelperFlags flag, bool set)
		{
			if (!set)
			{
				return target & ~flag;
			}
			return target | flag;
		}
	}
}
