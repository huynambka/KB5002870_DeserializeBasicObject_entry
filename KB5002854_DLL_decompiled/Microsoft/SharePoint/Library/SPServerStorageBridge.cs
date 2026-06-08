using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Library;

internal class SPServerStorageBridge : IServerStorageBridge
{
	private class ExecuteHotStorageRequestHelper : IDisposable
	{
		private class TokenAndId
		{
			public ulong token;

			public Guid partitionId;

			public SPFileFragmentId id;

			public bool fGetLabels;

			public TokenAndId(ulong inToken, Guid inPartId, SPFileFragmentId inId, bool fGetLabels)
			{
				token = inToken;
				partitionId = inPartId;
				id = inId;
				this.fGetLabels = fGetLabels;
			}
		}

		private class TokenAndTag
		{
			public ulong token;

			public Guid partitionId;

			public SPFileFragmentTag tag;

			public TokenAndTag(ulong inToken, Guid inPartId, SPFileFragmentTag inTag)
			{
				token = inToken;
				partitionId = inPartId;
				tag = inTag;
			}
		}

		private class TokenAndTagAndId
		{
			public ulong token;

			public Guid partitionId;

			public SPFileFragmentTag tag;

			public SPFileFragmentId id;

			public TokenAndTagAndId(ulong inToken, Guid inPartId, SPFileFragmentTag inTag, SPFileFragmentId id)
			{
				token = inToken;
				partitionId = inPartId;
				tag = inTag;
				this.id = id;
			}
		}

		private class DataToPut
		{
			public SPFileFragmentTag tag;

			public SPFileFragmentId oldId;

			public bool fDoCoherencyCheck;

			public Stream stm;

			public DataToPut(SPFileFragmentTag inTag, SPFileFragmentId inOldId, Stream inStm, bool fDoCoherencyCheckParm)
			{
				tag = inTag;
				oldId = inOldId;
				stm = inStm;
				fDoCoherencyCheck = fDoCoherencyCheckParm;
			}
		}

		private class TokenAndDataToPut
		{
			public ulong token;

			public Guid partitionId;

			public ArrayList listDataToPut;

			public TokenAndDataToPut(ulong inToken, Guid inPartId, ArrayList inListDataToPut)
			{
				token = inToken;
				partitionId = inPartId;
				listDataToPut = inListDataToPut;
			}
		}

		private class TokenAndDeleteAllBelow
		{
			public ulong token;

			public Guid partitionId;

			public SPFileFragmentId idWaterline;

			public TokenAndDeleteAllBelow(ulong inToken, Guid inPartId, SPFileFragmentId inIdWaterLine)
			{
				token = inToken;
				partitionId = inPartId;
				idWaterline = inIdWaterLine;
			}
		}

		private const int csiTagLength = 20;

		private const int guidLength = 16;

		private const int CURRENT_VERSION = 8;

		private bool m_disposed;

		private ArrayList m_listSinceIds;

		private ArrayList m_listBlobIds;

		private ArrayList m_listBlobTags;

		private ArrayList m_listBlobTagsLessThan;

		private ArrayList m_listPutTransactions;

		private ArrayList m_listDeleteAllBelow;

		private void Clear()
		{
			if (m_listSinceIds != null)
			{
				m_listSinceIds.Clear();
				m_listSinceIds.TrimToSize();
				m_listSinceIds = null;
			}
			if (m_listBlobIds != null)
			{
				m_listBlobIds.Clear();
				m_listBlobIds.TrimToSize();
				m_listBlobIds = null;
			}
			if (m_listBlobTags != null)
			{
				m_listBlobTags.Clear();
				m_listBlobTags.TrimToSize();
				m_listBlobTags = null;
			}
			if (m_listBlobTagsLessThan != null)
			{
				m_listBlobTagsLessThan.Clear();
				m_listBlobTagsLessThan.TrimToSize();
				m_listBlobTagsLessThan = null;
			}
			if (m_listPutTransactions != null)
			{
				if (m_listPutTransactions != null)
				{
					for (int num = m_listPutTransactions.Count - 1; num >= 0; num--)
					{
						TokenAndDataToPut tokenAndDataToPut = (TokenAndDataToPut)m_listPutTransactions[num];
						if (tokenAndDataToPut.listDataToPut != null)
						{
							for (int num2 = tokenAndDataToPut.listDataToPut.Count - 1; num2 >= 0; num2--)
							{
								DataToPut dataToPut = (DataToPut)tokenAndDataToPut.listDataToPut[num2];
								dataToPut.stm = (Stream)CleanupHelper.CloseOrDispose(dataToPut.stm, releaseComObject: false);
							}
							tokenAndDataToPut.listDataToPut.Clear();
							tokenAndDataToPut.listDataToPut.TrimToSize();
							tokenAndDataToPut.listDataToPut = null;
						}
					}
				}
				m_listPutTransactions.Clear();
				m_listPutTransactions.TrimToSize();
				m_listPutTransactions = null;
			}
			if (m_listDeleteAllBelow != null)
			{
				m_listDeleteAllBelow.Clear();
				m_listDeleteAllBelow.TrimToSize();
				m_listDeleteAllBelow = null;
			}
		}

		void IDisposable.Dispose()
		{
			if (!m_disposed)
			{
				Clear();
				m_disposed = true;
			}
		}

