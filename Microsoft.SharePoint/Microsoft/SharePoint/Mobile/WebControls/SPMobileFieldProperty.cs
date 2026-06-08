using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253E RID: 9534
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileFieldProperty : SPMobileFieldMetaData
	{
		// Token: 0x17007008 RID: 28680
		// (get) Token: 0x0601767D RID: 95869 RVA: 0x008EE305 File Offset: 0x008EC505
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_fieldtitlelimit";
			}
		}

		// Token: 0x17007009 RID: 28681
		// (get) Token: 0x0601767E RID: 95870 RVA: 0x008EE30C File Offset: 0x008EC50C
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string property = this.Field.GetProperty(this.PropertyName);
				return !string.IsNullOrEmpty(property) && this.TextLengthLimit > 0 && property.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x1700700A RID: 28682
		// (get) Token: 0x0601767F RID: 95871 RVA: 0x008EE34F File Offset: 0x008EC54F
		// (set) Token: 0x06017680 RID: 95872 RVA: 0x008EE357 File Offset: 0x008EC557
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

		// Token: 0x1700700B RID: 28683
		// (get) Token: 0x06017681 RID: 95873 RVA: 0x008EE360 File Offset: 0x008EC560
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

		// Token: 0x06017682 RID: 95874 RVA: 0x008EE3AC File Offset: 0x008EC5AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			LiteralText literalText = new LiteralText();
			literalText.Text = this.DisplayName;
			literalText.BreakAfter = this.BreakAfter;
			this.Controls.Add(literalText);
		}

		// Token: 0x0400F1A1 RID: 61857
		private string m_PropertyName = string.Empty;
	}
}
