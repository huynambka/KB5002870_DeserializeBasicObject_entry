using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards.Extensions;

public abstract class CustomReportViewWinControlBase : Panel
{
	public abstract string GetDisplayName();

	public abstract string GetCustomType();

	public abstract void SetCustomReportView(CustomReportView customReportView);

	public abstract void UpdateData();

	public abstract bool ValidateData();
}
