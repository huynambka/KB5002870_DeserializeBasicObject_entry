using System;
using System.Globalization;
using System.IO;
using System.Text;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;

namespace Cobalt;

public static class ZipCheck
{
	private class ZipBitReader
	{
		private long _maxReadableBytes;

		private int _countOfBitsInBuffer;

		private ulong _returnValueBuffer;

		private long _initialPositionInBinaryReader;

		public CobaltRandomAccessBinaryReader BinaryReader { get; private set; }

		public long Position
		{
			get
			{
				checked
				{
					return BinaryReader.LogicalPosition - ((_countOfBitsInBuffer != 0) ? (1 + unchecked(checked(_countOfBitsInBuffer - 1) / 8)) : 0);
				}
			}
		}

		public long BitPosition => checked(Position * 8 + BitPositionInCurrentByte);

		public long RelativePosition => checked(Position - _initialPositionInBinaryReader);

		public int BitPositionInCurrentByte
		{
			get
			{
				checked
				{
					return 8 - unchecked(_countOfBitsInBuffer % 8);
				}
			}
		}

		public ZipBitReader(CobaltRandomAccessBinaryReader binaryReader)
		{
			InitDefaultValues(binaryReader);
		}

		public ZipBitReader(CobaltRandomAccessBinaryReader binaryReader, long maxReadableBytes)
		{
			InitDefaultValues(binaryReader);
			_maxReadableBytes = maxReadableBytes;
		}

		private void InitDefaultValues(CobaltRandomAccessBinaryReader binaryReader)
		{
			BinaryReader = binaryReader;
			_returnValueBuffer = 0uL;
			_countOfBitsInBuffer = 0;
			_maxReadableBytes = checked(binaryReader.Length - binaryReader.LogicalPosition);
			_initialPositionInBinaryReader = binaryReader.LogicalPosition;
		}

		private void EnsureBuffer()
		{
			if (_countOfBitsInBuffer != 0)
			{
				return;
			}
			checked
			{
				if (_maxReadableBytes >= 8)
				{
					_returnValueBuffer = BinaryReader.ReadUInt64();
					_countOfBitsInBuffer = 64;
					_maxReadableBytes -= 8L;
					return;
				}
				if (_maxReadableBytes >= 4)
				{
					_returnValueBuffer = BinaryReader.ReadUInt32();
					_countOfBitsInBuffer = 32;
					_maxReadableBytes -= 4L;
					return;
				}
				if (_maxReadableBytes >= 2)
				{
					_returnValueBuffer = BinaryReader.ReadUInt16();
					_countOfBitsInBuffer = 16;
					_maxReadableBytes -= 2L;
					return;
				}
				if (_maxReadableBytes-- == 0)
				{
					throw new ArgumentOutOfRangeException("BitReader Error: Attempt to read past end of range");
				}
				_returnValueBuffer = BinaryReader.ReadByte();
				_countOfBitsInBuffer = 8;
			}
		}

		public void FlushBufferToByteBoundary()
		{
			if (_countOfBitsInBuffer != 0)
			{
				int num = _countOfBitsInBuffer / 8;
				checked
				{
					BinaryReader.Position -= num;
					_maxReadableBytes += num;
					_countOfBitsInBuffer = 0;
				}
			}
		}

		public void SeekForward(long cb)
		{
			FlushBufferToByteBoundary();
			if (_maxReadableBytes >= 0 && cb > _maxReadableBytes)
			{
				throw new ArgumentOutOfRangeException("BitReader Error: Attempt to read past end of range");
			}
			BinaryReader.SeekForward(cb);
			checked
			{
				_maxReadableBytes -= cb;
			}
		}

		public byte ReadByte()
		{
			if (_countOfBitsInBuffer != 0)
			{
				throw new ArgumentOutOfRangeException("BitReader Error: Attempt to read bytes without first calling FlushBufferToByteBoundary");
			}
			checked
			{
				_maxReadableBytes--;
				return BinaryReader.ReadByte();
			}
		}

		public byte[] ReadBytes(int cb)
		{
			if (_countOfBitsInBuffer != 0)
			{
				throw new ArgumentOutOfRangeException("BitReader Error: Attempt to read bytes without first calling FlushBufferToByteBoundary");
			}
			checked
			{
				_maxReadableBytes -= cb;
				return BinaryReader.ReadBytes(cb);
			}
		}

		public uint ReadBit()
		{
			if (_countOfBitsInBuffer == 0)
			{
				EnsureBuffer();
			}
			checked
			{
				uint result = (uint)_returnValueBuffer & 1;
				_returnValueBuffer >>= 1;
				_countOfBitsInBuffer--;
				return result;
			}
		}

		public uint ReadBits(int cbit)
		{
			uint num = 0u;
			int i = 0;
			if (cbit == 0)
			{
				return num;
			}
			if (cbit > 32)
			{
				throw new ArgumentOutOfRangeException("BitReader Error: Attempt to read more than 32 bits");
			}
			checked
			{
				int num2;
				for (; i < cbit; i += num2)
				{
					int val = cbit - i;
					if (_countOfBitsInBuffer == 0)
					{
						EnsureBuffer();
					}
					num2 = Math.Min(val, _countOfBitsInBuffer);
					num |= (uint)((_returnValueBuffer & unchecked((ulong)(~(-1L << num2)))) << i);
					_returnValueBuffer >>= num2;
					_countOfBitsInBuffer -= num2;
				}
				return num;
			}
		}
	}

	private class DeflateBlockReader
	{
		private class HuffmanDecoder
		{
			private ushort[] _literalAlphabetCodeLengths;

			private ushort[] _literalAlphabetHuffmanCodes;

			private ushort[] _distanceAlphabetCodeLengths;

			private ushort[] _distanceAlphabetHuffmanCodes;

			private readonly int[] _literalAlphabetHuffCodeTree;

			private readonly int[] _distanceAlphabetHuffCodeTree;

			private int _numberOfNonZeroLiteralAlphabetCodeLengths;

			private int _numberOfNonZeroDistanceAlphabetCodeLengths;

