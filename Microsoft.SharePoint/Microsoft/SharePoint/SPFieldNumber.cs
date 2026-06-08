using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200118C RID: 4492
	[ClientCallableType(Name = "FieldNumber", ServerTypeId = "{E32D2A19-D2A8-428c-B056-EA71EDE547CE}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldNumber : SPField
	{
		// Token: 0x0600B4E8 RID: 46312 RVA: 0x0048C101 File Offset: 0x0048A301
		public SPFieldNumber(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600B4E9 RID: 46313 RVA: 0x0048C10B File Offset: 0x0048A30B
		public SPFieldNumber(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600B4EA RID: 46314 RVA: 0x0048C116 File Offset: 0x0048A316
		internal SPFieldNumber(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600B4EB RID: 46315 RVA: 0x0048C120 File Offset: 0x0048A320
		internal SPFieldNumber(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x1700368D RID: 13965
		// (get) Token: 0x0600B4EC RID: 46316 RVA: 0x0048C12B File Offset: 0x0048A32B
		public override Type FieldValueType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x1700368E RID: 13966
		// (get) Token: 0x0600B4ED RID: 46317 RVA: 0x0048C138 File Offset: 0x0048A338
		public override object PreviewValueTyped
		{
			get
			{
				if (this.DefaultValueTyped != null)
				{
					return this.DefaultValueTyped;
				}
				if (base.Type == SPFieldType.Integer)
				{
					return 0;
				}
				switch (this.DisplayFormat)
				{
				case SPNumberFormatTypes.NoDecimal:
					return 1234.0;
				case SPNumberFormatTypes.OneDecimal:
					return 1234.5;
				case SPNumberFormatTypes.TwoDecimals:
					return 1234.56;
				case SPNumberFormatTypes.ThreeDecimals:
					return 1234.567;
				case SPNumberFormatTypes.FourDecimals:
					return 1234.5678;
				case SPNumberFormatTypes.FiveDecimals:
					return 1234.56789;
				default:
					return 1234.56;
				}
			}
		}

		// Token: 0x1700368F RID: 13967
		// (get) Token: 0x0600B4EE RID: 46318 RVA: 0x0048C1F4 File Offset: 0x0048A3F4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new NumberField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003690 RID: 13968
		// (get) Token: 0x0600B4EF RID: 46319 RVA: 0x0048C214 File Offset: 0x0048A414
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileNumberField();
			}
		}

		// Token: 0x17003691 RID: 13969
		// (get) Token: 0x0600B4F0 RID: 46320 RVA: 0x0048C21B File Offset: 0x0048A41B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileNumberField();
			}
		}

		// Token: 0x17003692 RID: 13970
		// (get) Token: 0x0600B4F1 RID: 46321 RVA: 0x0048C222 File Offset: 0x0048A422
		public override string IMEMode
		{
			get
			{
				return "inactive";
			}
		}

		// Token: 0x17003693 RID: 13971
		// (get) Token: 0x0600B4F2 RID: 46322 RVA: 0x0048C229 File Offset: 0x0048A429
		[ClientCallable(Name = "DisplayFormat", IsBeta = true)]
		internal int DisplayFormat_client
		{
			get
			{
				return (int)this.DisplayFormat;
			}
		}

		// Token: 0x17003694 RID: 13972
		// (get) Token: 0x0600B4F3 RID: 46323 RVA: 0x0048C234 File Offset: 0x0048A434
		// (set) Token: 0x0600B4F4 RID: 46324 RVA: 0x0048C265 File Offset: 0x0048A465
		public SPNumberFormatTypes DisplayFormat
		{
			get
			{
				if (base.HasExternalDataSource)
				{
					return SPNumberFormatTypes.Automatic;
				}
				int num;
				if (!base.GetFieldIntValue("Decimals", out num) || num < -1 || num > 5)
				{
					return SPNumberFormatTypes.Automatic;
				}
				return (SPNumberFormatTypes)num;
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

		// Token: 0x17003695 RID: 13973
		// (get) Token: 0x0600B4F5 RID: 46325 RVA: 0x0048C28C File Offset: 0x0048A48C
		// (set) Token: 0x0600B4F6 RID: 46326 RVA: 0x0048C2CC File Offset: 0x0048A4CC
		[ClientCallable]
		public double MinimumValue
		{
			get
			{
				double num = double.MinValue;
				if (!base.HasExternalDataSource && !SPGlobal.GetNamedDoubleItem(base.Node, "Min", out num))
				{
					num = double.MinValue;
				}
				return num;
			}
			set
			{
				if (value == -1.7976931348623157E+308)
				{
					base.Node.Attributes.RemoveNamedItem("Min");
					return;
				}
				if (value > this.MaximumValue)
				{
					throw new ArgumentOutOfRangeException();
				}
				SPGlobal.SetNamedDoubleItem(base.Node.OwnerDocument, base.Node, "Min", value);
			}
		}

		// Token: 0x17003696 RID: 13974
		// (get) Token: 0x0600B4F7 RID: 46327 RVA: 0x0048C328 File Offset: 0x0048A528
		// (set) Token: 0x0600B4F8 RID: 46328 RVA: 0x0048C368 File Offset: 0x0048A568
		[ClientCallable]
		public double MaximumValue
		{
			get
			{
				double num = double.MaxValue;
				if (!base.HasExternalDataSource && !SPGlobal.GetNamedDoubleItem(base.Node, "Max", out num))
				{
					num = double.MaxValue;
				}
				return num;
			}
			set
			{
				if (value == 1.7976931348623157E+308)
				{
					base.Node.Attributes.RemoveNamedItem("Max");
					return;
				}
				if (value < this.MinimumValue)
				{
					throw new ArgumentOutOfRangeException();
				}
				SPGlobal.SetNamedDoubleItem(base.Node.OwnerDocument, base.Node, "Max", value);
			}
		}

		// Token: 0x17003697 RID: 13975
		// (get) Token: 0x0600B4F9 RID: 46329 RVA: 0x0048C3C4 File Offset: 0x0048A5C4
		// (set) Token: 0x0600B4FA RID: 46330 RVA: 0x0048C3DB File Offset: 0x0048A5DB
		[ClientCallable]
		public virtual bool ShowAsPercentage
		{
			get
			{
				return !base.HasExternalDataSource && base.GetFieldBoolValue("Percentage");
			}
			set
			{
				if (base.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("ShowAsPercentage", false, base.GetType());
				}
				base.SetFieldBoolValue("Percentage", value);
			}
		}

		// Token: 0x17003698 RID: 13976
		// (get) Token: 0x0600B4FB RID: 46331 RVA: 0x0048C404 File Offset: 0x0048A604
		public override object DefaultValueTyped
		{
			get
			{
				string text = (string)base.DefaultValueTyped;
				if (text == null)
				{
					return null;
				}
				object obj;
				try
				{
					obj = Convert.ToDouble(text, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					obj = null;
				}
				return obj;
			}
		}

		// Token: 0x0600B4FC RID: 46332 RVA: 0x0048C44C File Offset: 0x0048A64C
		private static string AutoTrimDecimals(string strData, CultureInfo culture)
		{
			string numberDecimalSeparator = culture.NumberFormat.NumberDecimalSeparator;
			int num = strData.IndexOf(numberDecimalSeparator);
			if (num < 0)
			{
				return strData;
			}
			int num2 = strData.Length - 1;
			while (num2 > num && strData[num2] == '0')
			{
				num2--;
			}
			if (num2 > num)
			{
				num2++;
			}
			return strData.Substring(0, num2);
		}

		// Token: 0x0600B4FD RID: 46333 RVA: 0x0048C4A4 File Offset: 0x0048A6A4
		public static string GetFieldValueAsText(double data, CultureInfo culture, bool showAsPercentage, SPNumberFormatTypes displayFormat)
		{
			string text;
			if (showAsPercentage)
			{
				if (displayFormat == SPNumberFormatTypes.Automatic)
				{
					data *= 100.0;
					if (data < 0.0)
					{
						text = (-data).ToString("N15", culture);
					}
					else
					{
						text = data.ToString("N15", culture);
					}
					text = SPFieldNumber.AutoTrimDecimals(text, culture);
					string percentSymbol = culture.NumberFormat.PercentSymbol;
					if (data < 0.0)
					{
						string negativeSign = culture.NumberFormat.NegativeSign;
						switch (culture.NumberFormat.PercentNegativePattern)
						{
						case 0:
							text = negativeSign + text + " " + percentSymbol;
							break;
						case 1:
							text = negativeSign + text + percentSymbol;
							break;
						case 2:
							text = negativeSign + percentSymbol + text;
							break;
						}
					}
					else
					{
						switch (culture.NumberFormat.PercentPositivePattern)
						{
						case 0:
							text = text + " " + percentSymbol;
							break;
						case 1:
							text += percentSymbol;
							break;
						case 2:
							text = percentSymbol + text;
							break;
						}
					}
				}
				else
				{
					string text2 = "P";
					int num = (int)displayFormat;
					string text3 = text2 + num.ToString(CultureInfo.InvariantCulture);
					text = data.ToString(text3, culture);
				}
			}
			else if (displayFormat == SPNumberFormatTypes.Automatic)
			{
				if (data < 0.0)
				{
					text = (-data).ToString("N15", culture);
				}
				else
				{
					text = data.ToString("N15", culture);
				}
				text = SPFieldNumber.AutoTrimDecimals(text, culture);
				if (data < 0.0)
				{
					string negativeSign2 = culture.NumberFormat.NegativeSign;
					switch (culture.NumberFormat.NumberNegativePattern)
					{
					case 0:
						text = "(" + text + ")";
						break;
					case 1:
						text = negativeSign2 + text;
						break;
					case 2:
						text = negativeSign2 + " " + text;
						break;
					case 3:
						text += negativeSign2;
						break;
					case 4:
						text = text + " " + negativeSign2;
						break;
					}
				}
			}
			else
			{
				string text4 = "N";
				int num2 = (int)displayFormat;
				string text5 = text4 + num2.ToString(CultureInfo.InvariantCulture);
				text = data.ToString(text5, culture);
			}
			return text;
		}

		// Token: 0x0600B4FE RID: 46334 RVA: 0x0048C6E8 File Offset: 0x0048A8E8
		public override string GetFieldValueAsText(object value)
		{
			if (value == null || string.IsNullOrEmpty(value.ToString()))
			{
				return string.Empty;
			}
			double num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			return SPFieldNumber.GetFieldValueAsText(num, currentCulture, this.ShowAsPercentage, this.DisplayFormat);
		}

		// Token: 0x0600B4FF RID: 46335 RVA: 0x0048C735 File Offset: 0x0048A935
		public static string GetFieldValueAsHtml(double data, CultureInfo culture, bool showAsPercentage, SPNumberFormatTypes displayFormat)
		{
			return SPHttpUtility.HtmlEncode(SPFieldNumber.GetFieldValueAsText(data, culture, showAsPercentage, displayFormat));
		}

		// Token: 0x0600B500 RID: 46336 RVA: 0x0048C748 File Offset: 0x0048A948
		public override string GetFieldValueForEdit(object value)
		{
			if (value == null || string.IsNullOrEmpty(value.ToString()))
			{
				return string.Empty;
			}
			double num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			if (this.ShowAsPercentage)
			{
				num *= 100.0;
			}
			return SPFieldNumber.GetFieldValueAsText(num, currentCulture, false, this.DisplayFormat);
		}

		// Token: 0x0600B501 RID: 46337 RVA: 0x0048C7A4 File Offset: 0x0048A9A4
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B502 RID: 46338 RVA: 0x0048C7C0 File Offset: 0x0048A9C0
		public override void ParseAndSetValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			item[base.InternalName] = this.ParseValue(item, value);
		}

		// Token: 0x0600B503 RID: 46339 RVA: 0x0048C7E4 File Offset: 0x0048A9E4
		public override object ParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			value = value.Trim();
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string percentSymbol = currentCulture.NumberFormat.PercentSymbol;
			string negativeSign = currentCulture.NumberFormat.NegativeSign;
			bool flag = false;
			if (!string.IsNullOrEmpty(percentSymbol))
			{
				if (value.EndsWith(percentSymbol, StringComparison.Ordinal))
				{
					value = value.Substring(0, value.Length - percentSymbol.Length).Trim();
					flag = true;
				}
				else if (value.EndsWith(percentSymbol + negativeSign, StringComparison.Ordinal))
				{
					value = value.Substring(0, value.Length - percentSymbol.Length - negativeSign.Length).Trim() + negativeSign;
					flag = true;
				}
				else if (value.StartsWith(negativeSign + percentSymbol, StringComparison.Ordinal) || value.StartsWith(percentSymbol + negativeSign, StringComparison.Ordinal))
				{
					value = negativeSign + value.Substring(negativeSign.Length + percentSymbol.Length).Trim();
					flag = true;
				}
				else if (value.StartsWith(percentSymbol, StringComparison.Ordinal))
				{
					value = value.Substring(percentSymbol.Length).Trim();
					flag = true;
				}
			}
			double num;
			try
			{
				num = double.Parse(value, NumberStyles.Any, currentCulture);
			}
			catch (FormatException)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldNumberValidationMessage", new object[0]));
			}
			bool flag2 = this.ShowAsPercentage || flag;
			if (flag2)
			{
				num /= 100.0;
			}
			return SPFieldNumber.VerifyMinMaxValue(num, this.MinimumValue, this.MaximumValue, this.DisplayFormat, flag2);
		}

		// Token: 0x0600B504 RID: 46340 RVA: 0x0048C980 File Offset: 0x0048AB80
		internal void SetMinimumAndMaximum(double minimumValue, double maximumValue)
		{
			if (minimumValue > maximumValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (minimumValue == -1.7976931348623157E+308)
			{
				base.Node.Attributes.RemoveNamedItem("Min");
			}
			else
			{
				SPGlobal.SetNamedDoubleItem(base.Node.OwnerDocument, base.Node, "Min", minimumValue);
			}
			if (maximumValue == 1.7976931348623157E+308)
			{
				base.Node.Attributes.RemoveNamedItem("Max");
				return;
			}
			SPGlobal.SetNamedDoubleItem(base.Node.OwnerDocument, base.Node, "Max", maximumValue);
		}

		// Token: 0x0600B505 RID: 46341 RVA: 0x0048CA18 File Offset: 0x0048AC18
		internal override int Compare(string lhs, string rhs, params object[] argsRest)
		{
			int num;
			if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
			{
				if (!string.IsNullOrEmpty(lhs))
				{
					num = 1;
				}
				else if (!string.IsNullOrEmpty(rhs))
				{
					num = -1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				double num2 = (double)this.GetFieldValue(lhs);
				double num3 = (double)this.GetFieldValue(rhs);
				num = num2.CompareTo(num3);
			}
			return num;
		}

		// Token: 0x0600B506 RID: 46342 RVA: 0x0048CA77 File Offset: 0x0048AC77
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600B507 RID: 46343 RVA: 0x0048CAA8 File Offset: 0x0048ACA8
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			object obj;
			try
			{
				obj = this.ParseValue(item, value);
			}
			catch (FormatException)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NumberIncorrectFormat", new object[0]));
			}
			catch (OverflowException)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldValueOverflow", new object[0]));
			}
			if (obj != null)
			{
				return SPFieldNumber.VerifyMinMaxValue((double)obj, this.MinimumValue, this.MaximumValue, this.DisplayFormat, this.ShowAsPercentage);
			}
			if (base.Required)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
			}
			return null;
		}

		// Token: 0x0600B508 RID: 46344 RVA: 0x0048CB6C File Offset: 0x0048AD6C
		internal static double VerifyMinMaxValue(double fieldValueDouble, double minValue, double maxValue, SPNumberFormatTypes format, bool showAsPercentage)
		{
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (minValue != -1.7976931348623157E+308 && maxValue != 1.7976931348623157E+308)
			{
				if (fieldValueDouble < minValue || fieldValueDouble > maxValue)
				{
					double num = (showAsPercentage ? (minValue * 100.0) : minValue);
					double num2 = (showAsPercentage ? (maxValue * 100.0) : maxValue);
					throw new SPFieldValidationException(SPResource.GetString(currentUICulture, "NumberFieldRangeError", new object[]
					{
						SPFieldNumber.GetFieldValueAsHtml(num, currentUICulture, false, format),
						SPFieldNumber.GetFieldValueAsHtml(num2, currentUICulture, false, format)
					}));
				}
			}
			else if (minValue != -1.7976931348623157E+308)
			{
				if (fieldValueDouble < minValue)
				{
					double num3 = (showAsPercentage ? (minValue * 100.0) : minValue);
					throw new SPFieldValidationException(SPResource.GetString(currentUICulture, "NumberFieldGreaterRangeError", new object[] { SPFieldNumber.GetFieldValueAsHtml(num3, currentUICulture, false, format) }));
				}
			}
			else if (maxValue != 1.7976931348623157E+308 && fieldValueDouble > maxValue)
			{
				double num4 = (showAsPercentage ? (maxValue * 100.0) : maxValue);
				throw new SPFieldValidationException(SPResource.GetString(currentUICulture, "NumberFieldLessRangeError", new object[] { SPFieldNumber.GetFieldValueAsHtml(num4, currentUICulture, false, format) }));
			}
			return fieldValueDouble;
		}

		// Token: 0x0600B509 RID: 46345 RVA: 0x0048CCA0 File Offset: 0x0048AEA0
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				bool showAsPercentage = this.ShowAsPercentage;
				this.m_fieldSchema["ShowAsPercentage"] = showAsPercentage;
				if (!SPKillSwitch.IsActivated(SPFieldNumber.AddRenderedDefaultValue, "2/15/2018", "Send down Formateed default value.") && !string.IsNullOrEmpty(this.DefaultValue))
				{
					this.m_fieldSchema["DefaultValueFormatted"] = this.GetFieldValueForEdit(this.DefaultValue);
				}
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003699 RID: 13977
		// (get) Token: 0x0600B50A RID: 46346 RVA: 0x0048CD24 File Offset: 0x0048AF24
		// (set) Token: 0x0600B50B RID: 46347 RVA: 0x0048CD64 File Offset: 0x0048AF64
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldNumber))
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

		// Token: 0x04006753 RID: 26451
		private static Guid AddRenderedDefaultValue = new Guid("{88E4DCA2-A8DC-4F0B-8CCB-7ADB4B975F94}");

		// Token: 0x04006754 RID: 26452
		private Dictionary<string, object> m_fieldSchema;
	}
}
