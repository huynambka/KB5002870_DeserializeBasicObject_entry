using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer;

public interface IIndexer : IDisposable
{
	[return: MarshalAs(UnmanagedType.U1)]
	bool ProcessDocument(List<byte[]> docBuffers);

	[return: MarshalAs(UnmanagedType.U1)]
	bool ProcessDocument(byte[] docBuffer);

	[return: MarshalAs(UnmanagedType.U1)]
	bool PrepareGeneration();

	void CommitGeneration(long genid);

	void DeleteIdentifiers(long[] list);

	void SetRecorder(Recorder br);
}
