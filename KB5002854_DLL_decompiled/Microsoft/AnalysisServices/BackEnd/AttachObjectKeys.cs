namespace Microsoft.AnalysisServices.BackEnd;

internal static class AttachObjectKeys
{
	private static object _TokenInfoKey = typeof(ITokenizer);

	private static object _ColumnContainmentTestStateKey = typeof(ColumnContainmentTestState);

	internal static object TokenInfoKey => _TokenInfoKey;

	internal static object ColumnContainmentTestStateKey => _ColumnContainmentTestStateKey;
}
