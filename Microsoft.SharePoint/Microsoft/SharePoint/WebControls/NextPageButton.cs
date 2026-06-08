using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233E RID: 9022
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class NextPageButton : FormComponent
	{
		// Token: 0x17006990 RID: 27024
		// (get) Token: 0x06016219 RID: 90649 RVA: 0x00877ABE File Offset: 0x00875CBE
		protected override string DefaultTemplateName
		{
			get
			{
				return "NextPageButton";
			}
		}

		// Token: 0x17006991 RID: 27025
		// (get) Token: 0x0601621A RID: 90650 RVA: 0x00877AC5 File Offset: 0x00875CC5
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006992 RID: 27026
		// (get) Token: 0x0601621B RID: 90651 RVA: 0x00877AC8 File Offset: 0x00875CC8
		internal Button ButtonControl
		{
			get
			{
				if (this.m_nextPageButton == null)
				{
					Button button = (Button)this.TemplateContainer.FindControl("diidIONextPage");
					if (button == null)
					{
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidControlTemplate", new object[] { "NextPageButton" }));
					}
					this.m_nextPageButton = button;
				}
				return this.m_nextPageButton;
			}
		}

		// Token: 0x0601621C RID: 90652 RVA: 0x00877B28 File Offset: 0x00875D28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.List.BaseTemplate == SPListTemplateType.Survey && base.ItemContext.FormContext.NextFieldName != null)
			{
				this.Visible = true;
				if (base.IsClientRenderedForm)
				{
					if (base.ClientFormManager != null)
					{
						base.ClientFormManager.FormControlRequiringPostback = true;
					}
					Button buttonControl = this.ButtonControl;
					if (string.IsNullOrEmpty(buttonControl.OnClientClick) || buttonControl.OnClientClick.IndexOf("SPClientForms", StringComparison.Ordinal) == -1)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("if (SPClientForms.ClientFormManager.SubmitClientForm('");
						stringBuilder.Append(base.ListFormWP.Qualifier);
						stringBuilder.Append("')) return false;");
						Button button = buttonControl;
						button.OnClientClick += stringBuilder.ToString();
						return;
					}
				}
			}
			else
			{
				this.Visible = false;
			}
		}

		// Token: 0x0601621D RID: 90653 RVA: 0x00877C00 File Offset: 0x00875E00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				if (e2.CommandName == "NextPage")
				{
					flag = true;
					this.Page.Validate();
					if (this.Page.IsValid)
					{
						SPItem item = base.ItemContext.Item;
						if (base.ItemContext.FormContext.BranchingFieldName != null)
						{
							foreach (object obj in base.ItemContext.FormContext.FieldControlCollection)
							{
								Control control = (Control)obj;
								if ((control is RadioButtonChoiceField || control is DropDownChoiceField || control is BooleanField) && ((BaseFieldControl)control).Field.InternalName == base.ItemContext.FormContext.BranchingFieldName)
								{
									if (control is RadioButtonChoiceField)
									{
										((RadioButtonChoiceField)control).SetFirstFieldForNextPage();
									}
									else if (control is DropDownChoiceField)
									{
										((DropDownChoiceField)control).SetFirstFieldForNextPage();
									}
									else if (control is BooleanField)
									{
										((BooleanField)control).SetFirstFieldForNextPage();
									}
								}
							}
							SPFieldCollection fields = base.ItemContext.List.Fields;
							int i = 0;
							while (i < fields.Count && !SPUtility.StsCompareStrings(fields[i].InternalName, base.ItemContext.FormContext.BranchingFieldName))
							{
								i++;
							}
							for (i++; i < fields.Count; i++)
							{
								SPField spfield = fields[i];
								if (SPUtility.StsCompareStrings(spfield.InternalName, base.ItemContext.FormContext.NextFieldName))
								{
									break;
								}
								if (!spfield.Hidden && spfield.Type != SPFieldType.Attachments && !spfield.ReadOnlyField && !(spfield is SPFieldPageSeparator))
								{
									item[fields[i].InternalName] = null;
								}
							}
						}
						bool flag2 = false;
						try
						{
							if (base.ControlMode == SPControlMode.New)
							{
								((SPListItem)item).Checkout();
								flag2 = true;
							}
							else
							{
								((SPListItem)item).Update();
								flag2 = true;
							}
						}
						catch (SPListDataValidationException ex)
						{
							SaveButton.HandleListDataValidationException(ex, base.ItemContext);
						}
						if (flag2)
						{
							string text = this.Web.Site.MakeFullUrl(base.ItemContext.List.ParentWebUrl);
							text += "/";
							string text2 = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
							string text3 = 6.ToString(CultureInfo.InvariantCulture);
							string text4 = text;
							text = string.Concat(new string[]
							{
								text4,
								SPUtility.ContextLayoutsFolder,
								"/listform.aspx?ListId=",
								SPHttpUtility.UrlKeyValueEncode(text2),
								"&PageType=",
								text3
							});
							text += "&ID=";
							text += item.ID;
							text += "&FirstField=";
							text += base.ItemContext.FormContext.NextFieldName;
							SPUtility.Redirect(text, SPRedirectFlags.Default, this.Context);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0400E34B RID: 58187
		private Button m_nextPageButton;
	}
}