			public HuffmanDecoder()
			{
				_literalAlphabetCodeLengths = new ushort[288];
				_literalAlphabetHuffmanCodes = new ushort[288];
				_numberOfNonZeroLiteralAlphabetCodeLengths = 288;
				checked
				{
					for (int i = 0; i < 288; i++)
					{
						ushort num = 8;
						if (i >= 144 && i <= 255)
						{
							num = 9;
						}
						else if (i >= 256 && i <= 279)
						{
							num = 7;
						}
						_literalAlphabetCodeLengths[i] = num;
					}
					CalcHuffmanCodes(_literalAlphabetCodeLengths, _literalAlphabetHuffmanCodes);
					CalculateHuffManCodeTree(_literalAlphabetCodeLengths, _literalAlphabetHuffmanCodes, out _literalAlphabetHuffCodeTree);
					_distanceAlphabetCodeLengths = new ushort[32];
					_distanceAlphabetHuffmanCodes = new ushort[32];
					_numberOfNonZeroDistanceAlphabetCodeLengths = _distanceAlphabetCodeLengths.Length;
					for (int i = 0; i < _distanceAlphabetCodeLengths.Length; i++)
					{
						_distanceAlphabetCodeLengths[i] = 5;
					}
					CalcHuffmanCodes(_distanceAlphabetCodeLengths, _distanceAlphabetHuffmanCodes);
					CalculateHuffManCodeTree(_distanceAlphabetCodeLengths, _distanceAlphabetHuffmanCodes, out _distanceAlphabetHuffCodeTree);
				}
			}

			public HuffmanDecoder(ZipBitReader bitReader, Progress progress)
			{
				ushort[] array = new ushort[19];
				ushort[] rgCodes = new ushort[19];
				_literalAlphabetCodeLengths = new ushort[286];
				_literalAlphabetHuffmanCodes = new ushort[286];
				_distanceAlphabetCodeLengths = new ushort[30];
				_distanceAlphabetHuffmanCodes = new ushort[30];
				long bitPosition = bitReader.BitPosition;
				uint num = bitReader.ReadBits(5);
				uint num2 = bitReader.ReadBits(5);
				uint num3 = bitReader.ReadBits(4);
				int[] rgHuffNodes;
				checked
				{
					progress.VerboseOutput.WriteLineFormat("HLIT = {0} -> {1} Literal/Length codes", num, num + 257);
					progress.VerboseOutput.WriteLineFormat("HDIST = {0} -> {1} Distance codes", num2, num2 + 1);
					progress.VerboseOutput.WriteLineFormat("HCLEN = {0} -> {1} Code Length codes", num3, num3 + 4);
					int[] array2 = new int[19]
					{
						16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
						11, 4, 12, 3, 13, 2, 14, 1, 15
					};
					for (int i = 0; i < num3 + 4; i++)
					{
						array[array2[i]] = (ushort)bitReader.ReadBits(3);
					}
					CalcHuffmanCodes(array, rgCodes);
					CalculateHuffManCodeTree(array, rgCodes, out rgHuffNodes);
				}
				progress.VerboseOutput.WriteLineFormat("Code Length Alphabet Huffman code lengths requires {0},{1} bytes", checked(bitReader.BitPosition - bitPosition) / 8, checked(bitReader.BitPosition - bitPosition) % 8);
				progress.VerboseOutput.WriteLineFormat("Reading Huffman encoded code lengths using above Huffman codes");
				long bitPosition2 = bitReader.BitPosition;
				ushort[] array3;
				checked
				{
					uint num4 = num + 257 + num2 + 1;
					array3 = new ushort[num4];
					for (int i = 0; i < num4; i++)
					{
						int bitsConsumed;
						ushort num5 = FetchNextChar(bitReader, rgHuffNodes, out bitsConsumed);
						uint num6 = ((i >= num + 257) ? (num + 257) : 0u);
						if (num5 <= 15)
						{
							array3[i] = num5;
							progress.VerboseOutput.WriteLineFormat("{0} {1} Code Length(v0-15) = {2}", (num6 == 0) ? "Literal" : "Distance", i - num6, num5);
							continue;
						}
						int num7 = 0;
						ushort num8 = 0;
						switch (num5)
						{
						case 16:
							num7 = 3 + (int)bitReader.ReadBits(2);
							num8 = array3[i - 1];
							progress.VerboseOutput.WriteLineFormat("{0} Copy Previous Code(v16) {1} times", (num6 == 0) ? "Literal" : "Distance", num7);
							break;
						case 17:
							num7 = 3 + (int)bitReader.ReadBits(3);
							num8 = 0;
							progress.VerboseOutput.WriteLineFormat("{0} Fill with zero next {1} length code (v17)", (num6 == 0) ? "Literal" : "Distance", num7);
							break;
						case 18:
							num7 = 11 + (int)bitReader.ReadBits(7);
							num8 = 0;
							progress.VerboseOutput.WriteLineFormat("{0} Fill with zero next {1} length code (v18)", (num6 == 0) ? "Literal" : "Distance", num7);
							break;
						default:
							progress.VerboseOutput.WriteLine("Bogus value returned");
							break;
						}
						while (true)
						{
							array3[i] = num8;
							if (--num7 == 0)
							{
								break;
							}
							i++;
						}
					}
				}
				progress.VerboseOutput.WriteLineFormat("Literal and Distance Huffman code lengths requires {0},{1} bytes", checked(bitReader.BitPosition - bitPosition2) / 8, checked(bitReader.BitPosition - bitPosition2) % 8);
				checked
				{
					int i;
					for (i = 0; i < num + 257; i++)
					{
						ushort num9 = array3[i];
						_literalAlphabetCodeLengths[i] = num9;
						if (num9 != 0)
						{
							_numberOfNonZeroLiteralAlphabetCodeLengths++;
						}
					}
					int num10 = 0;
					while (num10 < num2 + 1)
					{
						ushort num11 = array3[i];
						_distanceAlphabetCodeLengths[num10] = num11;
						if (num11 != 0)
						{
							_numberOfNonZeroDistanceAlphabetCodeLengths++;
						}
						num10++;
						i++;
					}
					CalcHuffmanCodes(_literalAlphabetCodeLengths, _literalAlphabetHuffmanCodes);
					CalculateHuffManCodeTree(_literalAlphabetCodeLengths, _literalAlphabetHuffmanCodes, out _literalAlphabetHuffCodeTree);
					if (progress.IsVerbosityEnabled(Verbosity.VerboseEx))
					{
						progress.VerboseOutput.WriteLine("Literal Alpahbet Huffman code Lengths and codes");
						string text = "     ";
						for (int j = 0; j < 16; j++)
						{
							text += string.Format(CultureInfo.InvariantCulture, "  {0,1:X}  ", new object[1] { j });
						}
						progress.VerboseOutput.WriteLine(text);
						for (int j = 0; j < unchecked(checked(num + 257) / 16) + 1; j++)
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "  {0,2:X} ", new object[1] { j });
							long num12 = Math.Min(16L, num + 257 - j * 16);
							for (int k = 0; k < num12; k++)
							{
								int num13 = j * 16 + k;
								unchecked
								{
									char c = (char)((num13 > 32 && num13 < 256) ? checked((ushort)num13) : 32);
									text2 += string.Format(CultureInfo.InvariantCulture, " {0,1} {1,1:X} ", new object[2]
									{
										c,
										_literalAlphabetCodeLengths[num13]
									});
								}
							}
							progress.VerboseOutput.WriteLine(text2);
						}
					}
					CalcHuffmanCodes(_distanceAlphabetCodeLengths, _distanceAlphabetHuffmanCodes);
					CalculateHuffManCodeTree(_distanceAlphabetCodeLengths, _distanceAlphabetHuffmanCodes, out _distanceAlphabetHuffCodeTree);
				}
			}

