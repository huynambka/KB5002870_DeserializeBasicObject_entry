using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A2 RID: 8866
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BaseNumberField : BaseTextField
	{
		// Token: 0x1700678A RID: 26506
		// (get) Token: 0x06015C5C RID: 89180 RVA: 0x00856BD0 File Offset: 0x00854DD0
		// (set) Token: 0x06015C5D RID: 89181 RVA: 0x00856C24 File Offset: 0x00854E24
		public override object Value
		{
			get
			{
				if (string.IsNullOrEmpty(this.Text))
				{
					return null;
				}
				double num;
				try
				{
					num = this.ParseValue();
				}
				catch (FormatException)
				{
					return null;
				}
				catch (OverflowException)
				{
					return null;
				}
				return num;
			}
			set
			{
				if (value != null)
				{
					SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
					if (spfieldNumber == null)
					{
						return;
					}
					this.Text = spfieldNumber.GetFieldValueForEdit(value);
				}
			}
		}

		// Token: 0x1700678B RID: 26507
		// (get) Token: 0x06015C5E RID: 89182 RVA: 0x00856C51 File Offset: 0x00854E51
		// (set) Token: 0x06015C5F RID: 89183 RVA: 0x00856C6C File Offset: 0x00854E6C
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					this.m_cssClass = "ms-input";
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x1700678C RID: 26508
		// (get) Token: 0x06015C60 RID: 89184 RVA: 0x00856C75 File Offset: 0x00854E75
		protected override string DefaultTemplateName
		{
			get
			{
				return "NumberField";
			}
		}

		// Token: 0x06015C61 RID: 89185 RVA: 0x00856C7C File Offset: 0x00854E7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
			double minimumValue = spfieldNumber.MinimumValue;
			double maximumValue = spfieldNumber.MaximumValue;
			this.ValidateNumber(minimumValue, maximumValue);
		}

		// Token: 0x06015C62 RID: 89186 RVA: 0x00856CC4 File Offset: 0x00854EC4
		protected void ValidateNumber(double minValue, double maxValue)
		{
			base.IsValid = true;
			if (string.IsNullOrEmpty(this.Text))
			{
				return;
			}
			double num;
			try
			{
				num = this.ParseValue();
			}
			catch (FormatException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("NumberIncorrectFormat", new object[0]);
				return;
			}
			catch (OverflowException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("NumberFieldValueOverflow", new object[0]);
				return;
			}
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
			if (minValue != -1.7976931348623157E+308 && maxValue != 1.7976931348623157E+308)
			{
				if (num < minValue || num > maxValue)
				{
					base.ErrorMessage = SPResource.GetString("NumberFieldRangeError", new object[]
					{
						SPFieldNumber.GetFieldValueAsHtml(minValue, currentCulture, false, spfieldNumber.DisplayFormat),
						SPFieldNumber.GetFieldValueAsHtml(maxValue, currentCulture, false, spfieldNumber.DisplayFormat)
					});
					base.IsValid = false;
					return;
				}
			}
			else if (minValue != -1.7976931348623157E+308)
			{
				if (num < minValue)
				{
					base.ErrorMessage = SPResource.GetString("NumberFieldGreaterRangeError", new object[] { SPFieldNumber.GetFieldValueAsHtml(minValue, currentCulture, false, spfieldNumber.DisplayFormat) });
					base.IsValid = false;
					return;
				}
			}
			else if (maxValue != 1.7976931348623157E+308 && num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldLessRangeError", new object[] { SPFieldNumber.GetFieldValueAsHtml(maxValue, currentCulture, false, spfieldNumber.DisplayFormat) });
				base.IsValid = false;
			}
		}

		// Token: 0x06015C63 RID: 89187 RVA: 0x00856E54 File Offset: 0x00855054
		protected virtual double ParseValue()
		{
			return double.Parse(this.Text, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
		}

		// Token: 0x0400E02B RID: 57387
		private string m_cssClass;
	}
}
