namespace Microsoft.SharePoint.Lifecycle;

internal interface IFinalDeploy
{
	void FinalDeploy();

	void FinalRollback();
}
