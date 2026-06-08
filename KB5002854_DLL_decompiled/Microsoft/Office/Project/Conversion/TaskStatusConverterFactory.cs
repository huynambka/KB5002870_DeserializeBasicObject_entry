namespace Microsoft.Office.Project.Conversion;

public class TaskStatusConverterFactory : ConverterFactory<TaskStatusConverter, int>
{
	public override ConversionType ConvType => ConversionType.TaskStatus;

	public override TaskStatusConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new TaskStatusConverter(textConv, rc);
	}
}
