using System;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiLabel : Label
{
	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
		BiDiUtils.Category stringBiDiCategory = BiDiUtils.GetStringBiDiCategory(Text);
		if (BiDiUtils.DoesCategoryMatchRTL(stringBiDiCategory, RightToLeft))
		{
			return;
		}
		try
		{
			BiDiRichTextBox.SetRedraw(this, redraw: false);
			bool focused = Focused;
			RightToLeft = BiDiUtils.CategoryToRTL(stringBiDiCategory);
			if (!Focused && focused)
			{
				Focus();
			}
		}
		finally
		{
			BiDiRichTextBox.SetRedraw(this, redraw: true);
			Refresh();
		}
	}
}
