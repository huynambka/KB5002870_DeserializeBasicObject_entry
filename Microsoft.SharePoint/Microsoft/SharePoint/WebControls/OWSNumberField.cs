using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223E RID: 8766
	[Obsolete("This class has been deprecated.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OWSNumberField : OWSControl, IPostBackDataHandler
	{
		// Token: 0x17006620 RID: 26144
		// (get) Token: 0x060157F8 RID: 88056 RVA: 0x00842566 File Offset: 0x00840766
		// (set) Token: 0x060157F9 RID: 88057 RVA: 0x0084256E File Offset: 0x0084076E
		public string DisplayName
		{
			get
			{
				return this.m_strDisplayName;
			}
			set
			{
				this.m_strDisplayName = value;
			}
		}

		// Token: 0x17006621 RID: 26145
		// (get) Token: 0x060157FA RID: 88058 RVA: 0x00842577 File Offset: 0x00840777
		// (set) Token: 0x060157FB RID: 88059 RVA: 0x0084257F File Offset: 0x0084077F
		public string Value
		{
			get
			{
				return this.m_strValue;
			}
			set
			{
				this.m_strValue = value;
			}
		}

		// Token: 0x17006622 RID: 26146
		// (get) Token: 0x060157FC RID: 88060 RVA: 0x00842588 File Offset: 0x00840788
		// (set) Token: 0x060157FD RID: 88061 RVA: 0x00842590 File Offset: 0x00840790
		public string Min
		{
			get
			{
				return this.m_strMin;
			}
			set
			{
				this.m_strMin = value;
			}
		}

		// Token: 0x17006623 RID: 26147
		// (get) Token: 0x060157FE RID: 88062 RVA: 0x00842599 File Offset: 0x00840799
		// (set) Token: 0x060157FF RID: 88063 RVA: 0x008425A1 File Offset: 0x008407A1
		public string Max
		{
			get
			{
				return this.m_strMax;
			}
			set
			{
				this.m_strMax = value;
			}
		}

		// Token: 0x17006624 RID: 26148
		// (get) Token: 0x06015800 RID: 88064 RVA: 0x008425AA File Offset: 0x008407AA
		// (set) Token: 0x06015801 RID: 88065 RVA: 0x008425B2 File Offset: 0x008407B2
		public bool Required
		{
			get
			{
				return this.m_fRequired;
			}
			set
			{
				this.m_fRequired = value;
			}
		}

		// Token: 0x06015802 RID: 88066 RVA: 0x008425BC File Offset: 0x008407BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			if (text != null && text != "" && text != this.Value)
			{
				this.Value = text;
				return true;
			}
			return false;
		}

		// Token: 0x06015803 RID: 88067 RVA: 0x008425F9 File Offset: 0x008407F9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06015804 RID: 88068 RVA: 0x008425FC File Offset: 0x008407FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.WriteLine(string.Concat(new string[]
			{
				"<script type=\"text/javascript\">fld=new NumberField(",
				base.ParentOWSForm.Name,
				", \"",
				this.UniqueID,
				"\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DisplayName),
				"\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.Value),
				"\");"
			}));
			output.WriteLine("fld.wMin = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Min) + "\";");
			output.WriteLine("fld.wMax = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Max) + "\";");
			output.WriteLine("fld.BuildUI();");
			output.WriteLine("</script>");
		}

		// Token: 0x0400DE81 RID: 56961
		private string m_strDisplayName = "";

		// Token: 0x0400DE82 RID: 56962
		private string m_strValue = "";

		// Token: 0x0400DE83 RID: 56963
		private string m_strMin = "";

		// Token: 0x0400DE84 RID: 56964
		private string m_strMax = "";

		// Token: 0x0400DE85 RID: 56965
		private bool m_fRequired;
	}
}
