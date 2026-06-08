using System;
using System.IO;
using System.IO.Packaging;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Template;

internal static class PackagePartExtensions
{
	private const int ChunkSize = 65536;

	internal static string ReadAsText(this PackagePart part, int maxBytesToRead, ref int totalBytesRead)
	{
		return part.ReadAsText(Encoding.UTF8, maxBytesToRead, ref totalBytesRead);
	}

	internal static string ReadAsText(this PackagePart part, Encoding encoding, int maxBytesToRead, ref int totalBytesRead)
	{
		using Stream stream = GetStreamFromPart(part, maxBytesToRead, ref totalBytesRead);
		using StreamReader streamReader = new StreamReader(stream, encoding);
		return streamReader.ReadToEnd();
	}

	internal static byte[] ReadAsBinary(this PackagePart part, int maxBytesToRead, ref int totalBytesRead)
	{
		using Stream stream = part.GetStream();
		using BinaryReader binaryReader = new BinaryReader(stream);
		int num;
		try
		{
			num = Convert.ToInt32(stream.Length);
		}
		catch (OverflowException)
		{
			throw NewTemplateMaxSizeException(part, maxBytesToRead);
		}
		if (num <= 0)
		{
			ULS.SendTraceTag(1698262133u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "PackagePartExtensions.ReadAsBinary: Zero or negative size file at: {0}.  Size = {1}", part.Uri, num);
			throw new FileFormatException();
		}
		byte[] array = new byte[num];
		if (maxBytesToRead == -1)
		{
			if (binaryReader.Read(array, 0, num) < num)
			{
				ULS.SendTraceTag(930314341u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "PackagePartExtensions.ReadAsBinary: Failed to read file at: {0}", part.Uri);
				throw new IOException();
			}
		}
		else
		{
			int num2 = 0;
			for (int num3 = stream.Read(array, 0, Math.Min(num, 65536)); num3 > 0; num3 = stream.Read(array, num2, Math.Min(num, 65536)))
			{
				num2 += num3;
				totalBytesRead += num3;
				num -= num3;
				ULS.ShipAssertTag(1698262134u, ULSCat.msoulscat_ACCSRV14_Publish, num >= 0, "PackagePartExtensions.ReadAsBinary: bytesRemaining must not be negative. Value is: {0}", num);
				if (totalBytesRead > maxBytesToRead)
				{
					throw NewTemplateMaxSizeException(part, maxBytesToRead);
				}
			}
			if (num != 0)
			{
				ULS.SendTraceTag(1698262136u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "PackagePartExtensions.ReadAsBinary: Failed to read file at: {0}", part.Uri);
				throw new IOException();
			}
		}
		return array;
	}

	internal static PackagePart GetRootPackagePart(this Package package, PackageRelationship packageRel)
	{
		Uri partUri = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), packageRel.TargetUri);
		return package.GetPart(partUri);
	}

	private static Stream GetStreamFromPart(PackagePart part, int maxBytesToRead, ref int totalBytesRead)
	{
		if (maxBytesToRead == -1)
		{
			return part.GetStream();
		}
		byte[] buffer = part.ReadAsBinary(maxBytesToRead, ref totalBytesRead);
		return new MemoryStream(buffer, writable: false);
	}

	private static Exception NewTemplateMaxSizeException(PackagePart part, int maxBytes)
	{
		ULS.SendTraceTag(1701525299u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "PackagePartExtensions.ThrowTemplateMaxSizeException: Exceeded template size throttle setting reading part: {0}", part.Uri);
		return new TemplateInstantiationException(AccessServerMessageId.TemplateMaxSizeExceeded, maxBytes / 1048576);
	}
}
