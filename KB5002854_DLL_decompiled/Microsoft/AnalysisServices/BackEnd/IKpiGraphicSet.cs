using System.Drawing;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IKpiGraphicSet
{
	string Name { get; }

	string ServerDescriptor { get; }

	int Steps { get; }

	KpiGraphicSetColorStyle ColorStyle { get; }

	Bitmap[] GetBitmaps();

	Color[] GetColors();

	Image GetColorStyleRepresentationImage(KpiStatusType statusType);
}
