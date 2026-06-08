using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.NotesWebServiceWrapper;

[CoClass(typeof(NotesDataClass))]
[ComImport]
[Guid("0FF1CE15-0179-0000-0000-000000000000")]
public interface NotesData : INotesData
{
}
