using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public static class ZipUnitOfChangeAnalyzer
{
	private static ulong NodeEstimateWithDumbChunker(ulong sizeInBytes, UnitOfChangeAnalysis.Config config)
	{
		checked
		{
			return (unchecked(checked(sizeInBytes - 1) / config.SimpleChunkSize) + 1) * 2;
		}
	}

	private static ulong NodeEstimateForZipChunk(ulong sizeInBytes, UnitOfChangeAnalysis.Config config)
	{
		if (sizeInBytes <= config.SimpleChunkSize)
		{
			return 2uL;
		}
		checked
		{
			return 1 + (unchecked(checked(sizeInBytes - 1) / config.SimpleChunkSize) + 1) * 2;
		}
	}

	private static byte[] CalculateSignature(SHA1 sha, Bytes data, Range range, UnitOfChangeAnalysis.Config config)
	{
		if (range.Length > config.MaxChunkSizeToCheckSum)
		{
			Log.WriteTag(23660436u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: chunk > MaxChunkSize. Skipping SHA1 using GUID for signature.");
			return new Guid(new byte[16]).ToByteArray();
		}
		return sha.ComputeHash(new StreamFromBytes(new BytesRange(data, range)));
	}

	public static IList<UnitOfChange> ZipAnalyze(Bytes input, UnitOfChangeAnalysis.Config config)
	{
		using (ComponentTracer.Create(ComponentId.ZipUnitOfChangeAnalysis, Log.Level.Verbose, "ZipAnalyze", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\ZipUnitOfChange.cs", 58))
		{
			List<UnitOfChange> list = new List<UnitOfChange>();
			if (input.Length == 0)
			{
				return list;
			}
			ZipIncrementalAnalyzer zipIncrementalAnalyzer = new ZipIncrementalAnalyzer(config);
			new CobaltRandomAccessBinaryReader(input, 0L);
			FoundChunkResult foundChunkResult;
			do
			{
				FindNextChunkResult findNextChunkResult = zipIncrementalAnalyzer.FindNextChunk(new CobaltStreamFromBytes(input, 0), noMoreData: true);
				if (findNextChunkResult is NotSupportedFormatResult)
				{
					list = null;
					break;
				}
				if (findNextChunkResult is NoMoreChunksResult)
				{
					break;
				}
				if (findNextChunkResult is NeedMoreDataResult)
				{
					throw new CatastrophicBugException("FindNextChunk wants more data, but we've given it everything");
				}
				if (findNextChunkResult is FoundChunkResult)
				{
					foundChunkResult = (FoundChunkResult)findNextChunkResult;
					list.Add(new UnitOfChange
					{
						Location = foundChunkResult.Location,
						Signature = foundChunkResult.Signature,
						Filename = foundChunkResult.DiagnosticId
					});
					continue;
				}
				throw new NotSupportedException();
			}
			while (!foundChunkResult.IsLastChunk);
			if (list != null && list.Count == 0)
			{
				return null;
			}
			return list;
		}
	}

	public static IList<UnitOfChange> ZipAnalyzeDepricated(Bytes input, UnitOfChangeAnalysis.Config config)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.ZipUnitOfChangeAnalysis, Log.Level.Verbose, "ZipAnalyzeDepricated", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\ZipUnitOfChange.cs", 121))
			{
				List<UnitOfChange> list = new List<UnitOfChange>();
				bool flag = false;
				CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(input, 0L);
				Range range = Range.CreateFromMinMax(0, (ulong)input.Length);
				bool flag2 = false;
				bool flag3 = false;
				int num = 0;
				SHA1 sha = new SHA1CryptoServiceProvider();
				ulong num2 = 0uL;
				ZipLocalFileHeader zipLocalFileHeader = new ZipLocalFileHeader();
				ZipExtendedInformationHeader zipExtendedInformationHeader = new ZipExtendedInformationHeader();
				Zip64ExtendedInformation zip64ExtendedInformation = new Zip64ExtendedInformation();
				ulong num3 = 0uL;
				while (num3 < range.Max)
				{
					ulong num4 = num3;
					try
					{
						if (num2 + NodeEstimateWithDumbChunker(range.Length - num3, config) > config.MaxZipAnalysisGraphNodes)
						{
							Log.WriteTag(23660437u, ComponentId.GenericFda, Log.Level.Warning, "ZipUnitOfChangeAnalyzer: File too complex, changing to SimpleChunker after finding {0} Zip Items.", num);
							flag3 = true;
						}
						else
						{
							Range range2 = Range.CreateFromFirstAndSize(num3, 30u);
							if (range.Contains(range2))
							{
								zipLocalFileHeader.Load(cobaltRandomAccessBinaryReader);
								if (zipLocalFileHeader.LocalFileHeaderSignature != 67324752 || (zipLocalFileHeader.GeneralPurposeBitFlag & 8) != 0)
								{
									if (zipLocalFileHeader.LocalFileHeaderSignature == 33639248)
									{
										flag2 = true;
									}
								}
								else
								{
									flag = true;
									num++;
									ulong num5 = unchecked((ulong)zipLocalFileHeader.FileNameLength) + unchecked((ulong)zipLocalFileHeader.ExtraFieldLength);
									range2 = Range.CreateFromMinMax(range2.Min, range2.Max + num5);
									ulong num6 = 0uL;
									ulong num7 = 0uL;
									num6 = zipLocalFileHeader.UncompressedSize;
									num7 = zipLocalFileHeader.CompressedSize;
									int num8 = 128;
									string text = string.Empty;
									if (zipLocalFileHeader.FileNameLength < num8)
									{
										num8 = zipLocalFileHeader.FileNameLength;
									}
									byte[] bytes = cobaltRandomAccessBinaryReader.ReadBytes(num8);
									if (num8 > 0)
									{
										ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
										text = aSCIIEncoding.GetString(bytes);
									}
									if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
									{
										Log.WriteTag(23660438u, ComponentId.GenericFda, Log.Level.VerboseEx, "ZipUnitOfChangeAnalyzer: Found {0} with cbC={1}, cbUC = {2}, CRC={3}", text, zipLocalFileHeader.CompressedSize.ToString(CultureInfo.InvariantCulture), zipLocalFileHeader.UncompressedSize.ToString(CultureInfo.InvariantCulture), zipLocalFileHeader.Crc32.ToString(CultureInfo.InvariantCulture));
									}
									cobaltRandomAccessBinaryReader.SeekForward(zipLocalFileHeader.FileNameLength - num8);
									while ((ulong)cobaltRandomAccessBinaryReader.LogicalPosition < range2.Max)
									{
										zipExtendedInformationHeader.Load(cobaltRandomAccessBinaryReader);
										if (zipExtendedInformationHeader.HeaderID == 1)
										{
											if (!zip64ExtendedInformation.FLoad(cobaltRandomAccessBinaryReader, fLocalHeader: true, zipExtendedInformationHeader.DataSize, (uint)num6, (uint)num7, 0u, 0))
											{
												throw new EndOfStreamException("Extra block size not large enough for Zip64ExtendedInformation");
											}
											num6 = zip64ExtendedInformation.SizeOriginal;
											num7 = zip64ExtendedInformation.SizeCompressed;
										}
										else
										{
											cobaltRandomAccessBinaryReader.SeekForward(zipExtendedInformationHeader.DataSize);
										}
									}
									if (cobaltRandomAccessBinaryReader.LogicalPosition != (long)range2.Max)
									{
										Log.WriteTag(23660439u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: File is corrupt: ZipExtendedInformationHeader indicates more data is present than zip header");
									}
									else
									{
										Range range3 = Range.CreateFromFirstAndSize(range2.Max, num7);
										if (!range.Contains(range2) || (!range.Contains(range3) && num7 != 0))
										{
											Log.WriteTag(23660440u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: File is corrupt: Zip Header or Data truncated.");
										}
										else
										{
											byte[] array = CalculateSignature(sha, input, range2, config);
											byte[] array2 = new byte[20];
											CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(new MemoryStream(array2));
											cobaltBinaryWriter.Write(zipLocalFileHeader.Crc32);
											cobaltBinaryWriter.Write(num7);
											cobaltBinaryWriter.Write(num6);
											if (range2.Length + range3.Length > 4096)
											{
												list.Add(new UnitOfChange
												{
													Location = range2,
													Signature = array,
													Filename = text + " header"
												});
												num2 += NodeEstimateForZipChunk(range2.Length, config);
												if (!range3.IsNil)
												{
													list.Add(new UnitOfChange
													{
														Location = range3,
														Signature = array2,
														Filename = text + " payload"
													});
													num2 += NodeEstimateForZipChunk(range3.Length, config);
												}
											}
											else
											{
												byte[] array3 = array2;
												byte[] array4 = array;
												if (array3.Length > array4.Length)
												{
													array3 = array;
													array4 = array2;
												}
												byte[] array5 = new byte[array4.Length];
												Buffer.BlockCopy(array4, 0, array5, 0, array4.Length);
												for (int i = 0; i < array3.Length; i++)
												{
													array5[i] = (byte)(array3[i] ^ array4[i]);
												}
												Range location = Range.CreateFromFirstAndSize(num3, range2.Length + range3.Length);
												list.Add(new UnitOfChange
												{
													Location = location,
													Signature = array5,
													Filename = text
												});
												num2 += NodeEstimateForZipChunk(location.Length, config);
											}
											if (range2.Min != num3 || range2.Max != range3.Min)
											{
												throw new CatastrophicBugException("ZipUnitOfChangeAnalysis: End of Header is not start of Data");
											}
											num3 = range3.Max;
											cobaltRandomAccessBinaryReader.SeekForward((long)num3 - cobaltRandomAccessBinaryReader.LogicalPosition);
										}
									}
								}
							}
						}
					}
					catch (EndOfStreamException)
					{
					}
					catch (Exception ex2)
					{
						Log.WriteTag(23660441u, ComponentId.GenericFda, Log.Level.Error, "ZipUnitOfChangeAnalyzer: Failed with exception {0}.", ex2);
						throw;
					}
					if (num3 != num4)
					{
						continue;
					}
					if (!flag || (!flag3 && !flag2))
					{
						if (!flag2)
						{
							Log.WriteTag(23660442u, ComponentId.GenericFda, Log.Level.Info, "No zip central directory found");
						}
						return null;
					}
					Range range4 = Range.CreateFromMinMax(num3, range.Max);
					byte[] array6 = CalculateSignature(sha, input, range4, config);
					if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
					{
						Log.WriteTag(23660443u, ComponentId.GenericFda, Log.Level.VerboseEx, "Generic FDA Zip Analysis Final Binary Chunk: Range = {0}, Len = {1} Signature Len = {2}", range4.ToString(), range4.Length.ToString(CultureInfo.InvariantCulture), array6.Length.ToString(CultureInfo.InvariantCulture));
					}
					list.Add(new UnitOfChange
					{
						Location = range4,
						Signature = array6,
						Filename = "zipcentraldirectory"
					});
					num2 += NodeEstimateForZipChunk(range4.Length, config);
					num3 = range4.Max;
					if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
					{
						Log.WriteTag(23660444u, ComponentId.GenericFda, Log.Level.VerboseEx, "Generic FDA Zip Analysis Summary: ZE Total = {0}, UOC Total = {1}, GraphNodeTotal = {2} fFoundZipCentralDirectory = {3}", num.ToString(CultureInfo.InvariantCulture), list.Count.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture), flag2.ToString(CultureInfo.InvariantCulture));
					}
				}
				return list;
			}
		}
	}

	public static bool IsZipFileFormat(CobaltStream cobaltStream)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(cobaltStream);
		if (!cobaltBinaryReader.IsMoreDataAvailable(4))
		{
			return false;
		}
		return cobaltBinaryReader.PeekUInt32() == 67324752;
	}
}
