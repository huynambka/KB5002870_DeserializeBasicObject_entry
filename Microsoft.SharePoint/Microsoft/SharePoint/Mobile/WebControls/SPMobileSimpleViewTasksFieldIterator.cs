using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200257E RID: 9598
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSimpleViewTasksFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x170070C2 RID: 28866
		// (get) Token: 0x060177FB RID: 96251 RVA: 0x008F3EF9 File Offset: 0x008F20F9
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileSimpleViewTasksFieldIterator";
			}
		}

		// Token: 0x060177FC RID: 96252 RVA: 0x008F3F00 File Offset: 0x008F2100
		protected override void CreateChildControlsForListView()
		{
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("FileLeafRef", false);
			if (fieldByInternalName != null)
			{
				base.InstantiateFormField(fieldByInternalName);
			}
		}

		// Token: 0x060177FD RID: 96253 RVA: 0x008F3F30 File Offset: 0x008F2130
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, Convert.ToString(this.ItemId, CultureInfo.CurrentCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			this.RenderTaskCompleteCheckbox(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetItemUrl());
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(this.ListItem.Title));
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(this.GetInformationText()));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-align:center");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-rteThemeForeColor-5-0 mb-list-icon");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "font-size:20px");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			string childTasksText = this.GetChildTasksText();
			writer.Write(SPHttpUtility.HtmlEncode(childTasksText));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-align:center");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetChildUrl());
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon mb-list-1tier");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "font-family: Arial");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
			{
				writer.Write(SPHttpUtility.HtmlEncode("<"));
			}
			else
			{
				writer.Write(SPHttpUtility.HtmlEncode(">"));
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x060177FE RID: 96254 RVA: 0x008F411C File Offset: 0x008F231C
		private void RenderTaskCompleteCheckbox(HtmlTextWriter writer)
		{
			if (this.AllColumnsItem.Fields.ContainsField("PercentComplete"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon");
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
				if (!this.List.ReadOnlyUI && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "ToggleComplete(this, '" + this.ListItem.ID.ToString(CultureInfo.InvariantCulture) + "')");
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "true");
				}
				if (this.IsTaskCompleted())
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Checked, "true");
				}
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "20px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "20px");
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x060177FF RID: 96255 RVA: 0x008F420F File Offset: 0x008F240F
		private string GetItemUrl()
		{
			return SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
		}

		// Token: 0x06017800 RID: 96256 RVA: 0x008F4228 File Offset: 0x008F2428
		private bool IsTaskCompleted()
		{
			double num = (double)(this.AllColumnsItem["PercentComplete"] ?? 0.0);
			return num == 1.0;
		}

		// Token: 0x06017801 RID: 96257 RVA: 0x008F426C File Offset: 0x008F246C
		private string GetChildUrl()
		{
			return SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, new KeyValuePair<string, string>[]
			{
				new KeyValuePair<string, string>("ParentId", this.ListItem.ID.ToString(CultureInfo.InvariantCulture)),
				new KeyValuePair<string, string>("PageFirstRow", null)
			});
		}

		// Token: 0x06017802 RID: 96258 RVA: 0x008F42D0 File Offset: 0x008F24D0
		private string GetChildTasksText()
		{
			SPMobileListItemIteratorTask spmobileListItemIteratorTask = null;
			Control control = this.Parent;
			while (spmobileListItemIteratorTask == null && control != null)
			{
				spmobileListItemIteratorTask = control as SPMobileListItemIteratorTask;
				control = control.Parent;
			}
			if (spmobileListItemIteratorTask == null)
			{
				ULS.SendTraceTag(2361441U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMobileListItemIteratorTask not found", new object[0]);
				return string.Empty;
			}
			int childCount = spmobileListItemIteratorTask.GetChildCount(this.ListItem.ID);
			if (childCount > 0)
			{
				return string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:core,Task_SubtasksQtd", null, this.Web.Language), new object[] { childCount });
			}
			return string.Empty;
		}

		// Token: 0x06017803 RID: 96259 RVA: 0x008F4380 File Offset: 0x008F2580
		private string GetInformationText()
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,Task_Due", null, this.Web.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Yesterday", null, this.Web.Language);
			string localizedString3 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Tomorrow", null, this.Web.Language);
			string localizedString4 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Today", null, this.Web.Language);
			string localizedString5 = SPUtility.GetLocalizedString("$Resources:core,Task_By", null, this.Web.Language);
			string text = string.Empty;
			if (this.AllColumnsItem.Fields.ContainsField("DueDate"))
			{
				DateTime? dateTime = (DateTime?)this.AllColumnsItem["DueDate"];
				if (dateTime != null)
				{
					DateTime date = dateTime.Value.Date;
					DateTime date2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date;
					int num = (int)Math.Floor(date.Subtract(date2).TotalDays);
					if (num == 0)
					{
						text = localizedString4;
					}
					else if (num == 1)
					{
						text = localizedString3;
					}
					else if (num == -1)
					{
						text = localizedString2;
					}
					else
					{
						try
						{
							text = string.Format(CultureInfo.InvariantCulture, localizedString, new object[] { dateTime.Value.ToString("d", CultureInfo.CurrentCulture) });
						}
						catch (ArgumentException)
						{
						}
					}
				}
			}
			string text2 = string.Empty;
			if (this.AllColumnsItem.Fields.ContainsField("AssignedTo"))
			{
				SPFieldUserValueCollection spfieldUserValueCollection = this.AllColumnsItem["AssignedTo"] as SPFieldUserValueCollection;
				if (spfieldUserValueCollection != null && spfieldUserValueCollection.Count != 0)
				{
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					string text3 = " " + localizedString5;
					object[] array = new object[1];
					array[0] = spfieldUserValueCollection.Select<SPFieldUserValue, string>((SPFieldUserValue user) => user.LookupValue).Aggregate<string>((string aggregate, string user) => aggregate + ", " + user);
					text2 = string.Format(invariantCulture, text3, array);
				}
			}
			return text + text2;
		}

		// Token: 0x170070C3 RID: 28867
		// (get) Token: 0x06017804 RID: 96260 RVA: 0x008F45B8 File Offset: 0x008F27B8
		private SPListItem AllColumnsItem
		{
			get
			{
				if (this._allColumnsItem == null)
				{
					this._allColumnsItem = this.List.GetItemById(this.ListItem.ID);
				}
				return this._allColumnsItem;
			}
		}

		// Token: 0x0400F203 RID: 61955
		private SPListItem _allColumnsItem;
	}
}
