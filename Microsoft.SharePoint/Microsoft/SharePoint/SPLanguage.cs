using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014CA RID: 5322
	[SubsetCallableType]
	[ClientCallableType(Name = "Language", ValueObject = true, ServerTypeId = "{EAE9F1B5-1AE9-417B-9A8B-04A1B4C05A4B}", SampleUrl = "{apiroot}/sp_serversettings.getglobalinstalledlanguages({compatibilitylevel})")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPLanguage
	{
		// Token: 0x0600D7EA RID: 55274 RVA: 0x005518B1 File Offset: 0x0054FAB1
		internal SPLanguage(int lcid, string name, string languageTag = null)
		{
			this.m_lcid = lcid;
			this.m_strName = name;
			this.m_languageTag = languageTag;
		}

		// Token: 0x17004220 RID: 16928
		// (get) Token: 0x0600D7EB RID: 55275 RVA: 0x005518CE File Offset: 0x0054FACE
		[ClientCallable(Name = "Lcid")]
		public int LCID
		{
			get
			{
				return this.m_lcid;
			}
		}

		// Token: 0x17004221 RID: 16929
		// (get) Token: 0x0600D7EC RID: 55276 RVA: 0x005518D8 File Offset: 0x0054FAD8
		[ClientCallable]
		public string LanguageTag
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_languageTag))
				{
					return this.m_languageTag;
				}
				if (this.m_lcid != -1)
				{
					using (SPRequestAny requestAny = SPFarm.RequestAny)
					{
						requestAny.Request.GetLanguageTag((uint)this.m_lcid, out this.m_languageTag);
					}
				}
				return this.m_languageTag;
			}
		}

		// Token: 0x17004222 RID: 16930
		// (get) Token: 0x0600D7ED RID: 55277 RVA: 0x00551944 File Offset: 0x0054FB44
		[ClientCallable]
		public string DisplayName
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x0600D7EE RID: 55278 RVA: 0x0055194C File Offset: 0x0054FB4C
		public override bool Equals(object obj)
		{
			SPLanguage splanguage = obj as SPLanguage;
			return splanguage != null && splanguage.LCID == this.LCID;
		}

		// Token: 0x0600D7EF RID: 55279 RVA: 0x00551974 File Offset: 0x0054FB74
		public override int GetHashCode()
		{
			return this.LCID;
		}

		// Token: 0x0400882A RID: 34858
		private int m_lcid;

		// Token: 0x0400882B RID: 34859
		private string m_strName;

		// Token: 0x0400882C RID: 34860
		private string m_languageTag;
	}
}
