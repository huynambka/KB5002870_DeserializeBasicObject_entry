using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class CommonDataGridViewTextBoxCell : DataGridViewTextBoxCell
{
	private class CommonDataGridViewTextBoxCelllAccessibleObject : DataGridViewCellAccessibleObject
	{
		public override AccessibleStates State
		{
			get
			{
				AccessibleStates accessibleStates = base.State;
				if (base.Owner != null && base.Owner.ReadOnly)
				{
					accessibleStates |= AccessibleStates.ReadOnly;
				}
				return accessibleStates;
			}
		}

		public CommonDataGridViewTextBoxCelllAccessibleObject(CommonDataGridViewTextBoxCell owner)
			: base(owner)
		{
		}

		public CommonDataGridViewTextBoxCelllAccessibleObject()
		{
		}
	}

	protected override AccessibleObject CreateAccessibilityInstance()
	{
		return new CommonDataGridViewTextBoxCelllAccessibleObject(this);
	}
}
