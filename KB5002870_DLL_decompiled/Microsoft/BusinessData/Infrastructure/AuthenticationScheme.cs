using System.Runtime.InteropServices;

namespace Microsoft.BusinessData.Infrastructure;

[ComVisible(true)]
[Guid("02A81680-838B-4D83-A4B5-02E2A786CD36")]
public enum AuthenticationScheme
{
	Unknown,
	Forms,
	Ntlm,
	RunAs
}
