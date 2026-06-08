using System;
using System.Globalization;
using System.Threading;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E9C RID: 11932
	internal class NumericPropertyRow : PropertySheetRow
	{
		// Token: 0x0601CDC7 RID: 118215 RVA: 0x009DBB36 File Offset: 0x009D9D36
		public NumericPropertyRow(SPEditorPartNumericProperty psp)
			: base(psp)
		{
			this.m_SPEditorPartNumericProperty = psp;
			base.PreRender += this.NumericPropertyRowPreRender;
			this.CalculateNumberStyle();
		}

		// Token: 0x1700959C RID: 38300
		// (get) Token: 0x0601CDC8 RID: 118216 RVA: 0x009DBB66 File Offset: 0x009D9D66
		internal Type PropertyType
		{
			get
			{
				return this.m_SPEditorPartNumericProperty.PropertyType;
			}
		}

		// Token: 0x1700959D RID: 38301
		// (get) Token: 0x0601CDC9 RID: 118217 RVA: 0x009DBB74 File Offset: 0x009D9D74
		private bool IsIntegerType
		{
			get
			{
				return this.PropertyType == typeof(int) || this.PropertyType == typeof(byte) || this.PropertyType == typeof(sbyte) || this.PropertyType == typeof(short) || this.PropertyType == typeof(ushort) || this.PropertyType == typeof(uint) || this.PropertyType == typeof(long) || this.PropertyType == typeof(ulong);
			}
		}

		// Token: 0x1700959E RID: 38302
		// (get) Token: 0x0601CDCA RID: 118218 RVA: 0x009DBC40 File Offset: 0x009D9E40
		private bool IsFloatType
		{
			get
			{
				return this.PropertyType == typeof(double) || this.PropertyType == typeof(float) || this.PropertyType == typeof(decimal);
			}
		}

		// Token: 0x0601CDCB RID: 118219 RVA: 0x009DBC92 File Offset: 0x009D9E92
		private void CalculateNumberStyle()
		{
			if (this.IsIntegerType)
			{
				this.numStyle = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowThousands;
				return;
			}
			if (this.IsFloatType)
			{
				this.numStyle = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent;
				return;
			}
			this.numStyle = NumberStyles.None;
		}

		// Token: 0x0601CDCC RID: 118220 RVA: 0x009DBCC0 File Offset: 0x009D9EC0
		private void NumericPropertyRowPreRender(object sender, EventArgs eventArgs)
		{
			this.m_Editor.Style["text-align"] = "right";
			this.m_Editor.Columns = 10;
		}

		// Token: 0x0601CDCD RID: 118221 RVA: 0x009DBCE9 File Offset: 0x009D9EE9
		protected override WebControl CreateEditor()
		{
			this.m_Editor = base.CreateTextBoxEditor();
			return this.m_Editor;
		}

		// Token: 0x0601CDCE RID: 118222 RVA: 0x009DBCFD File Offset: 0x009D9EFD
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			this.m_Editor.Text = SPEditorPartPropertySyncChangesEventArgs.Value.ToString();
		}

		// Token: 0x0601CDCF RID: 118223 RVA: 0x009DBD18 File Offset: 0x009D9F18
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			NumberFormatInfo numberFormat = Thread.CurrentThread.CurrentCulture.NumberFormat;
			object obj = null;
			try
			{
				decimal.Parse(this.m_Editor.Text, NumberStyles.Any, numberFormat);
			}
			catch (FormatException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyNumericFormatException"));
			}
			catch (OverflowException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			try
			{
				if (this.PropertyType == typeof(int))
				{
					obj = int.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(byte))
				{
					obj = byte.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(sbyte))
				{
					obj = sbyte.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(short))
				{
					obj = short.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(ushort))
				{
					obj = ushort.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(uint))
				{
					obj = uint.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(long))
				{
					obj = long.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(ulong))
				{
					obj = ulong.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(double))
				{
					obj = double.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(float))
				{
					obj = float.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else if (this.PropertyType == typeof(decimal))
				{
					obj = decimal.Parse(this.m_Editor.Text, this.numStyle, numberFormat);
				}
				else
				{
					obj = this.m_Editor.Text;
				}
			}
			catch (OverflowException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			catch (FormatException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MustBeIntegerException"));
			}
			return new SPEditorPartNumericPropertyApplyChangesEventArgs(obj);
		}

		// Token: 0x0401807C RID: 98428
		private SPEditorPartNumericProperty m_SPEditorPartNumericProperty;

		// Token: 0x0401807D RID: 98429
		private TextBox m_Editor;

		// Token: 0x0401807E RID: 98430
		private NumberStyles numStyle = NumberStyles.Number;
	}
}
