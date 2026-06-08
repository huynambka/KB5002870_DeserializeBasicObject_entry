namespace Microsoft.Office.Access.Services.Notifications;

public class TestHelperNotification : Notification
{
	private string id;

	private object[] data;

	public string Id => id;

	public object[] Data => (object[])data.Clone();

	public TestHelperNotification(string id, params object[] data)
	{
		this.id = id;
		this.data = data;
	}
}
