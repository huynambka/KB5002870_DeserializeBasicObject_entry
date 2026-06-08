using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F7 RID: 9719
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFieldProperty : SPMobileFieldMetaData
	{
		// Token: 0x170071FF RID: 29183
		// (get) Token: 0x06017AD8 RID: 96984 RVA: 0x008FF039 File Offset: 0x008FD239
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_fieldtitlelimit";
			}
		}

		// Token: 0x17007200 RID: 29184
		// (get) Token: 0x06017AD9 RID: 96985 RVA: 0x008FF040 File Offset: 0x008FD240
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string property = this.Field.GetProperty(this.PropertyName);
				return !string.IsNullOrEmpty(property) && this.TextLengthLimit > 0 && property.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x17007201 RID: 29185
		// (get) Token: 0x06017ADA RID: 96986 RVA: 0x008FF083 File Offset: 0x008FD283
		// (set) Token: 0x06017ADB RID: 96987 RVA: 0x008FF08B File Offset: 0x008FD28B
		public string PropertyName
		{
			get
			{
				return this.m_PropertyName;
			}
			set
			{
				this.m_PropertyName = value;
			}
		}

		// Token: 0x17007202 RID: 29186
		// (get) Token: 0x06017ADC RID: 96988 RVA: 0x008FF094 File Offset: 0x008FD294
		public override string DisplayName
		{
			get
			{
				if (this.Field == null || string.IsNullOrEmpty(this.PropertyName))
				{
					return string.Empty;
				}
				string text = this.Field.GetProperty(this.PropertyName);
				if (this.NeedEllipsisRendering)
				{
					text = this.GetEllipsisString(text);
				}
				return text;
			}
		}

		// Token: 0x06017ADD RID: 96989 RVA: 0x008FF0E0 File Offset: 0x008FD2E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			LiteralText literalText = new LiteralText();
			literalText.Text = this.DisplayName;
			literalText.BreakAfter = this.BreakAfter;
			this.Controls.Add(literalText);
		}

		// Token: 0x0400F29F RID: 62111
		private string m_PropertyName = string.Empty;
	}
}
