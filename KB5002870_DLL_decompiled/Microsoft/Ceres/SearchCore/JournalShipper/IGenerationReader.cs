using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal interface IGenerationReader
{
	UniqueGeneration ReadGenerationFromJournal(GenerationId requestGeneration, ReadBufferWrapper bufferWrapper, out DataBuffer overrideBuffer);
}
