namespace Microsoft.Office.Project.Conversion;

public class TaskModeConverterFactory : ConverterFactory<TaskModeConverter, bool>
{
	public override ConversionType ConvType => ConversionType.TaskMode;

	public override TaskModeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new TaskModeConverter(textConv, rc);
	}
}
