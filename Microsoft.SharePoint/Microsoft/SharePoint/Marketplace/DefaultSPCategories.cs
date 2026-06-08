using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF3 RID: 7411
	internal class DefaultSPCategories
	{
		// Token: 0x06012514 RID: 75028 RVA: 0x007074E4 File Offset: 0x007056E4
		internal static string GetLocalizedTitle(string category)
		{
			if (category != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6011fce-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6011fce-1 = new Dictionary<string, int>(7)
					{
						{ "BlankCustom", 0 },
						{ "Collaboration", 1 },
						{ "Communication", 2 },
						{ "Content", 3 },
						{ "Data", 4 },
						{ "Search", 5 },
						{ "Tracking", 6 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6011fce-1.TryGetValue(category, out num))
				{
					string text;
					switch (num)
					{
					case 0:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_BlankCustom", new object[0]);
						break;
					case 1:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Collaboration", new object[0]);
						break;
					case 2:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Communication", new object[0]);
						break;
					case 3:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Content", new object[0]);
						break;
					case 4:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Data", new object[0]);
						break;
					case 5:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Search", new object[0]);
						break;
					case 6:
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Tracking", new object[0]);
						break;
					default:
						goto IL_0160;
					}
					return text;
				}
			}
			IL_0160:
			ULS.SendTraceTag(889372U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Category ID {0}", new object[] { category });
			throw new ArgumentException("Invalid Category ID");
		}

		// Token: 0x0400C110 RID: 49424
		internal const string BlankCustom = "BlankCustom";

		// Token: 0x0400C111 RID: 49425
		internal const string Collaboration = "Collaboration";

		// Token: 0x0400C112 RID: 49426
		internal const string Communication = "Communication";

		// Token: 0x0400C113 RID: 49427
		internal const string Content = "Content";

		// Token: 0x0400C114 RID: 49428
		internal const string Data = "Data";

		// Token: 0x0400C115 RID: 49429
		internal const string Search = "Search";

		// Token: 0x0400C116 RID: 49430
		internal const string Tracking = "Tracking";

		// Token: 0x0400C117 RID: 49431
		internal static readonly string[] AllCategories = new string[] { "BlankCustom", "Collaboration", "Communication", "Content", "Data", "Search", "Tracking" };
	}
}
