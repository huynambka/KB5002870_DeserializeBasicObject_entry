using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.UI.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Microsoft.Web.Design;

internal sealed class TemplateUITypeEditor : UITypeEditor
{
	private sealed class TemplateListControl : ListBox
	{
		private sealed class TemplateListControlItem
		{
			private TemplateEditingUI _templateEditingUI;

			private TemplateItem _ti;

			internal TemplateItem Item => _ti;

			internal TemplateListControlItem(TemplateItem ti, TemplateEditingUI templateDesigner)
			{
				_templateEditingUI = templateDesigner;
				_ti = ti;
			}

			public override string ToString()
			{
				string displayName = _ti.GetDisplayName(_templateEditingUI);
				if (_ti.IsTemplateGroup)
				{
					return displayName;
				}
				return "  " + displayName;
			}
		}

		private const int ListBoxMaximumHeight = 200;

		private static Graphics measureGraphics;

		private TemplateEditingUI _templateEditingUI;

		private TemplateUITypeEditor _editor;

		private IWindowsFormsEditorService _edSvc;

		private TemplateItem _ti;

		internal TemplateItem Value => _ti;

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
				foreach (TemplateListControlItem item in base.Items)
				{
					Font font = Font;
					if (item.Item.IsTemplateGroup)
					{
						font = new Font(Font, FontStyle.Bold);
					}
					num = Math.Max(num, measureGraphics.MeasureString(item.ToString(), font).ToSize().Width);
				}
				num += 2 * SystemInformation.BorderSize.Width + SystemInformation.VerticalScrollBarWidth;
				return num + 10;
			}
		}

		internal TemplateListControl(TemplateUITypeEditor editor, TemplateEditingUI templateDesigner, Font parentFont, object initialValue)
		{
			_editor = editor;
			DrawMode = DrawMode.OwnerDrawFixed;
			base.IntegralHeight = false;
			base.BorderStyle = BorderStyle.None;
			_templateEditingUI = templateDesigner;
			_ti = (TemplateItem)initialValue;
			base.Items.Clear();
			TemplateGroupCollection templateGroups = _templateEditingUI.Designer.TemplateGroups;
			if (templateGroups == null)
			{
				return;
			}
			for (int i = 0; i < templateGroups.Count; i++)
			{
				TemplateItem templateItem = new TemplateItem(i, -1);
				int selectedIndex = base.Items.Add(new TemplateListControlItem(templateItem, _templateEditingUI));
				if (_ti == templateItem)
				{
					SelectedIndex = selectedIndex;
				}
				TemplateGroup templateGroup = templateGroups[i];
				int num = templateGroup.Templates.Length;
				if (num <= 1)
				{
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					templateItem = new TemplateItem(i, j);
					selectedIndex = base.Items.Add(new TemplateListControlItem(templateItem, _templateEditingUI));
					if (_ti == templateItem)
					{
						SelectedIndex = selectedIndex;
					}
				}
			}
			if (parentFont != null)
			{
				Font = parentFont;
			}
			ItemHeight = Font.Height + SystemInformation.BorderSize.Width * 2;
			base.Width = PreferredWidth;
			base.Height = Math.Min(base.PreferredHeight, 200);
		}

		internal void End()
		{
			_edSvc = null;
			_templateEditingUI = null;
		}

		private void CloseDropDown(bool fPushValue)
		{
			if (fPushValue)
			{
				_ti = ((TemplateListControlItem)base.SelectedItem)?.Item;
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

		protected override void OnDrawItem(DrawItemEventArgs args)
		{
			if (args.Index >= 0 && args.Index < base.Items.Count)
			{
				StringFormat format = new StringFormat((RightToLeft == RightToLeft.Yes) ? StringFormatFlags.DirectionRightToLeft : ((StringFormatFlags)0));
				TemplateListControlItem templateListControlItem = (TemplateListControlItem)base.Items[args.Index];
				Font font = args.Font;
				if (templateListControlItem.Item.IsTemplateGroup)
				{
					font = new Font(args.Font, FontStyle.Bold);
				}
				args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
				args.Graphics.DrawString(templateListControlItem.ToString(), font, new SolidBrush(args.ForeColor), args.Bounds, format);
			}
			else
			{
				args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
			}
		}
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (provider != null && context != null && context.Instance != null)
		{
			IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
			TemplateEditingActionList templateEditingActionList = (TemplateEditingActionList)context.Instance;
			if (windowsFormsEditorService != null)
			{
				TemplateListControl templateListControl = new TemplateListControl(this, templateEditingActionList.TemplateEditingUI, templateEditingActionList.ParentFont, value);
				templateListControl.Start(windowsFormsEditorService);
				windowsFormsEditorService.DropDownControl(templateListControl);
				if (templateListControl.Value != null)
				{
					value = templateListControl.Value;
				}
				templateListControl.End();
			}
		}
		return value;
	}

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.DropDown;
	}
}
