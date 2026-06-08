using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02002FD5 RID: 12245
	internal sealed class WhatsNewToolPart : FrameworkClassesToolPart
	{
		// Token: 0x0601DA37 RID: 121399 RVA: 0x00A37406 File Offset: 0x00A35606
		public WhatsNewToolPart()
		{
			this.Title = WebPartPageResource.GetString("WhatsNewToolPartCaption");
		}

		// Token: 0x0601DA38 RID: 121400 RVA: 0x00A37420 File Offset: 0x00A35620
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			WhatsNewWebPart whatsNewWebPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
			this.toolpartCtrl = new WhatsNewToolPartControl();
			this.Controls.Add(this.toolpartCtrl);
			TextBox textBox = (TextBox)this.toolpartCtrl.TemplateContainer.FindControl("DataMaxDaysRetrieve");
			if (textBox != null)
			{
				textBox.Text = whatsNewWebPart.MaxDaysRetrieve.ToString(CultureInfo.InvariantCulture);
			}
			textBox = (TextBox)this.toolpartCtrl.TemplateContainer.FindControl("DataMaxPersonal");
			if (textBox != null)
			{
				textBox.Text = whatsNewWebPart.NumItemsPerson.ToString(CultureInfo.InvariantCulture);
			}
			textBox = (TextBox)this.toolpartCtrl.TemplateContainer.FindControl("DataMaxShared");
			if (textBox != null)
			{
				textBox.Text = whatsNewWebPart.NumItemsShared.ToString(CultureInfo.InvariantCulture);
			}
			CheckBox checkBox = (CheckBox)this.toolpartCtrl.TemplateContainer.FindControl("ShowDetails");
			if (checkBox != null)
			{
				checkBox.Checked = whatsNewWebPart.ShowDetails;
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(WhatsNewToolPart), "WhatsNewListFieldItems", this.GetListFieldsJSON());
			base.CreateChildControls();
		}

		// Token: 0x0601DA39 RID: 121401 RVA: 0x00A37554 File Offset: 0x00A35754
		private string GetInitScript()
		{
			WhatsNewWebPart whatsNewWebPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
			WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web, whatsNewWebPart.TargetConfig);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (document.getElementById('wnwp_lists_table') != undefined){");
			if (whatsNewTargetConfig.Count != 0)
			{
				for (int i = 0; i < whatsNewTargetConfig.Count; i++)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "wnwp_setup_item({0});", new object[] { whatsNewTargetConfig.GetLine(i) }));
				}
			}
			else
			{
				stringBuilder.Append("wnwp_setup_item('','');");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA3A RID: 121402 RVA: 0x00A375FC File Offset: 0x00A357FC
		private string GetListFieldsJSON()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			stringBuilder.Append("var wnwp_fieldlistdic = [");
			foreach (object obj in base.Web.Lists)
			{
				SPList splist = (SPList)obj;
				if (!splist.Hidden && splist.BaseTemplate != SPListTemplateType.Survey)
				{
					SPField fieldByInternalName = splist.Fields.GetFieldByInternalName("Modified", false);
					if (fieldByInternalName != null && fieldByInternalName.Indexed)
					{
						string text = null;
						string text2 = null;
						StringBuilder stringBuilder2 = new StringBuilder("[");
						foreach (object obj2 in splist.Fields)
						{
							SPField spfield = (SPField)obj2;
							if (!spfield.Hidden && (spfield.Type == SPFieldType.User || (splist.BaseTemplate == SPListTemplateType.CallTrack && spfield.InternalName == "V4CallTo") || (splist.BaseTemplate == SPListTemplateType.Circulation && spfield.InternalName == "V4SendTo")))
							{
								string text3 = Utility.FakeHTMLEllipsis(spfield.Title, 25);
								string internalName;
								if ((internalName = spfield.InternalName) != null)
								{
									if (internalName == "ExpandedCallTo")
									{
										continue;
									}
									if (internalName == "Editor")
									{
										text2 = text3;
										continue;
									}
									if (internalName == "Author")
									{
										text = text3;
										continue;
									}
								}
								stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[]
								{
									SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
									spfield.InternalName
								}));
								stringBuilder2.Append(',');
							}
						}
						if (text != null)
						{
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[]
							{
								SPHttpUtility.HtmlEncode(text),
								"Author"
							}));
							stringBuilder2.Append(',');
						}
						if (text2 != null)
						{
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[]
							{
								SPHttpUtility.HtmlEncode(text2),
								"Editor"
							}));
							stringBuilder2.Append(',');
						}
						if (stringBuilder2.Length > 1)
						{
							stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
						}
						stringBuilder2.Append("]");
						if (num++ > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"GUID\":\"{1}\",\"FLD\":{2}}}", new object[]
						{
							SPHttpUtility.EcmaScriptStringLiteralEncode(Utility.FakeHTMLEllipsis(splist.Title, 25)),
							splist.ID.ToString("D"),
							stringBuilder2.ToString()
						}));
					}
				}
			}
			stringBuilder.Append("];");
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA3B RID: 121403 RVA: 0x00A37948 File Offset: 0x00A35B48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(WhatsNewToolPart), "WhatsNewSettingsStartup", this.GetInitScript());
		}

		// Token: 0x0601DA3C RID: 121404 RVA: 0x00A379A4 File Offset: 0x00A35BA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void ApplyChanges()
		{
			WhatsNewWebPart webPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
			NameValueCollection @params = this.Context.Request.Params;
			string text = @params.Get("wnwp_lists_numitems");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web);
			int num = int.Parse(text, NumberFormatInfo.InvariantInfo);
			int num2 = 1;
			while (num2 <= num && num2 < 1000)
			{
				whatsNewTargetConfig.Add(@params.Get("wnwp_list_" + num2), @params.Get("wnwp_filter_field_" + num2));
				num2++;
			}
			webPart.TargetConfig = whatsNewTargetConfig.GetConfig();
			bool flag = false;
			flag |= this.TryConsumeValue(delegate(int value)
			{
				webPart.NumItemsPerson = value;
			}, "DataMaxPersonal", "InvalidPersonal");
			flag |= this.TryConsumeValue(delegate(int value)
			{
				webPart.NumItemsShared = value;
			}, "DataMaxShared", "InvalidShared");
			flag |= this.TryConsumeValue(delegate(int value)
			{
				webPart.MaxDaysRetrieve = value;
			}, "DataMaxDaysRetrieve", "InvalidDaysMax");
			if (flag)
			{
				throw new WebPartPageUserException();
			}
			CheckBox checkBox = (CheckBox)this.toolpartCtrl.TemplateContainer.FindControl("ShowDetails");
			webPart.ShowDetails = checkBox.Checked;
		}

		// Token: 0x0601DA3D RID: 121405 RVA: 0x00A37B10 File Offset: 0x00A35D10
		private bool TryConsumeValue(WhatsNewToolPart.ConsumeValueDelegate func, string controlID, string errorLabelID)
		{
			TextBox textBox = (TextBox)this.toolpartCtrl.TemplateContainer.FindControl(controlID);
			bool flag = false;
			try
			{
				int num = int.Parse(textBox.Text, NumberFormatInfo.InvariantInfo);
				func(num);
			}
			catch (FormatException)
			{
				flag = true;
			}
			catch (WebPartPageUserException)
			{
				flag = true;
			}
			Control control = this.toolpartCtrl.TemplateContainer.FindControl(errorLabelID);
			Control control2 = this.toolpartCtrl.TemplateContainer.FindControl(errorLabelID + "Div");
			control.Visible = flag;
			control2.Visible = flag;
			return flag;
		}

		// Token: 0x04018C9A RID: 101530
		private const string ID_DataMaxDaysRetrieve = "DataMaxDaysRetrieve";

		// Token: 0x04018C9B RID: 101531
		private const string ID_DataMaxPersonal = "DataMaxPersonal";

		// Token: 0x04018C9C RID: 101532
		private const string ID_DataMaxShared = "DataMaxShared";

		// Token: 0x04018C9D RID: 101533
		private const string ID_ShowDetails = "ShowDetails";

		// Token: 0x04018C9E RID: 101534
		private const string ID_InvalidDaysMax = "InvalidDaysMax";

		// Token: 0x04018C9F RID: 101535
		private const string ID_InvalidPersonal = "InvalidPersonal";

		// Token: 0x04018CA0 RID: 101536
		private const string ID_InvalidShared = "InvalidShared";

		// Token: 0x04018CA1 RID: 101537
		private const string PARAM_NUMITEMS = "wnwp_lists_numitems";

		// Token: 0x04018CA2 RID: 101538
		private const string PARAM_LIST = "wnwp_list_";

		// Token: 0x04018CA3 RID: 101539
		private const string PARAM_FIELD = "wnwp_filter_field_";

		// Token: 0x04018CA4 RID: 101540
		private const string LISTITEM = "{{\"DN\":\"{0}\",\"GUID\":\"{1}\",\"FLD\":{2}}}";

		// Token: 0x04018CA5 RID: 101541
		private const string FIELDITEM = "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}";

		// Token: 0x04018CA6 RID: 101542
		private WhatsNewToolPartControl toolpartCtrl;

		// Token: 0x02002FD6 RID: 12246
		// (Invoke) Token: 0x0601DA3F RID: 121407
		private delegate void ConsumeValueDelegate(int value);
	}
}
