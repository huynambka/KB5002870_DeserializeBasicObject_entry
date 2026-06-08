namespace Microsoft.SharePoint.Administration;

public sealed class UserIdAndSid
{
	private readonly int id;

	private readonly byte[] sid;

	public int Id => id;

	public byte[] Sid => sid;

	public UserIdAndSid(int id, byte[] sid)
	{
		this.id = id;
		this.sid = sid;
	}
}
