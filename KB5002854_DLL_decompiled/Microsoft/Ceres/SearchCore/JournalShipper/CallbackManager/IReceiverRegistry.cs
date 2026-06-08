namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface IReceiverRegistry
{
	void RegisterReceiver(string member, int id);

	void UnRegisterReceiver(string member, int id);

	string GetReceiverName(int receiverId);
}
