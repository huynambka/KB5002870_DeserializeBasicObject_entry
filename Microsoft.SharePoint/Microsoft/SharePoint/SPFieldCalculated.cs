using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E9 RID: 5097
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldCalculated", ServerTypeId = "{F9EE4627-2914-46cd-806A-4921F96A0C72}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldCalculated : SPField
	{
		// Token: 0x0600CB98 RID: 52120 RVA: 0x005184F9 File Offset: 0x005166F9
		internal SPFieldCalculated(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003D7C RID: 15740
		// (get) Token: 0x0600CB99 RID: 52121 RVA: 0x00518504 File Offset: 0x00516704
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CalculatedField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003D7D RID: 15741
		// (get) Token: 0x0600CB9A RID: 52122 RVA: 0x00518524 File Offset: 0x00516724
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileCalculatedField();
			}
		}

		// Token: 0x17003D7E RID: 15742
		// (get) Token: 0x0600CB9B RID: 52123 RVA: 0x0051852B File Offset: 0x0051672B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileCalculatedField();
			}
		}

		// Token: 0x17003D7F RID: 15743
		// (get) Token: 0x0600CB9C RID: 52124 RVA: 0x00518532 File Offset: 0x00516732
		internal string ReferencedFieldsSchema
		{
			get
			{
				return this.ReferencedFieldsSchemaFromListFields(null);
			}
		}

		// Token: 0x0600CB9D RID: 52125 RVA: 0x0051853C File Offset: 0x0051673C
		internal string ReferencedFieldsSchemaFromListFields(SPFieldCollection fldsList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Fields>");
			SPFieldCollection availableFields = base.Fields.Web.AvailableFields;
			if (base.FieldReferences == null)
			{
				return null;
			}
			int num = 0;
			IList<Guid> list = null;
			if (fldsList != null)
			{
				list = base.FieldRefIds;
			}
			foreach (string text in base.FieldReferences)
			{
				SPField spfield = null;
				if (list != null && list.Count > num)
				{
					spfield = fldsList.GetFieldById(list[num], false);
				}
				if (spfield == null)
				{
					spfield = availableFields.GetFieldByInternalName(text, false);
				}
				if (spfield != null)
				{
					if (spfield.InternalName == text)
					{
						stringBuilder.Append(spfield.SchemaXml);
					}
					else
					{
						string internalName = spfield.InternalName;
						spfield.SetFieldAttributeValue("Name", text);
						stringBuilder.Append(spfield.SchemaXml);
						spfield.SetFieldAttributeValue("Name", internalName);
					}
				}
				num++;
			}
			stringBuilder.Append("</Fields>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600CB9E RID: 52126 RVA: 0x0051864C File Offset: 0x0051684C
		internal string DisplayFormulaFromListFields(SPFieldCollection flds)
		{
			string text = null;
			XmlNode nodeFromXmlDom = base.GetNodeFromXmlDom("Formula");
			base.GetNodeFromXmlDom("FieldRefs");
			if (nodeFromXmlDom != null)
			{
				text = SPGlobal.HtmlDecode(nodeFromXmlDom.InnerText);
				if (text != null)
				{
					SPWeb web = base.Fields.Web;
					string text2 = null;
					string text3 = null;
					if (base.Fields.List != null)
					{
						text3 = base.Fields.List.InternalName;
					}
					else
					{
						text2 = this.ReferencedFieldsSchemaFromListFields(flds);
					}
					if (text3 == null)
					{
						if (text2 == null)
						{
							return text;
						}
					}
					try
					{
						text = web.Request.CallCalcEngine(1, web.Url, text3, text, text2);
					}
					catch (SPException)
					{
					}
				}
			}
			return text;
		}

		// Token: 0x17003D80 RID: 15744
		// (get) Token: 0x0600CB9F RID: 52127 RVA: 0x005186F4 File Offset: 0x005168F4
		// (set) Token: 0x0600CBA0 RID: 52128 RVA: 0x005186FD File Offset: 0x005168FD
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		public string Formula
		{
			get
			{
				return this.DisplayFormulaFromListFields(null);
			}
			set
			{
				base.SetInnerXmlForNode("Formula", SPHttpUtility.XmlValueEncode(value));
			}
		}

		// Token: 0x0600CBA1 RID: 52129 RVA: 0x00518714 File Offset: 0x00516914
		private static int CountSubstring(string str, string substr)
		{
			int num = 0;
			int i = 0;
			while (i >= 0)
			{
				i = str.IndexOf(substr, i);
				if (i >= 0)
				{
					num++;
					i += substr.Length;
				}
			}
			return num;
		}

		// Token: 0x0600CBA2 RID: 52130 RVA: 0x00518748 File Offset: 0x00516948
		internal static void CheckFormulaForTemplate(SPWeb web, XmlDocument xd, XmlElement xroot)
		{
			XmlElement xmlElement = xroot.SelectSingleNode("Formula") as XmlElement;
			XmlNode xmlNode = xroot.SelectSingleNode("FieldRefs");
			if (xmlElement != null && xmlNode == null)
			{
				string innerText = xmlElement.InnerText;
				List<Guid> list = new List<Guid>();
				string text = SPField.ParseFormula(web, innerText, list, null);
				string formulaBadColumnNameToken = SPField.GetFormulaBadColumnNameToken(web);
				int num = SPFieldCalculated.CountSubstring(innerText, formulaBadColumnNameToken);
				string text2 = web.Request.CallCalcEngine(0, web.Url, null, innerText, text);
				if (string.IsNullOrEmpty(text2) || SPFieldCalculated.CountSubstring(text2, formulaBadColumnNameToken) > num)
				{
					text2 = web.Request.CallCalcEngine(2, web.Url, null, innerText, xroot.GetAttribute("DisplayName"));
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = innerText;
				}
				xmlElement.InnerText = text2;
				xmlNode = xd.CreateElement("FieldRefs");
				foreach (Guid guid in list)
				{
					SPField spfield = web.AvailableFields[guid];
					XmlElement xmlElement2 = xd.CreateElement("FieldRef");
					xmlElement2.SetAttribute("Name", spfield.InternalName);
					xmlElement2.SetAttribute("ID", spfield.Id.ToString("b"));
					xmlNode.AppendChild(xmlElement2);
				}
				if (list.Count > 0)
				{
					xroot.InsertAfter(xmlNode, xmlElement);
				}
			}
		}

		// Token: 0x0600CBA3 RID: 52131 RVA: 0x005188C0 File Offset: 0x00516AC0
		internal static string GetCalcLibErrorString(string strErrorCode)
		{
			switch (strErrorCode)
			{
			case "0":
				return SPResource.GetString("CalcLibErrorDiv0", new object[0]);
			case "1":
				return SPResource.GetString("CalcLibErrorValue", new object[0]);
			case "3":
				return SPResource.GetString("CalcLibErrorNull", new object[0]);
			case "4":
				return SPResource.GetString("CalcLibErrorCirc", new object[0]);
			case "5":
				return SPResource.GetString("CalcLibErrorNum", new object[0]);
			case "6":
				return SPResource.GetString("CalcLibErrorRef", new object[0]);
			case "7":
				return SPResource.GetString("CalcLibErrorNA", new object[0]);
			}
			return SPResource.GetString("CalcLibErrorName", new object[0]);
		}

		// Token: 0x17003D81 RID: 15745
		// (get) Token: 0x0600CBA4 RID: 52132 RVA: 0x005189FB File Offset: 0x00516BFB
		// (set) Token: 0x0600CBA5 RID: 52133 RVA: 0x00518A03 File Offset: 0x00516C03
		[Obsolete("This property is no longer supported and will be removed in a future release. Use CurrencyLocaleId as an alternative.")]
		public SPCurrencyFieldFormats Currency
		{
			get
			{
				return (SPCurrencyFieldFormats)this.CurrencyLocaleId;
			}
			set
			{
				this.CurrencyLocaleId = (int)value;
			}
		}

		// Token: 0x17003D82 RID: 15746
		// (get) Token: 0x0600CBA6 RID: 52134 RVA: 0x00518A0C File Offset: 0x00516C0C
		// (set) Token: 0x0600CBA7 RID: 52135 RVA: 0x00518A3C File Offset: 0x00516C3C
		[ClientCallable]
		public int CurrencyLocaleId
		{
			get
			{
				SPWeb web = base.Fields.Web;
				int num;
				if (base.GetFieldIntValue("LCID", out num))
				{
					return num;
				}
				return web.CurrencyLocaleID;
			}
			set
			{
				base.SetFieldAttributeValue("LCID", Convert.ToString(value, CultureInfo.InvariantCulture));
				this.m_nfi = null;
			}
		}

		// Token: 0x17003D83 RID: 15747
		// (get) Token: 0x0600CBA8 RID: 52136 RVA: 0x00518A5C File Offset: 0x00516C5C
		[ClientCallable(Name = "DisplayFormat", IsBeta = true)]
		internal int DisplayFormat_client
		{
			get
			{
				return (int)this.DisplayFormat;
			}
		}

		// Token: 0x17003D84 RID: 15748
		// (get) Token: 0x0600CBA9 RID: 52137 RVA: 0x00518A64 File Offset: 0x00516C64
		// (set) Token: 0x0600CBAA RID: 52138 RVA: 0x00518A95 File Offset: 0x00516C95
		public SPNumberFormatTypes DisplayFormat
		{
			get
			{
				if (base.HasExternalDataSource)
				{
					return SPNumberFormatTypes.Automatic;
				}
				int num;
				if (base.GetFieldIntValue("Decimals", out num) || num >= -1 || num <= 5)
				{
					return (SPNumberFormatTypes)num;
				}
				return SPNumberFormatTypes.Automatic;
			}
			set
			{
				if (value <= SPNumberFormatTypes.Automatic || value > SPNumberFormatTypes.FiveDecimals)
				{
					base.RemoveFieldAttributeValue("Decimals");
					return;
				}
				base.SetFieldIntValue("Decimals", (int)value);
			}
		}

		// Token: 0x17003D85 RID: 15749
		// (get) Token: 0x0600CBAB RID: 52139 RVA: 0x00518ABC File Offset: 0x00516CBC
		// (set) Token: 0x0600CBAC RID: 52140 RVA: 0x00518AE4 File Offset: 0x00516CE4
		[ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.ConditionalExpressionTrue, Expression = "{0} == FieldType.Text || {0} == FieldType.Number || {0} == FieldType.Integer || {0} == FieldType.Currency || {0} == FieldType.Boolean || {0} == FieldType.DateTime", Value = "It MUST be FieldType.Text or FieldType.Number or FieldType.Integer or FieldType.Currency or FieldType.Boolean or FieldType.DateTime")]
		[ClientCallable]
		public SPFieldType OutputType
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("ResultType", 25);
				if (fieldAttributeValue == null)
				{
					return SPFieldType.Text;
				}
				return SPField.GetFieldType(fieldAttributeValue);
			}
			set
			{
				if (value == SPFieldType.Text || value == SPFieldType.Number || value == SPFieldType.Integer || value == SPFieldType.Currency || value == SPFieldType.Boolean || value == SPFieldType.DateTime)
				{
					base.SetFieldAttributeValue("ResultType", Enum.GetName(SPFieldType.Invalid.GetType(), value));
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17003D86 RID: 15750
		// (get) Token: 0x0600CBAD RID: 52141 RVA: 0x00518B33 File Offset: 0x00516D33
		// (set) Token: 0x0600CBAE RID: 52142 RVA: 0x00518B4C File Offset: 0x00516D4C
		[ClientCallable]
		public virtual bool ShowAsPercentage
		{
			get
			{
				return this.OutputType == SPFieldType.Number && base.GetFieldBoolValue("Percentage");
			}
			set
			{
				if (this.OutputType != SPFieldType.Number)
				{
					throw new ArgumentOutOfRangeException();
				}
				base.SetFieldBoolValue("Percentage", value);
			}
		}

		// Token: 0x17003D87 RID: 15751
		// (get) Token: 0x0600CBAF RID: 52143 RVA: 0x00518B6C File Offset: 0x00516D6C
		// (set) Token: 0x0600CBB0 RID: 52144 RVA: 0x00518BA1 File Offset: 0x00516DA1
		[ClientCallable]
		public SPDateTimeFieldFormatType DateFormat
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("Format", 16);
				if (fieldAttributeValue != null)
				{
					return (SPDateTimeFieldFormatType)Enum.Parse(typeof(SPDateTimeFieldFormatType), fieldAttributeValue);
				}
				return SPDateTimeFieldFormatType.DateOnly;
			}
			set
			{
				base.SetFieldAttributeValue("Format", Enum.GetName(SPDateTimeFieldFormatType.DateOnly.GetType(), value));
			}
		}

		// Token: 0x17003D88 RID: 15752
		// (get) Token: 0x0600CBB1 RID: 52145 RVA: 0x00518BC8 File Offset: 0x00516DC8
		private NumberFormatInfo CurrencyFormat
		{
			get
			{
				if (this.m_nfi == null)
				{
					CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
					if (currentCulture.LCID == this.CurrencyLocaleId && (this.DisplayFormat == SPNumberFormatTypes.Automatic || this.DisplayFormat == (SPNumberFormatTypes)currentCulture.NumberFormat.CurrencyDecimalDigits))
					{
						return currentCulture.NumberFormat;
					}
					this.m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
					SPFieldCurrency.GetCombinedNumberFormatInfo(this.m_nfi, this.CurrencyLocaleId, this.DisplayFormat);
				}
				else if (this.m_nfi.CurrencyDecimalDigits != (int)this.DisplayFormat)
				{
					if (this.DisplayFormat == SPNumberFormatTypes.Automatic)
					{
						this.m_nfi.CurrencyDecimalDigits = 2;
					}
					else
					{
						this.m_nfi.CurrencyDecimalDigits = (int)this.DisplayFormat;
					}
				}
				return this.m_nfi;
			}
		}

		// Token: 0x17003D89 RID: 15753
		// (get) Token: 0x0600CBB2 RID: 52146 RVA: 0x00518C92 File Offset: 0x00516E92
		internal override bool ShowInVersionHistoryDefault
		{
			get
			{
				return !base.Hidden;
			}
		}

		// Token: 0x17003D8A RID: 15754
		// (get) Token: 0x0600CBB3 RID: 52147 RVA: 0x00518C9D File Offset: 0x00516E9D
		// (set) Token: 0x0600CBB4 RID: 52148 RVA: 0x00518CA5 File Offset: 0x00516EA5
		internal bool NoHtmlEncode
		{
			get
			{
				return this.noHtmlEncode;
			}
			set
			{
				this.noHtmlEncode = value;
			}
		}

		// Token: 0x0600CBB5 RID: 52149 RVA: 0x00518CB0 File Offset: 0x00516EB0
		private string GetFieldValueAsTextOrHtml(object value, bool asHtml)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (this.NoHtmlEncode)
			{
				asHtml = false;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = value as string;
			if (text3 == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			text2 = text3;
			int num = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			text = text2.Substring(0, num).ToUpper(CultureInfo.InvariantCulture);
			text2 = text2.Substring(num + ";#".Length);
			if (this.OutputType != SPFieldType.Invalid && this.OutputType != SPFieldType.Error && !(text == "ERROR"))
			{
				string text5;
				try
				{
					if (text == "FLOAT")
					{
						double num2 = Convert.ToDouble(text2, CultureInfo.InvariantCulture);
						CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
						if (this.OutputType == SPFieldType.Currency)
						{
							string text4 = SPFieldCurrency.FormatValue(num2, this.CurrencyFormat);
							if (asHtml)
							{
								text4 = SPHttpUtility.HtmlEncode(text4);
							}
							text5 = text4;
						}
						else if (asHtml)
						{
							text5 = SPFieldNumber.GetFieldValueAsHtml(num2, currentCulture, this.ShowAsPercentage, this.DisplayFormat);
						}
						else
						{
							text5 = SPFieldNumber.GetFieldValueAsText(num2, currentCulture, this.ShowAsPercentage, this.DisplayFormat);
						}
					}
					else if (text == "DATETIME")
					{
						if (base.IsXLVWPConnection)
						{
							text5 = text2;
						}
						else
						{
							DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text2);
							SPDateFormat spdateFormat;
							if (this.DateFormat == SPDateTimeFieldFormatType.DateTime)
							{
								spdateFormat = SPDateFormat.DateTime;
							}
							else
							{
								spdateFormat = SPDateFormat.DateOnly;
							}
							if (asHtml)
							{
								text5 = SPFieldDateTime.GetFieldValueAsHtml(dateTime, base.Fields.Web, spdateFormat);
							}
							else
							{
								text5 = SPUtility.FormatDate(base.Fields.Web, dateTime, spdateFormat, !base.IsFormRendering);
							}
						}
					}
					else if (text == "BOOLEAN")
					{
						bool flag = text2 == "TRUE" || text2 == "-1" || text2 == "1";
						if (asHtml)
						{
							text5 = SPFieldBoolean.GetFieldValueAsHtml(flag);
						}
						else
						{
							text5 = SPFieldBoolean.GetFieldValueAsText(flag);
						}
					}
					else if (asHtml)
					{
						text5 = SPHttpUtility.HtmlEncode(text2);
					}
					else
					{
						text5 = text2;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					if (asHtml)
					{
						text5 = SPHttpUtility.HtmlEncode(text2);
					}
					else
					{
						text5 = text2;
					}
				}
				return text5;
			}
			string formattedErrorValue = this.GetFormattedErrorValue(text, text2);
			if (asHtml)
			{
				return SPHttpUtility.HtmlEncode(formattedErrorValue);
			}
			return formattedErrorValue;
		}

		// Token: 0x0600CBB6 RID: 52150 RVA: 0x00518F04 File Offset: 0x00517104
		private string GetFormattedErrorValue(string strType, string strData)
		{
			if (strType == "ERROR")
			{
				return SPFieldCalculated.GetCalcLibErrorString(strData);
			}
			return SPHttpUtility.HtmlEncode(SPResource.GetString("CalcLibErrorName", new object[0]));
		}

		// Token: 0x0600CBB7 RID: 52151 RVA: 0x00518F2F File Offset: 0x0051712F
		public override string GetFieldValueAsText(object value)
		{
			return this.GetFieldValueAsTextOrHtml(value, false);
		}

		// Token: 0x0600CBB8 RID: 52152 RVA: 0x00518F39 File Offset: 0x00517139
		public override string GetFieldValueAsHtml(object value)
		{
			return this.GetFieldValueAsTextOrHtml(value, true);
		}

		// Token: 0x17003D8B RID: 15755
		// (get) Token: 0x0600CBB9 RID: 52153 RVA: 0x00518F44 File Offset: 0x00517144
		// (set) Token: 0x0600CBBA RID: 52154 RVA: 0x00518F84 File Offset: 0x00517184
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldCalculated))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x04008314 RID: 33556
		private NumberFormatInfo m_nfi;

		// Token: 0x04008315 RID: 33557
		private bool noHtmlEncode;
	}
}
