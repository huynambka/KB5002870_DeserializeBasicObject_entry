using System;
using System.Globalization;
using System.Threading;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class NumericPropertyRow : PropertySheetRow
{
	private SPEditorPartNumericProperty m_SPEditorPartNumericProperty;

	private TextBox m_Editor;

	private NumberStyles numStyle = NumberStyles.Number;

	internal Type PropertyType => m_SPEditorPartNumericProperty.PropertyType;

	private bool IsIntegerType
	{
		get
		{
			if (!(PropertyType == typeof(int)) && !(PropertyType == typeof(byte)) && !(PropertyType == typeof(sbyte)) && !(PropertyType == typeof(short)) && !(PropertyType == typeof(ushort)) && !(PropertyType == typeof(uint)) && !(PropertyType == typeof(long)))
			{
				return PropertyType == typeof(ulong);
			}
			return true;
		}
	}

	private bool IsFloatType
	{
		get
		{
			if (!(PropertyType == typeof(double)) && !(PropertyType == typeof(float)))
			{
				return PropertyType == typeof(decimal);
			}
			return true;
		}
	}

	public NumericPropertyRow(SPEditorPartNumericProperty psp)
		: base(psp)
	{
		m_SPEditorPartNumericProperty = psp;
		base.PreRender += NumericPropertyRowPreRender;
		CalculateNumberStyle();
	}

	private void CalculateNumberStyle()
	{
		if (IsIntegerType)
		{
			numStyle = NumberStyles.Integer | NumberStyles.AllowTrailingSign | NumberStyles.AllowThousands;
		}
		else if (IsFloatType)
		{
			numStyle = NumberStyles.Float | NumberStyles.AllowThousands;
		}
		else
		{
			numStyle = NumberStyles.None;
		}
	}

	private void NumericPropertyRowPreRender(object sender, EventArgs eventArgs)
	{
		m_Editor.Style["text-align"] = "right";
		m_Editor.Columns = 10;
	}

	protected override WebControl CreateEditor()
	{
		m_Editor = CreateTextBoxEditor();
		return m_Editor;
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		m_Editor.Text = SPEditorPartPropertySyncChangesEventArgs.Value.ToString();
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		NumberFormatInfo numberFormat = Thread.CurrentThread.CurrentCulture.NumberFormat;
		object obj = null;
		try
		{
			decimal.Parse(m_Editor.Text, NumberStyles.Any, numberFormat);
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
			obj = ((PropertyType == typeof(int)) ? ((object)int.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(byte)) ? ((object)byte.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(sbyte)) ? ((object)sbyte.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(short)) ? ((object)short.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(ushort)) ? ((object)ushort.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(uint)) ? ((object)uint.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(long)) ? ((object)long.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(ulong)) ? ((object)ulong.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(double)) ? ((object)double.Parse(m_Editor.Text, numStyle, numberFormat)) : ((PropertyType == typeof(float)) ? ((object)float.Parse(m_Editor.Text, numStyle, numberFormat)) : ((!(PropertyType == typeof(decimal))) ? m_Editor.Text : ((object)decimal.Parse(m_Editor.Text, numStyle, numberFormat)))))))))))));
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
}
