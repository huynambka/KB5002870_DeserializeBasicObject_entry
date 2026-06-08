using System.Configuration;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

internal interface IWebConfigurationProvider
{
	[return: MarshalAs(UnmanagedType.IUnknown)]
	Configuration OpenWebConfiguration([MarshalAs(UnmanagedType.Bool)] bool readOnly);
}
