using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

internal class CustomDataGridViewImageCell : DataGridViewImageCell
{
	protected class CustomDataGridViewImageCellAccessibleObject : DataGridViewImageCellAccessibleObject
	{
		private string value = string.Empty;

		public override string Value
		{
			get
			{
				return value;
			}
			set
			{
				this.value = value;
			}
		}

		public CustomDataGridViewImageCellAccessibleObject(DataGridViewCell owner)
			: base(owner)
		{
		}
	}

	protected override AccessibleObject CreateAccessibilityInstance()
	{
		return new CustomDataGridViewImageCellAccessibleObject(this);
	}
}
