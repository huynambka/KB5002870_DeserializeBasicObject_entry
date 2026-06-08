using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class WrappedCssLayoutFixipVisitor : AspxDepthFirstWalkingVisitor
{
	private CssStyleSheet _styleSheet;

	private Browser _browser;

	internal WrappedCssLayoutFixipVisitor(Browser browser)
	{
		_browser = browser;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		BaseControl control2 = control.Control;
		if (_browser.IsStandard)
		{
			VisitInfoPathControlStandards(control, control2);
		}
		else
		{
			VisitInfoPathControlQuirks(control, control2);
		}
		base.VisitInfoPathControl(control);
	}

	private void VisitInfoPathControlStandards(AspxInfoPathControl control, BaseControl baseControl)
	{
		if (baseControl is LeafControl leafControl)
		{
			if (leafControl.RequiresWrappingSpanStandards())
			{
				FixupStylesStandards(control, leafControl);
				if (leafControl.RequiresSPCssOverride)
				{
					leafControl.FixupStylesStandards(_browser, control.CssClasses);
				}
			}
			else
			{
				leafControl.FixupStylesStandards(_browser, control.CssClasses);
			}
		}
		else if (baseControl is MultiSelectListBoxCollection)
		{
			FixupStylesStandards(control, control.Control);
		}
		baseControl.FixUp100PercentageWidthStandards(control, _styleSheet);
	}

	private void VisitInfoPathControlQuirks(AspxInfoPathControl control, BaseControl baseControl)
	{
		if (baseControl is LeafControl leafControl)
		{
			if (leafControl.RequiresWrappingSpanQuirks(_browser))
			{
				FixupStylesQuirks(control, leafControl);
			}
			else
			{
				leafControl.FixupStylesQuirks(_browser, control.CssClasses);
			}
		}
		else if (baseControl is MultiSelectListBoxCollection && _browser.Type == BrowserType.IE7Strict)
		{
			FixupStylesQuirks(control, control.Control);
		}
		baseControl.FixUp100PercentageWidthQuirks(_browser, control, _styleSheet);
	}

	private void FixupStylesStandards(AspxInfoPathControl control, BaseControl infoPathControl)
	{
		control.CssClasses.SplitOffMarginStyleStandards(_styleSheet, out var wrappedClasses, out var controlCssClasses);
		if (infoPathControl is LeafControl leafControl)
		{
			leafControl.FixupWrappingSpanStylesStandards(_browser, wrappedClasses, controlCssClasses);
		}
		else if (infoPathControl is MultiSelectListBoxCollection multiSelectListBoxCollection)
		{
			multiSelectListBoxCollection.FixUpWrappingStylesStandards(wrappedClasses);
		}
		control.WrappedCssClasses = wrappedClasses;
		control.CssClasses = controlCssClasses;
	}

	private void FixupStylesQuirks(AspxInfoPathControl control, BaseControl infoPathControl)
	{
		control.CssClasses.SplitOffBorderMarginPaddingStylesQuirks(_styleSheet, out var wrappedClasses, out var controlCssClasses);
		if (infoPathControl is LeafControl leafControl)
		{
			leafControl.FixupWrappingSpanStylesQuirks(_browser, wrappedClasses, controlCssClasses);
		}
		else if (infoPathControl is MultiSelectListBoxCollection multiSelectListBoxCollection)
		{
			multiSelectListBoxCollection.FixUpWrappingStylesQuirks(_browser, wrappedClasses, controlCssClasses);
		}
		control.WrappedCssClasses = wrappedClasses;
		control.CssClasses = controlCssClasses;
	}
}
