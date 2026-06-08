using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002222 RID: 8738
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CssRegistration : SPControl
	{
		// Token: 0x06015730 RID: 87856 RVA: 0x0083F67D File Offset: 0x0083D87D
		public CssRegistration()
		{
			this.m_cssRef = new CssRegistrationRecord(this, null);
		}

		// Token: 0x06015731 RID: 87857 RVA: 0x0083F692 File Offset: 0x0083D892
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.m_cssRef.Id = this.ID;
			CssRegistration.Register(this.m_cssRef);
		}

		// Token: 0x06015732 RID: 87858 RVA: 0x0083F6B8 File Offset: 0x0083D8B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("CSSRegistration Control Render"))
			{
				if (SPContext.Current != null && SPContext.Current.IsDesignTime && !string.IsNullOrEmpty(this.m_cssRef.CssReference))
				{
					SPWeb web = SPContext.Current.Web;
					if (web != null)
					{
						CssRegistrationRecord.UpdateThemableReferences(SPContext.Current.Web, new CssRegistrationRecord[] { this.m_cssRef });
						CssLink.RenderSingleCssLinkFromCssRef(output, web, this.m_cssRef.ThemedCssReference, true, this.ID);
					}
				}
			}
		}

		// Token: 0x06015733 RID: 87859 RVA: 0x0083F758 File Offset: 0x0083D958
		public static void RegisterCore()
		{
		}

		// Token: 0x06015734 RID: 87860 RVA: 0x0083F75A File Offset: 0x0083D95A
		public static void Register(string cssRef)
		{
			CssRegistration.Register(cssRef, null);
		}

		// Token: 0x06015735 RID: 87861 RVA: 0x0083F763 File Offset: 0x0083D963
		public static void Register(string cssRef, bool enableTheming)
		{
			CssRegistration.Register(cssRef, enableTheming, null);
		}

		// Token: 0x06015736 RID: 87862 RVA: 0x0083F76D File Offset: 0x0083D96D
		public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE)
		{
			CssRegistration.Register(cssRef, conditionalExpression, revealToNonIE, null);
		}

		// Token: 0x06015737 RID: 87863 RVA: 0x0083F778 File Offset: 0x0083D978
		public static void Register(string cssRef, string uiVersion)
		{
			CssRegistration.Register(null, new CssRegistrationRecord(null, cssRef), uiVersion);
		}

		// Token: 0x06015738 RID: 87864 RVA: 0x0083F788 File Offset: 0x0083D988
		public static void Register(string cssRef, bool enableTheming, string uiVersion)
		{
			CssRegistration.Register(null, new CssRegistrationRecord(null, cssRef, enableTheming), uiVersion);
		}

		// Token: 0x06015739 RID: 87865 RVA: 0x0083F799 File Offset: 0x0083D999
		public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion)
		{
			CssRegistration.Register(null, new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE), uiVersion);
		}

		// Token: 0x0601573A RID: 87866 RVA: 0x0083F7AB File Offset: 0x0083D9AB
		public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion, string[] after)
		{
			CssRegistration.Register(null, new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE, after), uiVersion);
		}

		// Token: 0x0601573B RID: 87867 RVA: 0x0083F7BF File Offset: 0x0083D9BF
		public static void Register(Control control, string cssRef)
		{
			CssRegistration.Register(control, cssRef, null);
		}

		// Token: 0x0601573C RID: 87868 RVA: 0x0083F7C9 File Offset: 0x0083D9C9
		public static void Register(Control control, string cssRef, string uiVersion)
		{
			CssRegistration.Register(control, new CssRegistrationRecord(control, cssRef), uiVersion);
		}

		// Token: 0x0601573D RID: 87869 RVA: 0x0083F7D9 File Offset: 0x0083D9D9
		public static void Register(Control control, string cssRef, bool enableTheming, string uiVersion)
		{
			CssRegistration.Register(control, new CssRegistrationRecord(control, cssRef, enableTheming), uiVersion);
		}

		// Token: 0x0601573E RID: 87870 RVA: 0x0083F7EA File Offset: 0x0083D9EA
		public static void Register(Control control, string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion)
		{
			CssRegistration.Register(control, new CssRegistrationRecord(control, cssRef, conditionalExpression, revealToNonIE), uiVersion);
		}

		// Token: 0x0601573F RID: 87871 RVA: 0x0083F7FD File Offset: 0x0083D9FD
		internal static void Register(CssRegistrationRecord cssRegistrationRecord)
		{
			CssRegistration.Register(null, cssRegistrationRecord, null);
		}

		// Token: 0x06015740 RID: 87872 RVA: 0x0083F807 File Offset: 0x0083DA07
		internal static void Register(Control control, string cssRef, bool enableTheming, bool bDelayLoad)
		{
			CssRegistration.Register(control, new CssRegistrationRecord(null, cssRef, enableTheming, bDelayLoad), null);
		}

		// Token: 0x06015741 RID: 87873 RVA: 0x0083F81C File Offset: 0x0083DA1C
		internal static void Register(Control control, CssRegistrationRecord cssRegistrationRecord, string uiVersion)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && spcontext.Web != null && !SPUtility.UIVersionsAreCompatible(spcontext.Web.UIVersion, uiVersion))
			{
				return;
			}
			if (!string.IsNullOrEmpty(cssRegistrationRecord.CssReference))
			{
				if (spcontext != null && cssRegistrationRecord != null)
				{
					spcontext.RegisterCssReference(control, cssRegistrationRecord);
				}
				return;
			}
			if (spcontext != null && spcontext.IsDesignTime)
			{
				return;
			}
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidCssReference", new object[0]));
		}

		// Token: 0x170065F3 RID: 26099
		// (get) Token: 0x06015742 RID: 87874 RVA: 0x0083F890 File Offset: 0x0083DA90
		// (set) Token: 0x06015743 RID: 87875 RVA: 0x0083F89D File Offset: 0x0083DA9D
		public string Name
		{
			get
			{
				return this.m_cssRef.CssReference;
			}
			set
			{
				this.m_cssRef.CssReference = value;
			}
		}

		// Token: 0x170065F4 RID: 26100
		// (get) Token: 0x06015744 RID: 87876 RVA: 0x0083F8AB File Offset: 0x0083DAAB
		// (set) Token: 0x06015745 RID: 87877 RVA: 0x0083F8B8 File Offset: 0x0083DAB8
		public string ConditionalExpression
		{
			get
			{
				return this.m_cssRef.ConditionalExpression;
			}
			set
			{
				this.m_cssRef.ConditionalExpression = value;
			}
		}

		// Token: 0x170065F5 RID: 26101
		// (get) Token: 0x06015746 RID: 87878 RVA: 0x0083F8C6 File Offset: 0x0083DAC6
		// (set) Token: 0x06015747 RID: 87879 RVA: 0x0083F8D3 File Offset: 0x0083DAD3
		public bool RevealToNonIE
		{
			get
			{
				return this.m_cssRef.RevealToNonIE;
			}
			set
			{
				this.m_cssRef.RevealToNonIE = value;
			}
		}

		// Token: 0x170065F6 RID: 26102
		// (get) Token: 0x06015748 RID: 87880 RVA: 0x0083F8E1 File Offset: 0x0083DAE1
		// (set) Token: 0x06015749 RID: 87881 RVA: 0x0083F8EE File Offset: 0x0083DAEE
		public bool? EnableCssTheming
		{
			get
			{
				return this.m_cssRef.EnableTheming;
			}
			set
			{
				this.m_cssRef.EnableTheming = value;
			}
		}

		// Token: 0x170065F7 RID: 26103
		// (get) Token: 0x0601574A RID: 87882 RVA: 0x0083F8FC File Offset: 0x0083DAFC
		// (set) Token: 0x0601574B RID: 87883 RVA: 0x0083F92C File Offset: 0x0083DB2C
		public string After
		{
			get
			{
				if (this.m_cssRef.After == null || this.m_cssRef.After.Length <= 0)
				{
					return null;
				}
				return this.m_cssRef.After[0];
			}
			set
			{
				this.m_cssRef.After = new string[] { value };
			}
		}

		// Token: 0x0400DE59 RID: 56921
		private CssRegistrationRecord m_cssRef;
	}
}
