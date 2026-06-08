using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Microsoft.Web.Design;

internal abstract class DataFormUITypeEditor : UITypeEditor
{
	private sealed class DataFormListControl : ListBox
	{
		private sealed class DataFormDropDownListControlItem
		{
			private DataFormDropDownItem _item;

			internal DataFormDropDownItem Item => _item;

			internal DataFormDropDownListControlItem(DataFormDropDownItem item)
			{
				_item = item;
			}

			public override string ToString()
			{
				return _item.GetDisplayName();
			}
		}

		private static Graphics measureGraphics;

		private IWindowsFormsEditorService _edSvc;

		private DataFormDropDownItem _item;

		internal DataFormDropDownItem Value => _item;

		internal int PreferredWidth
		{
			get
			{
				int num = 0;
				if (measureGraphics == null)
				{
					Bitmap image = new Bitmap(1, 1);
					measureGraphics = Graphics.FromImage(image);
				}
				foreach (DataFormDropDownListControlItem item in base.Items)
				{
					num = Math.Max(num, measureGraphics.MeasureString(item.ToString(), Font).ToSize().Width);
				}
				return num + 10;
			}
		}

		protected override void OnSelectedIndexChanged(EventArgs e)
		{
		}

		internal DataFormListControl(Font parentFont, object initialValue, DataFormUITypeEditor editor)
		{
			if (initialValue != null)
			{
				DrawMode = DrawMode.OwnerDrawFixed;
				base.IntegralHeight = false;
				base.BorderStyle = BorderStyle.None;
				base.Items.Clear();
				for (int i = 0; i < editor.ItemCount(); i++)
				{
					base.Items.Add(new DataFormDropDownListControlItem(new DataFormDropDownItem(editor.ItemIndex(i), editor.ItemAt(i))));
				}
				_item = (DataFormDropDownItem)initialValue;
				SelectedIndex = editor.ItemFromIndex(_item.PreviewIndex);
				if (SelectedIndex < 0 || SelectedIndex > editor.ItemCount())
				{
					SelectedIndex = 0;
				}
				if (parentFont != null)
				{
					Font = parentFont;
				}
				ItemHeight = Font.Height;
				base.Width = PreferredWidth;
				base.Height = base.PreferredHeight;
			}
		}

		protected override void OnDrawItem(DrawItemEventArgs args)
		{
			if (args.Index >= 0 && args.Index < base.Items.Count)
			{
				StringFormat format = new StringFormat((RightToLeft == RightToLeft.Yes) ? StringFormatFlags.DirectionRightToLeft : ((StringFormatFlags)0));
				DataFormDropDownListControlItem dataFormDropDownListControlItem = (DataFormDropDownListControlItem)base.Items[args.Index];
				Font font = args.Font;
				args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
				args.Graphics.DrawString(dataFormDropDownListControlItem.ToString(), font, new SolidBrush(args.ForeColor), args.Bounds, format);
			}
			else
			{
				args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
			}
		}

		internal void End()
		{
			_edSvc = null;
		}

		private void CloseDropDown(bool fPushValue)
		{
			if (fPushValue)
			{
				_item = ((DataFormDropDownListControlItem)base.SelectedItem)?.Item;
			}
			_edSvc.CloseDropDown();
		}

		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
			CloseDropDown(fPushValue: true);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape)
			{
				CloseDropDown(e.KeyCode == Keys.Return);
			}
		}

		internal void Start(IWindowsFormsEditorService edSvc)
		{
			_edSvc = edSvc;
		}
	}

	internal abstract int ItemCount();

	internal abstract string ItemAt(int index);

	internal abstract void SetContent(DataFormActionList actionList);

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (provider != null && context != null && context.Instance != null)
		{
			IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
			DataFormActionList dataFormActionList = (DataFormActionList)context.Instance;
			if (windowsFormsEditorService != null && dataFormActionList != null)
			{
				SetContent(dataFormActionList);
				DataFormListControl dataFormListControl = new DataFormListControl(dataFormActionList.ParentFont, value, this);
				dataFormListControl.Start(windowsFormsEditorService);
				windowsFormsEditorService.DropDownControl(dataFormListControl);
				if (dataFormListControl.Value != null)
				{
					value = dataFormListControl.Value;
				}
				dataFormListControl.End();
			}
		}
		return value;
	}

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.DropDown;
	}

	public virtual int ItemIndex(int index)
	{
		return index;
	}

	public virtual int ItemFromIndex(int index)
	{
		return index;
	}
}
