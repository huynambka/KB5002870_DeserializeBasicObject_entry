using Microsoft.Office.Project.DataEdit.Contours;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class Baseline
{
	public CturWork workContour;

	public CturCost costContour;

	public CturWork budgetWorkContour;

	public CturCost budgetCostContour;

	public double fixedCost;

	public short fixedCostAccrual;
}
