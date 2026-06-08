using Microsoft.Office.InfoPath.Server.Controls;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class FinalizeControlTreeVisitor : ControlTreeVisitor
{
	internal FinalizeControlTreeVisitor()
	{
	}

	internal override void VisitControl(BaseControl control)
	{
		control.ClearConverterControls();
		base.VisitControl(control);
	}
}
