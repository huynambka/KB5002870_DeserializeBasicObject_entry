using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal sealed class SPDocumentPreviewDataEntry : IEquatable<SPDocumentPreviewDataEntry>, IDisposable
{
	private const string ULSPrefix = "SPDocumentPreviewDataEntry::";

	private readonly string mimeType;

	private readonly Stream previewStream;

	private readonly int width;

	private readonly int height;

	private readonly PreviewImageSource source;

	internal string MimeType => mimeType;

	internal int PreviewByteLength => (int)previewStream.Length;

	internal int Height => height;

	internal int Width => width;

	internal PreviewImageSource Source => source;

	private SPDocumentPreviewDataEntry(string mimeType, int width, int height, PreviewImageSource source)
	{
		this.mimeType = mimeType ?? string.Empty;
		this.width = width;
		this.height = height;
		this.source = source;
	}

	internal SPDocumentPreviewDataEntry(string mimeType, int width, int height, Stream previewStream, PreviewImageSource source)
		: this(mimeType, width, height, source)
	{
		if (previewStream == null)
		{
			throw new ArgumentNullException("previewStream");
		}
		if (previewStream.Length > int.MaxValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "previewStream is too long:{0} bytes", new object[1] { previewStream.Length }));
		}
		this.previewStream = new SPChunkedStream((int)previewStream.Length);
		previewStream.CopyTo(this.previewStream);
	}

	internal SPDocumentPreviewDataEntry(string mimeType, int width, int height, byte[] previewBytes, PreviewImageSource source)
		: this(mimeType, width, height, source)
	{
		if (previewBytes == null)
		{
			throw new ArgumentNullException("previewBytes");
		}
		previewStream = new SPChunkedStream(previewBytes.Length);
		previewStream.Write(previewBytes, 0, previewBytes.Length);
	}

	internal SPDocumentPreviewDataEntry(BinaryReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		try
		{
			mimeType = reader.ReadString();
			width = reader.ReadInt32();
			height = reader.ReadInt32();
			if (width > 10000)
			{
				throw new InvalidDataException("invalid width, indicating corrupted stream");
			}
			if (height > 10000)
			{
				throw new InvalidDataException("invalid height, indicating corrupted stream");
			}
			int num = reader.ReadInt32();
			previewStream = new SPChunkedStream(num);
			ReadIntoStream(reader, previewStream, num);
			source = (PreviewImageSource)reader.ReadInt32();
		}
		catch (EndOfStreamException ex)
		{
			ULS.SendTraceTag(5248856u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewDataEntry::Could not parse stream. ex:{0}", ex);
			throw new InvalidDataException("Could not parse stream", ex);
		}
		catch (Exception innerException)
		{
			throw new InvalidDataException("unknown exception, corrupted stream?", innerException);
		}
	}

	internal static void ReadIntoStream(BinaryReader reader, Stream stream, int length)
	{
		byte[] array = new byte[1024];
		int num2;
		for (int i = 0; i < length; i += num2)
		{
			int num = Math.Min(array.Length, length - i);
			num2 = reader.Read(array, 0, num);
			if (num2 < num)
			{
				throw new InvalidDataException();
			}
			stream.Write(array, 0, num2);
		}
	}

	internal void Serialize(BinaryWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.Write(mimeType);
		writer.Write(width);
		writer.Write(height);
		writer.Write(PreviewByteLength);
		writer.Flush();
		previewStream.Position = 0L;
		previewStream.CopyTo(writer.BaseStream);
		writer.Write((int)source);
	}

	internal void WritePreviewBytes(Stream destinationStream)
	{
		if (destinationStream == null)
		{
			throw new ArgumentNullException("destinationStream");
		}
		previewStream.Position = 0L;
		previewStream.CopyTo(destinationStream);
	}

	public void Dispose()
	{
		previewStream.Dispose();
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SPDocumentPreviewDataEntry other))
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		throw new NotSupportedException();
	}

	public bool Equals(SPDocumentPreviewDataEntry other)
	{
		return Equals(this, other);
	}

	private static bool CompareBytes(Stream first, Stream second)
	{
		if (first.Length != second.Length)
		{
			return false;
		}
		first.Position = 0L;
		second.Position = 0L;
		for (int i = 0; i < second.Length; i++)
		{
			if (first.ReadByte() != second.ReadByte())
			{
				return false;
			}
		}
		return true;
	}

	private static bool Equals(SPDocumentPreviewDataEntry x, SPDocumentPreviewDataEntry y)
	{
		if (x.MimeType.Equals(y.MimeType) && x.Width.Equals(y.Width) && x.Height.Equals(y.Height) && CompareBytes(x.previewStream, y.previewStream))
		{
			return x.source.Equals(y.source);
		}
		return false;
	}
}
