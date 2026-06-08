namespace Microsoft.Office.Web.Common.Retry;

public interface IInternalFailureHistoryShared
{
	void NotifySuccess();

	void NotifyInconclusive();

	void Reset();

	void ValidateState();
}
