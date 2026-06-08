using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F2 RID: 6642
	internal sealed class SPDocumentPreviewDataEntry : IEquatable<SPDocumentPreviewDataEntry>, IDisposable
	{
		// Token: 0x06010BD4 RID: 68564 RVA: 0x0067A770 File Offset: 0x00678970
		private SPDocumentPreviewDataEntry(string mimeType, int width, int height, PreviewImageSource source)
		{
			this.mimeType = mimeType ?? string.Empty;
			this.width = width;
			this.height = height;
			this.source = source;
		}

		// Token: 0x06010BD5 RID: 68565 RVA: 0x0067A7A0 File Offset: 0x006789A0
		internal SPDocumentPreviewDataEntry(string mimeType, int width, int height, Stream previewStream, PreviewImageSource source)
			: this(mimeType, width, height, source)
		{
			if (previewStream == null)
			{
				throw new ArgumentNullException("previewStream");
			}
			if (previewStream.Length > 2147483647L)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "previewStream is too long:{0} bytes", new object[] { previewStream.Length }));
			}
			this.previewStream = new SPChunkedStream((int)previewStream.Length);
			previewStream.CopyTo(this.previewStream);
		}

		// Token: 0x06010BD6 RID: 68566 RVA: 0x0067A822 File Offset: 0x00678A22
		internal SPDocumentPreviewDataEntry(string mimeType, int width, int height, byte[] previewBytes, PreviewImageSource source)
			: this(mimeType, width, height, source)
		{
			if (previewBytes == null)
			{
				throw new ArgumentNullException("previewBytes");
			}
			this.previewStream = new SPChunkedStream(previewBytes.Length);
			this.previewStream.Write(previewBytes, 0, previewBytes.Length);
		}

		// Token: 0x06010BD7 RID: 68567 RVA: 0x0067A860 File Offset: 0x00678A60
		internal SPDocumentPreviewDataEntry(BinaryReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			try
			{
				this.mimeType = reader.ReadString();
				this.width = reader.ReadInt32();
				this.height = reader.ReadInt32();
				if (this.width > 10000)
				{
					throw new InvalidDataException("invalid width, indicating corrupted stream");
				}
				if (this.height > 10000)
				{
					throw new InvalidDataException("invalid height, indicating corrupted stream");
				}
				int num = reader.ReadInt32();
				this.previewStream = new SPChunkedStream(num);
				SPDocumentPreviewDataEntry.ReadIntoStream(reader, this.previewStream, num);
				this.source = (PreviewImageSource)reader.ReadInt32();
			}
			catch (EndOfStreamException ex)
			{
				ULS.SendTraceTag(5248856U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewDataEntry::Could not parse stream. ex:{0}", new object[] { ex });
				throw new InvalidDataException("Could not parse stream", ex);
			}
			catch (Exception ex2)
			{
				throw new InvalidDataException("unknown exception, corrupted stream?", ex2);
			}
		}

		// Token: 0x06010BD8 RID: 68568 RVA: 0x0067A95C File Offset: 0x00678B5C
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

		// Token: 0x170052F0 RID: 21232
		// (get) Token: 0x06010BD9 RID: 68569 RVA: 0x0067A9A9 File Offset: 0x00678BA9
		internal string MimeType
		{
			get
			{
				return this.mimeType;
			}
		}

		// Token: 0x170052F1 RID: 21233
		// (get) Token: 0x06010BDA RID: 68570 RVA: 0x0067A9B1 File Offset: 0x00678BB1
		internal int PreviewByteLength
		{
			get
			{
				return (int)this.previewStream.Length;
			}
		}

		// Token: 0x170052F2 RID: 21234
		// (get) Token: 0x06010BDB RID: 68571 RVA: 0x0067A9BF File Offset: 0x00678BBF
		internal int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x170052F3 RID: 21235
		// (get) Token: 0x06010BDC RID: 68572 RVA: 0x0067A9C7 File Offset: 0x00678BC7
		internal int Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x170052F4 RID: 21236
		// (get) Token: 0x06010BDD RID: 68573 RVA: 0x0067A9CF File Offset: 0x00678BCF
		internal PreviewImageSource Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x06010BDE RID: 68574 RVA: 0x0067A9D8 File Offset: 0x00678BD8
		internal void Serialize(BinaryWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.Write(this.mimeType);
			writer.Write(this.width);
			writer.Write(this.height);
			writer.Write(this.PreviewByteLength);
			writer.Flush();
			this.previewStream.Position = 0L;
			this.previewStream.CopyTo(writer.BaseStream);
			writer.Write((int)this.source);
		}

		// Token: 0x06010BDF RID: 68575 RVA: 0x0067AA53 File Offset: 0x00678C53
		internal void WritePreviewBytes(Stream destinationStream)
		{
			if (destinationStream == null)
			{
				throw new ArgumentNullException("destinationStream");
			}
			this.previewStream.Position = 0L;
			this.previewStream.CopyTo(destinationStream);
		}

		// Token: 0x06010BE0 RID: 68576 RVA: 0x0067AA7C File Offset: 0x00678C7C
		public void Dispose()
		{
			this.previewStream.Dispose();
		}

		// Token: 0x06010BE1 RID: 68577 RVA: 0x0067AA8C File Offset: 0x00678C8C
		public override bool Equals(object obj)
		{
			SPDocumentPreviewDataEntry spdocumentPreviewDataEntry = obj as SPDocumentPreviewDataEntry;
			return spdocumentPreviewDataEntry != null && this.Equals(spdocumentPreviewDataEntry);
		}

		// Token: 0x06010BE2 RID: 68578 RVA: 0x0067AAAC File Offset: 0x00678CAC
		public override int GetHashCode()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06010BE3 RID: 68579 RVA: 0x0067AAB3 File Offset: 0x00678CB3
		public bool Equals(SPDocumentPreviewDataEntry other)
		{
			return SPDocumentPreviewDataEntry.Equals(this, other);
		}

		// Token: 0x06010BE4 RID: 68580 RVA: 0x0067AABC File Offset: 0x00678CBC
		private static bool CompareBytes(Stream first, Stream second)
		{
			if (first.Length != second.Length)
			{
				return false;
			}
			first.Position = 0L;
			second.Position = 0L;
			int num = 0;
			while ((long)num < second.Length)
			{
				if (first.ReadByte() != second.ReadByte())
				{
					return false;
				}
				num++;
			}
			return true;
		}

		// Token: 0x06010BE5 RID: 68581 RVA: 0x0067AB0C File Offset: 0x00678D0C
		private static bool Equals(SPDocumentPreviewDataEntry x, SPDocumentPreviewDataEntry y)
		{
			return x.MimeType.Equals(y.MimeType) && x.Width.Equals(y.Width) && x.Height.Equals(y.Height) && SPDocumentPreviewDataEntry.CompareBytes(x.previewStream, y.previewStream) && x.source.Equals(y.source);
		}

		// Token: 0x0400ABAE RID: 43950
		private const string ULSPrefix = "SPDocumentPreviewDataEntry::";

		// Token: 0x0400ABAF RID: 43951
		private readonly string mimeType;

		// Token: 0x0400ABB0 RID: 43952
		private readonly Stream previewStream;

		// Token: 0x0400ABB1 RID: 43953
		private readonly int width;

		// Token: 0x0400ABB2 RID: 43954
		private readonly int height;

		// Token: 0x0400ABB3 RID: 43955
		private readonly PreviewImageSource source;
	}
}
