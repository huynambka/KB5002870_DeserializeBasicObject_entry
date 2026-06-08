namespace Microsoft.Office.Project.Conversion;

public class WorkflowStageStatusConverterFactory : ConverterFactory<WorkflowStageStatusConverter, int>
{
	public override ConversionType ConvType => ConversionType.WorflowStageStatus;

	public override WorkflowStageStatusConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new WorkflowStageStatusConverter(textConv, rc);
	}
}
