using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiListBox : ListBox
{
	private bool overrideDraw;

	public BiDiListBox()
	{
		DrawMode = DrawMode.OwnerDrawVariable;
	}

	public BiDiListBox(bool overrideBIDIDefaultDraw)
		: this()
	{
		overrideDraw = overrideBIDIDefaultDraw;
	}

	protected override void OnDrawItem(DrawItemEventArgs e)
	{
		if (e.Index < 0 || overrideDraw)
		{
			base.OnDrawItem(e);
		}
		else
		{
			BiDiListControlUtils.DrawItem(this, base.Items[e.Index], e);
		}
	}

	protected override void OnMeasureItem(MeasureItemEventArgs e)
	{
		if (e.Index < 0)
		{
			base.OnMeasureItem(e);
		}
		else
		{
			BiDiListControlUtils.MeasureItem(this, base.Items[e.Index], e);
		}
	}
}
