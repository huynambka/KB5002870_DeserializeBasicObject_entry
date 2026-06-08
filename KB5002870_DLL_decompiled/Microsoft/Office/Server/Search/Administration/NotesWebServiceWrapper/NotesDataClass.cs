using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.NotesWebServiceWrapper;

[ClassInterface(0)]
[ComImport]
[Guid("0FF1CE15-001A-0000-0000-000000000000")]
[TypeLibType(2)]
public class NotesDataClass : NotesData, INotesData
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void EnumerateServers([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] serverNames, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] displayUrls);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void EnumerateDatabases([In][MarshalAs(UnmanagedType.BStr)] string containerName, [In][MarshalAs(UnmanagedType.BStr)] string lastSeenDatabase, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] databaseNames, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] lastModifiedTimes, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] displayUrls, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] NTSecurityDescriptors);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetDatabase([In][MarshalAs(UnmanagedType.BStr)] string databasePath, [MarshalAs(UnmanagedType.BStr)] out string lastModifiedTime, [MarshalAs(UnmanagedType.BStr)] out string displayUrl, [MarshalAs(UnmanagedType.BStr)] out string NTSecurityDescriptor);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void EnumerateItems([In][MarshalAs(UnmanagedType.BStr)] string databasePath, [In][MarshalAs(UnmanagedType.BStr)] string lastSeenItem, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] documentIDs, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] lastModifiedTimes, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] displayUrls);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void FetchItem([In][MarshalAs(UnmanagedType.BStr)] string noteID, [MarshalAs(UnmanagedType.BStr)] out string text, [MarshalAs(UnmanagedType.BStr)] out string lastModifiedTime, [MarshalAs(UnmanagedType.BStr)] out string displayUrl, [MarshalAs(UnmanagedType.BStr)] out string NTSecurityDescriptor, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] propName, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] propValue, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] propType, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] attachmentName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetAttachment([In][MarshalAs(UnmanagedType.BStr)] string noteID, [In][MarshalAs(UnmanagedType.BStr)] string attachmentName, [MarshalAs(UnmanagedType.BStr)] out string attachmentLocalFileName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetDocumentSecurityDescriptor([In][MarshalAs(UnmanagedType.BStr)] string databasePath, [In][MarshalAs(UnmanagedType.BStr)] string notesID, [MarshalAs(UnmanagedType.BStr)] out string NTSecurityDescriptor);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetDatabaseSecurityDescriptor([In][MarshalAs(UnmanagedType.BStr)] string databasePath, [MarshalAs(UnmanagedType.BStr)] out string NTSecurityDescriptor);
}
