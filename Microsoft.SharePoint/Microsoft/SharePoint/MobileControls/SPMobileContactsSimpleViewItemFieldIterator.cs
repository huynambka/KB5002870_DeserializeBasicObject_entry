using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002622 RID: 9762
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileContactsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x06017C05 RID: 97285 RVA: 0x0090387C File Offset: 0x00901A7C
		protected override void CreateChildControlsForListView()
		{
			if (string.IsNullOrEmpty(this.NameText))
			{
				base.CreateChildControlsForListView();
				return;
			}
			string text = this.NameText;
			string fieldValueAsText = base.GetFieldValueAsText(this.AdditionalContactInfoField);
			if (!string.IsNullOrEmpty(fieldValueAsText))
			{
				string @string = SPResource.GetString("MobileContactsSimpleViewItemFormat", new object[0]);
				text = string.Format(CultureInfo.InvariantCulture, @string, new object[] { this.NameText, fieldValueAsText });
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			SPMobileLink navigationLink = base.GetNavigationLink(text, dispFormUrl, false);
			base.TryCreateFieldDirectionPanel(SPMobileUtility.GetTextDirection(this.List.Direction));
			base.DirectionPanelChildren.Add(navigationLink);
		}

		// Token: 0x1700728A RID: 29322
		// (get) Token: 0x06017C06 RID: 97286 RVA: 0x00903938 File Offset: 0x00901B38
		private string NameText
		{
			get
			{
				string fieldValueAsText = base.GetFieldValueAsText(base.LinkTitleField);
				string fieldValueAsText2 = base.GetFieldValueAsText(this.FirstNameField);
				if (string.IsNullOrEmpty(fieldValueAsText) && string.IsNullOrEmpty(fieldValueAsText2))
				{
					return string.Empty;
				}
				if (!string.IsNullOrEmpty(fieldValueAsText) && !string.IsNullOrEmpty(fieldValueAsText2))
				{
					string @string = SPResource.GetString("MobileContactsSimpleViewNameFormat", new object[0]);
					return string.Format(CultureInfo.InvariantCulture, @string, new object[] { fieldValueAsText, fieldValueAsText2 });
				}
				if (string.IsNullOrEmpty(fieldValueAsText))
				{
					return fieldValueAsText2;
				}
				return fieldValueAsText;
			}
		}

		// Token: 0x1700728B RID: 29323
		// (get) Token: 0x06017C07 RID: 97287 RVA: 0x009039C0 File Offset: 0x00901BC0
		internal SPField FirstNameField
		{
			get
			{
				if (this.m_firstNameField == null && this.View != null)
				{
					string text = "FirstName";
					if (this.View.ViewFields.Exists(text))
					{
						this.m_firstNameField = this.List.Fields.GetFieldByInternalName(text);
					}
				}
				return this.m_firstNameField;
			}
		}

		// Token: 0x1700728C RID: 29324
		// (get) Token: 0x06017C08 RID: 97288 RVA: 0x00903A14 File Offset: 0x00901C14
		internal SPField AdditionalContactInfoField
		{
			get
			{
				if (this.m_additionalContactInfoField == null && this.View != null)
				{
					foreach (object obj in this.View.ViewFields)
					{
						string text = (string)obj;
						if (!string.IsNullOrEmpty(text) && !text.Equals("LinkTitle") && !text.Equals("LinkTitleNoMenu") && !text.Equals("FirstName"))
						{
							SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text);
							if (!SPMobileUtility.IsViewFieldExcluded(fieldByInternalName))
							{
								this.m_additionalContactInfoField = fieldByInternalName;
								break;
							}
						}
					}
				}
				return this.m_additionalContactInfoField;
			}
		}

		// Token: 0x0400F2DB RID: 62171
		private SPField m_firstNameField;

		// Token: 0x0400F2DC RID: 62172
		private SPField m_additionalContactInfoField;
	}
}
