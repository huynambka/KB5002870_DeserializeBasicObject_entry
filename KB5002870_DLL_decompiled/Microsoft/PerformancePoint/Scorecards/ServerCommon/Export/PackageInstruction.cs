using System;
using System.IO;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public abstract class PackageInstruction
{
	public string ContentType { get; protected set; }

	public Uri TargetUri { get; set; }

	public abstract bool CreateNew { get; }

	public abstract void Save(Stream stream);

	protected static void CopyStream(Stream source, Stream target)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (target.Length < source.Length)
		{
			target.SetLength(source.Length);
		}
		byte[] buffer = new byte[4096];
		int num = 0;
		while ((num = source.Read(buffer, 0, 4096)) > 0)
		{
			target.Write(buffer, 0, num);
		}
		if (target.Length > source.Length)
		{
			target.SetLength(source.Length);
		}
	}
}
