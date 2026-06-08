using System;
using System.CodeDom.Compiler;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct SSPM_CONNPROPS
{
	public Guid uidItemID;

	[MarshalAs(UnmanagedType.IUnknown)]
	public IStream pStream;

	public Guid uidImageID;

	public Guid uidParentImageID;

	public string bstrLocation;

	public int nVersion;

	public int nRetries;

	public int nTimeoutSeconds;

	public bool in_fLoadReadOnly;

	public string bstrUserName;

	public string bstrUserID;

	public string bstrUserTenant;

	public bool fUnattendedRefresh;

	public string bstrWorkbookEtag;

	public string bstrParentDatabaseUri;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("SSPM Connection Properties:");
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Item ID:{0}", new object[1] { uidItemID }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Image ID:{0}", new object[1] { uidImageID }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Parent Image ID:{0}", new object[1] { uidParentImageID }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Has Stream: {0}", new object[1] { pStream != null }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "SharePoint file version: {0}", new object[1] { nVersion }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Connection retry count: {0}", new object[1] { nRetries }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Connection timeout in seconds: {0}", new object[1] { nTimeoutSeconds }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Read only: {0}", new object[1] { in_fLoadReadOnly }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "User Tenant: {0}", new object[1] { bstrUserTenant }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Is Unattended Refresh: {0}", new object[1] { fUnattendedRefresh }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Workbook ETag: {0}", new object[1] { bstrWorkbookEtag }));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Parent database Uri: {0}", new object[1] { bstrParentDatabaseUri }));
		return stringBuilder.ToString();
	}
}
