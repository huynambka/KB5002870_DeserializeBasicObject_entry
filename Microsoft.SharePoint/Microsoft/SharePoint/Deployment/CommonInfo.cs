using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B6 RID: 6326
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class CommonInfo
	{
		// Token: 0x06010018 RID: 65560 RVA: 0x006505B8 File Offset: 0x0064E7B8
		private CommonInfo()
		{
		}

		// Token: 0x06010019 RID: 65561 RVA: 0x006505C0 File Offset: 0x0064E7C0
		public static void GetFlags(SerializationInfo info, ref bool isPreSubElement, ref bool isPostSubElement)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "_presubelement_")
				{
					isPreSubElement = true;
				}
				else if (serializationEntry.Name == "_postsubelement_")
				{
					isPostSubElement = true;
				}
			}
			if (isPostSubElement)
			{
				isPreSubElement = false;
			}
		}

		// Token: 0x0601001A RID: 65562 RVA: 0x0065061A File Offset: 0x0064E81A
		public static void SetPreSubElement(SerializationInfo info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("_presubelement_", true);
		}

		// Token: 0x0601001B RID: 65563 RVA: 0x00650636 File Offset: 0x0064E836
		public static void SetPostSubElement(SerializationInfo info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("_postsubelement_", true);
		}

		// Token: 0x0400A0E1 RID: 41185
		private const string PreSubElement = "_presubelement_";

		// Token: 0x0400A0E2 RID: 41186
		private const string PostSubElement = "_postsubelement_";

		// Token: 0x0400A0E3 RID: 41187
		private const string ObjectType = "_objecttype_";
	}
}
