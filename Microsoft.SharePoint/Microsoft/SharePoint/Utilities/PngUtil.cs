using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC9 RID: 8137
	internal class PngUtil
	{
		// Token: 0x06014110 RID: 82192 RVA: 0x007C615C File Offset: 0x007C435C
		public static void RemoveChunks(Stream input, Stream output, PngChunkType[] chunks)
		{
			PngUtil pngUtil = new PngUtil(input, output);
			List<uint> intChunks = new List<uint>(chunks.Length);
			Array.ForEach<PngChunkType>(chunks, delegate(PngChunkType value)
			{
				intChunks.Add((uint)value);
			});
			pngUtil.RemoveChunks(intChunks);
			intChunks = null;
		}

		// Token: 0x06014111 RID: 82193 RVA: 0x007C61AC File Offset: 0x007C43AC
		private PngUtil(Stream input, Stream output)
		{
			this.mInputStream = input;
			this.mOutputStream = output;
		}

		// Token: 0x06014112 RID: 82194 RVA: 0x007C61C4 File Offset: 0x007C43C4
		private void RemoveChunks(List<uint> chunks)
		{
			BinaryReader binaryReader = new BinaryReader(this.mInputStream);
			if (9894494448401390090UL != PngUtil.ReadNetwork64(binaryReader))
			{
				binaryReader = null;
				return;
			}
			BinaryWriter binaryWriter = new BinaryWriter(this.mOutputStream);
			PngUtil.WriteNetwork64(binaryWriter, 9894494448401390090UL);
			try
			{
				uint num2;
				do
				{
					uint num = PngUtil.ReadNetwork32(binaryReader);
					num2 = PngUtil.ReadNetwork32(binaryReader);
					byte[] array = binaryReader.ReadBytes((int)num);
					uint num3 = PngUtil.ReadNetwork32(binaryReader);
					if (!chunks.Contains(num2))
					{
						PngUtil.WriteNetwork32(binaryWriter, num);
						PngUtil.WriteNetwork32(binaryWriter, num2);
						binaryWriter.Write(array);
						PngUtil.WriteNetwork32(binaryWriter, num3);
					}
				}
				while (1229278788U != num2);
			}
			catch (EndOfStreamException)
			{
			}
			binaryReader = null;
			binaryWriter = null;
		}

		// Token: 0x06014113 RID: 82195 RVA: 0x007C6278 File Offset: 0x007C4478
		private static uint ReadNetwork32(BinaryReader reader)
		{
			return PngUtil.NetworkOrder(reader.ReadUInt32());
		}

		// Token: 0x06014114 RID: 82196 RVA: 0x007C6285 File Offset: 0x007C4485
		private static void WriteNetwork32(BinaryWriter writer, uint number)
		{
			writer.Write(PngUtil.NetworkOrder(number));
		}

		// Token: 0x06014115 RID: 82197 RVA: 0x007C6293 File Offset: 0x007C4493
		private static ulong ReadNetwork64(BinaryReader reader)
		{
			return PngUtil.NetworkOrder(reader.ReadUInt64());
		}

		// Token: 0x06014116 RID: 82198 RVA: 0x007C62A0 File Offset: 0x007C44A0
		private static void WriteNetwork64(BinaryWriter writer, ulong number)
		{
			writer.Write(PngUtil.NetworkOrder(number));
		}

		// Token: 0x06014117 RID: 82199 RVA: 0x007C62B0 File Offset: 0x007C44B0
		private static ulong NetworkOrder(ulong number)
		{
			return ((number >> 56) & 255UL) | ((number >> 40) & 65280UL) | ((number >> 24) & 16711680UL) | ((number >> 8) & (ulong)(-16777216)) | ((number << 8) & 1095216660480UL) | ((number << 24) & 280375465082880UL) | ((number << 40) & 71776119061217280UL) | ((number << 56) & 18374686479671623680UL);
		}

		// Token: 0x06014118 RID: 82200 RVA: 0x007C6326 File Offset: 0x007C4526
		private static uint NetworkOrder(uint number)
		{
			return ((number >> 24) & 255U) | ((number >> 8) & 65280U) | ((number << 8) & 16711680U) | ((number << 24) & 4278190080U);
		}

		// Token: 0x0400D233 RID: 53811
		private const ulong pngSignature = 9894494448401390090UL;

		// Token: 0x0400D234 RID: 53812
		private const uint pngChunkIEND = 1229278788U;

		// Token: 0x0400D235 RID: 53813
		private Stream mInputStream;

		// Token: 0x0400D236 RID: 53814
		private Stream mOutputStream;
	}
}
