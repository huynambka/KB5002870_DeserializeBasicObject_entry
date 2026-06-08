namespace Microsoft.Office.Project.Conversion;

public class TaskTypeConverterFactory : ConverterFactory<TaskTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.TaskType;

	public override TaskTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new TaskTypeConverter(textConv, rc);
	}
}
