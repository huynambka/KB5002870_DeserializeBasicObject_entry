namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal interface IStreamCopy
{
	void Copy(IStream input, IStream output, long size);
}