		public void ParseRequestStream(Stream request, object[] requestReferences)
		{
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Expected O, but got Unknown
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Expected O, but got Unknown
			Clear();
			using BinaryReader binaryReader = new BinaryReader(request);
			uint num = binaryReader.ReadUInt32();
			if (num != 8)
			{
				ULS.SendTraceTag(1630875958u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteHotStorageRequestHelper.ParseRequestStream:  Schema version {0} does not match expected version of {1}", num, 8);
				throw new FormatException();
			}
			uint num2 = binaryReader.ReadUInt32();
			if (num2 != 0)
			{
				m_listSinceIds = new ArrayList();
			}
			for (int i = 0; i < num2; i++)
			{
				ulong inToken = binaryReader.ReadUInt64();
				byte[] array = new byte[16];
				if (16 != binaryReader.Read(array, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId = new Guid(array);
				SPFileFragmentId inId = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
				bool fGetLabels = binaryReader.ReadBoolean();
				m_listSinceIds.Add(new TokenAndId(inToken, inPartId, inId, fGetLabels));
			}
			uint num3 = binaryReader.ReadUInt32();
			if (num3 != 0)
			{
				m_listBlobTags = new ArrayList();
			}
			for (int j = 0; j < num3; j++)
			{
				ulong inToken2 = binaryReader.ReadUInt64();
				byte[] array2 = new byte[16];
				if (16 != binaryReader.Read(array2, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId2 = new Guid(array2);
				byte[] array3 = new byte[SPFileFragmentTag.MaxSize];
				for (int k = 20; k < SPFileFragmentTag.MaxSize; k++)
				{
					array3[k] = 0;
				}
				if (20 != binaryReader.Read(array3, 0, 20))
				{
					throw new FormatException();
				}
				m_listBlobTags.Add(new TokenAndTag(inToken2, inPartId2, new SPFileFragmentTag(array3)));
			}
			uint num4 = binaryReader.ReadUInt32();
			if (num4 != 0)
			{
				m_listBlobTagsLessThan = new ArrayList();
			}
			for (int l = 0; l < num4; l++)
			{
				ulong inToken3 = binaryReader.ReadUInt64();
				byte[] array4 = new byte[16];
				if (16 != binaryReader.Read(array4, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId3 = new Guid(array4);
				byte[] array5 = new byte[SPFileFragmentTag.MaxSize];
				for (int m = 20; m < SPFileFragmentTag.MaxSize; m++)
				{
					array5[m] = 0;
				}
				if (20 != binaryReader.Read(array5, 0, 20))
				{
					throw new FormatException();
				}
				SPFileFragmentId id = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
				m_listBlobTagsLessThan.Add(new TokenAndTagAndId(inToken3, inPartId3, new SPFileFragmentTag(array5), id));
			}
			uint num5 = binaryReader.ReadUInt32();
			if (num5 != 0)
			{
				m_listBlobIds = new ArrayList();
			}
			for (int n = 0; n < num5; n++)
			{
				ulong inToken4 = binaryReader.ReadUInt64();
				byte[] array6 = new byte[16];
				if (16 != binaryReader.Read(array6, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId4 = new Guid(array6);
				SPFileFragmentId inId2 = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
				m_listBlobIds.Add(new TokenAndId(inToken4, inPartId4, inId2, fGetLabels: false));
			}
			uint num6 = binaryReader.ReadUInt32();
			if (num6 != 0)
			{
				m_listPutTransactions = new ArrayList();
			}
			for (int num7 = 0; num7 < num6; num7++)
			{
				ulong inToken5 = binaryReader.ReadUInt64();
				byte[] array7 = new byte[16];
				if (16 != binaryReader.Read(array7, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId5 = new Guid(array7);
				uint num8 = binaryReader.ReadUInt32();
				ArrayList arrayList = new ArrayList((int)num8);
				try
				{
					for (int num9 = 0; num9 < num8; num9++)
					{
						ulong num10 = binaryReader.ReadUInt64();
						byte[] array8 = new byte[SPFileFragmentTag.MaxSize];
						for (int num11 = 20; num11 < SPFileFragmentTag.MaxSize; num11++)
						{
							array8[num11] = 0;
						}
						if (20 != binaryReader.Read(array8, 0, 20))
						{
							throw new FormatException();
						}
						SPFileFragmentTag inTag = new SPFileFragmentTag(array8);
						ulong num12 = binaryReader.ReadUInt64();
						bool flag = binaryReader.ReadBoolean();
						SPFileFragmentId inOldId = null;
						bool fDoCoherencyCheckParm;
						if (num10 == 0)
						{
							fDoCoherencyCheckParm = num12 != 0 || flag;
							if (num12 != 0)
							{
								inOldId = new SPFileFragmentId(BitConverter.GetBytes((long)num12));
							}
						}
						else
						{
							fDoCoherencyCheckParm = false;
							inOldId = new SPFileFragmentId(BitConverter.GetBytes((long)num10));
						}
						IStreamBridge val = null;
						Stream stream = null;
						try
						{
							ulong num13 = binaryReader.ReadUInt64();
							val = (IStreamBridge)requestReferences[num13];
							stream = SPStreamOnCsiStreamBridge.GetStream(val);
							val = null;
							arrayList.Add(new DataToPut(inTag, inOldId, stream, fDoCoherencyCheckParm));
							stream = null;
						}
						catch
						{
							stream = (Stream)CleanupHelper.CloseOrDispose(stream, releaseComObject: false);
							val = (IStreamBridge)CleanupHelper.CloseOrDispose(val, releaseComObject: true);
							throw;
						}
					}
					m_listPutTransactions.Add(new TokenAndDataToPut(inToken5, inPartId5, arrayList));
					arrayList = null;
				}
				catch
				{
					if (arrayList != null)
					{
						for (int num14 = arrayList.Count - 1; num14 >= 0; num14--)
						{
							DataToPut dataToPut = (DataToPut)arrayList[num14];
							dataToPut.stm = (Stream)CleanupHelper.CloseOrDispose(dataToPut.stm, releaseComObject: false);
						}
						arrayList.Clear();
						arrayList.TrimToSize();
						arrayList = null;
					}
					throw;
				}
			}
			uint num15 = binaryReader.ReadUInt32();
			if (num15 != 0)
			{
				m_listDeleteAllBelow = new ArrayList();
			}
			for (int num16 = 0; num16 < num15; num16++)
			{
				ulong inToken6 = binaryReader.ReadUInt64();
				byte[] array9 = new byte[16];
				if (16 != binaryReader.Read(array9, 0, 16))
				{
					throw new FormatException();
				}
				Guid inPartId6 = new Guid(array9);
				ulong value = binaryReader.ReadUInt64();
				SPFileFragmentId inIdWaterLine = new SPFileFragmentId(BitConverter.GetBytes((long)value));
				m_listDeleteAllBelow.Add(new TokenAndDeleteAllBelow(inToken6, inPartId6, inIdWaterLine));
			}
		}

		public void EncodeResponseStream(SPFileFragmentManager fragManager, out Stream responseStream, ref List<IStreamBridge> responseReferenceList)
		{
			responseStream = null;
			responseReferenceList.Clear();
			SPChunkedStream sPChunkedStream = new SPChunkedStream();
			BinaryWriter binaryWriter = new BinaryWriter(sPChunkedStream);
			binaryWriter.Write(8u);
			uint num = ((m_listSinceIds != null) ? ((uint)m_listSinceIds.Count) : 0u);
			binaryWriter.Write(num);
			for (int i = 0; i < num; i++)
			{
				SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
				SPFileFragmentCollection sPFileFragmentCollection2 = null;
				uint num2 = 0u;
				SPFileFragmentPartition fileFragmentPartition = fragManager.GetFileFragmentPartition(((TokenAndId)m_listSinceIds[i]).partitionId.ToString("D"));
				SPFileFragmentId id = ((TokenAndId)m_listSinceIds[i]).id;
				bool fGetLabels = ((TokenAndId)m_listSinceIds[i]).fGetLabels;
				int num3 = 0;
				do
				{
					try
					{
						sPFileFragmentCollection2 = fragManager.GetAllFragmentsAfterId(fileFragmentPartition, id);
						num3 = sPFileFragmentCollection2.Count;
						foreach (SPFileFragment item3 in sPFileFragmentCollection2)
						{
							sPFileFragmentCollection.Add(item3);
						}
						if (num3 > 0)
						{
							id = sPFileFragmentCollection2[num3 - 1].Id;
						}
					}
					catch (Exception ex)
					{
						fragManager.File.Dirty();
						num2 = hrResultFromException(ex);
						string text = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num2 });
						ULS.SendTraceTag(1802057850u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments since fail as HRESULT 0x{0}. {1}", text, ex);
						break;
					}
				}
				while (num3 > fragManager.MaxRows);
				binaryWriter.Write(((TokenAndId)m_listSinceIds[i]).token);
				binaryWriter.Write(num2);
				if (num2 != 0)
				{
					continue;
				}
				uint count = (uint)sPFileFragmentCollection.Count;
				binaryWriter.Write(count);
				for (int j = 0; j < count; j++)
				{
					SPFileFragment sPFileFragment = sPFileFragmentCollection[j];
					SPFileFragmentId id2 = sPFileFragment.Id;
					id2.WriteToWriter(binaryWriter);
					if (fGetLabels)
					{
						binaryWriter.Write(value: true);
						sPFileFragment.Tag.WriteToWriter(binaryWriter, 0, 20);
					}
					else
					{
						binaryWriter.Write(value: false);
					}
					binaryWriter.Write((ulong)responseReferenceList.Count);
					SPCsiStreamBridge item = new SPCsiStreamBridge(sPFileFragment.Data, closeStream: true);
					responseReferenceList.Add((IStreamBridge)(object)item);
				}
			}
			uint num4 = ((m_listBlobIds != null) ? ((uint)m_listBlobIds.Count) : 0u);
			uint num5 = ((m_listBlobTags != null) ? ((uint)m_listBlobTags.Count) : 0u);
			uint num6 = ((m_listBlobTagsLessThan != null) ? ((uint)m_listBlobTagsLessThan.Count) : 0u);
			uint num7 = num4 + num5 + num6;
			binaryWriter.Write(num7);
			if (num7 != 0)
			{
				for (int k = 0; k < num7; k++)
				{
					ulong num8 = 0uL;
					uint num9 = 0u;
					SPFileFragment sPFileFragment2 = null;
					SPFileFragmentId[] array = null;
					SPFileFragmentTag[] array2 = null;
					SPFileFragmentCollection sPFileFragmentCollection3 = null;
					try
					{
						if (k < num4)
						{
							num8 = ((TokenAndId)m_listBlobIds[k]).token;
							num9 = 0u;
							try
							{
								sPFileFragmentCollection3 = fragManager.GetFragmentsById(fragmentIds: new SPFileFragmentId[1] { ((TokenAndId)m_listBlobIds[k]).id }, partition: fragManager.GetFileFragmentPartition(((TokenAndId)m_listBlobIds[k]).partitionId.ToString("D")));
								if (sPFileFragmentCollection3.Count != 1)
								{
									num9 = 2147500037u;
								}
							}
							catch (FileNotFoundException e)
							{
								num9 = hrResultFromException(e);
							}
							catch (Exception ex2)
							{
								fragManager.File.Dirty();
								num9 = hrResultFromException(ex2);
								string text2 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num9 });
								ULS.SendTraceTag(1802058032u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by id fail as HRESULT 0x{0}. {1}", text2, ex2);
							}
							if (num9 == 0)
							{
								sPFileFragment2 = sPFileFragmentCollection3[0];
							}
						}
						else if (k < num4 + num5)
						{
							num8 = ((TokenAndTag)m_listBlobTags[(int)(k - num4)]).token;
							num9 = 0u;
							try
							{
								sPFileFragmentCollection3 = fragManager.GetLatestFragmentsByTag(tags: new SPFileFragmentTag[1] { ((TokenAndTag)m_listBlobTags[(int)(k - num4)]).tag }, partition: fragManager.GetFileFragmentPartition(((TokenAndTag)m_listBlobTags[(int)(k - num4)]).partitionId.ToString("D")));
								if (sPFileFragmentCollection3.Count != 1)
								{
									num9 = 2147500037u;
								}
							}
							catch (FileNotFoundException e2)
							{
								num9 = hrResultFromException(e2);
							}
							catch (Exception ex3)
							{
								fragManager.File.Dirty();
								num9 = hrResultFromException(ex3);
								string text3 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num9 });
								ULS.SendTraceTag(1802058033u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by tag fail as HRESULT 0x{0}. {1}", text3, ex3);
							}
							if (num9 == 0)
							{
								sPFileFragment2 = sPFileFragmentCollection3[0];
							}
						}
						else
						{
							num8 = ((TokenAndTagAndId)m_listBlobTagsLessThan[(int)(k - num4 - num5)]).token;
							num9 = 0u;
							try
							{
								sPFileFragmentCollection3 = fragManager.GetAllFragmentsByTag(fragManager.GetFileFragmentPartition(((TokenAndTagAndId)m_listBlobTagsLessThan[(int)(k - num4 - num5)]).partitionId.ToString("D")), ((TokenAndTagAndId)m_listBlobTagsLessThan[(int)(k - num4 - num5)]).tag);
							}
							catch (Exception ex4)
							{
								fragManager.File.Dirty();
								num9 = hrResultFromException(ex4);
								string text4 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num9 });
								ULS.SendTraceTag(1802058034u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by tag less than fail as HRESULT 0x{0}. {1}", text4, ex4);
							}
							if (num9 == 0)
							{
								sPFileFragment2 = null;
								for (int l = 0; l < sPFileFragmentCollection3.Count; l++)
								{
									if ((sPFileFragment2 == null || sPFileFragmentCollection3[l].Id > sPFileFragment2.Id) && sPFileFragmentCollection3[l].Id < ((TokenAndTagAndId)m_listBlobTagsLessThan[(int)(k - num4 - num5)]).id)
									{
										sPFileFragment2 = sPFileFragmentCollection3[l];
									}
								}
								if (sPFileFragment2 == null)
								{
									num9 = 2147942402u;
								}
							}
						}
						binaryWriter.Write(num8);
						binaryWriter.Write(num9);
						if (num9 == 0)
						{
							SPFileFragmentId id3 = sPFileFragment2.Id;
							binaryWriter.Write((ulong)id3.privateToInt64());
							binaryWriter.Write((ulong)responseReferenceList.Count);
							SPCsiStreamBridge item2 = new SPCsiStreamBridge(sPFileFragment2.Data, closeStream: true);
							responseReferenceList.Add((IStreamBridge)(object)item2);
						}
					}
					finally
					{
						if (sPFileFragment2 != null)
						{
							sPFileFragmentCollection3.Remove(sPFileFragment2);
						}
						sPFileFragmentCollection3 = (SPFileFragmentCollection)CleanupHelper.CloseOrDispose(sPFileFragmentCollection3, releaseComObject: false);
					}
				}
			}
			uint num10 = ((m_listPutTransactions != null) ? ((uint)m_listPutTransactions.Count) : 0u);
			binaryWriter.Write(num10);
			if (num10 != 0)
			{
				for (int m = 0; m < num10; m++)
				{
					int count2 = ((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut.Count;
					ArrayList arrayList = new ArrayList();
					ArrayList arrayList2 = new ArrayList();
					SPFileFragment[] array3 = null;
					SPFileFragmentOperation[] array4 = null;
					try
					{
						SPFileFragmentPartition fileFragmentPartition2 = fragManager.GetFileFragmentPartition(((TokenAndDataToPut)m_listPutTransactions[m]).partitionId.ToString("D"));
						for (int n = 0; n < count2; n++)
						{
							SPFileFragmentId oldId = ((DataToPut)((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut[n]).oldId;
							SPFileFragmentTag tag = ((DataToPut)((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut[n]).tag;
							Stream stm = ((DataToPut)((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut[n]).stm;
							bool fDoCoherencyCheck = ((DataToPut)((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut[n]).fDoCoherencyCheck;
							SPFileFragment sPFileFragment3 = new SPFileFragment(oldId, tag, fileFragmentPartition2, stm, (int)stm.Length, 0);
							((DataToPut)((TokenAndDataToPut)m_listPutTransactions[m]).listDataToPut[n]).stm = null;
							try
							{
								arrayList.Add(sPFileFragment3);
								sPFileFragment3 = null;
							}
							catch
							{
								sPFileFragment3 = (SPFileFragment)CleanupHelper.CloseOrDispose(sPFileFragment3, releaseComObject: false);
								throw;
							}
							if (fDoCoherencyCheck)
							{
								arrayList2.Add(SPFileFragmentOperation.SaveByTag);
							}
							else
							{
								arrayList2.Add(SPFileFragmentOperation.SaveById);
							}
						}
						array3 = (SPFileFragment[])arrayList.ToArray(typeof(SPFileFragment));
						array4 = (SPFileFragmentOperation[])arrayList2.ToArray(typeof(SPFileFragmentOperation));
						uint num11 = 0u;
						SPFileFragmentId[] array5 = null;
						try
						{
							array5 = fragManager.SaveFragments(array3, array4);
						}
						catch (Exception ex5)
						{
							fragManager.File.Dirty();
							num11 = hrResultFromException(ex5);
							string text5 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num11 });
							ULS.SendTraceTag(1802058035u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "put fragments fail as HRESULT 0x{0}. {1}", text5, ex5);
						}
						binaryWriter.Write(((TokenAndDataToPut)m_listPutTransactions[m]).token);
						binaryWriter.Write(num11);
						if (num11 == 0)
						{
							binaryWriter.Write((uint)array5.Length);
							for (int num12 = 0; num12 < array5.Length; num12++)
							{
								array5[num12].WriteToWriter(binaryWriter);
							}
						}
					}
					finally
					{
						if (array3 != null)
						{
							for (int num13 = array3.Length - 1; num13 >= 0; num13--)
							{
								array3[num13] = (SPFileFragment)CleanupHelper.CloseOrDispose(array3[num13], releaseComObject: false);
							}
						}
						if (arrayList != null)
						{
							for (int num14 = arrayList.Count - 1; num14 >= 0; num14--)
							{
								arrayList[num14] = CleanupHelper.CloseOrDispose(arrayList[num14], releaseComObject: false);
							}
							arrayList.Clear();
							arrayList.TrimToSize();
							arrayList = null;
						}
						if (arrayList2 != null)
						{
							arrayList2.Clear();
							arrayList2.TrimToSize();
							arrayList2 = null;
						}
					}
				}
			}
			uint num15 = ((m_listDeleteAllBelow != null) ? ((uint)m_listDeleteAllBelow.Count) : 0u);
			binaryWriter.Write(num15);
			for (int num16 = 0; num16 < num15; num16++)
			{
				uint num17 = 0u;
				SPFileFragmentPartition fileFragmentPartition3 = fragManager.GetFileFragmentPartition(((TokenAndDeleteAllBelow)m_listDeleteAllBelow[num16]).partitionId.ToString("D"));
				SPFileFragmentId idWaterline = ((TokenAndDeleteAllBelow)m_listDeleteAllBelow[num16]).idWaterline;
				try
				{
					fragManager.DeleteFragmentsUntilId(fileFragmentPartition3, idWaterline);
				}
				catch (Exception e3)
				{
					fragManager.File.Dirty();
					num17 = hrResultFromException(e3);
					string text6 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { num17 });
					ULS.SendTraceTag(1802058036u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "delete fragments Until Id fail as HRESULT 0x{0}", text6);
				}
				binaryWriter.Write(((TokenAndDeleteAllBelow)m_listDeleteAllBelow[num16]).token);
				binaryWriter.Write(num17);
			}
			sPChunkedStream.Position = 0L;
			responseStream = sPChunkedStream;
		}
	}

	private class ExecuteColdStorageRequestHelper : IDisposable
	{
		public enum ColdBlobRequest
		{
			cbrPut,
			cbrGet,
			cbrDelete,
			cbrDeleteAllExcept,
			cbrExists
		}

		private class TokenAndData
		{
			public ulong token;

			public uint cbr;

			public uint nLabels;

			public ArrayList labels;

			public string wzType;

			public Stream stream;

			public TokenAndData(ulong inToken, uint inCbr, uint inNLabels, ArrayList inLabels, string inWzType, Stream inStream)
			{
				token = inToken;
				cbr = inCbr;
				nLabels = inNLabels;
				labels = inLabels;
				wzType = inWzType;
				stream = inStream;
			}
		}

		private class Label
		{
			public Guid guid;

			public uint n;

			public Label(Guid guid, uint n)
			{
				this.guid = guid;
				this.n = n;
			}

			public override string ToString()
			{
				return guid.ToString() + ((n == 0) ? "" : ("." + n.ToString("X8")));
			}
		}

		private const int guidLength = 16;

		private const int CURRENT_VERSION = 1;

		private bool m_disposed;

		private SPFolder m_spThicketFolder;

		private ArrayList m_listRequests;

		public ExecuteColdStorageRequestHelper(SPFile spfile, string thicketFolderSuffix)
		{
			SPWeb web = spfile.Web;
			string name = spfile.Name;
			int num = name.LastIndexOf('.');
			bool flag = num > 0;
			if (thicketFolderSuffix == null)
			{
				thicketFolderSuffix = ((!flag) ? "_thicketfiles" : ("_" + name.Substring(num + 1).ToUpperInvariant() + "files"));
			}
			m_spThicketFolder = web.GetFolder(web.GetWebRelativeUrl((flag ? name.Remove(num) : name) + thicketFolderSuffix, spfile.ParentFolder, includeQueryString: true, canonicalizeUrl: true));
		}

		private void Clear()
		{
			if (m_listRequests != null)
			{
				for (int num = m_listRequests.Count - 1; num >= 0; num--)
				{
					TokenAndData tokenAndData = (TokenAndData)m_listRequests[num];
					tokenAndData.stream = (Stream)CleanupHelper.CloseOrDispose(tokenAndData.stream, releaseComObject: false);
					tokenAndData.labels.Clear();
					tokenAndData.labels.TrimToSize();
					tokenAndData.labels = null;
				}
				m_listRequests.Clear();
				m_listRequests.TrimToSize();
				m_listRequests = null;
			}
		}

		void IDisposable.Dispose()
		{
			if (!m_disposed)
			{
				Clear();
				m_disposed = true;
			}
		}

		private string ConstructBlobFileName(string label, string wzType, bool fFullUrl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (fFullUrl)
			{
				stringBuilder.Append(m_spThicketFolder.Url);
				stringBuilder.Append("/");
			}
			stringBuilder.Append(label);
			stringBuilder.Append(".");
			stringBuilder.Append(wzType);
			return stringBuilder.ToString();
		}

		public void ParseRequestStream(Stream request, object[] requestReferences)
		{
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected O, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Expected O, but got Unknown
			Clear();
			using BinaryReader binaryReader = new BinaryReader(request);
			uint num = binaryReader.ReadUInt32();
			if (num != 1)
			{
				ULS.SendTraceTag(929853809u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.ParseRequestStream:  Schema version {0} does not match expected version of {1}", num, 1);
				throw new FormatException();
			}
			uint num2 = binaryReader.ReadUInt32();
			if (num2 != 0)
			{
				m_listRequests = new ArrayList();
			}
			for (int i = 0; i < num2; i++)
			{
				ulong inToken = binaryReader.ReadUInt64();
				uint num3 = binaryReader.ReadUInt32();
				uint num4 = binaryReader.ReadUInt32();
				IStreamBridge val = null;
				Stream stream = null;
				ArrayList arrayList = new ArrayList();
				try
				{
					for (int j = 0; j < num4; j++)
					{
						byte[] array = new byte[16];
						if (16 != binaryReader.Read(array, 0, 16))
						{
							ULS.SendTraceTag(929853810u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.ParseRequestStream:  failed to read blob label");
							throw new FormatException();
						}
						uint n = binaryReader.ReadUInt32();
						arrayList.Add(new Label(new Guid(array), n));
					}
					uint num5 = binaryReader.ReadUInt32();
					byte[] bytes = binaryReader.ReadBytes((int)(num5 * 2));
					string inWzType = Encoding.Unicode.GetString(bytes);
					if (num3 == 0)
					{
						ulong num6 = binaryReader.ReadUInt64();
						val = (IStreamBridge)requestReferences[num6];
						stream = SPStreamOnCsiStreamBridge.GetStream(val);
						val = null;
					}
					m_listRequests.Add(new TokenAndData(inToken, num3, num4, arrayList, inWzType, stream));
					stream = null;
					arrayList = null;
				}
				finally
				{
					val = (IStreamBridge)CleanupHelper.CloseOrDispose(val, releaseComObject: true);
					stream = (Stream)CleanupHelper.CloseOrDispose(stream, releaseComObject: false);
					if (arrayList != null)
					{
						arrayList.Clear();
						arrayList.TrimToSize();
						arrayList = null;
					}
				}
			}
		}

		public void EncodeResponseStream(out Stream responseStream, ref List<IStreamBridge> responseReferenceList)
		{
			responseStream = null;
			responseReferenceList.Clear();
			SPChunkedStream sPChunkedStream = new SPChunkedStream();
			BinaryWriter binaryWriter = new BinaryWriter(sPChunkedStream);
			binaryWriter.Write(1u);
			uint num = ((m_listRequests != null) ? ((uint)m_listRequests.Count) : 0u);
			binaryWriter.Write(num);
			for (int i = 0; i < num; i++)
			{
				IntPtr zero = IntPtr.Zero;
				uint value = 0u;
				TokenAndData tokenAndData = (TokenAndData)m_listRequests[i];
				binaryWriter.Write(tokenAndData.token);
				binaryWriter.Write(tokenAndData.cbr);
				try
				{
					switch ((ColdBlobRequest)tokenAndData.cbr)
					{
					case ColdBlobRequest.cbrGet:
					{
						string strUrl = ConstructBlobFileName(((Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, fFullUrl: true);
						SPFile file = m_spThicketFolder.Files.Web.GetFile(strUrl);
						binaryWriter.Write(value);
						SPCsiStreamBridge item = new SPCsiStreamBridge(file.OpenBinaryStream(), closeStream: true);
						binaryWriter.Write((ulong)responseReferenceList.Count);
						responseReferenceList.Add((IStreamBridge)(object)item);
						break;
					}
					case ColdBlobRequest.cbrExists:
						if (m_spThicketFolder != null)
						{
							string strUrl2 = ConstructBlobFileName(((Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, fFullUrl: true);
							SPFile file2 = m_spThicketFolder.Files.Web.GetFile(strUrl2);
							if (!file2.CheckExists())
							{
								value = 2147942402u;
							}
						}
						else
						{
							value = 2147942402u;
						}
						binaryWriter.Write(value);
						break;
					case ColdBlobRequest.cbrPut:
					{
						string urlOfFile = ConstructBlobFileName(((Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, fFullUrl: true);
						SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
						sPFileCollectionAddParameters.CreateParentFolder = true;
						sPFileCollectionAddParameters.Overwrite = false;
						try
						{
							m_spThicketFolder.Files.Add(urlOfFile, tokenAndData.stream, sPFileCollectionAddParameters);
						}
						catch (SPException ex4)
						{
							if (ex4.ErrorCode != -2147024713 && ex4.ErrorCode != -2147024816)
							{
								value = (uint)ex4.ErrorCode;
							}
						}
						binaryWriter.Write(value);
						break;
					}
					case ColdBlobRequest.cbrDelete:
					{
						string strUrl3 = ConstructBlobFileName(((Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, fFullUrl: true);
						SPFile file3 = m_spThicketFolder.Files.Web.GetFile(strUrl3);
						if (!file3.Exists)
						{
							value = 2147942402u;
						}
						else
						{
							file3.Delete();
						}
						binaryWriter.Write(value);
						break;
					}
					case ColdBlobRequest.cbrDeleteAllExcept:
						if (m_spThicketFolder.Exists)
						{
							Hashtable hashtable = new Hashtable();
							LinkedList<string> linkedList = new LinkedList<string>();
							for (int num2 = (int)(tokenAndData.nLabels - 1); num2 >= 0; num2--)
							{
								string key = ConstructBlobFileName(((Label)tokenAndData.labels[num2]).ToString(), tokenAndData.wzType, fFullUrl: false);
								try
								{
									hashtable.Add(key, true);
								}
								catch (ArgumentException)
								{
								}
							}
							SPFileCollection files = m_spThicketFolder.Files;
							int count = files.Count;
							for (int j = 0; j < count; j++)
							{
								string name = files[j].Name;
								if (name.EndsWith(tokenAndData.wzType, StringComparison.OrdinalIgnoreCase) && !hashtable.Contains(name))
								{
									linkedList.AddLast(files[j].Url);
								}
							}
							foreach (string item2 in linkedList)
							{
								try
								{
									files.Web.GetFile(item2).Delete();
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(929853811u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception while deleteing files in DeleteAllExcept\n{0}", ex2.ToString());
								}
							}
							if (tokenAndData.nLabels == 0 && m_spThicketFolder.ItemCount == 0)
							{
								try
								{
									m_spThicketFolder.Delete();
								}
								catch (Exception ex3)
								{
									ULS.SendTraceTag(1664444517u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception while deleteing the empty thicket folder in DeleteAllExcept\n{0}", ex3.ToString());
								}
							}
						}
						binaryWriter.Write(value);
						break;
					default:
						throw new InvalidOperationException();
					}
				}
				catch (Exception ex5)
				{
					value = hrResultFromException(ex5);
					binaryWriter.Write(value);
					ULS.SendTraceTag(929853812u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception and passing HResult to response stream\n{0}", ex5.ToString());
					if (zero != IntPtr.Zero)
					{
						Marshal.Release(zero);
						zero = IntPtr.Zero;
					}
				}
			}
			sPChunkedStream.Position = 0L;
			responseStream = sPChunkedStream;
		}
	}

	private SPFile m_spfile;

	public SPServerStorageBridge(SPFile spfile)
	{
		if (spfile == null)
		{
			throw SPUtility.GetStandardArgumentNullException("spfile");
		}
		m_spfile = spfile;
	}

	void IServerStorageBridge.CompareContentTags(string contentTag1, string contentTag2, bool strictMatch, out int match)
	{
		if (!SPFile.CompareContentTags(contentTag1, contentTag2, strictMatch, out match))
		{
			ULS.SendTraceTag(1802057839u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "CompareContentTags failed for {0} with strict={1}, {2} != {3}.", m_spfile, strictMatch, contentTag1, contentTag2);
			match = -3;
		}
		ULS.SendTraceTag(1802057840u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "ContentTag comparison for {0} with strict={1}, {2} == {3} returned {4}.", m_spfile, strictMatch, contentTag1, contentTag2, match);
	}

	void IServerStorageBridge.GetEtag(out string etag)
	{
		etag = m_spfile.ETag;
		ULS.SendTraceTag(1802057841u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetEtag for {0}, {1}.", m_spfile, etag);
	}

	void IServerStorageBridge.GetContentTagAndDirtyState(out string contentTag, out bool contentTagDirty)
	{
		contentTag = m_spfile.ContentTag;
		contentTagDirty = m_spfile.ContentTagIsDirty;
		ULS.SendTraceTag(1802057842u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetContentTagAndDirty for {0}: {1},{2}.", m_spfile, contentTag, contentTagDirty);
	}

	void IServerStorageBridge.GetNextContentTag(string contentTagCurrent, out string contentTagNext)
	{
		contentTagNext = m_spfile.GetNextContentTag(m_spfile.NewDocId, contentTagCurrent);
		ULS.SendTraceTag(1802057843u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "NextContentTag for {0}, {1} -> {2}.", m_spfile, contentTagCurrent, contentTagNext);
	}

	void IServerStorageBridge.GetFileAndMetaDataReadStreams(string etagMatch, out IStreamBridge fileStreamBridge, out IStreamBridge metaDataStreamBridge, out string etag, out string contentTag, out bool contentTagDirty)
	{
		fileStreamBridge = null;
		metaDataStreamBridge = null;
		etag = null;
		contentTag = null;
		contentTagDirty = false;
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge GetFileAndMetaData", 120000u, new SPSqlQueryCounter()))
		{
			if (m_spfile.ContentTagIsDirty)
			{
				try
				{
					using (m_spfile.OpenBinaryStream())
					{
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1802057844u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Could not clean file {0}. {1}.", m_spfile, ex);
				}
				m_spfile.Dirty();
			}
			contentTagDirty = m_spfile.ContentTagIsDirty;
			etag = m_spfile.ETag;
			contentTag = m_spfile.ContentTag;
			m_spfile.SendTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose);
			bool equal = false;
			if (etagMatch != null && (!SPFile.CompareETags(etagMatch, etag, out equal) || !equal))
			{
				ULS.SendTraceTag(1715040622u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "ETag client mismatch for {0}, {1} != {2}", m_spfile, etag, etagMatch);
				m_spfile.Dirty();
				throw new COMException("Client ETag mismatch", -2130575305);
			}
			Stream stream = null;
			try
			{
				stream = m_spfile.OpenFFM(etag, contentTag, out var ffmConsistent);
				contentTagDirty = contentTagDirty || !ffmConsistent;
			}
			catch (Exception ex2)
			{
				m_spfile.Dirty();
				if (ex2 is SPException { ErrorCode: -2130575339 })
				{
					ULS.SendTraceTag(1802057845u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "FFM tag server mismatch for {0}, ETag={1}, ContentTag={2}", m_spfile, etag, contentTag);
					throw new COMException("FFM tag server mismatch", -2130575305);
				}
				ULS.SendTraceTag(1802057846u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Unknown error for FFM tag server mismatch for {0}, ETag={1}, ContentTag={2}. {3}", m_spfile, etag, contentTag, ex2);
				throw;
			}
			if (stream != null)
			{
				metaDataStreamBridge = (IStreamBridge)(object)new SPCsiStreamBridge(stream, closeStream: true);
			}
			fileStreamBridge = (IStreamBridge)(object)new SPCsiStreamBridge(m_spfile, closeStream: true);
		}
	}

	internal static bool IsEmptyString(string str)
	{
		if (str != null)
		{
			return str.Length == 0;
		}
		return true;
	}

	void IServerStorageBridge.PutStreams(IStreamBridge fileStreamBridge, IStreamBridge metaDataStreamBridge, string etagMatch, bool fMatchLastFileFragmentId, ulong lastFileFragmentIdMatch, string contentChangeUnit, string clientFileID, string bypassSchemaID, int nLockType, string lockID, int minTimeout, bool createParentFolder, bool fMakeNewVersion, bool fTakeExclusiveLockAsSystemUser, out string etagReturn, out bool fRequiredFieldsIgnored, out string exceptionErrMsg, out uint hrException)
	{
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Expected O, but got Unknown
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Expected O, but got Unknown
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge PutStreams", 120000u, new SPSqlQueryCounter()))
		{
			Stream fileStream = null;
			Stream metaDataStream = null;
			string etagReturnLocal = null;
			fRequiredFieldsIgnored = false;
			SPFileCollectionAddParameters sPFileCollectionAddParameters = null;
			exceptionErrMsg = null;
			etagReturn = null;
			hrException = 0u;
			try
			{
				if (fileStreamBridge != null)
				{
					fileStream = SPStreamOnCsiStreamBridge.GetStream(fileStreamBridge);
					fileStreamBridge = null;
				}
				if (metaDataStreamBridge != null)
				{
					metaDataStream = SPStreamOnCsiStreamBridge.GetStream(metaDataStreamBridge);
					metaDataStreamBridge = null;
				}
				SPVirusCheckStatus virusCheckStatus = SPVirusCheckStatus.Clean;
				string virusCheckMessage = "";
				object varProperties = null;
				bool syncUpdate = contentChangeUnit != null || clientFileID != null;
				if (syncUpdate)
				{
					ConvertSyncParamsToMetaInfo(ref varProperties, contentChangeUnit, clientFileID);
				}
				Guid s_Partition = SPFileFragmentManager.s_Partition0;
				SPFileFragmentPartition[] spPartitions = new SPFileFragmentPartition[1];
				spPartitions[0] = m_spfile.FileFragmentManager.GetFileFragmentPartition(s_Partition.ToString("D"));
				SPFileFragmentId spFileFragmentIdToMatch = null;
				if (fMatchLastFileFragmentId)
				{
					spFileFragmentIdToMatch = new SPFileFragmentId(BitConverter.GetBytes(lastFileFragmentIdMatch));
				}
				bool fIsOneNoteFileType = FIsOneNoteFileType(m_spfile.Name);
				Guid newDocId = (m_spfile.Exists ? Guid.Empty : m_spfile.NewDocId);
				fRequiredFieldsIgnored = false;
				if (fileStream != null)
				{
					if (fTakeExclusiveLockAsSystemUser)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using SPSite sPSite = new SPSite(m_spfile.Web.Url);
							using SPWeb sPWeb = sPSite.OpenWeb();
							sPWeb.AllowUnsafeUpdates = true;
							SPFile file2 = sPWeb.GetFile(m_spfile.Url);
							SPFileSaveBinaryParameters sPFileSaveBinaryParameters3 = new SPFileSaveBinaryParameters
							{
								AutoCheckoutOnInvalidData = false,
								CheckRequiredFields = !fIsOneNoteFileType,
								CreateVersion = fMakeNewVersion,
								LockIdMatch = ((bypassSchemaID == Guid.Empty.ToString()) ? null : bypassSchemaID),
								Properties = varProperties,
								FragmentPartitionToCheck = (fMatchLastFileFragmentId ? spPartitions[0] : null),
								FragmentIdToCheck = spFileFragmentIdToMatch,
								FragmentPartitionsToDelete = spPartitions,
								PartitionsToDelete = new HashSet<string>(),
								FileFormatMetaInfo = metaDataStream,
								ETagMatch = etagMatch,
								SyncUpdate = syncUpdate,
								NewLockType = SPFile.SPLockType.Exclusive,
								NewLockId = lockID,
								NewLockTimeout = new TimeSpan(0, 3, 0),
								RefreshLock = false,
								RequireWebFilePermissions = true,
								FailIfRequiredCheckout = fIsOneNoteFileType,
								ValidateRequiredFields = false,
								NewDocId = newDocId,
								ThrowOnVirusFound = false
							};
							file2.SaveBinary(fileStream, sPFileSaveBinaryParameters3);
							virusCheckMessage = sPFileSaveBinaryParameters3.OutVirusCheckMessage;
							virusCheckStatus = sPFileSaveBinaryParameters3.OutVirusCheckStatus;
							etagReturnLocal = sPFileSaveBinaryParameters3.OutETagNew;
						});
					}
					else
					{
						bool flag = false;
						TimeSpan newLockTimeout = new TimeSpan(0, minTimeout, 0);
						string lockIdMatch = ((bypassSchemaID == Guid.Empty.ToString() || !IsEmptyString(lockID)) ? null : bypassSchemaID);
						try
						{
							SPFileSaveBinaryParameters sPFileSaveBinaryParameters = new SPFileSaveBinaryParameters();
							sPFileSaveBinaryParameters.AutoCheckoutOnInvalidData = false;
							sPFileSaveBinaryParameters.CheckRequiredFields = !fIsOneNoteFileType;
							sPFileSaveBinaryParameters.CreateVersion = fMakeNewVersion;
							sPFileSaveBinaryParameters.LockIdMatch = lockIdMatch;
							sPFileSaveBinaryParameters.Properties = varProperties;
							sPFileSaveBinaryParameters.FragmentPartitionToCheck = (fMatchLastFileFragmentId ? spPartitions[0] : null);
							sPFileSaveBinaryParameters.FragmentIdToCheck = spFileFragmentIdToMatch;
							sPFileSaveBinaryParameters.FragmentPartitionsToDelete = spPartitions;
							sPFileSaveBinaryParameters.PartitionsToDelete = new HashSet<string>();
							sPFileSaveBinaryParameters.FileFormatMetaInfo = metaDataStream;
							sPFileSaveBinaryParameters.ETagMatch = etagMatch;
							sPFileSaveBinaryParameters.SyncUpdate = syncUpdate;
							sPFileSaveBinaryParameters.NewLockType = (SPFile.SPLockType)nLockType;
							sPFileSaveBinaryParameters.NewLockId = lockID;
							sPFileSaveBinaryParameters.NewLockTimeout = newLockTimeout;
							sPFileSaveBinaryParameters.RefreshLock = false;
							sPFileSaveBinaryParameters.RequireWebFilePermissions = true;
							sPFileSaveBinaryParameters.FailIfRequiredCheckout = fIsOneNoteFileType;
							sPFileSaveBinaryParameters.ValidateRequiredFields = false;
							sPFileSaveBinaryParameters.NewDocId = newDocId;
							sPFileSaveBinaryParameters.ThrowOnVirusFound = false;
							m_spfile.SaveBinary(fileStream, sPFileSaveBinaryParameters);
							virusCheckMessage = sPFileSaveBinaryParameters.OutVirusCheckMessage;
							virusCheckStatus = sPFileSaveBinaryParameters.OutVirusCheckStatus;
							etagReturnLocal = sPFileSaveBinaryParameters.OutETagNew;
						}
						catch (SPFileLockException ex)
						{
							if (IsEmptyString(lockID) || ex.Type != SPFileLockExceptionType.ExclusiveLockExists || !(ex.LockId == lockID))
							{
								if (IsEmptyString(lockID) && !IsEmptyString(bypassSchemaID) && ex.Type == SPFileLockExceptionType.BadLockArguments && ex.LockId != null && ex.LockId != bypassSchemaID)
								{
									if (m_spfile.LockType == SPFile.SPLockType.Exclusive)
									{
										throw SPFileLockException.MakeGenericException(m_spfile, SPFileLockExceptionType.ExclusiveLockExists);
									}
									if (m_spfile.LockType == SPFile.SPLockType.Shared)
									{
										throw SPFileLockException.MakeGenericException(m_spfile, SPFileLockExceptionType.SharedLockExists);
									}
									throw;
								}
								throw;
							}
							flag = true;
						}
						if (flag)
						{
							SPFileSaveBinaryParameters sPFileSaveBinaryParameters2 = new SPFileSaveBinaryParameters();
							sPFileSaveBinaryParameters2.AutoCheckoutOnInvalidData = false;
							sPFileSaveBinaryParameters2.CheckRequiredFields = !fIsOneNoteFileType;
							sPFileSaveBinaryParameters2.CreateVersion = fMakeNewVersion;
							sPFileSaveBinaryParameters2.LockIdMatch = ((bypassSchemaID == Guid.Empty.ToString()) ? null : bypassSchemaID);
							sPFileSaveBinaryParameters2.Properties = varProperties;
							sPFileSaveBinaryParameters2.FragmentPartitionToCheck = null;
							sPFileSaveBinaryParameters2.FragmentIdToCheck = null;
							sPFileSaveBinaryParameters2.FragmentPartitionsToDelete = spPartitions;
							sPFileSaveBinaryParameters2.PartitionsToDelete = new HashSet<string>();
							sPFileSaveBinaryParameters2.FileFormatMetaInfo = metaDataStream;
							sPFileSaveBinaryParameters2.ETagMatch = etagMatch;
							sPFileSaveBinaryParameters2.SyncUpdate = syncUpdate;
							sPFileSaveBinaryParameters2.NewLockType = (SPFile.SPLockType)nLockType;
							sPFileSaveBinaryParameters2.NewLockId = lockID;
							sPFileSaveBinaryParameters2.NewLockTimeout = newLockTimeout;
							sPFileSaveBinaryParameters2.RefreshLock = true;
							sPFileSaveBinaryParameters2.RequireWebFilePermissions = true;
							sPFileSaveBinaryParameters2.FailIfRequiredCheckout = fIsOneNoteFileType;
							sPFileSaveBinaryParameters2.ValidateRequiredFields = false;
							sPFileSaveBinaryParameters2.NewDocId = newDocId;
							sPFileSaveBinaryParameters2.ThrowOnVirusFound = false;
							m_spfile.SaveBinary(fileStream, sPFileSaveBinaryParameters2);
							virusCheckMessage = sPFileSaveBinaryParameters2.OutVirusCheckMessage;
							virusCheckStatus = sPFileSaveBinaryParameters2.OutVirusCheckStatus;
							etagReturnLocal = sPFileSaveBinaryParameters2.OutETagNew;
						}
					}
				}
				else
				{
					sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
					sPFileCollectionAddParameters.CheckRequiredFields = false;
					sPFileCollectionAddParameters.AutoCheckoutOnInvalidData = false;
					sPFileCollectionAddParameters.FailIfRequiredCheckout = fIsOneNoteFileType;
					sPFileCollectionAddParameters.SyncUpdate = syncUpdate;
					sPFileCollectionAddParameters.Overwrite = false;
					sPFileCollectionAddParameters.PropertiesArray = varProperties;
					using MemoryStream file = new MemoryStream(new byte[0]);
					m_spfile = m_spfile.Web.Files.Add(m_spfile.Url, file, sPFileCollectionAddParameters);
				}
				switch (virusCheckStatus)
				{
				case SPVirusCheckStatus.Cleaned:
					throw new SPException(virusCheckMessage, -2130209275);
				case SPVirusCheckStatus.Timeout:
					throw new SPException(virusCheckMessage, -2130209261);
				default:
					throw new SPException(virusCheckMessage, -2130209276);
				case SPVirusCheckStatus.Clean:
					break;
				}
			}
			catch (Exception ex2)
			{
				hrException = hrResultFromException(ex2);
				exceptionErrMsg = ex2.Message;
				string text = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { hrException });
				ULS.SendTraceTag(1802057847u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "PutStreams fail as HRESULT 0x{0}. {1}", text, ex2);
				throw;
			}
			finally
			{
				if (sPFileCollectionAddParameters != null)
				{
					etagReturnLocal = sPFileCollectionAddParameters.OutETag;
				}
				etagReturn = etagReturnLocal;
				fileStream = (Stream)CleanupHelper.CloseOrDispose(fileStream, releaseComObject: false);
				metaDataStream = (Stream)CleanupHelper.CloseOrDispose(metaDataStream, releaseComObject: false);
				fileStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(fileStreamBridge, releaseComObject: true);
				metaDataStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(metaDataStreamBridge, releaseComObject: true);
			}
		}
	}

	void IServerStorageBridge.ReleaseSystemExclusiveLock(string lockid, out bool fLockReleased)
	{
		bool fLockReleasedLocal = false;
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ReleaseSystemExclusiveLock", 120000u, new SPSqlQueryCounter()))
		{
			fLockReleased = false;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(m_spfile.Web.Url);
				using SPWeb sPWeb = sPSite.OpenWeb();
				sPWeb.AllowUnsafeUpdates = true;
				SPFile file = sPWeb.GetFile(m_spfile.Url);
				file.ReleaseLock(lockid);
				fLockReleasedLocal = true;
			});
		}
		fLockReleased = fLockReleasedLocal;
	}

	void IServerStorageBridge.PutMetaDataStream(IStreamBridge metaDataStreamBridge, string etagMatch, string contentTag)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge PutMetadataStream", 120000u, new SPSqlQueryCounter()))
		{
			Stream stream = null;
			ULS.SendTraceTag(1802057848u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "PutMetaDataStream: writing new FFM with etagMatch={0} and contentTagMatch={1}.", etagMatch, contentTag);
			try
			{
				if (metaDataStreamBridge == null)
				{
					throw SPUtility.GetStandardArgumentException("metaDataStreamBridge");
				}
				stream = SPStreamOnCsiStreamBridge.GetStream(metaDataStreamBridge);
				metaDataStreamBridge = null;
				m_spfile.SaveFFM(stream, 0, (int)stream.Length, failIfExists: false, etagMatch, contentTag);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1802057849u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "PutMetaDataStream failed with etag/contenttag match={0},{1}. {2}", etagMatch, contentTag, ex);
				throw;
			}
			finally
			{
				stream = (Stream)CleanupHelper.CloseOrDispose(stream, releaseComObject: false);
				metaDataStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(metaDataStreamBridge, releaseComObject: true);
			}
		}
	}

	void IServerStorageBridge.GetExpectedAccess(out uint hrRead, out uint hrWrite)
	{
		using (new SPMonitoredScope("Cobalt: ICsiServerStorageBridge GetExpectedAccess", 120000u, new SPSqlQueryCounter()))
		{
			hrRead = 0u;
			hrWrite = 0u;
			try
			{
				SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.Open;
				SPBasePermissions sPBasePermissions2 = sPBasePermissions | SPBasePermissions.EditListItems;
				if (!m_spfile.Exists)
				{
					hrRead = SPWin32ErrorHelper.HresultFromWin32(2u);
					SPBasePermissions sPBasePermissions3 = m_spfile.Web.GetListFromUrl(m_spfile.Url)?.EffectiveBasePermissions ?? m_spfile.Web.RootFolder.EffectiveRawPermissions;
					if ((sPBasePermissions3 & sPBasePermissions2) != sPBasePermissions2)
					{
						hrWrite = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
				}
				else
				{
					if ((m_spfile.EffectiveRawPermissions & sPBasePermissions) != sPBasePermissions)
					{
						hrRead = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
					if ((m_spfile.EffectiveRawPermissions & sPBasePermissions2) != sPBasePermissions2)
					{
						hrWrite = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
				}
				if (hrWrite != 0 || !FIsOneNoteFileType(m_spfile.Name))
				{
					return;
				}
				try
				{
					bool flag = !m_spfile.RequiresCheckout;
					if (flag)
					{
						SPFieldCollection sPFieldCollection = null;
						SPContentType contentType = m_spfile.Item.ContentType;
						if (contentType != null)
						{
							sPFieldCollection = contentType.Fields;
						}
						else
						{
							SPDocumentLibrary documentLibrary = m_spfile.DocumentLibrary;
							if (documentLibrary != null)
							{
								sPFieldCollection = documentLibrary.Fields;
							}
						}
						if (sPFieldCollection != null)
						{
							foreach (SPField item in sPFieldCollection)
							{
								if ((item.Required || item.ValidationFormula != null) && m_spfile.Item[item.InternalName] == null)
								{
									ULS.SendTraceTag(528413u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Column {0} is either Required = {1} or have validation formula '{2}'", item.Title, item.Required, item.ValidationFormula);
									flag = false;
									break;
								}
							}
						}
					}
					if (!flag)
					{
						hrWrite = SPWin32ErrorHelper.HresultFromWin32(158u);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(528414u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "An exception was thrown while checking required properties and property validation.{0}", ex);
				}
			}
			catch (UnauthorizedAccessException e)
			{
				hrRead = hrResultFromException(e);
				hrWrite = hrRead;
			}
		}
	}

	void IServerStorageBridge.ExecuteHotStorageRequest(IStreamBridge requestStreamBridge, object[] requestReferences, out IStreamBridge responseStreamBridge, out object[] responseReferences)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ExecuteHotStorageRequest", 120000u, new SPSqlQueryCounter()))
		{
			Stream stream = null;
			Stream responseStream = null;
			responseStreamBridge = null;
			responseReferences = null;
			List<IStreamBridge> responseReferenceList = new List<IStreamBridge>();
			try
			{
				using (ExecuteHotStorageRequestHelper executeHotStorageRequestHelper = new ExecuteHotStorageRequestHelper())
				{
					stream = SPStreamOnCsiStreamBridge.GetStream(requestStreamBridge);
					requestStreamBridge = null;
					executeHotStorageRequestHelper.ParseRequestStream(stream, requestReferences);
					executeHotStorageRequestHelper.EncodeResponseStream(m_spfile.FileFragmentManager, out responseStream, ref responseReferenceList);
				}
				responseStreamBridge = (IStreamBridge)(object)new SPCsiStreamBridge(responseStream, closeStream: true);
				responseStream = null;
				responseReferences = responseReferenceList.ToArray();
				responseReferenceList = null;
			}
			finally
			{
				requestStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(requestStreamBridge, releaseComObject: true);
				stream = (Stream)CleanupHelper.CloseOrDispose(stream, releaseComObject: false);
				responseStream = (Stream)CleanupHelper.CloseOrDispose(responseStream, releaseComObject: false);
				if (responseReferenceList != null)
				{
					foreach (IStreamBridge item in responseReferenceList)
					{
						CleanupHelper.CloseOrDispose(item, releaseComObject: false);
					}
					responseReferenceList.Clear();
					responseReferenceList.TrimExcess();
					responseReferenceList = null;
				}
			}
		}
	}

	private bool FIsOneNoteFileType(string path)
	{
		string text = Path.GetExtension(path).ToUpperInvariant();
		if (!(text == ".ONE") && !(text == ".ONETMP"))
		{
			return text == ".ONETOC2";
		}
		return true;
	}

	private void ConvertSyncParamsToMetaInfo(ref object varProperties, string contentChangeUnit, string clientFileID)
	{
		Hashtable hashtable = new Hashtable();
		if (contentChangeUnit != null)
		{
			hashtable.Add("vti_contentchangeunit", contentChangeUnit);
		}
		else
		{
			hashtable.Add("vti_contentchangeunit", string.Empty);
		}
		if (clientFileID != null && clientFileID.Length > 0)
		{
			hashtable.Add("vti_clientid", clientFileID);
		}
		SPUtility.UpdateArrayFromHashtable(ref varProperties, hashtable);
	}

	public static uint hrResultFromException(Exception e)
	{
		if (e == null)
		{
			return 2147500037u;
		}
		if (e is DirectoryNotFoundException || e is FileNotFoundException)
		{
			return 2147942402u;
		}
		if (e is SPException ex)
		{
			return (uint)ex.ErrorCode;
		}
		if (e is COMException ex2)
		{
			return (uint)ex2.ErrorCode;
		}
		return (uint)Marshal.GetHRForException(e);
	}

	void IServerStorageBridge.ExecuteColdStorageRequest(IStreamBridge requestStreamBridge, object[] requestReferences, string thicketFolderName, out IStreamBridge responseStreamBridge, out object[] responseReferences)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ExecuteColdStorageRequest", 120000u, new SPSqlQueryCounter()))
		{
			Stream stream = null;
			Stream responseStream = null;
			responseStreamBridge = null;
			responseReferences = null;
			List<IStreamBridge> responseReferenceList = new List<IStreamBridge>();
			try
			{
				using (ExecuteColdStorageRequestHelper executeColdStorageRequestHelper = new ExecuteColdStorageRequestHelper(m_spfile, thicketFolderName))
				{
					stream = SPStreamOnCsiStreamBridge.GetStream(requestStreamBridge);
					requestStreamBridge = null;
					executeColdStorageRequestHelper.ParseRequestStream(stream, requestReferences);
					executeColdStorageRequestHelper.EncodeResponseStream(out responseStream, ref responseReferenceList);
				}
				responseStreamBridge = (IStreamBridge)(object)new SPCsiStreamBridge(responseStream, closeStream: true);
				responseStream = null;
				responseReferences = responseReferenceList.ToArray();
				responseReferenceList = null;
			}
			finally
			{
				requestStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(requestStreamBridge, releaseComObject: true);
				stream = (Stream)CleanupHelper.CloseOrDispose(stream, releaseComObject: false);
				responseStream = (Stream)CleanupHelper.CloseOrDispose(responseStream, releaseComObject: false);
				if (responseReferenceList != null)
				{
					foreach (IStreamBridge item in responseReferenceList)
					{
						CleanupHelper.CloseOrDispose(item, releaseComObject: false);
					}
					responseReferenceList.Clear();
					responseReferenceList.TrimExcess();
					responseReferenceList = null;
				}
			}
		}
	}

	void IServerStorageBridge.CompareEtags(string etagMatch, out bool fMatching)
	{
		fMatching = false;
		SPSite sPSite = new SPSite(m_spfile.Web.Url);
		SPWeb sPWeb = sPSite.OpenWeb();
		SPFile file = sPWeb.GetFile(m_spfile.Url);
		string eTag = file.ETag;
		bool equal = false;
		if (etagMatch != null && SPFile.CompareETags(etagMatch, eTag, out equal) && equal)
		{
			fMatching = true;
		}
	}

	void IServerStorageBridge.GetMaximumFileSize(out uint cbMaximumFileSize)
	{
		cbMaximumFileSize = (uint)m_spfile.Web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null);
	}

	void IServerStorageBridge.GetFileID(out Guid guidFileID)
	{
		guidFileID = Guid.Empty;
		if (m_spfile.Exists)
		{
			guidFileID = m_spfile.UniqueId;
		}
	}

	void IServerStorageBridge.MarkFileDirty()
	{
		m_spfile.Dirty();
	}
}
