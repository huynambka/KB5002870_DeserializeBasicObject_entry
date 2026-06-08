using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001356 RID: 4950
	internal class SPDocumentConverterElement : SPElementDefinition
	{
		// Token: 0x17003BAF RID: 15279
		// (get) Token: 0x0600C5E9 RID: 50665 RVA: 0x004FC43D File Offset: 0x004FA63D
		public static string RootTag
		{
			get
			{
				return "DocumentConverter";
			}
		}

		// Token: 0x17003BB0 RID: 15280
		// (get) Token: 0x0600C5EA RID: 50666 RVA: 0x004FC444 File Offset: 0x004FA644
		public string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17003BB1 RID: 15281
		// (get) Token: 0x0600C5EB RID: 50667 RVA: 0x004FC451 File Offset: 0x004FA651
		public string App
		{
			get
			{
				return base.GetRootAttrVal("App");
			}
		}

		// Token: 0x17003BB2 RID: 15282
		// (get) Token: 0x0600C5EC RID: 50668 RVA: 0x004FC45E File Offset: 0x004FA65E
		public string From
		{
			get
			{
				return base.GetRootAttrVal("From");
			}
		}

		// Token: 0x17003BB3 RID: 15283
		// (get) Token: 0x0600C5ED RID: 50669 RVA: 0x004FC46B File Offset: 0x004FA66B
		public string To
		{
			get
			{
				return base.GetRootAttrVal("To");
			}
		}

		// Token: 0x17003BB4 RID: 15284
		// (get) Token: 0x0600C5EE RID: 50670 RVA: 0x004FC478 File Offset: 0x004FA678
		public string ConverterUIPage
		{
			get
			{
				return base.GetRootAttrVal("ConverterUIPage");
			}
		}

		// Token: 0x17003BB5 RID: 15285
		// (get) Token: 0x0600C5EF RID: 50671 RVA: 0x004FC485 File Offset: 0x004FA685
		public string ConverterSpecificSettingsUI
		{
			get
			{
				return base.GetRootAttrVal("ConverterSpecificSettingsUI");
			}
		}

		// Token: 0x17003BB6 RID: 15286
		// (get) Token: 0x0600C5F0 RID: 50672 RVA: 0x004FC492 File Offset: 0x004FA692
		public string ConverterSettingsForContentType
		{
			get
			{
				return base.GetRootAttrVal("ConverterSettingsForContentType");
			}
		}

		// Token: 0x0600C5F1 RID: 50673 RVA: 0x004FC4A0 File Offset: 0x004FA6A0
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			if (webApp == null)
			{
				return;
			}
			SPDocumentConverter spdocumentConverter = new SPDocumentConverter(Guid.NewGuid(), this.Name, webApp);
			spdocumentConverter.ConverterId = new Guid(base.Id);
			webApp.DocumentConverters.Add(spdocumentConverter);
			SQM.SetDpValue(SQMDP.DATAID_DOCCONVINSTALLED, (uint)webApp.DocumentConverters.Count);
			base.ElementActivated(props, sqlcmdAppendOnly, webApp, site, web, fForce);
		}

		// Token: 0x0600C5F2 RID: 50674 RVA: 0x004FC50C File Offset: 0x004FA70C
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			if (webApp == null)
			{
				return;
			}
			webApp.DocumentConverters.RemoveConverter(new Guid(base.Id));
			SQM.SetDpValue(SQMDP.DATAID_DOCCONVINSTALLED, (uint)webApp.DocumentConverters.Count);
			base.ElementDeactivating(sqlcmdAppendOnly, webApp, site, web, fForce);
		}
	}
}
