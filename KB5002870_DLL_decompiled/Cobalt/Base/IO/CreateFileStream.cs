using System.IO;

namespace Cobalt.Base.IO;

public delegate FileStream CreateFileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options);
