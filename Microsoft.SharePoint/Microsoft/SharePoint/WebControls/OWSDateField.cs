using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223D RID: 8765
	[Obsolete("This class has been deprecated.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OWSDateField : OWSControl, IPostBackDataHandler
	{
		// Token: 0x1700661B RID: 26139
		// (get) Token: 0x060157EA RID: 88042 RVA: 0x00842337 File Offset: 0x00840537
		// (set) Token: 0x060157EB RID: 88043 RVA: 0x0084233F File Offset: 0x0084053F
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

		// Token: 0x1700661C RID: 26140
		// (get) Token: 0x060157EC RID: 88044 RVA: 0x00842348 File Offset: 0x00840548
		// (set) Token: 0x060157ED RID: 88045 RVA: 0x00842350 File Offset: 0x00840550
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

		// Token: 0x1700661D RID: 26141
		// (get) Token: 0x060157EE RID: 88046 RVA: 0x00842359 File Offset: 0x00840559
		// (set) Token: 0x060157EF RID: 88047 RVA: 0x00842361 File Offset: 0x00840561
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

		// Token: 0x1700661E RID: 26142
		// (get) Token: 0x060157F0 RID: 88048 RVA: 0x0084236A File Offset: 0x0084056A
		// (set) Token: 0x060157F1 RID: 88049 RVA: 0x00842372 File Offset: 0x00840572
		public bool DateOnly
		{
			get
			{
				return this.m_fDateOnly;
			}
			set
			{
				this.m_fDateOnly = value;
			}
		}

		// Token: 0x1700661F RID: 26143
		// (get) Token: 0x060157F2 RID: 88050 RVA: 0x0084237B File Offset: 0x0084057B
		// (set) Token: 0x060157F3 RID: 88051 RVA: 0x00842383 File Offset: 0x00840583
		public bool HideDescription
		{
			get
			{
				return this.m_fHideDescription;
			}
			set
			{
				this.m_fHideDescription = value;
			}
		}

		// Token: 0x060157F4 RID: 88052 RVA: 0x0084238C File Offset: 0x0084058C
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

		// Token: 0x060157F5 RID: 88053 RVA: 0x008423C9 File Offset: 0x008405C9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x060157F6 RID: 88054 RVA: 0x008423CC File Offset: 0x008405CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.Context == null)
			{
				return;
			}
			if (this.Value == "[Today]")
			{
				this.Value = DateTime.Now.ToString("u");
			}
			output.WriteLine("<script type=\"text/javascript\">");
			output.WriteLine(string.Concat(new string[]
			{
				"\tg_fld=new DateField(",
				base.ParentOWSForm.Name,
				", \"",
				this.UniqueID,
				"\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DisplayName),
				"\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.Value),
				"\");"
			}));
			output.WriteLine("\tg_fld.fDateOnly = " + this.DateOnly.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.fHideDescription = " + this.HideDescription.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.caltype = " + ((int)SPControl.GetContextWeb(this.Context).RegionalSettings.CalendarType).ToString() + ";");
			output.WriteLine("\tg_fld.fRequired = " + this.Required.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.BuildUI();");
			output.WriteLine("</script>");
		}

		// Token: 0x0400DE7C RID: 56956
		private string m_strDisplayName = "";

		// Token: 0x0400DE7D RID: 56957
		private string m_strValue = "";

		// Token: 0x0400DE7E RID: 56958
		private bool m_fRequired;

		// Token: 0x0400DE7F RID: 56959
		private bool m_fDateOnly;

		// Token: 0x0400DE80 RID: 56960
		private bool m_fHideDescription;
	}
}
