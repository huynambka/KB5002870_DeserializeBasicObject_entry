using System;
using System.Collections;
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
	// Token: 0x020022B6 RID: 8886
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RatingScaleField : BaseFieldControl
	{
		// Token: 0x170067CB RID: 26571
		// (get) Token: 0x06015D0A RID: 89354 RVA: 0x0085BC58 File Offset: 0x00859E58
		protected int NumberOfChoices
		{
			get
			{
				if (this.m_numberOfChoices < 0)
				{
					SPFieldRatingScale spfieldRatingScale = (SPFieldRatingScale)this.Field;
					if (spfieldRatingScale != null)
					{
						this.m_numberOfChoices = spfieldRatingScale.Choices.Count;
					}
				}
				return this.m_numberOfChoices;
			}
		}

		// Token: 0x170067CC RID: 26572
		// (get) Token: 0x06015D0B RID: 89355 RVA: 0x0085BC94 File Offset: 0x00859E94
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				SPFieldRatingScale spfieldRatingScale = (SPFieldRatingScale)this.Field;
				if (spfieldRatingScale == null)
				{
					return null;
				}
				SPFieldRatingScaleValue spfieldRatingScaleValue = new SPFieldRatingScaleValue();
				for (int i = 0; i < this.NumberOfChoices; i++)
				{
					for (int j = 0; j < spfieldRatingScale.RangeCount; j++)
					{
						if (this.m_radioButtonCollection[i, j].Checked)
						{
							spfieldRatingScaleValue.Add(spfieldRatingScale.Choices[i], spfieldRatingScale.GridStartNumber + j);
							break;
						}
					}
				}
				return spfieldRatingScaleValue;
			}
		}

		// Token: 0x06015D0C RID: 89356 RVA: 0x0085BD11 File Offset: 0x00859F11
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			this.RenderFieldHelper(output);
			base.RenderValidationMessage(output);
		}

		// Token: 0x06015D0D RID: 89357 RVA: 0x0085BD21 File Offset: 0x00859F21
		protected override void RenderFieldForDisplay(HtmlTextWriter output)
		{
			this.RenderFieldHelper(output);
		}

		// Token: 0x06015D0E RID: 89358 RVA: 0x0085BD2C File Offset: 0x00859F2C
		private void RenderFieldHelper(HtmlTextWriter output)
		{
			SPFieldRatingScale spfieldRatingScale = (SPFieldRatingScale)this.Field;
			if (spfieldRatingScale == null)
			{
				return;
			}
			bool flag = !string.IsNullOrEmpty(spfieldRatingScale.Direction) && !spfieldRatingScale.Direction.Equals("none", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				output.Write("<span dir=\"" + spfieldRatingScale.Direction + "\">");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Height, "95%");
			output.AddAttribute("summary", SPHttpUtility.HtmlEncode(SPResource.GetString("RatingScaleQuestionSummary", new object[0])));
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-verticaldots");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			SPHttpUtility.HtmlEncode(spfieldRatingScale.GridTextRangeLow, output);
			output.Write("&#160;");
			output.RenderEndTag();
			int num = spfieldRatingScale.GridEndNumber - spfieldRatingScale.GridStartNumber - 2;
			for (int i = 0; i < num / 2; i++)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
			if (num % 2 == 1)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			}
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			SPHttpUtility.HtmlEncode(spfieldRatingScale.GridTextRangeAverage, output);
			output.RenderEndTag();
			for (int j = 0; j < num / 2; j++)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			SPHttpUtility.HtmlEncode(spfieldRatingScale.GridTextRangeHigh, output);
			output.RenderEndTag();
			if (!string.IsNullOrEmpty(spfieldRatingScale.GridNAOptionText))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;");
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-verticaldots");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			output.RenderEndTag();
			for (int k = spfieldRatingScale.GridStartNumber; k <= spfieldRatingScale.GridEndNumber; k++)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
				output.RenderBeginTag(HtmlTextWriterTag.Th);
				output.Write(k.ToString(CultureInfo.InvariantCulture));
				output.RenderEndTag();
			}
			if (!string.IsNullOrEmpty(spfieldRatingScale.GridNAOptionText))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
				output.RenderBeginTag(HtmlTextWriterTag.Th);
				SPHttpUtility.HtmlEncode(spfieldRatingScale.GridNAOptionText, output);
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-sectionline");
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Height, "1");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Alt, "");
			output.AddAttribute(HtmlTextWriterAttribute.Src, "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif");
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			for (int l = 0; l < this.NumberOfChoices; l++)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridT1");
				output.AddAttribute(HtmlTextWriterAttribute.Scope, "row");
				output.RenderBeginTag(HtmlTextWriterTag.Th);
				SPHttpUtility.HtmlEncode(spfieldRatingScale.Choices[l], output);
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-verticaldots");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;");
				output.RenderEndTag();
				for (int m = 0; m < spfieldRatingScale.RangeCount; m++)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Align, "center");
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					if (base.ControlMode == SPControlMode.Display)
					{
						output.AddAttribute("onclick", "window.location.reload()", false);
					}
					this.m_radioButtonCollection[l, m].RenderControl(output);
					output.Write("<script type=\"text/javascript\">document.getElementById('");
					output.Write(this.m_radioButtonCollection[l, m].ClientID);
					output.Write("').title='");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(spfieldRatingScale.Choices[l]);
					stringBuilder.Append(" ");
					stringBuilder.Append(SPResource.GetString("RatingScaleValue", new object[0]));
					stringBuilder.Append(" ");
					if (m + spfieldRatingScale.GridStartNumber > spfieldRatingScale.GridEndNumber)
					{
						stringBuilder.Append(spfieldRatingScale.GridNAOptionText);
					}
					else
					{
						stringBuilder.Append((m + spfieldRatingScale.GridStartNumber).ToString(CultureInfo.InvariantCulture));
					}
					output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()));
					output.Write("';</script>");
					output.RenderEndTag();
				}
				output.RenderEndTag();
			}
			output.RenderEndTag();
			if (flag)
			{
				output.Write("</span>");
			}
		}

		// Token: 0x06015D0F RID: 89359 RVA: 0x0085C2A4 File Offset: 0x0085A4A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (this.Field.Required && (this.Value as SPFieldRatingScaleValue).Count != this.NumberOfChoices)
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				base.IsValid = false;
			}
		}

		// Token: 0x06015D10 RID: 89360 RVA: 0x0085C30B File Offset: 0x0085A50B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_radioButtonCollection[0, 0] != null)
			{
				this.m_radioButtonCollection[0, 0].Focus();
			}
		}

		// Token: 0x06015D11 RID: 89361 RVA: 0x0085C340 File Offset: 0x0085A540
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldRatingScale spfieldRatingScale = (SPFieldRatingScale)this.Field;
			if (spfieldRatingScale == null)
			{
				return;
			}
			this.Controls.Clear();
			this.m_radioButtonCollection = new RadioButton[this.NumberOfChoices, spfieldRatingScale.RangeCount];
			SPFieldRatingScaleValue spfieldRatingScaleValue;
			if (this.ItemFieldValue == null)
			{
				spfieldRatingScaleValue = new SPFieldRatingScaleValue();
			}
			else if (this.ItemFieldValue is string)
			{
				spfieldRatingScaleValue = new SPFieldRatingScaleValue((string)this.ItemFieldValue);
			}
			else
			{
				if (!(this.ItemFieldValue is SPFieldRatingScaleValue))
				{
					throw new ArgumentException();
				}
				spfieldRatingScaleValue = (SPFieldRatingScaleValue)this.ItemFieldValue;
			}
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			for (int i = 0; i < spfieldRatingScaleValue.Count; i++)
			{
				int num = spfieldRatingScaleValue[i].IndexOf(";#");
				arrayList.Add(spfieldRatingScaleValue[i].Substring(0, num));
				arrayList2.Add(spfieldRatingScaleValue[i].Substring(num + 2));
			}
			for (int i = 0; i < this.NumberOfChoices; i++)
			{
				string text = spfieldRatingScale.Choices[i];
				bool flag = false;
				int num2 = -999;
				for (int j = 0; j < arrayList.Count; j++)
				{
					if ((string)arrayList[j] == text)
					{
						num2 = Convert.ToInt32(arrayList2[j], CultureInfo.InvariantCulture);
						arrayList.RemoveAt(j);
						arrayList2.RemoveAt(j);
					}
				}
				for (int k = 0; k < spfieldRatingScale.RangeCount; k++)
				{
					RadioButton radioButton = new RadioButton();
					radioButton.GroupName = "RadioButtons:" + i.ToString(CultureInfo.InvariantCulture);
					radioButton.TabIndex = this.TabIndex;
					if (!flag && num2 == k + spfieldRatingScale.GridStartNumber)
					{
						radioButton.Checked = true;
						flag = true;
					}
					this.Controls.Add(radioButton);
					this.m_radioButtonCollection[i, k] = radioButton;
				}
			}
		}

		// Token: 0x0400E062 RID: 57442
		private RadioButton[,] m_radioButtonCollection;

		// Token: 0x0400E063 RID: 57443
		private int m_numberOfChoices = -1;
	}
}
