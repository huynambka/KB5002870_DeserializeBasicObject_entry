using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ListViewEditor : FilterPropertyEditorControl<SpListFilterWebPart>
{
	private sealed class InternalEditor : GuidSelectPropertyEditor<SpListFilterWebPart>
	{
		private ListUrlEditor listEditor;

		public ListUrlEditor ListEditor => listEditor;

		public Guid SelectedViewId
		{
			get
			{
				return Value;
			}
			set
			{
				Value = value;
			}
		}

		public InternalEditor(ListUrlEditor urlEditor)
			: base("SP_view", required: true)
		{
			base.WebPartProperty = "ViewGuid";
			listEditor = urlEditor;
			ListUrlEditor listUrlEditor = listEditor;
			EventHandler value = delegate
			{
				Repopulate();
			};
			listUrlEditor.ListChanged += value;
		}

		protected override void AddListItems()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			SPView val = null;
			SPSite site;
			SPList selectedList = listEditor.GetSelectedList(out site);
			if (selectedList == null)
			{
				return;
			}
			base.List.Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)7132), Guid.Empty.ToString("D")));
			SPSite val2 = site;
			try
			{
				foreach (SPView item in (SPBaseCollection)selectedList.Views)
				{
					SPView val3 = item;
					if (!val3.Hidden && !val3.PersonalView)
					{
						base.List.Items.Add(new ListItem(val3.Title, val3.ID.ToString("D")));
						if (val == null && val3.DefaultView)
						{
							val = val3;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (val != null)
			{
				SelectedViewId = val.ID;
			}
		}

		protected override DropDownList CreateEditControl()
		{
			DropDownList dropDownList = base.CreateEditControl();
			dropDownList.AutoPostBack = true;
			return dropDownList;
		}
	}

	public ListUrlEditor ListEditor => Editor.ListEditor;

	public Guid SelectedViewId => Editor.SelectedViewId;

	private new InternalEditor Editor => (InternalEditor)base.Editor;

	public event EventHandler ValueChanged
	{
		add
		{
			Editor.ValueChanged += value;
		}
		remove
		{
			Editor.ValueChanged -= value;
		}
	}

	public ListViewEditor(ListUrlEditor urlEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2181), (ComposedPropertyEditor<SpListFilterWebPart>)new InternalEditor(urlEditor))
	{
		base.DisableWhenConnected = true;
	}
}
