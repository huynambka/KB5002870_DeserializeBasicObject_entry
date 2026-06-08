using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002221 RID: 8737
	internal sealed class CssRegistrationRecord : IComparable<CssRegistrationRecord>, IEquatable<CssRegistrationRecord>
	{
		// Token: 0x06015725 RID: 87845 RVA: 0x0083F3D4 File Offset: 0x0083D5D4
		public CssRegistrationRecord(Control control, string cssRef)
		{
			this.Control = control;
			this.CssReference = cssRef;
		}

		// Token: 0x06015726 RID: 87846 RVA: 0x0083F3EA File Offset: 0x0083D5EA
		public CssRegistrationRecord(Control control, string cssRef, bool enableTheming)
		{
			this.Control = control;
			this.CssReference = cssRef;
			this.EnableTheming = new bool?(enableTheming);
		}

		// Token: 0x06015727 RID: 87847 RVA: 0x0083F40C File Offset: 0x0083D60C
		public CssRegistrationRecord(Control control, string cssRef, bool enableTheming, bool bDelayLoad)
			: this(control, cssRef, enableTheming)
		{
			this.bDelayLoad = bDelayLoad;
		}

		// Token: 0x06015728 RID: 87848 RVA: 0x0083F41F File Offset: 0x0083D61F
		public CssRegistrationRecord(Control control, string cssReference, string conditionalExpression, bool revealToNonIE)
		{
			this.Control = control;
			this.CssReference = cssReference;
			this.ConditionalExpression = conditionalExpression;
			this.RevealToNonIE = revealToNonIE;
		}

		// Token: 0x06015729 RID: 87849 RVA: 0x0083F444 File Offset: 0x0083D644
		public CssRegistrationRecord(Control control, string cssReference, string conditionalExpression, bool revealToNonIE, string[] after)
		{
			this.Control = control;
			this.CssReference = cssReference;
			this.ConditionalExpression = conditionalExpression;
			this.RevealToNonIE = revealToNonIE;
			this.After = after;
		}

		// Token: 0x170065F1 RID: 26097
		// (get) Token: 0x0601572A RID: 87850 RVA: 0x0083F474 File Offset: 0x0083D674
		public string CanonicalCssReference
		{
			get
			{
				if (this.m_CanonicalRef != null)
				{
					return this.m_CanonicalRef;
				}
				SPContext spcontext = SPContext.Current;
				if (SPUrlUtility.IsUrlFull(this.CssReference))
				{
					this.m_CanonicalRef = this.CssReference;
				}
				else
				{
					try
					{
						this.m_CanonicalRef = CssLink.MakeCssUrl(spcontext.Web, 0, this.CssReference, spcontext.IsDesignTime);
					}
					catch (SPException)
					{
						return "";
					}
				}
				return this.m_CanonicalRef;
			}
		}

		// Token: 0x170065F2 RID: 26098
		// (get) Token: 0x0601572B RID: 87851 RVA: 0x0083F4F4 File Offset: 0x0083D6F4
		public string ThemedCssReference
		{
			get
			{
				if (ThemingUtils.UseClientSideTheming(null))
				{
					return this.CanonicalCssReference;
				}
				return ThmxTheme.GetThemedCssReference(this.CanonicalCssReference, this.EnableTheming);
			}
		}

		// Token: 0x0601572C RID: 87852 RVA: 0x0083F518 File Offset: 0x0083D718
		internal static void UpdateThemableReferences(SPWeb web, IEnumerable<CssRegistrationRecord> references)
		{
			foreach (ThemingLocation themingLocation in ThemingLocations.GetThemableStylesFolders(web, true, false, null))
			{
				string url = themingLocation.Url;
				foreach (CssRegistrationRecord cssRegistrationRecord in references)
				{
					if (cssRegistrationRecord != null && cssRegistrationRecord.EnableTheming == null && cssRegistrationRecord.CanonicalCssReference.StartsWith(url, StringComparison.OrdinalIgnoreCase))
					{
						cssRegistrationRecord.EnableTheming = new bool?(true);
					}
				}
			}
		}

		// Token: 0x0601572D RID: 87853 RVA: 0x0083F5D0 File Offset: 0x0083D7D0
		public int CompareTo(CssRegistrationRecord other)
		{
			int num = string.CompareOrdinal(this.CanonicalCssReference, other.CanonicalCssReference);
			if (num == 0)
			{
				num = string.CompareOrdinal(this.ConditionalExpression, other.ConditionalExpression);
				if (num == 0)
				{
					num = this.RevealToNonIE.CompareTo(other.RevealToNonIE);
				}
			}
			return num;
		}

		// Token: 0x0601572E RID: 87854 RVA: 0x0083F61A File Offset: 0x0083D81A
		public bool Equals(CssRegistrationRecord other)
		{
			return string.Equals(this.CanonicalCssReference, other.CanonicalCssReference, StringComparison.Ordinal) && string.Equals(this.ConditionalExpression, other.ConditionalExpression, StringComparison.Ordinal) && this.RevealToNonIE.Equals(other.RevealToNonIE);
		}

		// Token: 0x0601572F RID: 87855 RVA: 0x0083F657 File Offset: 0x0083D857
		public bool HasSameConditionalGroupAs(CssRegistrationRecord other)
		{
			return string.Equals(this.ConditionalExpression, other.ConditionalExpression, StringComparison.Ordinal) && this.RevealToNonIE == other.RevealToNonIE;
		}

		// Token: 0x0400DE50 RID: 56912
		public string Id;

		// Token: 0x0400DE51 RID: 56913
		public string CssReference;

		// Token: 0x0400DE52 RID: 56914
		public string ConditionalExpression;

		// Token: 0x0400DE53 RID: 56915
		public bool RevealToNonIE;

		// Token: 0x0400DE54 RID: 56916
		public bool bDelayLoad;

		// Token: 0x0400DE55 RID: 56917
		public string[] After;

		// Token: 0x0400DE56 RID: 56918
		public Control Control;

		// Token: 0x0400DE57 RID: 56919
		public bool? EnableTheming;

		// Token: 0x0400DE58 RID: 56920
		private string m_CanonicalRef;
	}
}
