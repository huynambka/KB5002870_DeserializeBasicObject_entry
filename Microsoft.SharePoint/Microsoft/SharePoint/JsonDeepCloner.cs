using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FEE RID: 8174
	internal static class JsonDeepCloner
	{
		// Token: 0x0601427F RID: 82559 RVA: 0x007CE5F0 File Offset: 0x007CC7F0
		internal static T Clone<T>(T original)
		{
			string text = JsonConvert.SerializeObject(original);
			return JsonConvert.DeserializeObject<T>(text);
		}
	}
}
