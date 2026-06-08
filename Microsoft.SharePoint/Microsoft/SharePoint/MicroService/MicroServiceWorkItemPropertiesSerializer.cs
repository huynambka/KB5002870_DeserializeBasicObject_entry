using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D15 RID: 7445
	internal static class MicroServiceWorkItemPropertiesSerializer
	{
		// Token: 0x0601269B RID: 75419 RVA: 0x007112F8 File Offset: 0x0070F4F8
		internal static string Serialize(MicroServiceWorkItemProperties workItemProperties)
		{
			return JsonConvert.SerializeObject(workItemProperties);
		}

		// Token: 0x0601269C RID: 75420 RVA: 0x00711300 File Offset: 0x0070F500
		internal static MicroServiceWorkItemProperties Deserialize(string workItemPropertiesAsString)
		{
			return JsonConvert.DeserializeObject<MicroServiceWorkItemProperties>(workItemPropertiesAsString);
		}
	}
}
