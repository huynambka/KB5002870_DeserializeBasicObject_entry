using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001717 RID: 5911
	[ClientCallableType(Name = "WebCreationInformation", ServerTypeId = "{8f9e9fbe-189e-492f-884f-98f9ef9cc4d6}", ValueObject = true)]
	internal class SPWebCreationInformation
	{
		// Token: 0x17004B51 RID: 19281
		// (get) Token: 0x0600F476 RID: 62582 RVA: 0x005FB0B5 File Offset: 0x005F92B5
		// (set) Token: 0x0600F477 RID: 62583 RVA: 0x005FB0BD File Offset: 0x005F92BD
		[ClientCallableConstraint(FixedId = "beginswithendswith", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT begin with or end with '/', '.'.", Expression = "!({0}.StartsWith(\"/\", StringComparison.OrdinalIgnoreCase) || {0}.StartsWith(\".\", StringComparison.OrdinalIgnoreCase) || {0}.EndsWith(\"/\", StringComparison.OrdinalIgnoreCase) || {0}.EndsWith(\".\", StringComparison.OrdinalIgnoreCase))")]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "illegalstrings", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT contain consecutive '/' or '.'.", Expression = "({0}.IndexOf(\"//\", StringComparison.OrdinalIgnoreCase) < 0)&& ({0}.IndexOf(\"..\", StringComparison.OrdinalIgnoreCase) < 0)")]
		[ClientCallableConstraint(FixedId = "urlReservednew", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Value = " It MUST NOT contain /wpresources.", Expression = "{0}.IndexOf(\"/wpresources\", StringComparison.OrdinalIgnoreCase) < 0")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "illegalcharsnew", Type = ClientCallableConstraintType.Custom, Value = " It MUST NOT contain any of the following characters: \"#%\\*:<>?\\\\|\\x7F.")]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17004B52 RID: 19282
		// (get) Token: 0x0600F478 RID: 62584 RVA: 0x005FB0C6 File Offset: 0x005F92C6
		// (set) Token: 0x0600F479 RID: 62585 RVA: 0x005FB0CE File Offset: 0x005F92CE
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17004B53 RID: 19283
		// (get) Token: 0x0600F47A RID: 62586 RVA: 0x005FB0D7 File Offset: 0x005F92D7
		// (set) Token: 0x0600F47B RID: 62587 RVA: 0x005FB0DF File Offset: 0x005F92DF
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x17004B54 RID: 19284
		// (get) Token: 0x0600F47C RID: 62588 RVA: 0x005FB0E8 File Offset: 0x005F92E8
		// (set) Token: 0x0600F47D RID: 62589 RVA: 0x005FB0F0 File Offset: 0x005F92F0
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "validLCID", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid LCID.")]
		public int Language
		{
			get
			{
				return this.m_language;
			}
			set
			{
				this.m_language = value;
			}
		}

		// Token: 0x17004B55 RID: 19285
		// (get) Token: 0x0600F47E RID: 62590 RVA: 0x005FB0F9 File Offset: 0x005F92F9
		// (set) Token: 0x0600F47F RID: 62591 RVA: 0x005FB101 File Offset: 0x005F9301
		[ClientCallable]
		public string WebTemplate
		{
			get
			{
				return this.m_webTemplate;
			}
			set
			{
				this.m_webTemplate = value;
			}
		}

		// Token: 0x17004B56 RID: 19286
		// (get) Token: 0x0600F480 RID: 62592 RVA: 0x005FB10A File Offset: 0x005F930A
		// (set) Token: 0x0600F481 RID: 62593 RVA: 0x005FB112 File Offset: 0x005F9312
		[ClientCallable]
		public bool UseSamePermissionsAsParentSite
		{
			get
			{
				return this.m_useSamePermissionsAsParentSite;
			}
			set
			{
				this.m_useSamePermissionsAsParentSite = value;
			}
		}

		// Token: 0x040097D2 RID: 38866
		private string m_url;

		// Token: 0x040097D3 RID: 38867
		private string m_title;

		// Token: 0x040097D4 RID: 38868
		private string m_description;

		// Token: 0x040097D5 RID: 38869
		private int m_language;

		// Token: 0x040097D6 RID: 38870
		private string m_webTemplate;

		// Token: 0x040097D7 RID: 38871
		private bool m_useSamePermissionsAsParentSite;
	}
}