			public ushort FetchNextLiteralCode(ZipBitReader bitReader, out int bitsConsumed)
			{
				return FetchNextChar(bitReader, _literalAlphabetHuffCodeTree, out bitsConsumed);
			}

			public ushort FetchNextDistanceChar(ZipBitReader bitReader, out int bitsConsumed)
			{
				return FetchNextChar(bitReader, _distanceAlphabetHuffCodeTree, out bitsConsumed);
			}

			private static ushort FetchNextChar(ZipBitReader bitReader, int[] rgHuffCodeTree, out int bitsConsumed)
			{
				checked
				{
					int num = rgHuffCodeTree.Length - 2;
					bitsConsumed = 0;
					do
					{
						num = rgHuffCodeTree[(int)bitReader.ReadBits(1) + num];
						bitsConsumed++;
					}
					while (num >= 0);
					return (ushort)(-(num + 1));
				}
			}

			private static void CalculateHuffManCodeTree(ushort[] rgCodeLengths, ushort[] rgCodes, out int[] rgHuffNodes)
			{
				int num = 0;
				int num2 = 0;
				if (rgCodeLengths.Length != rgCodes.Length)
				{
					throw new ArgumentException();
				}
				checked
				{
					foreach (ushort num3 in rgCodeLengths)
					{
						if (num3 != 0)
						{
							num++;
						}
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
					rgHuffNodes = new int[(num - 1) * 2];
					int num4 = 0;
					int num5 = 0;
					for (int num6 = num2; num6 > 0; num6--)
					{
						int num7 = num4;
						for (int j = 0; j < rgCodeLengths.Length; j++)
						{
							if (rgCodeLengths[j] == num6)
							{
								rgHuffNodes[num4++] = -1 - j;
							}
						}
						for (int k = num5; k < num7; k += 2)
						{
							rgHuffNodes[num4++] = k;
						}
						num5 = num7;
					}
				}
			}

			private static void CalcHuffmanCodes(ushort[] rgCodeLengths, ushort[] rgCodes)
			{
				if (rgCodeLengths.Length != rgCodes.Length)
				{
					throw new ArgumentException();
				}
				ushort[] array = new ushort[32];
				ushort[] array2 = new ushort[32];
				int num = 0;
				checked
				{
					foreach (int num2 in rgCodeLengths)
					{
						ref ushort reference = ref array[num2];
						reference = (ushort)unchecked((int)checked(unchecked((uint)reference) + 1u));
						if (num2 > num)
						{
							num = num2;
						}
					}
					ushort num3 = 0;
					array[0] = 0;
					for (int j = 1; j <= num; j++)
					{
						num3 = (array2[j] = (ushort)(num3 + array[j - 1] << 1));
					}
					for (int k = 0; k < rgCodeLengths.Length; k++)
					{
						ushort num4 = rgCodeLengths[k];
						if (num4 != 0)
						{
							rgCodes[k] = array2[num4];
							ref ushort reference2 = ref array2[num4];
							reference2 = (ushort)unchecked((int)checked(unchecked((uint)reference2) + 1u));
						}
					}
				}
			}
		}

		private readonly int _blockType;

		private readonly ushort _len;

		private readonly HuffmanDecoder _huffmanDecoder;

		private readonly ZipCrc32 _crc32;

		private long _totalLiteralBits;

		private long _totalLiteralChars;

		private long _totalLengthDistanceBits;

		private long _totalLengthDistanceSequences;

		private long _totalCharsCopied;

		public DeflateBlockReader(ZipBitReader bitReader, ZipCrc32 crc32, int blockType, Progress progress)
		{
			_blockType = blockType;
			_crc32 = crc32;
			_totalLiteralChars = 0L;
			_totalLiteralBits = 0L;
			_totalLengthDistanceBits = 0L;
			_totalLengthDistanceSequences = 0L;
			_totalCharsCopied = 0L;
			checked
			{
				switch (blockType)
				{
				case 0:
				{
					bitReader.FlushBufferToByteBoundary();
					_len = (ushort)bitReader.ReadBits(16);
					ushort num = (ushort)bitReader.ReadBits(16);
					if (_len != (num ^ 0xFFFF))
					{
						progress.VerboseOutput.WriteLineFormat("Uncompressed block size corrupt. LEN = {0}, while NLEN = {1}", _len, num);
					}
					break;
				}
				case 1:
					_huffmanDecoder = new HuffmanDecoder();
					break;
				case 2:
					_huffmanDecoder = new HuffmanDecoder(bitReader, progress);
					break;
				}
			}
		}

