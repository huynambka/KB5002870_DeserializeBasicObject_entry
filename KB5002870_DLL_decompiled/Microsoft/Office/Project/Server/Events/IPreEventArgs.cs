namespace Microsoft.Office.Project.Server.Events;

public interface IPreEventArgs
{
	bool Cancel { get; set; }

	string CancelReason { get; set; }

	void CancelEvent(string reason);
}
