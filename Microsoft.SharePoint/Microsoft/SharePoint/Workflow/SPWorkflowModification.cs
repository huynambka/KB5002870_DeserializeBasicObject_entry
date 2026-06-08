using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024EE RID: 9454
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflowModification
	{
		// Token: 0x0601723E RID: 94782 RVA: 0x008D5994 File Offset: 0x008D3B94
		internal SPWorkflowModification(Guid subscriptionId, Guid modificationId, Guid modificationTypeId, string contextData, string nameFormatData)
		{
			this.m_subId = subscriptionId;
			this.m_modificationId = modificationId;
			this.m_modificationTypeId = modificationTypeId;
			this.m_contextData = contextData;
			this.m_nameFormatData = nameFormatData;
		}

		// Token: 0x17006E92 RID: 28306
		// (get) Token: 0x0601723F RID: 94783 RVA: 0x008D59C1 File Offset: 0x008D3BC1
		internal Guid SubscriptionId
		{
			get
			{
				return this.m_subId;
			}
		}

		// Token: 0x17006E93 RID: 28307
		// (get) Token: 0x06017240 RID: 94784 RVA: 0x008D59C9 File Offset: 0x008D3BC9
		public Guid Id
		{
			get
			{
				return this.m_modificationId;
			}
		}

		// Token: 0x17006E94 RID: 28308
		// (get) Token: 0x06017241 RID: 94785 RVA: 0x008D59D1 File Offset: 0x008D3BD1
		public Guid TypeId
		{
			get
			{
				return this.m_modificationTypeId;
			}
		}

		// Token: 0x17006E95 RID: 28309
		// (get) Token: 0x06017242 RID: 94786 RVA: 0x008D59D9 File Offset: 0x008D3BD9
		public string ContextData
		{
			get
			{
				return this.m_contextData;
			}
		}

		// Token: 0x17006E96 RID: 28310
		// (get) Token: 0x06017243 RID: 94787 RVA: 0x008D59E1 File Offset: 0x008D3BE1
		public string NameFormatData
		{
			get
			{
				return this.m_nameFormatData;
			}
		}

		// Token: 0x17006E97 RID: 28311
		// (get) Token: 0x06017244 RID: 94788 RVA: 0x008D59EC File Offset: 0x008D3BEC
		internal string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Mod>");
				stringBuilder.Append("<SubId>");
				stringBuilder.Append(this.SubscriptionId.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant());
				stringBuilder.Append("</SubId>");
				stringBuilder.Append("<Id>");
				stringBuilder.Append(this.Id.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant());
				stringBuilder.Append("</Id>");
				if (!object.Equals(this.Id, this.TypeId))
				{
					stringBuilder.Append("<TemplateId>");
					stringBuilder.Append(this.TypeId.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant());
					stringBuilder.Append("</TemplateId>");
				}
				if (!string.IsNullOrEmpty(this.ContextData))
				{
					stringBuilder.Append("<Data>");
					stringBuilder.Append(SPEncode.HtmlEncode(this.ContextData));
					stringBuilder.Append("</Data>");
				}
				if (!string.IsNullOrEmpty(this.NameFormatData))
				{
					stringBuilder.Append("<FormatData>");
					stringBuilder.Append(SPEncode.HtmlEncode(this.NameFormatData));
					stringBuilder.Append("</FormatData>");
				}
				stringBuilder.Append("</Mod>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0400EFD5 RID: 61397
		private Guid m_subId;

		// Token: 0x0400EFD6 RID: 61398
		private Guid m_modificationId;

		// Token: 0x0400EFD7 RID: 61399
		private Guid m_modificationTypeId;

		// Token: 0x0400EFD8 RID: 61400
		private string m_contextData;

		// Token: 0x0400EFD9 RID: 61401
		private string m_nameFormatData;
	}
}
