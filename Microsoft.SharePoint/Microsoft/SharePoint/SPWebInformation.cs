using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001719 RID: 5913
	[ClientCallableType(Name = "WebInformation", ServerTypeId = "{f847686b-8e42-401c-88e4-b5ed4261a788}", SampleUrl = "{apiroot}/web/webinfos({webid})")]
	internal class SPWebInformation
	{
		// Token: 0x0600F490 RID: 62608 RVA: 0x005FB194 File Offset: 0x005F9394
		public SPWebInformation(DateTime created, string description, Guid id, uint language, DateTime lastItemModifiedDate, string title, int webTemplateId, string serverRelativeUrl, string webTemplate, short configuration, DateTime? lastItemUserModifiedDate = null)
		{
			this.m_created = created;
			this.m_description = description;
			this.m_id = id;
			this.m_language = language;
			this.m_lastItemModifiedDate = lastItemModifiedDate;
			this.m_title = title;
			this.m_webTemplateId = this.WebTemplateId;
			this.m_serverRelativeUrl = serverRelativeUrl;
			this.m_webTemplate = webTemplate;
			this.m_configuration = configuration;
			this.m_lastItemUserModifiedDate = lastItemUserModifiedDate ?? lastItemModifiedDate;
		}

		// Token: 0x17004B5D RID: 19293
		// (get) Token: 0x0600F491 RID: 62609 RVA: 0x005FB215 File Offset: 0x005F9415
		[ClientCallable]
		public DateTime Created
		{
			get
			{
				return this.m_created;
			}
		}

		// Token: 0x17004B5E RID: 19294
		// (get) Token: 0x0600F492 RID: 62610 RVA: 0x005FB21D File Offset: 0x005F941D
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_description;
			}
		}

		// Token: 0x17004B5F RID: 19295
		// (get) Token: 0x0600F493 RID: 62611 RVA: 0x005FB225 File Offset: 0x005F9425
		[ClientCallable]
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17004B60 RID: 19296
		// (get) Token: 0x0600F494 RID: 62612 RVA: 0x005FB22D File Offset: 0x005F942D
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint Language
		{
			get
			{
				return this.m_language;
			}
		}

		// Token: 0x17004B61 RID: 19297
		// (get) Token: 0x0600F495 RID: 62613 RVA: 0x005FB235 File Offset: 0x005F9435
		[ClientCallable]
		public string Title
		{
			get
			{
				return this.m_title;
			}
		}

		// Token: 0x17004B62 RID: 19298
		// (get) Token: 0x0600F496 RID: 62614 RVA: 0x005FB23D File Offset: 0x005F943D
		[ClientCallable]
		public int WebTemplateId
		{
			get
			{
				return this.m_webTemplateId;
			}
		}

		// Token: 0x17004B63 RID: 19299
		// (get) Token: 0x0600F497 RID: 62615 RVA: 0x005FB245 File Offset: 0x005F9445
		[ClientCallable]
		public DateTime LastItemModifiedDate
		{
			get
			{
				return this.m_lastItemModifiedDate;
			}
		}

		// Token: 0x17004B64 RID: 19300
		// (get) Token: 0x0600F498 RID: 62616 RVA: 0x005FB24D File Offset: 0x005F944D
		[ClientCallable]
		public DateTime LastItemUserModifiedDate
		{
			get
			{
				return this.m_lastItemUserModifiedDate;
			}
		}

		// Token: 0x17004B65 RID: 19301
		// (get) Token: 0x0600F499 RID: 62617 RVA: 0x005FB255 File Offset: 0x005F9455
		[ClientCallable]
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17004B66 RID: 19302
		// (get) Token: 0x0600F49A RID: 62618 RVA: 0x005FB25D File Offset: 0x005F945D
		[ClientCallable]
		public string WebTemplate
		{
			get
			{
				return this.m_webTemplate;
			}
		}

		// Token: 0x17004B67 RID: 19303
		// (get) Token: 0x0600F49B RID: 62619 RVA: 0x005FB265 File Offset: 0x005F9465
		[ClientCallable]
		public short Configuration
		{
			get
			{
				return this.m_configuration;
			}
		}

		// Token: 0x040097DE RID: 38878
		private DateTime m_created;

		// Token: 0x040097DF RID: 38879
		private string m_description;

		// Token: 0x040097E0 RID: 38880
		private Guid m_id;

		// Token: 0x040097E1 RID: 38881
		private uint m_language;

		// Token: 0x040097E2 RID: 38882
		private DateTime m_lastItemModifiedDate;

		// Token: 0x040097E3 RID: 38883
		private DateTime m_lastItemUserModifiedDate;

		// Token: 0x040097E4 RID: 38884
		private string m_title;

		// Token: 0x040097E5 RID: 38885
		private int m_webTemplateId;

		// Token: 0x040097E6 RID: 38886
		private string m_serverRelativeUrl;

		// Token: 0x040097E7 RID: 38887
		private string m_webTemplate;

		// Token: 0x040097E8 RID: 38888
		private short m_configuration;
	}
}
