using System.Runtime.InteropServices;

namespace Microsoft.BusinessData.Infrastructure;

[ComVisible(true)]
[Guid("FD317883-FDD4-460d-9F21-9C7E677E403B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ILobiAuthenticationProvider
{
	AuthenticationScheme GetAuthenticationScheme(string server, string serverURL);

	string GetCookie(string server, string serverURL);

	string GetUserId(string server, string serverURL);

	string GetPassword(string server, string serverURL);
}
