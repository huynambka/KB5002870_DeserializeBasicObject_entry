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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RatingScaleField : BaseFieldControl
{
	private RadioButton[,] m_radioButtonCollection;

	private int m_numberOfChoices = -1;

	protected int NumberOfChoices
	{
		get
		{
			if (m_numberOfChoices < 0)
			{
				SPFieldRatingScale sPFieldRatingScale = (SPFieldRatingScale)Field;
				if (sPFieldRatingScale != null)
				{
					m_numberOfChoices = sPFieldRatingScale.Choices.Count;
				}
			}
			return m_numberOfChoices;
		}
	}

	public override object Value
	{
		get
		{
			EnsureChildControls();
			SPFieldRatingScale sPFieldRatingScale = (SPFieldRatingScale)Field;
			if (sPFieldRatingScale == null)
			{
				return null;
			}
			SPFieldRatingScaleValue sPFieldRatingScaleValue = new SPFieldRatingScaleValue();
			for (int i = 0; i < NumberOfChoices; i++)
			{
				for (int j = 0; j < sPFieldRatingScale.RangeCount; j++)
				{
					if (m_radioButtonCollection[i, j].Checked)
					{
						sPFieldRatingScaleValue.Add(sPFieldRatingScale.Choices[i], sPFieldRatingScale.GridStartNumber + j);
						break;
					}
				}
			}
			return sPFieldRatingScaleValue;
		}
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		RenderFieldHelper(output);
		base.RenderValidationMessage(output);
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		RenderFieldHelper(output);
	}

	private void RenderFieldHelper(HtmlTextWriter output)
	{
		SPFieldRatingScale sPFieldRatingScale = (SPFieldRatingScale)Field;
		if (sPFieldRatingScale == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(sPFieldRatingScale.Direction) && !sPFieldRatingScale.Direction.Equals("none", StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			output.Write("<span dir=\"" + sPFieldRatingScale.Direction + "\">");
		}
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Height, "95%");
		output.AddAttribute("summary", SPHttpUtility.HtmlEncode(SPResource.GetString("RatingScaleQuestionSummary")));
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
		SPHttpUtility.HtmlEncode(sPFieldRatingScale.GridTextRangeLow, output);
		output.Write("&#160;");
		output.RenderEndTag();
		int num = sPFieldRatingScale.GridEndNumber - sPFieldRatingScale.GridStartNumber - 2;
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
		SPHttpUtility.HtmlEncode(sPFieldRatingScale.GridTextRangeAverage, output);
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
		SPHttpUtility.HtmlEncode(sPFieldRatingScale.GridTextRangeHigh, output);
		output.RenderEndTag();
		if (!string.IsNullOrEmpty(sPFieldRatingScale.GridNAOptionText))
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
		for (int k = sPFieldRatingScale.GridStartNumber; k <= sPFieldRatingScale.GridEndNumber; k++)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			output.Write(k.ToString(CultureInfo.InvariantCulture));
			output.RenderEndTag();
		}
		if (!string.IsNullOrEmpty(sPFieldRatingScale.GridNAOptionText))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridCol");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			SPHttpUtility.HtmlEncode(sPFieldRatingScale.GridNAOptionText, output);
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
		for (int l = 0; l < NumberOfChoices; l++)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gridT1");
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "row");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			SPHttpUtility.HtmlEncode(sPFieldRatingScale.Choices[l], output);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-verticaldots");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&#160;");
			output.RenderEndTag();
			for (int m = 0; m < sPFieldRatingScale.RangeCount; m++)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "center");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				if (base.ControlMode == SPControlMode.Display)
				{
					output.AddAttribute("onclick", "window.location.reload()", fEndode: false);
				}
				m_radioButtonCollection[l, m].RenderControl(output);
				output.Write("<script type=\"text/javascript\">document.getElementById('");
				output.Write(m_radioButtonCollection[l, m].ClientID);
				output.Write("').title='");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(sPFieldRatingScale.Choices[l]);
				stringBuilder.Append(" ");
				stringBuilder.Append(SPResource.GetString("RatingScaleValue"));
				stringBuilder.Append(" ");
				if (m + sPFieldRatingScale.GridStartNumber > sPFieldRatingScale.GridEndNumber)
				{
					stringBuilder.Append(sPFieldRatingScale.GridNAOptionText);
				}
				else
				{
					stringBuilder.Append((m + sPFieldRatingScale.GridStartNumber).ToString(CultureInfo.InvariantCulture));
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (Field.Required && (Value as SPFieldRatingScaleValue).Count != NumberOfChoices)
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField");
				base.IsValid = false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_radioButtonCollection[0, 0] != null)
			{
				m_radioButtonCollection[0, 0].Focus();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldRatingScale sPFieldRatingScale = (SPFieldRatingScale)Field;
		if (sPFieldRatingScale == null)
		{
			return;
		}
		Controls.Clear();
		m_radioButtonCollection = new RadioButton[NumberOfChoices, sPFieldRatingScale.RangeCount];
		SPFieldRatingScaleValue sPFieldRatingScaleValue;
		if (ItemFieldValue == null)
		{
			sPFieldRatingScaleValue = new SPFieldRatingScaleValue();
		}
		else if (ItemFieldValue is string)
		{
			sPFieldRatingScaleValue = new SPFieldRatingScaleValue((string)ItemFieldValue);
		}
		else
		{
			if (!(ItemFieldValue is SPFieldRatingScaleValue))
			{
				throw new ArgumentException();
			}
			sPFieldRatingScaleValue = (SPFieldRatingScaleValue)ItemFieldValue;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		for (int i = 0; i < sPFieldRatingScaleValue.Count; i++)
		{
			int num = sPFieldRatingScaleValue[i].IndexOf(";#");
			arrayList.Add(sPFieldRatingScaleValue[i].Substring(0, num));
			arrayList2.Add(sPFieldRatingScaleValue[i].Substring(num + 2));
		}
		for (int i = 0; i < NumberOfChoices; i++)
		{
			string text = sPFieldRatingScale.Choices[i];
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
			for (int k = 0; k < sPFieldRatingScale.RangeCount; k++)
			{
				RadioButton radioButton = new RadioButton();
				radioButton.GroupName = "RadioButtons:" + i.ToString(CultureInfo.InvariantCulture);
				radioButton.TabIndex = TabIndex;
				if (!flag && num2 == k + sPFieldRatingScale.GridStartNumber)
				{
					radioButton.Checked = true;
					flag = true;
				}
				Controls.Add(radioButton);
				m_radioButtonCollection[i, k] = radioButton;
			}
		}
	}
}
