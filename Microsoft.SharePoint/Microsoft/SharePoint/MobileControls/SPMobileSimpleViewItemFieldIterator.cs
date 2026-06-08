using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002621 RID: 9761
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSimpleViewItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x17007288 RID: 29320
		// (get) Token: 0x06017BFF RID: 97279 RVA: 0x009036D7 File Offset: 0x009018D7
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileSimpleViewItemFieldIterator";
			}
		}

		// Token: 0x06017C00 RID: 97280 RVA: 0x009036E0 File Offset: 0x009018E0
		protected override void CreateChildControlsForListView()
		{
			if (this.View == null)
			{
				return;
			}
			SPField spfield = null;
			string mobileSimpleViewField = this.View.MobileSimpleViewField;
			if (!string.IsNullOrEmpty(mobileSimpleViewField))
			{
				spfield = this.List.Fields.GetFieldByInternalName(mobileSimpleViewField, false);
			}
			if (spfield == null)
			{
				foreach (object obj in this.View.ViewFields)
				{
					string text = (string)obj;
					spfield = this.List.Fields.GetFieldByInternalName(text, false);
					if (!SPMobileUtility.IsViewFieldExcluded(spfield))
					{
						break;
					}
				}
			}
			if (spfield != null)
			{
				base.InstantiateFormField(spfield);
			}
		}

		// Token: 0x06017C01 RID: 97281 RVA: 0x00903794 File Offset: 0x00901994
		internal string GetFieldValueAsText(SPField field)
		{
			if (field == null)
			{
				return string.Empty;
			}
			object obj = this.ListItem[field.InternalName];
			return field.GetFieldValueAsText(obj);
		}

		// Token: 0x06017C02 RID: 97282 RVA: 0x009037C4 File Offset: 0x009019C4
		internal SPMobileLink GetNavigationLink(string text, string url, bool breakAfter)
		{
			return new SPMobileLink
			{
				Text = text,
				NavigateUrl = url,
				BreakAfter = breakAfter
			};
		}

		// Token: 0x17007289 RID: 29321
		// (get) Token: 0x06017C03 RID: 97283 RVA: 0x009037F0 File Offset: 0x009019F0
		internal SPField LinkTitleField
		{
			get
			{
				if (this.m_linkTitleField == null && this.View != null)
				{
					string text = string.Empty;
					if (this.View.ViewFields.Exists("LinkTitle"))
					{
						text = "LinkTitle";
					}
					else if (this.View.ViewFields.Exists("LinkTitleNoMenu"))
					{
						text = "LinkTitleNoMenu";
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.m_linkTitleField = this.List.Fields.GetFieldByInternalName(text);
					}
				}
				return this.m_linkTitleField;
			}
		}

		// Token: 0x0400F2DA RID: 62170
		private SPField m_linkTitleField;
	}
}
