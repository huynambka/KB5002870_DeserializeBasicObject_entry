using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PercentCompleteWF4IntrinsicField : PercentCompleteIntrinsicField
{
	public override string PropertyName => ProjectPropertyIntrinsicField.PercentCompleteWF4;
}
