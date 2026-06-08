using System;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021FC RID: 8700
	internal static class WebTemplateExtensionIdUtility
	{
		// Token: 0x06015581 RID: 87425 RVA: 0x00836F34 File Offset: 0x00835134
		internal static Guid GetWebTemplateExtensionId(SPWeb web)
		{
			Guid empty = Guid.Empty;
			string text = web.AllProperties["WebTemplateExtensionId"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			return empty;
		}

		// Token: 0x06015582 RID: 87426 RVA: 0x00836F6F File Offset: 0x0083516F
		internal static void SetWebTemplateExtensionId(SPWeb web, Guid webTemplateExtensionId)
		{
			web.AllProperties["WebTemplateExtensionId"] = webTemplateExtensionId.ToString();
		}

		// Token: 0x0400DDAA RID: 56746
		private const string WebTemplateExtensionIdKey = "WebTemplateExtensionId";
	}
}
