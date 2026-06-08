namespace Microsoft.AnalysisServices.Tabular;

internal class CustomizedPropertyName
{
	internal string OriginalName { get; set; }

	internal string CustomName { get; set; }

	internal CustomizedPropertyName(string originalName, string customName)
	{
		OriginalName = originalName;
		CustomName = customName;
	}
}
