namespace Microsoft.SharePoint;

internal class SecurityUpdateV4
{
	public static string ClearParticipantBit => "UPDATE [dbo].[Roles] SET PermMask=PermMask&~CONVERT(bigint,0x0000020000000000)";

	public static string DeleteParticipantRole => "\r\n                   DELETE [dbo].[Roles] WHERE Type=6";
}