		public bool ReadBlockIntoBuffer(ref ZipBitReader bitReader, ref MemoryStream memoryStream, Progress progress)
		{
			if (_blockType == 0)
			{
				bitReader.FlushBufferToByteBoundary();
				int len = _len;
				while (checked(len--) > 0)
				{
					byte b = bitReader.ReadByte();
					_crc32.UpdateCrc(b);
					memoryStream.WriteByte(b);
				}
			}
			else
			{
				checked
				{
					int bitsConsumed;
					while (true)
					{
						ushort num = _huffmanDecoder.FetchNextLiteralCode(bitReader, out bitsConsumed);
						if (num <= 255)
						{
							memoryStream.WriteByte((byte)num);
							_crc32.UpdateCrc((byte)num);
							_totalLiteralBits += bitsConsumed;
							_totalLiteralChars++;
							continue;
						}
						if (num == 256)
						{
							break;
						}
						int num2;
						int num3;
						if (num <= 264)
						{
							num2 = 3 + (num - 257);
							num3 = 0;
						}
						else if (num <= 268)
						{
							num2 = 11 + 2 * (num - 265);
							num3 = 1;
						}
						else if (num <= 272)
						{
							num2 = 19 + 4 * (num - 269);
							num3 = 2;
						}
						else if (num <= 276)
						{
							num2 = 35 + 8 * (num - 273);
							num3 = 3;
						}
						else if (num <= 280)
						{
							num2 = 67 + 16 * (num - 277);
							num3 = 4;
						}
						else if (num <= 284)
						{
							num2 = 131 + 32 * (num - 281);
							num3 = 5;
						}
						else
						{
							num2 = 258;
							num3 = 0;
						}
						if (num3 > 0)
						{
							num2 += (int)bitReader.ReadBits(num3);
						}
						bitsConsumed += num3;
						int bitsConsumed2;
						ushort num4 = _huffmanDecoder.FetchNextDistanceChar(bitReader, out bitsConsumed2);
						int num5 = 0;
						if (num4 <= 3)
						{
							num5 = num4 + 1;
							num3 = 0;
						}
						else
						{
							num3 = num4 - 2 >> 1;
							num5 = (2 << num3) + 1;
							if ((num4 & 1) != 0)
							{
								num5 += 2 << num3 - 1;
							}
						}
						if (num3 > 0)
						{
							num5 += (int)bitReader.ReadBits(num3);
						}
						_totalLengthDistanceBits += bitsConsumed + bitsConsumed2 + num3;
						_totalLengthDistanceSequences++;
						_totalCharsCopied += num2;
						while (num2-- > 0)
						{
							long position = memoryStream.Position;
							memoryStream.Position = position - num5;
							byte b2 = (byte)memoryStream.ReadByte();
							_crc32.UpdateCrc(b2);
							memoryStream.Position = position;
							memoryStream.WriteByte(b2);
						}
					}
					_totalLiteralBits += bitsConsumed;
					_totalLiteralChars++;
				}
				if (progress.IsVerbosityEnabled(Verbosity.Verbose))
				{
					progress.VerboseOutput.WriteLineFormat("Total Literal Bits, Bytes, Chars = {0}, {1}, {2} Avg = {3:F3}", _totalLiteralBits, _totalLiteralBits / 8, _totalLiteralChars, (float)_totalLiteralBits / (float)_totalLiteralChars);
					progress.VerboseOutput.WriteLineFormat("Total Length Distance Bits, Bytes, Seqs = {0}, {1}, {2} Avg = {3:F3} Avg Len = {4:F3}", _totalLengthDistanceBits, _totalLengthDistanceBits / 8, _totalLengthDistanceSequences, (float)_totalLengthDistanceBits / (float)_totalLengthDistanceSequences, (float)_totalCharsCopied / (float)_totalLengthDistanceSequences);
				}
			}
			return true;
		}
	}

	private static bool FReadDataDescriptor(CobaltRandomAccessBinaryReader binaryReader, out uint crc, out ulong compressedSize, out ulong uncompressedSize)
	{
		long logicalPosition = binaryReader.LogicalPosition;
		checked
		{
			binaryReader.Position += 12L;
			uint num = binaryReader.ReadUInt32();
			if (num == 67324752 || num == 33639248)
			{
				binaryReader.Position = logicalPosition;
				crc = binaryReader.ReadUInt32();
				compressedSize = binaryReader.ReadUInt32();
				uncompressedSize = binaryReader.ReadUInt32();
				return true;
			}
			binaryReader.Position = logicalPosition + 20;
			num = binaryReader.ReadUInt32();
			if (num == 67324752 || num == 33639248)
			{
				binaryReader.Position = logicalPosition;
				crc = binaryReader.ReadUInt32();
				compressedSize = binaryReader.ReadUInt64();
				uncompressedSize = binaryReader.ReadUInt64();
				return true;
			}
			crc = 0u;
			compressedSize = 0uL;
			uncompressedSize = 0uL;
			return false;
		}
	}

	public static ZipCheckResults Analyze(Bytes file, Progress progress = null, bool checkDataCrc = true)
	{
		checked
		{
			using (progress = Progress.Ensure(progress, "Analyzing zip structure"))
			{
				if (file.Length <= 4 || new CobaltRandomAccessBinaryReader(file, 0L).ReadUInt32() != 67324752)
				{
					return ZipCheckResults.ForNonZipFile;
				}
				CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(new ProgressBytes(file, progress), 0L);
				ZipCheckResults.Builder builder = new ZipCheckResults.Builder();
				ZipExtendedInformationHeader zipExtendedInformationHeader = new ZipExtendedInformationHeader();
				Zip64ExtendedInformation zip64ExtendedInformation = new Zip64ExtendedInformation();
				ulong[,] array = new ulong[16, 2]
				{
					{ 1024uL, 0uL },
					{ 2048uL, 0uL },
					{ 3072uL, 0uL },
					{ 4096uL, 0uL },
					{ 8192uL, 0uL },
					{ 16384uL, 0uL },
					{ 32768uL, 0uL },
					{ 65536uL, 0uL },
					{ 131072uL, 0uL },
					{ 262144uL, 0uL },
					{ 524288uL, 0uL },
					{ 1048576uL, 0uL },
					{ 2097152uL, 0uL },
					{ 4194304uL, 0uL },
					{ 8388608uL, 0uL },
					{ 2147483648uL, 0uL }
				};
				try
				{
					Range range = Range.CreateFromMinMax(0, (ulong)file.Length);
					bool flag = false;
					ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
					progress.VerboseOutput.WriteLine("Looking for inline Zip Headers");
					uint num;
					while (true)
					{
						if (!range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, 30u)))
						{
							builder.AddIssue("File Looks truncated, expected Zip Local File Header but stream contains too few bytes");
							num = 0u;
							break;
						}
						ZipLocalFileHeader zipLocalFileHeader = ZipLocalFileHeader.CreateAndLoad(cobaltRandomAccessBinaryReader);
						num = zipLocalFileHeader.LocalFileHeaderSignature;
						if (num != 67324752)
						{
							if (builder.ZipLocalFileHeaders.Count == 0)
							{
								builder.AddIssue("No Zip Headers Found...Not a Zip file");
								return builder.ToResults();
							}
							cobaltRandomAccessBinaryReader.Position -= 30L;
							break;
						}
						builder.ZipLocalFileHeaders.Add(zipLocalFileHeader);
						if (!range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipLocalFileHeader.FileNameLength)))
						{
							builder.AddIssue("File Looks truncated, expected Zip Local File Header path but stream contains too few bytes");
							return builder.ToResults();
						}
						string text = aSCIIEncoding.GetString(cobaltRandomAccessBinaryReader.ReadBytes(zipLocalFileHeader.FileNameLength));
						builder.ZipLocalFileHeaderPaths.Add(text);
						ulong num2 = 30u + unchecked((uint)zipLocalFileHeader.FileNameLength) + zipLocalFileHeader.ExtraFieldLength + zipLocalFileHeader.CompressedSize;
						if (builder.ZipLocalFileHeaders.Count == 1)
						{
							progress.VerboseOutput.WriteLine("Found inline Zip Header...Dumping inline zip headers");
							progress.VerboseOutput.WriteLineFormat("{0,-3}{1,8}{2,8}{3,8}{4,8} Path", "", "CSize", "UCSize", "XSize", "cbTotal");
						}
						string line = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8}{4,8} " + text, builder.ZipLocalFileHeaders.Count, zipLocalFileHeader.CompressedSize, zipLocalFileHeader.UncompressedSize, zipLocalFileHeader.ExtraFieldLength, num2);
						if (zipLocalFileHeader.ExtraFieldLength != 0 && !range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipLocalFileHeader.ExtraFieldLength)))
						{
							builder.AddIssue("File Looks truncated, expected Zip Local File Header Extra Field Data but stream contains too few bytes");
							return builder.ToResults();
						}
						Range range2 = Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipLocalFileHeader.ExtraFieldLength);
						while ((ulong)cobaltRandomAccessBinaryReader.LogicalPosition < range2.Max)
						{
							zipExtendedInformationHeader.Load(cobaltRandomAccessBinaryReader);
							if (zipExtendedInformationHeader.HeaderID == 1)
							{
								if (!zip64ExtendedInformation.FLoad(cobaltRandomAccessBinaryReader, fLocalHeader: false, zipExtendedInformationHeader.DataSize, (uint)zipLocalFileHeader.UncompressedSize, (uint)zipLocalFileHeader.CompressedSize, 0u, 0))
								{
									throw new EndOfStreamException("Extra block size not large enough for Zip64ExtendedInformation");
								}
								zipLocalFileHeader.UncompressedSize = zip64ExtendedInformation.SizeOriginal;
								zipLocalFileHeader.CompressedSize = zip64ExtendedInformation.SizeCompressed;
								line = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8}{4,8} " + text + "::Zip64", builder.ZipLocalFileHeaders.Count, zipLocalFileHeader.CompressedSize, zipLocalFileHeader.UncompressedSize, zipLocalFileHeader.ExtraFieldLength, num2);
							}
							else
							{
								cobaltRandomAccessBinaryReader.SeekForward(zipExtendedInformationHeader.DataSize);
							}
						}
						if (zipLocalFileHeader.CompressedSize != 0 && !range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipLocalFileHeader.CompressedSize)))
						{
							builder.AddIssue("File Looks truncated, expected Zip Local File Data but stream contains too few bytes");
							return builder.ToResults();
						}
						if (zipLocalFileHeader.CompressionMethod == 8)
						{
							if (progress.IsVerbosityEnabled(Verbosity.Verbose) || checkDataCrc || zipLocalFileHeader.FHasDataDescriptor())
							{
								long logicalPosition = cobaltRandomAccessBinaryReader.LogicalPosition;
								if (progress.IsVerbosityEnabled(Verbosity.Verbose))
								{
									progress.VerboseOutput.WriteLine(line);
									line = "<<End>>";
								}
								ulong uncompressedSize;
								using (Progress progress2 = progress.CreateChildProgress())
								{
									AnalyzeCompressedData(cobaltRandomAccessBinaryReader, builder, progress2, zipLocalFileHeader.FHasDataDescriptor() ? ulong.MaxValue : zipLocalFileHeader.CompressedSize, zipLocalFileHeader.Crc32, out uncompressedSize);
								}
								if (zipLocalFileHeader.FHasDataDescriptor())
								{
									long logicalPosition2 = cobaltRandomAccessBinaryReader.LogicalPosition;
									if (cobaltRandomAccessBinaryReader.ReadUInt32() == 134695760 && FReadDataDescriptor(cobaltRandomAccessBinaryReader, out zipLocalFileHeader.Crc32, out zipLocalFileHeader.CompressedSize, out zipLocalFileHeader.UncompressedSize))
									{
										num2 += zipLocalFileHeader.CompressedSize;
										line = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8}{4,8} " + text + "::DD", builder.ZipLocalFileHeaders.Count, zipLocalFileHeader.CompressedSize, zipLocalFileHeader.UncompressedSize, zipLocalFileHeader.ExtraFieldLength, num2);
									}
									else
									{
										cobaltRandomAccessBinaryReader.Position = logicalPosition2;
										zipLocalFileHeader.CompressedSize = (ulong)(cobaltRandomAccessBinaryReader.LogicalPosition - logicalPosition);
										zipLocalFileHeader.UncompressedSize = uncompressedSize;
										num2 += zipLocalFileHeader.CompressedSize;
										builder.AddIssue("Missing Data Descriptor. Calculating compressedSize and uncompressedSize");
										line = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8}{4,8} " + text + "::Deflate Calc", builder.ZipLocalFileHeaders.Count, zipLocalFileHeader.CompressedSize, zipLocalFileHeader.UncompressedSize, zipLocalFileHeader.ExtraFieldLength, num2);
									}
								}
							}
							else
							{
								cobaltRandomAccessBinaryReader.Position += (long)zipLocalFileHeader.CompressedSize;
							}
						}
						else if (zipLocalFileHeader.CompressionMethod == 0)
						{
							ZipCrc32 zipCrc = new ZipCrc32();
							if (zipLocalFileHeader.FHasDataDescriptor())
							{
								uint runningHash = 0u;
								byte[] array2 = new byte[4] { 80, 75, 7, 8 };
								int num3 = 0;
								while (true)
								{
									byte b = cobaltRandomAccessBinaryReader.ReadByte();
									if (b == array2[num3])
									{
										if (num3 == 0)
										{
											runningHash = zipCrc.RunningHash;
										}
										num3++;
									}
									else
									{
										num3 = 0;
									}
									if (num3 > 3)
									{
										long logicalPosition3 = cobaltRandomAccessBinaryReader.LogicalPosition;
										if (FReadDataDescriptor(cobaltRandomAccessBinaryReader, out zipLocalFileHeader.Crc32, out zipLocalFileHeader.CompressedSize, out zipLocalFileHeader.UncompressedSize))
										{
											break;
										}
										num3 = 0;
										cobaltRandomAccessBinaryReader.Position = logicalPosition3;
									}
									zipCrc.UpdateCrc(b);
								}
								num2 += zipLocalFileHeader.CompressedSize;
								line = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8}{4,8} " + text + "::DD", builder.ZipLocalFileHeaders.Count, zipLocalFileHeader.CompressedSize, zipLocalFileHeader.UncompressedSize, zipLocalFileHeader.ExtraFieldLength, num2);
								zipCrc.RunningHash = runningHash;
							}
							else if (checkDataCrc)
							{
								for (ulong num4 = zipLocalFileHeader.CompressedSize; num4 != 0; num4--)
								{
									zipCrc.UpdateCrc(cobaltRandomAccessBinaryReader.ReadByte());
								}
							}
							else
							{
								cobaltRandomAccessBinaryReader.Position += (long)zipLocalFileHeader.CompressedSize;
							}
							if (checkDataCrc && zipLocalFileHeader.Crc32 != zipCrc.FinalizeAndReturnCrc())
							{
								progress.VerboseOutput.WriteLineFormat("Header CRC: {0:X8} != Data CRC: {1:X8}...Possible CORRUPT FILE.", zipLocalFileHeader.LocalFileHeaderSignature, zipCrc.FinalizeAndReturnCrc());
							}
						}
						else
						{
							if (checkDataCrc)
							{
								builder.AddIssue($"No CRC check...unsupported compression type {zipLocalFileHeader.CompressionMethod}");
							}
							cobaltRandomAccessBinaryReader.Position += (long)zipLocalFileHeader.CompressedSize;
						}
						progress.VerboseOutput.WriteLine(line);
						for (int i = 0; i < 16; i++)
						{
							if (num2 < array[i, 0])
							{
								array[i, 1]++;
								break;
							}
						}
					}
					progress.VerboseOutput.WriteLine("Found " + builder.ZipLocalFileHeaders.Count + " Zip Headers\n");
					progress.VerboseOutput.WriteLine("Looking for Central Directory");
					if (num != 33639248)
					{
						builder.AddIssue("+++++No Central Directory Found after Local Zip items++++++ Finding Central Directory");
						cobaltRandomAccessBinaryReader.Position = file.Length - 22;
						ZipEndOfCentralDirectoryRecord zipEndOfCentralDirectoryRecord = ZipEndOfCentralDirectoryRecord.CreateAndLoad(cobaltRandomAccessBinaryReader);
						if (zipEndOfCentralDirectoryRecord.EndOfCentralDirSignature != 101010256)
						{
							builder.IsCorrupt = true;
							builder.AddIssue("Could not find central directory End Record");
							return builder.ToResults();
						}
						cobaltRandomAccessBinaryReader.Position = zipEndOfCentralDirectoryRecord.OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber;
					}
					while (true)
					{
						if (!range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, 46u)))
						{
							if (builder.ZipCentralDirectoryFileHeaders.Count != 0)
							{
								break;
							}
							builder.IsCorrupt = true;
							builder.AddIssue("File Looks truncated, expected Zip Central Directory File Header but stream contains too few bytes");
							return builder.ToResults();
						}
						ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = ZipCentralDirectoryFileHeader.CreateAndLoad(cobaltRandomAccessBinaryReader);
						if (zipCentralDirectoryFileHeader.CentralFileHeaderSignature != 33639248)
						{
							cobaltRandomAccessBinaryReader.Position -= 46L;
							break;
						}
						builder.ZipCentralDirectoryFileHeaders.Add(zipCentralDirectoryFileHeader);
						if (!range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipCentralDirectoryFileHeader.FileNameLength)))
						{
							builder.IsCorrupt = true;
							builder.AddIssue("File Looks truncated, expected Zip Central Directory File Header Path but stream contains too few bytes");
							return builder.ToResults();
						}
						string text2 = aSCIIEncoding.GetString(cobaltRandomAccessBinaryReader.ReadBytes(zipCentralDirectoryFileHeader.FileNameLength));
						if (builder.ZipCentralDirectoryFileHeaders.Count == 1)
						{
							progress.VerboseOutput.WriteLine("Found Zip Central Directory...Dumping Central Directory Table");
							progress.VerboseOutput.WriteLineFormat("{0,-3}{1,8}{2,8}{3,8} {4,8} Path", "", "CSize", "UCSize", "XSize", "CRC");
						}
						string line2 = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8} {4:X8} " + text2, builder.ZipCentralDirectoryFileHeaders.Count, zipCentralDirectoryFileHeader.CompressedSize, zipCentralDirectoryFileHeader.UncompressedSize, zipCentralDirectoryFileHeader.ExtraFieldLength, zipCentralDirectoryFileHeader.Crc32);
						builder.ZipCentralDirectoryHeaderPaths.Add(text2);
						if (unchecked((ulong)zipCentralDirectoryFileHeader.ExtraFieldLength) + unchecked((ulong)zipCentralDirectoryFileHeader.FileCommentLength) != 0 && !range.Contains(Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, unchecked((ulong)zipCentralDirectoryFileHeader.ExtraFieldLength) + unchecked((ulong)zipCentralDirectoryFileHeader.FileCommentLength))))
						{
							builder.IsCorrupt = true;
							builder.AddIssue("File Looks truncated, expected Zip Central Directory File Header Extra and comment data but stream contains too few bytes");
							return builder.ToResults();
						}
						Range range3 = Range.CreateFromFirstAndSize((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, zipCentralDirectoryFileHeader.ExtraFieldLength);
						while ((ulong)cobaltRandomAccessBinaryReader.LogicalPosition < range3.Max)
						{
							zipExtendedInformationHeader.Load(cobaltRandomAccessBinaryReader);
							if (zipExtendedInformationHeader.HeaderID == 1)
							{
								if (!zip64ExtendedInformation.FLoad(cobaltRandomAccessBinaryReader, fLocalHeader: false, zipExtendedInformationHeader.DataSize, (uint)zipCentralDirectoryFileHeader.UncompressedSize, (uint)zipCentralDirectoryFileHeader.CompressedSize, (uint)zipCentralDirectoryFileHeader.RelativeOffsetOfLocalHeader, (ushort)zipCentralDirectoryFileHeader.DiskNumberStart))
								{
									throw new EndOfStreamException("Extra block size not large enough for Zip64ExtendedInformation");
								}
								zipCentralDirectoryFileHeader.UncompressedSize = zip64ExtendedInformation.SizeOriginal;
								zipCentralDirectoryFileHeader.CompressedSize = zip64ExtendedInformation.SizeCompressed;
								zipCentralDirectoryFileHeader.RelativeOffsetOfLocalHeader = zip64ExtendedInformation.RelativeHeaderOffset;
								zipCentralDirectoryFileHeader.DiskNumberStart = zip64ExtendedInformation.DiskStartNumber;
								line2 = string.Format(CultureInfo.InvariantCulture, "{0,-3}{1,8}{2,8}{3,8} {4:X8} " + text2 + "::Zip64", builder.ZipCentralDirectoryFileHeaders.Count, zipCentralDirectoryFileHeader.CompressedSize, zipCentralDirectoryFileHeader.UncompressedSize, zipCentralDirectoryFileHeader.ExtraFieldLength, zipCentralDirectoryFileHeader.Crc32);
							}
							else
							{
								cobaltRandomAccessBinaryReader.SeekForward(zipExtendedInformationHeader.DataSize);
							}
						}
						progress.VerboseOutput.WriteLine(line2);
						cobaltRandomAccessBinaryReader.SeekForward(zipCentralDirectoryFileHeader.FileCommentLength);
					}
					progress.VerboseOutput.WriteLine("Found " + builder.ZipCentralDirectoryFileHeaders.Count + " Zip Central Directory Headers\n");
					num = cobaltRandomAccessBinaryReader.ReadUInt32();
					if (num != 101010256 && num != 101075792)
					{
						builder.IsCorrupt = true;
						builder.AddIssue("End of Central Directory Signature missing at end of chain of central headers");
						return builder.ToResults();
					}
					if (builder.ZipLocalFileHeaders.Count != builder.ZipCentralDirectoryFileHeaders.Count)
					{
						builder.AddIssue("Central Directory and Local Header table contain different number of elements. Attempting diff anyway.");
						flag = true;
					}
					progress.VerboseOutput.WriteLine("\nDiffing Central Directory and Local Header table");
					int j = 0;
					for (int num5 = ((builder.ZipLocalFileHeaders.Count < builder.ZipCentralDirectoryFileHeaders.Count) ? builder.ZipLocalFileHeaders.Count : builder.ZipCentralDirectoryFileHeaders.Count); j < num5; j++)
					{
						ZipLocalFileHeader zipLocalFileHeader = builder.ZipLocalFileHeaders[j];
						ZipCentralDirectoryFileHeader zipCentralDirectoryFileHeader = builder.ZipCentralDirectoryFileHeaders[j];
						int num6 = j + 1;
						if (zipLocalFileHeader.VersionNeededToExtract != zipCentralDirectoryFileHeader.VersionNeededToExtract)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH wVerwVersionRequired " + zipLocalFileHeader.VersionNeededToExtract + " <> CD VersionNeededToExtract " + zipCentralDirectoryFileHeader.VersionNeededToExtract);
							flag = true;
						}
						if (zipLocalFileHeader.GeneralPurposeBitFlag != zipCentralDirectoryFileHeader.GeneralPurposeBitFlag)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH GeneralPurposeBitFlag " + zipLocalFileHeader.GeneralPurposeBitFlag + " <> CD GeneralPurposeBitFlag " + zipCentralDirectoryFileHeader.GeneralPurposeBitFlag);
						}
						if (zipLocalFileHeader.CompressionMethod != zipCentralDirectoryFileHeader.CompressionMethod)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH CompressionMethod " + zipLocalFileHeader.CompressionMethod + " <> CD CompressionMethod " + zipCentralDirectoryFileHeader.CompressionMethod);
							flag = true;
						}
						if (zipLocalFileHeader.LastModFileTime != zipCentralDirectoryFileHeader.LastModFileTime)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH LastModFileTime " + zipLocalFileHeader.LastModFileTime + " <> CD LastModFileTime " + zipCentralDirectoryFileHeader.LastModFileTime);
							flag = true;
						}
						if (zipLocalFileHeader.LastModFileDate != zipCentralDirectoryFileHeader.LastModFileDate)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH LastModFileDate " + zipLocalFileHeader.LastModFileDate + " <> CD LastModFileDate " + zipCentralDirectoryFileHeader.LastModFileDate);
							flag = true;
						}
						if (zipLocalFileHeader.Crc32 != zipCentralDirectoryFileHeader.Crc32)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH Crc32 " + zipLocalFileHeader.Crc32 + " <> CD Crc32" + zipCentralDirectoryFileHeader.Crc32);
							flag = true;
						}
						if (zipLocalFileHeader.CompressedSize != zipCentralDirectoryFileHeader.CompressedSize)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH CompressedSize " + zipLocalFileHeader.CompressedSize + " <> CD CompressedSize " + zipCentralDirectoryFileHeader.CompressedSize);
							flag = true;
						}
						if (zipLocalFileHeader.UncompressedSize != zipCentralDirectoryFileHeader.UncompressedSize)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH UncompressedSize " + zipLocalFileHeader.UncompressedSize + " <> CD UncompressedSize " + zipCentralDirectoryFileHeader.UncompressedSize);
							flag = true;
						}
						if (zipLocalFileHeader.FileNameLength != zipCentralDirectoryFileHeader.FileNameLength)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH FileNameLength " + zipLocalFileHeader.FileNameLength + " <> CD FileNameLength " + zipCentralDirectoryFileHeader.FileNameLength);
							flag = true;
						}
						if (zipLocalFileHeader.ExtraFieldLength != zipCentralDirectoryFileHeader.ExtraFieldLength)
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH ExtraFieldLength " + zipLocalFileHeader.ExtraFieldLength + " <> CD ExtraFieldLength " + zipCentralDirectoryFileHeader.ExtraFieldLength + " (expected in metro files)");
						}
						if (builder.ZipLocalFileHeaderPaths[j] != builder.ZipCentralDirectoryHeaderPaths[j])
						{
							progress.VerboseOutput.WriteLine(num6 + ": LH FileHeaderPath " + builder.ZipLocalFileHeaderPaths[j] + " <> CD ExtraFieldLength " + builder.ZipCentralDirectoryHeaderPaths[j]);
							flag = true;
						}
					}
					if (flag)
					{
						builder.AddIssue("ERROR: most likely CORRUPT. Inline Zip Headers do not match Zip Central Directory.");
						builder.IsCorrupt = true;
					}
					else
					{
						builder.IsCorrupt = false;
					}
					progress.VerboseOutput.WriteLine("Historgram of Chunks Sizes:");
					ulong num7 = 0uL;
					for (int k = 0; k < 16; k++)
					{
						progress.VerboseOutput.WriteLine("There were " + array[k, 1] + " between " + num7 + " and " + array[k, 0]);
						num7 = array[k, 0];
					}
				}
				catch (Exception ex)
				{
					builder.IsCorrupt = true;
					builder.AddIssue(ex.Message);
				}
				return builder.ToResults();
			}
		}
	}

	private static void AnalyzeCompressedData(CobaltRandomAccessBinaryReader binaryReader, ZipCheckResults.Builder resultBuilder, Progress progress, ulong compressedSizeInBytes, uint headerCrc32, out ulong uncompressedSize)
	{
		MemoryStream memoryStream = null;
		checked
		{
			try
			{
				ZipBitReader bitReader = new ZipBitReader(binaryReader, (long)compressedSizeInBytes);
				memoryStream = new MemoryStream(4096);
				ZipCrc32 zipCrc = new ZipCrc32();
				uint num2;
				do
				{
					long relativePosition = bitReader.RelativePosition;
					long num = bitReader.BitPositionInCurrentByte;
					long position = memoryStream.Position;
					num2 = bitReader.ReadBits(1);
					uint num3 = bitReader.ReadBits(2);
					if (num3 > 2)
					{
						resultBuilder.AddIssue("Invalid bType found in block");
						break;
					}
					DeflateBlockReader deflateBlockReader = new DeflateBlockReader(bitReader, zipCrc, (int)num3, progress);
					deflateBlockReader.ReadBlockIntoBuffer(ref bitReader, ref memoryStream, progress);
					progress.VerboseOutput.WriteLineFormat("bType: " + num3 + " Start: " + relativePosition + "," + num + " End: " + bitReader.RelativePosition + "," + bitReader.BitPositionInCurrentByte + " cbUncomp: " + (memoryStream.Position - position) + " cbComp: " + (bitReader.RelativePosition - relativePosition - ((num > bitReader.BitPositionInCurrentByte) ? 1 : 0)) + "," + (bitReader.BitPositionInCurrentByte - num + ((num > bitReader.BitPositionInCurrentByte) ? 8 : 0)));
				}
				while (num2 == 0);
				if (headerCrc32 == 0)
				{
					progress.VerboseOutput.WriteLineFormat("CRC: {0:X8}", zipCrc.FinalizeAndReturnCrc());
				}
				else if (zipCrc.FinalizeAndReturnCrc() != headerCrc32)
				{
					resultBuilder.AddIssue($"Header CRC: {headerCrc32:X8} != Data CRC: {zipCrc.FinalizeAndReturnCrc():X8}...Possible CORRUPT FILE.");
				}
				else
				{
					progress.VerboseOutput.WriteLineFormat("Header CRC: {0:X8} == Data CRC: {0:X8}", zipCrc.FinalizeAndReturnCrc());
				}
				uncompressedSize = (ulong)memoryStream.Length;
			}
			finally
			{
				memoryStream?.Close();
			}
		}
	}
}
