using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CF0 RID: 7408
	internal class SPOutOfBoxAppId
	{
		// Token: 0x17005903 RID: 22787
		// (get) Token: 0x060124F5 RID: 74997 RVA: 0x00706F9A File Offset: 0x0070519A
		internal Guid FeatureId
		{
			get
			{
				return this.featureId;
			}
		}

		// Token: 0x17005904 RID: 22788
		// (get) Token: 0x060124F6 RID: 74998 RVA: 0x00706FA2 File Offset: 0x007051A2
		internal SPListTemplateType ListTemplateType
		{
			get
			{
				return this.listTemplateType;
			}
		}

		// Token: 0x17005905 RID: 22789
		// (get) Token: 0x060124F7 RID: 74999 RVA: 0x00706FAA File Offset: 0x007051AA
		internal string CustomTemplateName
		{
			get
			{
				return this.customTemplateName;
			}
		}

		// Token: 0x17005906 RID: 22790
		// (get) Token: 0x060124F8 RID: 75000 RVA: 0x00706FB2 File Offset: 0x007051B2
		internal SPOutOfBoxAppType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x060124F9 RID: 75001 RVA: 0x00706FBC File Offset: 0x007051BC
		internal SPOutOfBoxAppId(string appId)
		{
			if (!string.IsNullOrEmpty(appId))
			{
				string[] array = appId.Split(";".ToCharArray());
				if (array.Length < 2 || !Enum.TryParse<SPOutOfBoxAppType>(array[0], out this.type))
				{
					return;
				}
				switch (this.type)
				{
				case SPOutOfBoxAppType.ListTemplate:
					if (array.Length < 4 || !Guid.TryParse(array[1], out this.featureId) || !Enum.TryParse<SPListTemplateType>(array[2], out this.listTemplateType))
					{
						this.type = SPOutOfBoxAppType.InvalidType;
						return;
					}
					if (!string.IsNullOrEmpty(array[3]))
					{
						this.customTemplateName = SPEncode.UrlDecodeAsUrl(array[3]);
					}
					break;
				case SPOutOfBoxAppType.Feature:
					if (!Guid.TryParse(array[1], out this.featureId))
					{
						this.type = SPOutOfBoxAppType.InvalidType;
						return;
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060124FA RID: 75002 RVA: 0x0070709A File Offset: 0x0070529A
		internal static string GetOOBAppId(SPFeatureDefinition featureDefinition)
		{
			return SPOutOfBoxAppId.GetOOBAppId(featureDefinition.Id);
		}

		// Token: 0x060124FB RID: 75003 RVA: 0x007070A8 File Offset: 0x007052A8
		internal static string GetOOBAppId(SPListTemplate listTemplate)
		{
			string text = (listTemplate.IsCustomTemplate ? listTemplate.InternalName : string.Empty);
			return SPOutOfBoxAppId.GetOOBAppId(listTemplate.FeatureId, listTemplate.Type, text);
		}

		// Token: 0x060124FC RID: 75004 RVA: 0x007070DD File Offset: 0x007052DD
		internal static string GetOOBAppId(Guid featureId, SPListTemplateType listTemplateType)
		{
			return SPOutOfBoxAppId.GetOOBAppId(featureId, listTemplateType, null);
		}

		// Token: 0x060124FD RID: 75005 RVA: 0x007070E8 File Offset: 0x007052E8
		internal static string GetOOBAppId(Guid featureId, SPListTemplateType listTemplateType, string customTemplateName)
		{
			customTemplateName = (string.IsNullOrEmpty(customTemplateName) ? string.Empty : customTemplateName);
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{1}{3}{1}{4}", new object[]
			{
				0,
				";",
				featureId,
				(int)listTemplateType,
				SPEncode.UrlEncodeAsUrl(customTemplateName)
			});
		}

		// Token: 0x060124FE RID: 75006 RVA: 0x0070714C File Offset: 0x0070534C
		internal static string GetOOBAppId(Guid featureId)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[] { 1, ";", featureId });
		}

		// Token: 0x0400C10A RID: 49418
		public const string IdStringDelimiter = ";";

		// Token: 0x0400C10B RID: 49419
		private Guid featureId = Guid.Empty;

		// Token: 0x0400C10C RID: 49420
		private SPListTemplateType listTemplateType = SPListTemplateType.InvalidType;

		// Token: 0x0400C10D RID: 49421
		private SPOutOfBoxAppType type = SPOutOfBoxAppType.InvalidType;

		// Token: 0x0400C10E RID: 49422
		private string customTemplateName = string.Empty;
	}
}
