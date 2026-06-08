namespace Microsoft.Office.Access.Services.Host;

internal interface IUserPeer
{
	string LoginName { get; }

	IUserTokenPeer UserToken { get; }

	byte[] BinaryID { get; }

	int ID { get; }

	string Email { get; }

	string Name { get; }

	int GroupsCount { get; }

	int GroupIdAt(int index);

	string GroupNameAt(int index);
}
