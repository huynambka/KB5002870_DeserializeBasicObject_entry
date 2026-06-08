namespace Microsoft.SharePoint.Lifecycle;

internal sealed class BooleanTaskSuccess : TaskSuccess
{
	private bool s;

	internal BooleanTaskSuccess(bool s)
	{
		this.s = s;
	}

	internal override bool? GetSuccess()
	{
		return s;
	}
}
