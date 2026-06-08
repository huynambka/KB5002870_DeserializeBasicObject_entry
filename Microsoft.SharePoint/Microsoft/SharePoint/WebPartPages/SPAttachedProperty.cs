using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EE7 RID: 12007
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAttachedProperty
	{
		// Token: 0x0601D08E RID: 118926 RVA: 0x009F2D85 File Offset: 0x009F0F85
		public SPAttachedProperty(object value, bool isPersonalizable, PersonalizationScope scope)
		{
			this.m_value = value;
			this.m_isPersonalizable = isPersonalizable;
			this.m_scope = scope;
		}

		// Token: 0x17009600 RID: 38400
		// (get) Token: 0x0601D08F RID: 118927 RVA: 0x009F2DA2 File Offset: 0x009F0FA2
		// (set) Token: 0x0601D090 RID: 118928 RVA: 0x009F2DAA File Offset: 0x009F0FAA
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x17009601 RID: 38401
		// (get) Token: 0x0601D091 RID: 118929 RVA: 0x009F2DB3 File Offset: 0x009F0FB3
		public bool IsPersonalizable
		{
			get
			{
				return this.m_isPersonalizable;
			}
		}

		// Token: 0x17009602 RID: 38402
		// (get) Token: 0x0601D092 RID: 118930 RVA: 0x009F2DBB File Offset: 0x009F0FBB
		public PersonalizationScope Scope
		{
			get
			{
				if (!this.m_isPersonalizable)
				{
					throw new InvalidOperationException();
				}
				return this.m_scope;
			}
		}

		// Token: 0x17009603 RID: 38403
		// (get) Token: 0x0601D094 RID: 118932 RVA: 0x009F2DDA File Offset: 0x009F0FDA
		// (set) Token: 0x0601D093 RID: 118931 RVA: 0x009F2DD1 File Offset: 0x009F0FD1
		public bool Fixup
		{
			get
			{
				if (!this.m_isPersonalizable)
				{
					throw new InvalidOperationException();
				}
				return PersonalizationScope.Shared == this.m_scope && this.m_fixup;
			}
			set
			{
				this.m_fixup = value;
			}
		}

		// Token: 0x17009604 RID: 38404
		// (get) Token: 0x0601D096 RID: 118934 RVA: 0x009F2E04 File Offset: 0x009F1004
		// (set) Token: 0x0601D095 RID: 118933 RVA: 0x009F2DFB File Offset: 0x009F0FFB
		public bool ConvertServerLinksToRelative
		{
			get
			{
				if (!this.m_isPersonalizable)
				{
					throw new InvalidOperationException();
				}
				return PersonalizationScope.Shared == this.m_scope && this.m_convertServerLinksToRelative;
			}
			set
			{
				this.m_convertServerLinksToRelative = value;
			}
		}

		// Token: 0x0401870A RID: 100106
		private object m_value;

		// Token: 0x0401870B RID: 100107
		private bool m_isPersonalizable;

		// Token: 0x0401870C RID: 100108
		private PersonalizationScope m_scope;

		// Token: 0x0401870D RID: 100109
		private bool m_fixup;

		// Token: 0x0401870E RID: 100110
		private bool m_convertServerLinksToRelative;
	}
}
