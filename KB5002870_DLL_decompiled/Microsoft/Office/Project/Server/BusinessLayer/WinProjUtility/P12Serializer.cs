using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.LookupTableUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class P12Serializer
{
	private WinProjTraceContext _wpTraceContext;

	private P12StreamHeader _streamHeader;

	private IPlatformContext _context;

	internal P12Serializer(WinProjTraceContext wpTraceContext, IPlatformContext context)
	{
		_wpTraceContext = wpTraceContext;
		_context = context;
	}

	internal P12StreamHeader GetStreamHeader(bool sendDelta, bool isExternallyEdited, short version)
	{
		if (_streamHeader == null)
		{
			_streamHeader = new P12StreamHeader(_wpTraceContext, version, 0, 0u);
			if (!sendDelta)
			{
				_streamHeader.ShouldOverwriteProject = true;
			}
			_streamHeader.IsExternallyEditedProject = isExternallyEdited;
		}
		return _streamHeader;
	}

	internal void WriteStreamHeader(P12StreamHeader strHeader, BinaryWriter writer)
	{
		strHeader.WriteTo(writer);
	}

	internal void SerializeProjectData(string serializationLoggingCategory, Guid projGuid, IProjectServerDataReader dataReader, List<string> tableNames, List<ContainerProcessingInfo> resultSets, bool sendDelta, bool isCoreData, Dictionary<int, CustomFieldMetadata> customFields, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues, WinProjSecurity securityWorker, BinaryWriter writer, IWinProjProjectData winProjProjectData, Dictionary<ContainerID, int> maxContainerUniqueID, bool isInVisibilityMode)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SerializeProjectData - " + serializationLoggingCategory, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			bool flag = true;
			P12ContainerHeader cntrHeader = null;
			BinaryWriter binaryWriter = null;
			Dictionary<Guid, Dictionary<short, object>> dictionary = null;
			Dictionary<Guid, Dictionary<int, object>> dictionary2 = null;
			HashSet<Tuple<ContainerID, int>> hashSet = new HashSet<Tuple<ContainerID, int>>();
			binaryWriter = ((!writer.BaseStream.CanSeek) ? GetNewContainerWriter() : writer);
			int num = 0;
			foreach (ContainerProcessingInfo resultSet in resultSets)
			{
				SPMonitoredScope val2 = new SPMonitoredScope("SerializeProjectData - " + serializationLoggingCategory + " - " + resultSet.ContainerId, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					if (!flag)
					{
						throw new Exception(string.Concat("No results to process for container info ", resultSet.ContainerId, ", ", resultSet.RowState));
					}
					ContainerID containerId = resultSet.ContainerId;
					ContainerInfo containerInfo = Metadata.GetContainerInfo(containerId);
					string text = tableNames[num++];
					if (DataRowState.Deleted == resultSet.RowState)
					{
						if (Metadata.IsBaselineShadowTable(text))
						{
							if (cntrHeader != null)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
							}
							if (dataReader.HasRows)
							{
								dictionary = new Dictionary<Guid, Dictionary<short, object>>();
								PreProcessDeletedBaselineData(containerId, dataReader, dictionary);
							}
						}
						else if (Metadata.IsCustomFieldValuesShadowTable(text))
						{
							if (cntrHeader != null)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
							}
							if (dataReader.HasRows)
							{
								dictionary2 = new Dictionary<Guid, Dictionary<int, object>>();
								PreProcessDeletedCustomFieldValues(containerId, dataReader, dictionary2);
							}
						}
						else if (dataReader.HasRows)
						{
							if (cntrHeader == null || cntrHeader.ContainerID != resultSet.ContainerId || !cntrHeader.HasDeletedData || cntrHeader.HasCustomData)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
								cntrHeader = GetDeletedDataContainerHeader(containerInfo, isCoreData);
								cntrHeader.WriteTo(_wpTraceContext, binaryWriter);
							}
							WriteContainerDeletedData(cntrHeader, dataReader, binaryWriter);
						}
					}
					else
					{
						if (DataRowState.Modified != resultSet.RowState)
						{
							throw new Exception("Unsupported row state: " + resultSet.RowState);
						}
						if (Metadata.IsBaselineTable(text))
						{
							if (cntrHeader != null)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
							}
							Dictionary<short, int[]> pamFilteredPids = new Dictionary<short, int[]>(11);
							if (dataReader.HasRows || (dictionary != null && dictionary.Count != 0))
							{
								cntrHeader = GetBaselineDataContainerHeader(containerInfo, projGuid, securityWorker, winProjProjectData);
								cntrHeader.WriteTo(_wpTraceContext, binaryWriter);
							}
							int num2 = 0;
							if (dataReader.HasRows)
							{
								Dictionary<int, int> ordinals = new Dictionary<int, int>(50);
								AddToOrdinals(ordinals, cntrHeader.FixedPids, cntrHeader.ContainerInfo, dataReader, _context.Dal);
								AddToOrdinals(ordinals, winProjProjectData.GetBaselineProperties(_context.Dal, containerId, 0), cntrHeader.ContainerInfo, dataReader, _context.Dal);
								Guid guid = Guid.Empty;
								int ordinal = dataReader.GetOrdinal(containerInfo.GuidColName);
								int ordinal2 = dataReader.GetOrdinal(Metadata.GetBaselineNumberColumnName(containerId));
								Dictionary<short, object[]> dictionary3 = null;
								Dictionary<short, object> dictionary4 = null;
								while (dataReader.Read())
								{
									object[] array = new object[dataReader.FieldCount];
									dataReader.GetValues(array);
									Guid guid2 = (Guid)array[ordinal];
									short key = (short)array[ordinal2];
									if (Guid.Empty != guid && guid2 != guid)
									{
										WriteBaselineDataRow(cntrHeader, projGuid, guid, dictionary3, dictionary, ordinals, pamFilteredPids, securityWorker, binaryWriter, winProjProjectData);
										num2++;
										guid = Guid.Empty;
									}
									if (Guid.Empty == guid)
									{
										guid = guid2;
										dictionary4 = ((dictionary == null || !dictionary.ContainsKey(guid)) ? null : dictionary[guid]);
										dictionary3 = new Dictionary<short, object[]>(11);
									}
									dictionary3.Add(key, array);
									dictionary4?.Remove(key);
								}
								WriteBaselineDataRow(cntrHeader, projGuid, guid, dictionary3, dictionary, ordinals, pamFilteredPids, securityWorker, binaryWriter, winProjProjectData);
								num2++;
							}
							if (dictionary != null && dictionary.Count != 0)
							{
								List<Guid> list = new List<Guid>(dictionary.Keys);
								foreach (Guid item in list)
								{
									WriteBaselineDataRow(cntrHeader, projGuid, item, null, dictionary, null, pamFilteredPids, securityWorker, binaryWriter, winProjProjectData);
									num2++;
								}
							}
							if (_wpTraceContext.ShouldTraceVerboseEx)
							{
								_wpTraceContext.Context.Error.SendTraceTag(959800368u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Baseline rows written: " + num2 + " for container " + containerId));
							}
							dictionary = null;
						}
						else if (Metadata.IsCustomFieldValuesTable(text))
						{
							if (cntrHeader != null)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
							}
							if (dataReader.HasRows || (dictionary2 != null && dictionary2.Count != 0))
							{
								cntrHeader = GetCustomFieldValuesContainerHeader(containerInfo, customFields, winProjProjectData);
								cntrHeader.WriteTo(_wpTraceContext, binaryWriter);
							}
							int num3 = 0;
							if (dataReader.HasRows)
							{
								int ordinal3 = dataReader.GetOrdinal(containerInfo.GuidColName);
								int ordinal4 = dataReader.GetOrdinal("MD_PROP_ID");
								Dictionary<string, int> ordinals2 = new Dictionary<string, int>(20);
								AddToOrdinals(ordinals2, winProjProjectData.CustomFieldValuesColumns, dataReader);
								Guid guid3 = Guid.Empty;
								Dictionary<int, List<object[]>> dictionary5 = null;
								Dictionary<int, object> dictionary6 = null;
								while (dataReader.Read())
								{
									object[] array2 = new object[dataReader.FieldCount];
									dataReader.GetValues(array2);
									Guid guid4 = (Guid)array2[ordinal3];
									int key2 = (int)array2[ordinal4];
									if (Guid.Empty != guid3 && guid4 != guid3)
									{
										WriteCustomFieldValuesDataRow(cntrHeader, projGuid, guid3, dictionary5, dictionary2, ordinals2, customFields, securityWorker, binaryWriter);
										num3++;
										guid3 = Guid.Empty;
									}
									if (Guid.Empty == guid3)
									{
										guid3 = guid4;
										dictionary6 = ((dictionary2 == null || !dictionary2.ContainsKey(guid3)) ? null : dictionary2[guid3]);
										dictionary5 = new Dictionary<int, List<object[]>>();
									}
									List<object[]> list2 = null;
									if (dictionary5.ContainsKey(key2))
									{
										list2 = dictionary5[key2];
									}
									else
									{
										list2 = new List<object[]>();
										dictionary5.Add(key2, list2);
									}
									list2.Add(array2);
									dictionary6?.Remove(key2);
								}
								WriteCustomFieldValuesDataRow(cntrHeader, projGuid, guid3, dictionary5, dictionary2, ordinals2, customFields, securityWorker, binaryWriter);
								num3++;
							}
							if (dictionary2 != null && dictionary2.Count != 0)
							{
								List<Guid> list3 = new List<Guid>(dictionary2.Keys);
								foreach (Guid item2 in list3)
								{
									WriteCustomFieldValuesDataRow(cntrHeader, projGuid, item2, null, dictionary2, null, customFields, securityWorker, binaryWriter);
									num3++;
								}
							}
							if (_wpTraceContext.ShouldTraceVerboseEx)
							{
								_wpTraceContext.Context.Error.SendTraceTag(959800369u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Custom field values rows written: " + num3 + " for container " + containerId));
							}
							dictionary2 = null;
						}
						else if (dataReader.HasRows)
						{
							int[] nonBooleanPropertiesForContainer = winProjProjectData.GetNonBooleanPropertiesForContainer(_context.Dal, containerId);
							int[] saveOnlyPropertiesForContainer = winProjProjectData.GetSaveOnlyPropertiesForContainer(_context.Dal, containerId);
							nonBooleanPropertiesForContainer = FilterOutSaveOnlyPids(nonBooleanPropertiesForContainer, saveOnlyPropertiesForContainer);
							if (cntrHeader == null || cntrHeader.ContainerID != resultSet.ContainerId || !cntrHeader.HasUpdatedData || cntrHeader.HasCustomData)
							{
								FinishContainer(ref cntrHeader, writer, ref binaryWriter);
								cntrHeader = GetUpdatedIntrinsicDataContainerHeader(containerInfo, projGuid, isCoreData, securityWorker, winProjProjectData);
								cntrHeader.WriteTo(_wpTraceContext, binaryWriter);
							}
							Dictionary<int, int> dictionary7 = new Dictionary<int, int>(50);
							AddToOrdinals(dictionary7, cntrHeader.BoolPids, cntrHeader.ContainerInfo, dataReader, _context.Dal);
							AddToOrdinals(dictionary7, cntrHeader.FixedPids, cntrHeader.ContainerInfo, dataReader, _context.Dal);
							AddToOrdinals(dictionary7, nonBooleanPropertiesForContainer, cntrHeader.ContainerInfo, dataReader, _context.Dal);
							object[] array3 = null;
							int num4 = 0;
							Dictionary<Guid, int> listItemMappings = new Dictionary<Guid, int>();
							if (text == "MSP_TASKS" && isInVisibilityMode)
							{
								Project.TryRunActionWithProjectWorkspaceWeb(_context, projGuid, delegate(SPWeb web)
								{
									//IL_001f: Unknown result type (might be due to invalid IL or missing references)
									//IL_0025: Expected O, but got Unknown
									SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
									if (taskList != null)
									{
										foreach (SPListItem item3 in (SPBaseCollection)taskList.Items)
										{
											SPListItem val3 = item3;
											listItemMappings.Add(val3.UniqueId, ((SPItem)val3).ID);
										}
									}
								});
							}
							while (dataReader.Read())
							{
								if (array3 == null)
								{
									array3 = new object[dataReader.FieldCount];
								}
								dataReader.GetValues(array3);
								if ((maxContainerUniqueID != null && cntrHeader.ContainerID == ContainerID.Task) || cntrHeader.ContainerID == ContainerID.Resource)
								{
									int key3 = ((cntrHeader.ContainerID == ContainerID.Task) ? 188743766 : 205520923);
									if (dictionary7.ContainsKey(key3))
									{
										int num5 = (int)array3[dictionary7[key3]];
										if (num5 >= 0)
										{
											if (hashSet.Contains(new Tuple<ContainerID, int>(cntrHeader.ContainerID, num5)))
											{
												if (_wpTraceContext.ShouldTraceMedium)
												{
													_wpTraceContext.Context.Error.SendTraceTag(1714209u, _wpTraceContext.TraceCategory, ULSTraceLevel.Medium, _wpTraceContext.GetTraceMessage("Fixed duplicate UID: " + num5 + " for container " + containerId));
												}
												num5 = ++maxContainerUniqueID[cntrHeader.ContainerID];
												array3[dictionary7[key3]] = num5;
											}
											hashSet.Add(new Tuple<ContainerID, int>(cntrHeader.ContainerID, num5));
										}
									}
								}
								WriteIntrinsicDataRow(cntrHeader, dataReader, array3, nonBooleanPropertiesForContainer, dictionary7, sendDelta, binaryWriter, extraPropValues, listItemMappings);
								num4++;
							}
							if (_wpTraceContext.ShouldTraceVerboseEx)
							{
								_wpTraceContext.Context.Error.SendTraceTag(959800370u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Data rows written: " + num4 + " for container " + containerId));
							}
						}
					}
					flag = dataReader.NextResult();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			if (cntrHeader != null)
			{
				FinishContainer(ref cntrHeader, writer, ref binaryWriter);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void FinishContainer(ref P12ContainerHeader cntrHeader, BinaryWriter writer, ref BinaryWriter cntrWriter)
	{
		if (cntrHeader != null)
		{
			cntrHeader.WriteContainerSize(_wpTraceContext, cntrWriter);
			cntrHeader = null;
			if (writer != cntrWriter)
			{
				cntrWriter.Flush();
				MemoryStream memoryStream = (MemoryStream)cntrWriter.BaseStream;
				writer.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				cntrWriter = GetNewContainerWriter();
			}
		}
	}

	private void WriteContainerDeletedData(P12ContainerHeader header, IProjectServerDataReader dr, BinaryWriter writer)
	{
		if (!dr.HasRows)
		{
			return;
		}
		writer.Seek(0, SeekOrigin.End);
		string guidColName = header.ContainerInfo.GuidColName;
		int ordinal = dr.GetOrdinal(guidColName);
		while (dr.Read())
		{
			WriteGuid(dr.GetGuid(ordinal), writer);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800371u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Deleted object: " + dr.GetGuid(ordinal)));
			}
		}
	}

	private P12ContainerHeader GetDeletedDataContainerHeader(ContainerInfo cntrInfo, bool isCoreData)
	{
		P12ContainerHeader p12ContainerHeader = new P12ContainerHeader(_wpTraceContext, cntrInfo, 0, 0, 0, 0, 0u, null, null, null, null);
		p12ContainerHeader.HasCoreData = isCoreData;
		p12ContainerHeader.HasDeletedData = true;
		return p12ContainerHeader;
	}

	private P12ContainerHeader GetUpdatedIntrinsicDataContainerHeader(ContainerInfo cntrInfo, Guid projGuid, bool isCoreData, WinProjSecurity winProjSecurity, IWinProjProjectData winProjProjectData)
	{
		int[] booleanPropertiesForContainer = winProjProjectData.GetBooleanPropertiesForContainer(_context.Dal, cntrInfo.ContainerID);
		int[] fixedPropertiesForContainer = winProjProjectData.GetFixedPropertiesForContainer(_context.Dal, cntrInfo.ContainerID);
		int[] saveOnlyPropertiesForContainer = winProjProjectData.GetSaveOnlyPropertiesForContainer(_context.Dal, cntrInfo.ContainerID);
		booleanPropertiesForContainer = FilterOutSaveOnlyPids(booleanPropertiesForContainer, saveOnlyPropertiesForContainer);
		fixedPropertiesForContainer = FilterOutSaveOnlyPids(fixedPropertiesForContainer, saveOnlyPropertiesForContainer);
		uint flags = 0u;
		if (booleanPropertiesForContainer != null && 0 < booleanPropertiesForContainer.Length)
		{
			flags = WinProjUtility.ApplyMask(val: true, flags, 1073741824u);
		}
		if (fixedPropertiesForContainer != null && 0 < fixedPropertiesForContainer.Length)
		{
			flags = WinProjUtility.ApplyMask(val: true, flags, 536870912u);
		}
		P12ContainerHeader p12ContainerHeader = new P12ContainerHeader(_wpTraceContext, cntrInfo, 0, 0, 0, 0, flags, booleanPropertiesForContainer, fixedPropertiesForContainer, null, null);
		p12ContainerHeader.HasCoreData = isCoreData;
		p12ContainerHeader.HasUpdatedData = true;
		p12ContainerHeader.AddPidVarTypes(fixedPropertiesForContainer);
		p12ContainerHeader.AddPidVarTypes(winProjProjectData.GetNonBooleanPropertiesForContainer(_context.Dal, cntrInfo.ContainerID));
		return p12ContainerHeader;
	}

	private void WriteIntrinsicDataRow(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, int[] nonBoolPids, Dictionary<int, int> ordinals, bool sendDelta, BinaryWriter writer, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues, Dictionary<Guid, int> listItemMappings)
	{
		writer.Seek(0, SeekOrigin.End);
		int num = (int)writer.BaseStream.Length;
		writer.Write(0);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800372u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote intrinsic data size = 0"));
		}
		WriteFixedProperties(header, dr, values, ordinals, writer, extraPropValues);
		WriteIntrinsicBoolProperties(header, dr, values, ordinals, writer, extraPropValues);
		WriteIntrinsicNullProperties(header, dr, values, ordinals, sendDelta, nonBoolPids, writer, extraPropValues, listItemMappings);
		WriteIntrinsicNonNullProperties(header, dr, values, ordinals, nonBoolPids, writer, extraPropValues, listItemMappings);
		writer.Seek(num, SeekOrigin.Begin);
		writer.Write((int)(writer.BaseStream.Length - num));
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800373u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote intrinsic data size = " + (writer.BaseStream.Length - num)));
		}
	}

	private void WriteIntrinsicBoolProperties(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, BinaryWriter writer, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues)
	{
		int[] boolPids = header.BoolPids;
		int byteCountForBoolValues = WinProjUtility.GetByteCountForBoolValues(boolPids);
		if (0 >= byteCountForBoolValues)
		{
			return;
		}
		ContainerInfo containerInfo = header.ContainerInfo;
		byte[] array = new byte[byteCountForBoolValues];
		for (int i = 0; i < byteCountForBoolValues; i++)
		{
			array[i] = 0;
		}
		byte b = 128;
		for (int j = 0; j < boolPids.Length; j++)
		{
			int num = j / 8;
			b = (byte)((j % 8 != 0) ? ((byte)(b >> 1)) : 128);
			int num2 = boolPids[j];
			Property property = containerInfo.GetProperty(num2);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800374u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")"));
				}
				throw new Exception("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")");
			}
			bool flag = false;
			if (WinProjPropertyValue.NeedsSpecialHandling(num2, _context.Dal, containerInfo))
			{
				flag = (bool)WinProjPropertyValue.ToWinProj(num2, dr, values, ordinals, containerInfo, extraPropValues, null);
			}
			else
			{
				object obj = values[ordinals[num2]];
				flag = ((DBNull.Value != obj || !(property is WinProjProperty) || ((WinProjProperty)property).DefaultValue == null) ? (DBNull.Value != obj && (bool)obj) : ((bool)((WinProjProperty)property).DefaultValue));
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "prop: " + property;
				_wpTraceContext.Context.Error.SendTraceTag(959800375u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (flag)
			{
				array[num] |= b;
			}
		}
		writer.Seek(0, SeekOrigin.End);
		writer.Write(array);
	}

	private void WriteIntrinsicNullProperties(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, bool sendDelta, int[] nonBoolPids, BinaryWriter writer, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues, Dictionary<Guid, int> listItemMappings)
	{
		writer.Seek(0, SeekOrigin.End);
		int offset = (int)writer.BaseStream.Length;
		ushort num = 0;
		writer.Write(num);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800377u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote initial nullPropsCount = " + num));
		}
		if (nonBoolPids != null && 0 < nonBoolPids.Length)
		{
			ContainerInfo containerInfo = header.ContainerInfo;
			for (int i = 0; i < nonBoolPids.Length; i++)
			{
				int num2 = nonBoolPids[i];
				if (373293077 == num2 && ContainerID.LookupTableStructure == containerInfo.ContainerID)
				{
					if (IsNullLookupTableValue(header, dr, values, ordinals))
					{
						if (_wpTraceContext.ShouldTraceVerboseEx)
						{
							_wpTraceContext.Context.Error.SendTraceTag(959800417u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote null pid: " + num2));
						}
						writer.Write((ushort)21);
						num++;
					}
					continue;
				}
				if (373293078 == num2 && ContainerID.LookupTableStructure == containerInfo.ContainerID)
				{
					if (IsNullLookupTableValue(header, dr, values, ordinals))
					{
						if (_wpTraceContext.ShouldTraceVerboseEx)
						{
							_wpTraceContext.Context.Error.SendTraceTag(959800418u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote null pid: " + num2));
						}
						writer.Write((ushort)22);
						num++;
					}
					continue;
				}
				Property property = containerInfo.GetProperty(num2);
				if (property == null)
				{
					if (_wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959800419u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")"));
					}
					throw new Exception("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")");
				}
				object obj = null;
				obj = ((!WinProjPropertyValue.NeedsSpecialHandling(num2, _context.Dal, containerInfo)) ? values[ordinals[num2]] : WinProjPropertyValue.ToWinProj(num2, dr, values, ordinals, containerInfo, extraPropValues, listItemMappings));
				if (WinProjUtility.IsNullValue(property, obj))
				{
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						string message = "prop: " + property;
						_wpTraceContext.Context.Error.SendTraceTag(959800420u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
					}
					writer.Write((ushort)(num2 & 0xFFFF));
					num++;
				}
			}
		}
		writer.Seek(offset, SeekOrigin.Begin);
		writer.Write(num);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800421u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote nullPropsCount = " + num));
		}
	}

	private void WriteIntrinsicNonNullProperties(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, int[] nonBoolPids, BinaryWriter writer, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues, Dictionary<Guid, int> listItemMappings)
	{
		if (nonBoolPids == null || 0 >= nonBoolPids.Length)
		{
			return;
		}
		ContainerInfo containerInfo = header.ContainerInfo;
		for (int i = 0; i < nonBoolPids.Length; i++)
		{
			int num = nonBoolPids[i];
			Property property = containerInfo.GetProperty(num);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800422u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tpid " + num + " (" + num.ToString("X") + ")"));
				}
				throw new Exception("Unable to find\tinfo for\tpid " + num + " (" + num.ToString("X") + ")");
			}
			if (373293077 == num && ContainerID.LookupTableStructure == containerInfo.ContainerID)
			{
				WriteLookupTableStructureType(header, dr, values, ordinals, writer);
				continue;
			}
			if (373293078 == num && ContainerID.LookupTableStructure == containerInfo.ContainerID)
			{
				WriteLookupTableStructureValue(header, dr, values, ordinals, writer);
				continue;
			}
			object obj = null;
			obj = ((!WinProjPropertyValue.NeedsSpecialHandling(num, _context.Dal, containerInfo)) ? values[ordinals[num]] : WinProjPropertyValue.ToWinProj(num, dr, values, ordinals, containerInfo, extraPropValues, listItemMappings));
			if (!WinProjUtility.IsNullValue(property, obj))
			{
				ushort value = (ushort)(num & 0xFFFF);
				writer.Seek(0, SeekOrigin.End);
				writer.Write(value);
				WritePropertyValue(containerInfo, property, obj, writer);
			}
		}
	}

	private void PreProcessDeletedCustomFieldValues(ContainerID cntrId, IProjectServerDataReader dr, Dictionary<Guid, Dictionary<int, object>> deletedCustomFieldValues)
	{
		if (!dr.HasRows)
		{
			return;
		}
		string guidColName = Metadata.GetContainerInfo(cntrId).GuidColName;
		int ordinal = dr.GetOrdinal(guidColName);
		int ordinal2 = dr.GetOrdinal("MD_PROP_ID");
		object[] array = null;
		while (dr.Read())
		{
			if (array == null)
			{
				array = new object[dr.FieldCount];
			}
			dr.GetValues(array);
			AddDeletedCustomFieldValue((Guid)array[ordinal], (int)array[ordinal2], deletedCustomFieldValues);
		}
	}

	private static void AddDeletedCustomFieldValue(Guid entityGuid, int pid, Dictionary<Guid, Dictionary<int, object>> deletedCustomFieldValues)
	{
		Dictionary<int, object> dictionary = null;
		if (!deletedCustomFieldValues.ContainsKey(entityGuid))
		{
			dictionary = new Dictionary<int, object>();
			deletedCustomFieldValues.Add(entityGuid, dictionary);
		}
		dictionary = deletedCustomFieldValues[entityGuid];
		if (!dictionary.ContainsKey(pid))
		{
			dictionary.Add(pid, null);
		}
	}

	private void WriteCustomFieldValuesDataRow(P12ContainerHeader header, Guid projGuid, Guid entityGuid, Dictionary<int, List<object[]>> propValues, Dictionary<Guid, Dictionary<int, object>> deletedPropValues, Dictionary<string, int> ordinals, Dictionary<int, CustomFieldMetadata> customFields, WinProjSecurity securityWorker, BinaryWriter writer)
	{
		writer.Seek(0, SeekOrigin.End);
		int num = (int)writer.BaseStream.Length;
		writer.Write(0);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800423u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote custom data size = 0"));
		}
		writer.Write(20);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800424u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote fixed props size = " + 20));
		}
		WriteGuid(entityGuid, writer);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800425u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote row guid: " + entityGuid));
		}
		Dictionary<int, object> dictionary = null;
		dictionary = ((deletedPropValues == null || !deletedPropValues.ContainsKey(entityGuid)) ? new Dictionary<int, object>() : deletedPropValues[entityGuid]);
		Dictionary<int, bool> boolValues = new Dictionary<int, bool>();
		Dictionary<int, List<object[]>> nonNullValues = new Dictionary<int, List<object[]>>();
		Dictionary<int, int> graphicalIndicators = new Dictionary<int, int>();
		PartitionCustomFieldValuesBySection(projGuid, propValues, nonNullValues, boolValues, dictionary, graphicalIndicators, ordinals, securityWorker, customFields);
		WriteCustomGraphicalIndicators(header, graphicalIndicators, writer);
		WriteCustomBoolProperties(header, boolValues, writer);
		WritePids(_wpTraceContext, writer, new List<int>(dictionary.Keys));
		WriteCustomNonNullProperties(header, nonNullValues, ordinals, customFields, writer);
		deletedPropValues?.Remove(entityGuid);
		writer.Seek(num, SeekOrigin.Begin);
		writer.Write((int)(writer.BaseStream.Length - num));
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800426u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote intrinsic data size = " + (writer.BaseStream.Length - num)));
		}
	}

	private P12ContainerHeader GetCustomFieldValuesContainerHeader(ContainerInfo cntrInfo, Dictionary<int, CustomFieldMetadata> customFields, IWinProjProjectData winProjProjectData)
	{
		int[] customRowFixedPropertiesForContainer = winProjProjectData.GetCustomRowFixedPropertiesForContainer(_context.Dal, cntrInfo.ContainerID);
		uint flags = 0u;
		if (customRowFixedPropertiesForContainer != null && 0 < customRowFixedPropertiesForContainer.Length)
		{
			flags = WinProjUtility.ApplyMask(val: true, flags, 536870912u);
		}
		P12ContainerHeader p12ContainerHeader = new P12ContainerHeader(_wpTraceContext, cntrInfo, 0, 0, 0, 0, flags, null, customRowFixedPropertiesForContainer, null, null);
		p12ContainerHeader.HasCoreData = false;
		p12ContainerHeader.HasCustomData = true;
		p12ContainerHeader.HasUpdatedData = true;
		p12ContainerHeader.AddPidVarTypes(customRowFixedPropertiesForContainer);
		foreach (KeyValuePair<int, CustomFieldMetadata> customField in customFields)
		{
			if (customField.Value.ContainerID == cntrInfo.ContainerID || (cntrInfo.ContainerID == ContainerID.Resource && customField.Value.ContainerID == ContainerID.EnterpriseResource) || (cntrInfo.ContainerID == ContainerID.EnterpriseResource && customField.Value.ContainerID == ContainerID.Resource))
			{
				p12ContainerHeader.AddPidVarType(customField.Key, customField.Value.VarType);
				if (customField.Value.IsEnterprise)
				{
					p12ContainerHeader.AddCustomFieldGuid(customField.Key, customField.Value.Guid);
				}
			}
		}
		return p12ContainerHeader;
	}

	private void PartitionCustomFieldValuesBySection(Guid projGuid, Dictionary<int, List<object[]>> propValues, Dictionary<int, List<object[]>> nonNullValues, Dictionary<int, bool> boolValues, Dictionary<int, object> nullPids, Dictionary<int, int> graphicalIndicators, Dictionary<string, int> ordinals, WinProjSecurity securityWorker, Dictionary<int, CustomFieldMetadata> customFields)
	{
		if (propValues == null)
		{
			return;
		}
		foreach (int key in propValues.Keys)
		{
			if (!customFields.ContainsKey(key))
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800427u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Sending null value for deleted pid " + key));
				}
				nullPids[key] = null;
				continue;
			}
			CustomFieldMetadata customFieldMetadata = customFields[key];
			List<object[]> list = propValues[key];
			if (1 > list.Count)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800428u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("null valuelist for pid " + key));
				}
				continue;
			}
			object[] array = list[0];
			CustomField.LocalType localType = (CustomField.LocalType)(byte)array[ordinals["FIELD_TYPE_ENUM"]];
			if (!customFieldMetadata.Guid.Equals((Guid)array[ordinals["MD_PROP_UID"]]))
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800429u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Sending null value for guid mismatch pid " + key));
				}
				nullPids[key] = null;
				continue;
			}
			if (customFieldMetadata.PropertyType != localType)
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800430u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Sending null value for changed pid " + key));
				}
				nullPids[key] = null;
				continue;
			}
			bool flag = DBNull.Value != array[ordinals["CODE_VALUE"]];
			if (customFieldMetadata.HasLookupTable != flag)
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800431u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Sending null value for lt changed pid " + key));
				}
				nullPids[key] = null;
				continue;
			}
			if (DBNull.Value != array[ordinals["INDICATOR_VALUE"]])
			{
				graphicalIndicators.Add(key, (int)array[ordinals["INDICATOR_VALUE"]]);
			}
			switch (localType)
			{
			case CustomField.LocalType.Cost:
			case CustomField.LocalType.Number:
				if (!flag && DBNull.Value == array[ordinals["NUM_VALUE"]])
				{
					if (!nullPids.ContainsKey(key))
					{
						nullPids.Add(key, null);
					}
				}
				else
				{
					nonNullValues.Add(key, list);
				}
				break;
			case CustomField.LocalType.Date:
			case CustomField.LocalType.FinishDate:
			case CustomField.LocalType.StartDate:
				if (!flag && DBNull.Value == array[ordinals["DATE_VALUE"]])
				{
					if (!nullPids.ContainsKey(key))
					{
						nullPids.Add(key, null);
					}
				}
				else
				{
					nonNullValues.Add(key, list);
				}
				break;
			case CustomField.LocalType.Duration:
				if (!flag && DBNull.Value == array[ordinals["DUR_VALUE"]])
				{
					if (!nullPids.ContainsKey(key))
					{
						nullPids.Add(key, null);
					}
				}
				else
				{
					nonNullValues.Add(key, list);
				}
				break;
			case CustomField.LocalType.Flag:
				if (!flag && DBNull.Value == array[ordinals["FLAG_VALUE"]])
				{
					if (!nullPids.ContainsKey(key))
					{
						nullPids.Add(key, null);
					}
				}
				else
				{
					boolValues.Add(key, (bool)array[ordinals["FLAG_VALUE"]]);
				}
				break;
			case CustomField.LocalType.Text:
				if (!flag && (DBNull.Value == array[ordinals["TEXT_VALUE"]] || ((string)array[ordinals["TEXT_VALUE"]]).Length <= 0))
				{
					if (!nullPids.ContainsKey(key))
					{
						nullPids.Add(key, null);
					}
				}
				else
				{
					nonNullValues.Add(key, list);
				}
				break;
			}
		}
	}

	private void WriteCustomGraphicalIndicators(P12ContainerHeader header, Dictionary<int, int> graphicalIndicators, BinaryWriter writer)
	{
		writer.Write(graphicalIndicators.Count);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800432u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote graphical indicator count: " + graphicalIndicators.Count));
		}
		foreach (int key in graphicalIndicators.Keys)
		{
			ushort num = (ushort)(0xFFFF & key);
			writer.Write(num);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800433u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote pid: " + num));
			}
			int value = graphicalIndicators[key];
			writer.Write(value);
		}
	}

	private void WriteCustomBoolProperties(P12ContainerHeader header, Dictionary<int, bool> boolValues, BinaryWriter writer)
	{
		List<int> list = new List<int>(boolValues.Keys);
		WritePids(_wpTraceContext, writer, list);
		int byteCountForBoolValues = WinProjUtility.GetByteCountForBoolValues(list.Count);
		if (0 >= byteCountForBoolValues)
		{
			return;
		}
		byte[] array = new byte[byteCountForBoolValues];
		for (int i = 0; i < byteCountForBoolValues; i++)
		{
			array[i] = 0;
		}
		byte b = 128;
		for (int j = 0; j < list.Count; j++)
		{
			int num = j / 8;
			b = (byte)((j % 8 != 0) ? ((byte)(b >> 1)) : 128);
			int num2 = list[j];
			bool flag = boolValues[num2];
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "Bool prop : " + num2;
				_wpTraceContext.Context.Error.SendTraceTag(959800435u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (flag)
			{
				array[num] |= b;
			}
		}
		writer.Seek(0, SeekOrigin.End);
		writer.Write(array);
	}

	private void WriteCustomNonNullProperties(P12ContainerHeader header, Dictionary<int, List<object[]>> nonNullValues, Dictionary<string, int> ordinals, Dictionary<int, CustomFieldMetadata> customFields, BinaryWriter writer)
	{
		writer.Seek(0, SeekOrigin.End);
		foreach (int key in nonNullValues.Keys)
		{
			ushort num = (ushort)(0xFFFF & key);
			List<object[]> list = nonNullValues[key];
			CustomFieldMetadata customFieldMetadata = customFields[key];
			writer.Write(num);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800437u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote pid: " + num));
			}
			if (customFieldMetadata.HasLookupTable)
			{
				writer.Write((short)list.Count);
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800438u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote property values count: " + (short)list.Count));
				}
				foreach (object[] item in list)
				{
					Guid guid = (Guid)item[ordinals["CODE_VALUE"]];
					WriteGuid(guid, writer);
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959800439u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote Guid: " + guid));
					}
				}
				continue;
			}
			object[] array = list[0];
			switch ((CustomField.LocalType)(byte)array[ordinals["FIELD_TYPE_ENUM"]])
			{
			case CustomField.LocalType.Cost:
			case CustomField.LocalType.Number:
				writer.Write(decimal.ToDouble((decimal)array[ordinals["NUM_VALUE"]]));
				break;
			case CustomField.LocalType.Date:
			case CustomField.LocalType.FinishDate:
			case CustomField.LocalType.StartDate:
				writer.Write(WinProjUtility.GetDateTime((DateTime)array[ordinals["DATE_VALUE"]]));
				break;
			case CustomField.LocalType.Duration:
			{
				writer.Write((int)array[ordinals["DUR_VALUE"]]);
				byte value = 7;
				if (DBNull.Value != array[ordinals["DUR_FMT"]])
				{
					value = (byte)array[ordinals["DUR_FMT"]];
				}
				writer.Write(value);
				break;
			}
			case CustomField.LocalType.Text:
				WriteString((string)array[ordinals["TEXT_VALUE"]], writer);
				break;
			}
		}
	}

	private static BinaryWriter GetNewContainerWriter()
	{
		return new BinaryWriter(new MemoryStream(16384));
	}

	private static void AddToOrdinals(Dictionary<int, int> ordinals, int[] pids, ContainerInfo cntrInfo, IProjectServerDataReader dr, IProjectServerSqlSessionProvider provider)
	{
		if (pids == null || pids.Length <= 0)
		{
			return;
		}
		foreach (int num in pids)
		{
			if (WinProjPropertyValue.NeedsSpecialHandling(num, provider, cntrInfo))
			{
				WinProjPropertyValue.AddToOrdinals(num, cntrInfo, dr, provider, ordinals);
				continue;
			}
			Property property = cntrInfo.GetProperty(num);
			if (property != null && property.DatabaseColumnName != null)
			{
				int ordinal = dr.GetOrdinal(property.DatabaseColumnName);
				ordinals.Add(num, ordinal);
			}
		}
	}

	private static void AddToOrdinals(Dictionary<string, int> ordinals, string[] columnNames, IProjectServerDataReader dr)
	{
		if (columnNames != null && columnNames.Length > 0)
		{
			foreach (string text in columnNames)
			{
				int ordinal = dr.GetOrdinal(text);
				ordinals.Add(text, ordinal);
			}
		}
	}

	private void WriteFixedProperties(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, BinaryWriter writer, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues)
	{
		writer.Seek(0, SeekOrigin.End);
		int num = (int)writer.BaseStream.Length;
		writer.Write(0);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800626u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote initial fixed props size: 0"));
		}
		int[] fixedPids = header.FixedPids;
		if (fixedPids != null && 0 < fixedPids.Length)
		{
			ContainerInfo containerInfo = header.ContainerInfo;
			for (int i = 0; i < fixedPids.Length; i++)
			{
				int num2 = fixedPids[i];
				Property property = containerInfo.GetProperty(num2);
				if (property == null)
				{
					if (_wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959800627u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")"));
					}
					throw new Exception("Unable to find\tinfo for\tpid " + num2 + " (" + num2.ToString("X") + ")");
				}
				if (WinProjPropertyValue.NeedsSpecialHandling(num2, _context.Dal, containerInfo))
				{
					object val = WinProjPropertyValue.ToWinProj(num2, dr, values, ordinals, containerInfo, extraPropValues, null);
					WritePropertyValue(containerInfo, property, val, writer);
					continue;
				}
				object obj = values[ordinals[num2]];
				if (DBNull.Value != obj)
				{
					WritePropertyValue(containerInfo, property, obj, writer);
					continue;
				}
				switch (Metadata.GetDbType(property))
				{
				case DbType.Boolean:
					writer.Write(value: false);
					break;
				case DbType.Byte:
					if (2 == property.Size)
					{
						writer.Write((short)0);
					}
					else
					{
						writer.Write(0);
					}
					break;
				case DbType.DateTime:
					writer.Write(uint.MaxValue);
					break;
				case DbType.Decimal:
					writer.Write(0.0);
					break;
				case DbType.Guid:
					WriteGuid(Guid.Empty, writer);
					break;
				case DbType.Int16:
					if (2 == property.Size)
					{
						writer.Write((short)0);
					}
					else
					{
						writer.Write(0);
					}
					break;
				case DbType.Int32:
					if (2 == property.Size)
					{
						writer.Write((short)0);
					}
					else
					{
						writer.Write(0);
					}
					break;
				case DbType.Binary:
					writer.Write(0u);
					break;
				case DbType.String:
					writer.Write(0u);
					break;
				case DbType.StringFixedLength:
					writer.Write(0u);
					break;
				default:
					throw new Exception("value is null for fixed property: " + property);
				}
			}
		}
		writer.Seek(num, SeekOrigin.Begin);
		writer.Write((int)(writer.BaseStream.Length - num));
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800628u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote fixed prop data size = " + (writer.BaseStream.Length - num)));
		}
	}

	internal static void WritePids(WinProjTraceContext wpTraceContext, BinaryWriter writer, List<int> pids)
	{
		writer.Seek(0, SeekOrigin.End);
		if (pids == null)
		{
			writer.Write((ushort)0);
			if (wpTraceContext.ShouldTraceVerboseEx)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800629u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage("Wrote PidsCount = " + 0));
			}
			return;
		}
		writer.Write((ushort)pids.Count);
		if (wpTraceContext.ShouldTraceVerboseEx)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800630u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage("Wrote PidsCount = " + pids.Count));
		}
		for (int i = 0; i < pids.Count; i++)
		{
			int num = pids[i];
			writer.Write((ushort)(0xFFFF & num));
			if (wpTraceContext.ShouldTraceVerboseEx)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800631u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage("Wrote Pid = " + (ushort)(0xFFFF & num)));
			}
		}
	}

	private void WritePropertyValue(ContainerInfo cntrInfo, Property prop, object val, BinaryWriter writer)
	{
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			string message = "prop: " + prop;
			_wpTraceContext.Context.Error.SendTraceTag(959800632u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
		}
		writer.Seek(0, SeekOrigin.End);
		switch (Metadata.GetSerializedDbType(prop))
		{
		case DbType.Boolean:
			throw new Exception("Unable to handle bool property type for property " + prop);
		case DbType.Byte:
			if (2 == prop.Size)
			{
				writer.Write((short)(byte)val);
			}
			else
			{
				writer.Write((int)(byte)val);
			}
			break;
		case DbType.DateTime:
			writer.Write(WinProjUtility.GetDateTime((DateTime)val));
			break;
		case DbType.Decimal:
			writer.Write(decimal.ToDouble((decimal)val));
			break;
		case DbType.Guid:
			WriteGuid((Guid)val, writer);
			break;
		case DbType.Int16:
			if (2 == prop.Size)
			{
				writer.Write((short)val);
			}
			else
			{
				writer.Write((int)(short)val);
			}
			break;
		case DbType.Int32:
			if (2 == prop.Size)
			{
				writer.Write((short)(int)val);
			}
			else
			{
				writer.Write((int)val);
			}
			break;
		case DbType.Binary:
			WriteBytes((byte[])val, writer);
			break;
		case DbType.String:
			WriteString((string)val, writer);
			break;
		case DbType.StringFixedLength:
			WriteString((string)val, writer);
			break;
		case DbType.AnsiString:
			WriteString((string)val, writer);
			break;
		case DbType.AnsiStringFixedLength:
			WriteString((string)val, writer);
			break;
		default:
			throw new Exception("Unable to handle property type for property " + prop);
		}
	}

	private static void WriteGuid(Guid guid, BinaryWriter writer)
	{
		writer.Write(guid.ToByteArray());
	}

	private void WriteString(string str, BinaryWriter writer)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(str);
		WriteBytes(bytes, writer);
	}

	private void WriteBytes(byte[] bytes, BinaryWriter writer)
	{
		writer.Write((uint)bytes.Length);
		writer.Write(bytes);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800633u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("value  size = " + bytes.Length));
		}
	}

	private static int[] FilterOutSaveOnlyPids(int[] pids, int[] saveOnlyPids)
	{
		if (saveOnlyPids == null || 0 >= saveOnlyPids.Length || pids == null || 0 >= pids.Length)
		{
			return pids;
		}
		Dictionary<int, object> dictionary = new Dictionary<int, object>(saveOnlyPids.Length);
		for (int i = 0; i < saveOnlyPids.Length; i++)
		{
			dictionary.Add(saveOnlyPids[i], null);
		}
		List<int> list = new List<int>(pids.Length);
		for (int j = 0; j < pids.Length; j++)
		{
			if (!dictionary.ContainsKey(pids[j]))
			{
				list.Add(pids[j]);
			}
		}
		return list.ToArray();
	}

	private static bool IsNullLookupTableValue(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals)
	{
		int ordinal = dr.GetOrdinal("LT_VALUE_TEXT");
		int ordinal2 = dr.GetOrdinal("LT_VALUE_DATE");
		int ordinal3 = dr.GetOrdinal("LT_VALUE_NUM");
		int ordinal4 = dr.GetOrdinal("LT_VALUE_DUR");
		if (DBNull.Value == values[ordinal2] && DBNull.Value == values[ordinal3] && DBNull.Value == values[ordinal4])
		{
			if (DBNull.Value != values[ordinal])
			{
				return ((string)values[ordinal]).Length <= 0;
			}
			return true;
		}
		return false;
	}

	private void WriteLookupTableStructureType(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, BinaryWriter writer)
	{
		int ordinal = dr.GetOrdinal("LT_VALUE_TEXT");
		int ordinal2 = dr.GetOrdinal("LT_VALUE_DATE");
		int ordinal3 = dr.GetOrdinal("LT_VALUE_NUM");
		int ordinal4 = dr.GetOrdinal("LT_VALUE_DUR");
		int ordinal5 = dr.GetOrdinal("LT_MASK_STRUCT_TYPE_ENUM");
		if ((DBNull.Value == values[ordinal] || ((string)values[ordinal]).Length <= 0) && DBNull.Value == values[ordinal2] && DBNull.Value == values[ordinal3] && DBNull.Value == values[ordinal4])
		{
			return;
		}
		writer.Seek(0, SeekOrigin.End);
		writer.Write((ushort)21);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800673u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value type pid: " + (ushort)21));
		}
		if (DBNull.Value != values[ordinal])
		{
			writer.Write((short)21);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800674u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value type: " + PropertyType.StringEng96));
			}
		}
		else if (DBNull.Value != values[ordinal3])
		{
			CustomField.LocalType localType = CustomField.LocalType.Number;
			if (DBNull.Value != values[ordinal5])
			{
				localType = Const.GetCustomFieldTypeFromMaskType((LookupTables.LocalMaskSequence)(byte)values[ordinal5]);
			}
			writer.Write((short)localType);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800675u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value type: " + localType));
			}
		}
		else if (DBNull.Value != values[ordinal2])
		{
			CustomField.LocalType localType2 = CustomField.LocalType.Date;
			if (DBNull.Value != values[ordinal5])
			{
				localType2 = Const.GetCustomFieldTypeFromMaskType((LookupTables.LocalMaskSequence)(byte)values[ordinal5]);
			}
			writer.Write((short)localType2);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800676u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value type: " + localType2));
			}
		}
		else
		{
			if (DBNull.Value == values[ordinal4])
			{
				throw new Exception("Lookup table type is invalid");
			}
			writer.Write((short)6);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800677u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value type: " + PropertyType.DurationEng96));
			}
		}
	}

	private void WriteLookupTableStructureValue(P12ContainerHeader header, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, BinaryWriter writer)
	{
		int ordinal = dr.GetOrdinal("LT_VALUE_TEXT");
		int ordinal2 = dr.GetOrdinal("LT_VALUE_DATE");
		int ordinal3 = dr.GetOrdinal("LT_VALUE_NUM");
		int ordinal4 = dr.GetOrdinal("LT_VALUE_DUR");
		int ordinal5 = dr.GetOrdinal("LT_VALUE_DUR_FMT");
		if (DBNull.Value == values[ordinal] && DBNull.Value == values[ordinal2] && DBNull.Value == values[ordinal3] && DBNull.Value == values[ordinal4])
		{
			return;
		}
		writer.Seek(0, SeekOrigin.End);
		writer.Write((ushort)22);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800678u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote lt struct value pid: " + (ushort)22));
		}
		if (DBNull.Value != values[ordinal])
		{
			WriteString((string)values[ordinal], writer);
			return;
		}
		if (DBNull.Value != values[ordinal3])
		{
			writer.Write(8);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800680u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote value size: 8"));
			}
			writer.Write(decimal.ToDouble((decimal)values[ordinal3]));
			return;
		}
		if (DBNull.Value != values[ordinal2])
		{
			writer.Write(4);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800682u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote value size: 4"));
			}
			writer.Write(WinProjUtility.GetDateTime((DateTime)values[ordinal2]));
			return;
		}
		if (DBNull.Value != values[ordinal4])
		{
			writer.Write(6);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800684u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote value size: 6"));
			}
			writer.Write((int)values[ordinal4]);
			byte value = 7;
			if (DBNull.Value != values[ordinal5])
			{
				value = (byte)values[ordinal5];
			}
			writer.Write(System.Convert.ToInt16(value));
			return;
		}
		throw new Exception("Lookup table value type is invalid");
	}

	private static void PreProcessDeletedBaselineData(ContainerID cntrId, IProjectServerDataReader dr, Dictionary<Guid, Dictionary<short, object>> deletedBaselines)
	{
		if (!dr.HasRows)
		{
			return;
		}
		string guidColName = Metadata.GetContainerInfo(cntrId).GuidColName;
		string baselineNumberColumnName = Metadata.GetBaselineNumberColumnName(cntrId);
		int ordinal = dr.GetOrdinal(guidColName);
		int ordinal2 = dr.GetOrdinal(baselineNumberColumnName);
		object[] array = null;
		while (dr.Read())
		{
			if (array == null)
			{
				array = new object[dr.FieldCount];
			}
			dr.GetValues(array);
			AddDeletedBaseline((Guid)array[ordinal], (short)array[ordinal2], deletedBaselines);
		}
	}

	private static void AddDeletedBaseline(Guid entityGuid, short baselineNum, Dictionary<Guid, Dictionary<short, object>> deletedBaselines)
	{
		Dictionary<short, object> dictionary = null;
		if (!deletedBaselines.ContainsKey(entityGuid))
		{
			dictionary = new Dictionary<short, object>(10);
			deletedBaselines.Add(entityGuid, dictionary);
		}
		dictionary = deletedBaselines[entityGuid];
		if (!dictionary.ContainsKey(baselineNum))
		{
			dictionary.Add(baselineNum, null);
		}
	}

	private P12ContainerHeader GetBaselineDataContainerHeader(ContainerInfo cntrInfo, Guid projGuid, WinProjSecurity winProjSecurity, IWinProjProjectData winProjProjectData)
	{
		int[] baselineFixedPropertiesForContainer = winProjProjectData.GetBaselineFixedPropertiesForContainer(_context.Dal, cntrInfo.ContainerID);
		uint flags = 0u;
		if (baselineFixedPropertiesForContainer != null && 0 < baselineFixedPropertiesForContainer.Length)
		{
			flags = WinProjUtility.ApplyMask(val: true, flags, 536870912u);
		}
		P12ContainerHeader p12ContainerHeader = new P12ContainerHeader(_wpTraceContext, cntrInfo, 0, 0, 0, 0, flags, null, baselineFixedPropertiesForContainer, null, null);
		p12ContainerHeader.HasCoreData = false;
		p12ContainerHeader.HasUpdatedData = true;
		p12ContainerHeader.AddPidVarTypes(baselineFixedPropertiesForContainer);
		if (cntrInfo.HasBaselineProperties)
		{
			p12ContainerHeader.AddPidVarTypes(winProjProjectData.GetBaselinePropertiesForContainer(_context.Dal, cntrInfo.ContainerID));
		}
		return p12ContainerHeader;
	}

	private static int[] FilterBaselineWithPAM(Guid projGuid, short baselineNum, int[] pids, Dictionary<short, int[]> pamFilteredPids, WinProjSecurity securityWorker)
	{
		if (pamFilteredPids.ContainsKey(baselineNum))
		{
			return pamFilteredPids[baselineNum];
		}
		return pamFilteredPids[baselineNum] = pids;
	}

	private void WriteBaselineDataRow(P12ContainerHeader header, Guid projGuid, Guid entityGuid, Dictionary<short, object[]> baselineData, Dictionary<Guid, Dictionary<short, object>> deletedBaselines, Dictionary<int, int> ordinals, Dictionary<short, int[]> pamFilteredPids, WinProjSecurity securityWorker, BinaryWriter writer, IWinProjProjectData winProjProjectData)
	{
		writer.Seek(0, SeekOrigin.End);
		int num = (int)writer.BaseStream.Length;
		writer.Write(0);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800687u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote baseline row data size = 0"));
		}
		writer.Write(20);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800688u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote fixed props size = " + 20));
		}
		WriteGuid(entityGuid, writer);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800689u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote guid: " + entityGuid));
		}
		Dictionary<short, object> dictionary = null;
		if (deletedBaselines != null && deletedBaselines.ContainsKey(entityGuid))
		{
			dictionary = deletedBaselines[entityGuid];
		}
		WriteBaselineNullProperties(header, projGuid, baselineData, dictionary, ordinals, pamFilteredPids, securityWorker, writer, winProjProjectData);
		if (baselineData != null)
		{
			WriteBaselineNonNullProperties(header, projGuid, baselineData, ordinals, pamFilteredPids, securityWorker, writer, winProjProjectData);
		}
		if (deletedBaselines != null && dictionary != null)
		{
			deletedBaselines.Remove(entityGuid);
		}
		writer.Seek(num, SeekOrigin.Begin);
		writer.Write((int)(writer.BaseStream.Length - num));
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800690u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote baseline row data size = " + (writer.BaseStream.Length - num)));
		}
		writer.Seek(0, SeekOrigin.End);
	}

	private void WriteBaselineNullProperties(P12ContainerHeader header, Guid projGuid, Dictionary<short, object[]> baselineData, Dictionary<short, object> entityDeletedBaselines, Dictionary<int, int> ordinals, Dictionary<short, int[]> pamFilteredPids, WinProjSecurity securityWorker, BinaryWriter writer, IWinProjProjectData winProjProjectData)
	{
		writer.Seek(0, SeekOrigin.End);
		int offset = (int)writer.BaseStream.Length;
		ushort num = 0;
		writer.Write(num);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800691u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote initial nullPropsCount = " + num));
		}
		if (entityDeletedBaselines != null)
		{
			foreach (short key in entityDeletedBaselines.Keys)
			{
				int[] baselineProperties = winProjProjectData.GetBaselineProperties(_context.Dal, header.ContainerID, key);
				baselineProperties = FilterBaselineWithPAM(projGuid, key, baselineProperties, pamFilteredPids, securityWorker);
				foreach (int num2 in baselineProperties)
				{
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						string message = "baseline pid: " + num2;
						_wpTraceContext.Context.Error.SendTraceTag(959800692u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
					}
					writer.Write((ushort)(num2 & 0xFFFF));
					num++;
				}
			}
		}
		if (baselineData != null)
		{
			foreach (short key2 in baselineData.Keys)
			{
				object[] array = baselineData[key2];
				int[] baselineProperties2 = winProjProjectData.GetBaselineProperties(_context.Dal, header.ContainerID, key2);
				baselineProperties2 = FilterBaselineWithPAM(projGuid, key2, baselineProperties2, pamFilteredPids, securityWorker);
				foreach (int num3 in baselineProperties2)
				{
					Property prototypeBaselineProperty = winProjProjectData.GetPrototypeBaselineProperty(_context.Dal, header.ContainerID, num3);
					if (DBNull.Value == array[ordinals[prototypeBaselineProperty.WinprojPid]])
					{
						if (_wpTraceContext.ShouldTraceVerboseEx)
						{
							string message2 = "baseline pid: " + num3;
							_wpTraceContext.Context.Error.SendTraceTag(959800693u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message2));
						}
						writer.Write((ushort)(num3 & 0xFFFF));
						num++;
					}
				}
			}
		}
		writer.Seek(offset, SeekOrigin.Begin);
		writer.Write(num);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800694u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote nullPropsCount = " + num));
		}
		writer.Seek(0, SeekOrigin.End);
	}

	private void WriteBaselineNonNullProperties(P12ContainerHeader header, Guid projGuid, Dictionary<short, object[]> baselineData, Dictionary<int, int> ordinals, Dictionary<short, int[]> pamFilteredPids, WinProjSecurity securityWorker, BinaryWriter writer, IWinProjProjectData winProjProjectData)
	{
		if (baselineData == null)
		{
			return;
		}
		foreach (short key in baselineData.Keys)
		{
			object[] array = baselineData[key];
			int[] baselineProperties = winProjProjectData.GetBaselineProperties(_context.Dal, header.ContainerID, key);
			baselineProperties = FilterBaselineWithPAM(projGuid, key, baselineProperties, pamFilteredPids, securityWorker);
			for (int i = 0; i < baselineProperties.Length; i++)
			{
				int num = baselineProperties[i];
				Property prototypeBaselineProperty = winProjProjectData.GetPrototypeBaselineProperty(_context.Dal, header.ContainerID, num);
				if (DBNull.Value != array[ordinals[prototypeBaselineProperty.WinprojPid]])
				{
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						string message = "baseline pid: " + num + " (" + num.ToString("X") + ")";
						_wpTraceContext.Context.Error.SendTraceTag(959800695u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
					}
					ushort num2 = (ushort)(num & 0xFFFF);
					writer.Seek(0, SeekOrigin.End);
					writer.Write(num2);
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959800696u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Wrote non-null baseline pid: " + num2));
					}
					WritePropertyValue(header.ContainerInfo, prototypeBaselineProperty, array[ordinals[prototypeBaselineProperty.WinprojPid]], writer);
				}
			}
		}
	}
}
