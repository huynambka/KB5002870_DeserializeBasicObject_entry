using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001330 RID: 4912
	internal class SPHideCustomActionElement : SPElementDefinition
	{
		// Token: 0x17003B1B RID: 15131
		// (get) Token: 0x0600C4A9 RID: 50345 RVA: 0x004F6D41 File Offset: 0x004F4F41
		public string Location
		{
			get
			{
				return base.GetRootAttrVal("Location");
			}
		}

		// Token: 0x17003B1C RID: 15132
		// (get) Token: 0x0600C4AA RID: 50346 RVA: 0x004F6D4E File Offset: 0x004F4F4E
		public string HideActionId
		{
			get
			{
				return base.GetRootAttrVal("HideActionId");
			}
		}

		// Token: 0x17003B1D RID: 15133
		// (get) Token: 0x0600C4AB RID: 50347 RVA: 0x004F6D5B File Offset: 0x004F4F5B
		public string GroupId
		{
			get
			{
				return base.GetRootAttrVal("GroupId");
			}
		}

		// Token: 0x17003B1E RID: 15134
		// (get) Token: 0x0600C4AC RID: 50348 RVA: 0x004F6D68 File Offset: 0x004F4F68
		public static string RootTag
		{
			get
			{
				return "HideCustomAction";
			}
		}

		// Token: 0x17003B1F RID: 15135
		// (get) Token: 0x0600C4AD RID: 50349 RVA: 0x004F6D6F File Offset: 0x004F4F6F
		public override string UIVersion
		{
			get
			{
				return base.GetRootAttrVal("UIVersion");
			}
		}

		// Token: 0x04007394 RID: 29588
		internal const string c_attrHideActionId = "HideActionId";

		// Token: 0x04007395 RID: 29589
		internal const string c_attrUIVersion = "UIVersion";
	}
}
