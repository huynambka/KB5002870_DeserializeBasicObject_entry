using System;
using System.Web.UI.WebControls;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class DimensionEditor : FilterPropertyEditorControl<ScorecardFilterWebPart>
{
	private sealed class InternalEditor : StringSelectPropertyEditor<ScorecardFilterWebPart>
	{
		private OdcFileNameEditor odcFileEditor;

		private Dimension selectedDimension;

		public Dimension SelectedDimension
		{
			get
			{
				if (selectedDimension == (Dimension)null)
				{
					CubeDef selectedCube = odcFileEditor.SelectedCube;
					if (selectedCube != (CubeDef)null)
					{
						string value = Value;
						if (!string.IsNullOrEmpty(value))
						{
							selectedDimension = selectedCube.Dimensions.Find(value);
						}
					}
				}
				return selectedDimension;
			}
		}

		public event EventHandler DimensionChanged;

		public InternalEditor(OdcFileNameEditor odcFileEditor)
			: base("AS_dimension", required: true)
		{
			this.odcFileEditor = odcFileEditor;
			OdcFileNameEditor odcFileNameEditor = this.odcFileEditor;
			EventHandler value = delegate
			{
				Repopulate();
				OnDimensionChanged();
			};
			odcFileNameEditor.CubeChanged += value;
		}

		protected override DropDownList CreateEditControl()
		{
			DropDownList dropDownList = base.CreateEditControl();
			dropDownList.AutoPostBack = true;
			dropDownList.SelectedIndexChanged += delegate
			{
				OnDimensionChanged();
			};
			return dropDownList;
		}

		protected override void ApplyChanges(ScorecardFilterWebPart webPart)
		{
			if (SelectedDimension != (Dimension)null)
			{
				webPart.DimensionName = SelectedDimension.Name;
			}
		}

		protected override void SyncChanges(ScorecardFilterWebPart webPart)
		{
			Value = webPart.DimensionName;
		}

		protected override void AddListItems()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			CubeDef selectedCube = odcFileEditor.SelectedCube;
			if (selectedCube != (CubeDef)null)
			{
				ListItemCollection items = base.List.Items;
				items.Add(new ListItem());
				Enumerator enumerator = selectedCube.Dimensions.GetEnumerator();
				while (((Enumerator)(ref enumerator)).MoveNext())
				{
					Dimension current = ((Enumerator)(ref enumerator)).Current;
					items.Add(new ListItem(current.Caption, current.Name));
				}
			}
		}

		private void OnDimensionChanged()
		{
			selectedDimension = null;
			if (this.DimensionChanged != null)
			{
				this.DimensionChanged(this, EventArgs.Empty);
			}
		}
	}

	public Dimension SelectedDimension => Editor.SelectedDimension;

	private new InternalEditor Editor => (InternalEditor)base.Editor;

	public event EventHandler DimensionChanged
	{
		add
		{
			Editor.DimensionChanged += value;
		}
		remove
		{
			Editor.DimensionChanged -= value;
		}
	}

	public DimensionEditor(OdcFileNameEditor odcFileEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2176), (ComposedPropertyEditor<ScorecardFilterWebPart>)new InternalEditor(odcFileEditor))
	{
		base.DisableWhenConnected = true;
	}
}
