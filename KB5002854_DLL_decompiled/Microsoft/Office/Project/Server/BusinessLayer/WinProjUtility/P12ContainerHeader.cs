using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class P12ContainerHeader
{
	private const uint MinHeaderSize = 10u;

	internal const uint HasCoreDataMask = 2147483648u;

	internal const uint HasBoolPidsMask = 1073741824u;

	internal const uint HasFixedPidsMask = 536870912u;

	internal const uint HasDeletedDataMask = 268435456u;

	internal const uint HasUpdatedDataMask = 134217728u;

	internal const uint HasNewDataMask = 67108864u;

	internal const uint HasCustomDataMask = 33554432u;

	internal const uint HasContinuationRowMask = 16777216u;

	internal const uint HasContinuationPidMask = 8388608u;

	internal const uint IsTruncatedMask = 4194304u;

	internal const uint HasPidVarTypesMask = 2097152u;

	private WinProjTraceContext _wpTraceContext;

	private int _containerSize;

	private int _containerStartOffset;

	private int _containerDataStartOffset;

	private int _containerEndOffset;

	private ContainerInfo _containerInfo;

	private uint _flags;

	private int[] _boolPids;

	private int[] _fixedPids;

	private Dictionary<int, VarEnum> _pidVarTypes;

	private Dictionary<int, Guid> _customFieldGuids;

	internal uint Flags => _flags;

	internal bool HasCoreData
	{
		get
		{
			return 0 != (_flags & 0x80000000u);
		}
		set
		{
			ApplyMask(value, 2147483648u);
		}
	}

	internal bool HasBoolPids
	{
		get
		{
			return 0 != (_flags & 0x40000000);
		}
		set
		{
			ApplyMask(value, 1073741824u);
		}
	}

	internal bool HasFixedPids
	{
		get
		{
			return 0 != (_flags & 0x20000000);
		}
		set
		{
			ApplyMask(value, 536870912u);
		}
	}

	internal bool HasDeletedData
	{
		get
		{
			return 0 != (_flags & 0x10000000);
		}
		set
		{
			ApplyMask(value, 268435456u);
		}
	}

	internal bool HasUpdatedData
	{
		get
		{
			return 0 != (_flags & 0x8000000);
		}
		set
		{
			ApplyMask(value, 134217728u);
		}
	}

	internal bool HasNewData
	{
		get
		{
			return 0 != (_flags & 0x4000000);
		}
		set
		{
			ApplyMask(value, 67108864u);
		}
	}

	internal bool HasCustomData
	{
		get
		{
			return 0 != (_flags & 0x2000000);
		}
		set
		{
			ApplyMask(value, 33554432u);
		}
	}

	internal bool HasContinuationRow
	{
		get
		{
			return 0 != (_flags & 0x1000000);
		}
		set
		{
			ApplyMask(value, 16777216u);
		}
	}

	internal bool HasContinuationPid
	{
		get
		{
			return 0 != (_flags & 0x800000);
		}
		set
		{
			ApplyMask(value, 8388608u);
		}
	}

	internal bool IsTruncated
	{
		get
		{
			return 0 != (_flags & 0x400000);
		}
		set
		{
			ApplyMask(value, 4194304u);
		}
	}

	internal bool HasPidVarTypes
	{
		get
		{
			return 0 != (_flags & 0x200000);
		}
		set
		{
			ApplyMask(value, 2097152u);
		}
	}

	internal int[] BoolPids => _boolPids;

	internal ushort BoolPidsCount
	{
		get
		{
			if (_boolPids != null)
			{
				return (ushort)_boolPids.Length;
			}
			return 0;
		}
	}

	internal int[] FixedPids => _fixedPids;

	internal ushort FixedPidsCount
	{
		get
		{
			if (_fixedPids != null)
			{
				return (ushort)_fixedPids.Length;
			}
			return 0;
		}
	}

	internal bool HasData => _containerDataStartOffset < _containerEndOffset;

	internal ContainerInfo ContainerInfo => _containerInfo;

	internal ContainerID ContainerID => _containerInfo.ContainerID;

	internal int ContainerSize => _containerSize;

	internal int ContainerDataSize => _containerEndOffset - _containerDataStartOffset;

	internal int ContainerStartOffset => _containerStartOffset;

	internal int ContainerDataStartOffset => _containerDataStartOffset;

	internal int ContainerEndOffset => _containerEndOffset;

	internal P12ContainerHeader(WinProjTraceContext wpTraceContext, ContainerInfo containerInfo, int containerSize, int containerStartOffset, int containerDataStartOffset, int containerEndOffset, uint flags, int[] boolPids, int[] fixedPids, Dictionary<int, VarEnum> pidVarTypes, Dictionary<int, Guid> customFieldGuids)
	{
		_wpTraceContext = wpTraceContext;
		_containerInfo = containerInfo;
		_containerSize = containerSize;
		_containerStartOffset = containerStartOffset;
		_containerDataStartOffset = containerDataStartOffset;
		_containerEndOffset = containerEndOffset;
		_flags = flags;
		_boolPids = boolPids;
		_fixedPids = fixedPids;
		_pidVarTypes = pidVarTypes;
		if (_pidVarTypes == null)
		{
			_pidVarTypes = new Dictionary<int, VarEnum>();
		}
		_customFieldGuids = customFieldGuids;
		if (_customFieldGuids == null)
		{
			_customFieldGuids = new Dictionary<int, Guid>(0);
		}
		if (HasBoolPids)
		{
			if (_boolPids == null)
			{
				throw new ArgumentNullException("boolPids");
			}
			if (0 >= _boolPids.Length)
			{
				throw new ArgumentOutOfRangeException("boolPids");
			}
		}
		if (_boolPids != null && 0 < _boolPids.Length && !HasBoolPids)
		{
			throw new ArgumentOutOfRangeException("HasBoolPids");
		}
		if (HasFixedPids)
		{
			if (_fixedPids == null)
			{
				throw new ArgumentNullException("fixedPids");
			}
			if (0 >= _fixedPids.Length)
			{
				throw new ArgumentOutOfRangeException("fixedPids");
			}
		}
		if (_fixedPids != null && 0 < _fixedPids.Length && !HasFixedPids)
		{
			throw new ArgumentOutOfRangeException("HasFixedPids");
		}
		if (HasPidVarTypes)
		{
			if (_pidVarTypes == null)
			{
				throw new ArgumentNullException("pidVarTypes");
			}
			if (0 >= _pidVarTypes.Count)
			{
				throw new ArgumentOutOfRangeException("pidVarTypes");
			}
		}
		if (_pidVarTypes != null && 0 < _pidVarTypes.Count && !HasPidVarTypes)
		{
			throw new ArgumentOutOfRangeException("HasPidVarTypes");
		}
	}

	internal bool HasPidVarType(int pid)
	{
		if (HasPidVarTypes)
		{
			return _pidVarTypes.ContainsKey(pid);
		}
		return false;
	}

	internal bool HasCustomFieldGuid(int pid)
	{
		if (HasCustomData)
		{
			return _customFieldGuids.ContainsKey(pid);
		}
		return false;
	}

	internal VarEnum GetPidVarType(int pid)
	{
		if (HasPidVarType(pid))
		{
			return _pidVarTypes[pid];
		}
		throw new ArgumentException("No vt type for pid : " + pid);
	}

	internal Guid GetCustomFieldGuid(int pid)
	{
		if (HasCustomFieldGuid(pid))
		{
			return _customFieldGuids[pid];
		}
		throw new ArgumentException("No custom field guid for pid : " + pid);
	}

	internal void AddPidVarType(int pid, VarEnum varType)
	{
		if (varType != VarEnum.VT_EMPTY)
		{
			HasPidVarTypes = true;
			_pidVarTypes[pid] = varType;
		}
	}

	internal void AddCustomFieldGuid(int pid, Guid cfGuid)
	{
		if (!Guid.Empty.Equals(cfGuid))
		{
			_customFieldGuids[pid] = cfGuid;
		}
	}

	internal void AddPidVarTypes(int[] pids)
	{
		if (pids == null || 0 >= pids.Length)
		{
			return;
		}
		for (int i = 0; i < pids.Length; i++)
		{
			int num = pids[i];
			Property property = _containerInfo.GetProperty(num);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959789174u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find prop info for pid " + num + " (" + num.ToString("X") + ")"));
				}
			}
			else
			{
				AddPidVarType(num, property.VarEnum);
			}
		}
	}

	internal static P12ContainerHeader ReadFrom(WinProjTraceContext wpTraceContext, BinaryReader reader, IWinProjProjectData winprojProjectData)
	{
		int num = (int)reader.BaseStream.Position;
		if ((long)num + 10L > reader.BaseStream.Length)
		{
			throw new WinProjException(wpTraceContext, "Container header size is smaller than " + 10u, PSErrorID.ActiveCacheInvalidDataFormat, "Container header size is smaller than " + 10u);
		}
		int num2 = reader.ReadInt32();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789175u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read Container size = " + num2));
		}
		int num3 = num + num2;
		if (num3 > reader.BaseStream.Length)
		{
			throw new WinProjException(wpTraceContext, "Container size " + num2 + " is larger than available data stream size " + (reader.BaseStream.Length - num), PSErrorID.ActiveCacheInvalidDataFormat, "Container size " + num2 + " is larger than available data stream size " + (reader.BaseStream.Length - num));
		}
		ContainerID containerID = (ContainerID)reader.ReadUInt16();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789176u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read Container ID = " + containerID));
		}
		if (!Enum.IsDefined(typeof(ContainerID), containerID))
		{
			throw new WinProjException(wpTraceContext, "Unknown contianer id: " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown contianer id: " + containerID);
		}
		ContainerInfo containerInfo = Metadata.GetContainerInfo(containerID);
		uint num4 = reader.ReadUInt32();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789177u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read flags: 0x" + num4.ToString("X8")));
		}
		int[] array = null;
		if ((num4 & 0x40000000) != 0)
		{
			if (reader.BaseStream.Position + 2 > num3)
			{
				throw new WinProjException(wpTraceContext, "Insufficient data to read count of boolean pids in container header for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read count of boolean pids in container header for container " + containerID);
			}
			ushort num5 = reader.ReadUInt16();
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789178u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read boolPidsCount = " + num5));
			}
			if (0 >= num5)
			{
				throw new WinProjException(wpTraceContext, "non positive number of bool pids " + num5 + " for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "non positive number of bool pids " + num5 + " for container " + containerID);
			}
			if (num5 > 0)
			{
				array = new int[num5];
				for (ushort num6 = 0; num6 < num5; num6++)
				{
					if (reader.BaseStream.Position + 2 > num3)
					{
						throw new WinProjException(wpTraceContext, "Insufficient data to read boolean pid #" + (num6 + 1) + " in container header for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read boolean pid #" + (num6 + 1) + " in container header for container " + containerID);
					}
					ushort num7 = reader.ReadUInt16();
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789409u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read boolPids[" + num6 + "] = " + num7));
					}
					array[num6] = containerInfo.PIDMask | num7;
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789410u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read boolPids[" + num6 + "] = " + array[num6]));
					}
				}
			}
		}
		int[] array2 = null;
		if ((num4 & 0x20000000) != 0)
		{
			if (reader.BaseStream.Position + 2 > num3)
			{
				throw new WinProjException(wpTraceContext, "Insufficient data to read number of fixed pids for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read number of fixed pids for container " + containerID);
			}
			ushort num8 = reader.ReadUInt16();
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789412u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read fixedPidsCount = " + num8));
			}
			if (0 >= num8)
			{
				throw new WinProjException(wpTraceContext, "non positive number of fixed pids " + num8 + " for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "non positive number of fixed pids " + num8 + " for container " + containerID);
			}
			if (num8 > 0)
			{
				array2 = new int[num8];
				for (ushort num9 = 0; num9 < num8; num9++)
				{
					if (reader.BaseStream.Position + 2 > num3)
					{
						throw new WinProjException(wpTraceContext, "Insufficient data to read fixed pid #" + (num9 + 1) + " in container header for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read fixed pid #" + (num9 + 1) + " in container header for container " + containerID);
					}
					ushort num10 = reader.ReadUInt16();
					array2[num9] = containerInfo.PIDMask | num10;
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789413u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read fixedPids[" + num9 + "] = " + array2[num9]));
					}
				}
			}
		}
		Dictionary<int, VarEnum> dictionary = new Dictionary<int, VarEnum>();
		if ((num4 & 0x200000) != 0)
		{
			if (reader.BaseStream.Position + 2 > num3)
			{
				throw new WinProjException(wpTraceContext, "Insufficient data to read number of pid var types for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read number of pid var types for container " + containerID);
			}
			ushort num11 = reader.ReadUInt16();
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789415u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read varTypePidsCount = " + num11));
			}
			if (0 >= num11)
			{
				throw new WinProjException(wpTraceContext, "non positive number of varTypePidsCount " + num11 + " for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "non positive number of varTypePidsCount " + num11 + " for container " + containerID);
			}
			if (num11 > 0)
			{
				bool flag = 0 != (num4 & 0x2000000);
				for (ushort num12 = 0; num12 < num11; num12++)
				{
					if (reader.BaseStream.Position + 2 > num3)
					{
						throw new WinProjException(wpTraceContext, "Insufficient data to read pid for var type #" + (num12 + 1) + " in container header for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read pid for var type #" + (num12 + 1) + " in container header for container " + containerID);
					}
					ushort num13 = reader.ReadUInt16();
					int num14 = containerInfo.PIDMask | num13;
					if (flag)
					{
						num14 = containerInfo.CustomPIDMask | num13;
						if (ContainerID.Project == containerID)
						{
							num14 = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(num14);
						}
					}
					if (wpTraceContext.ShouldTraceVerboseEx)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789416u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage("Read varTypePids[" + num12 + "] pid = " + num14));
					}
					if (reader.BaseStream.Position + 2 > num3)
					{
						throw new WinProjException(wpTraceContext, "Insufficient data to read var type #" + (num12 + 1) + " for pid " + num14.ToString("X") + " in container header for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient data to read var type #" + (num12 + 1) + " for pid " + num14.ToString("X") + " in container header for container " + containerID);
					}
					VarEnum varEnum = (VarEnum)reader.ReadInt16();
					if (wpTraceContext.ShouldTraceVerboseEx)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789417u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage("Read varTypePids[" + num12 + "] VarType = " + varEnum));
					}
					dictionary[num14] = varEnum;
				}
			}
		}
		Dictionary<int, Guid> dictionary2 = new Dictionary<int, Guid>(0);
		if ((num4 & 0x2000000) != 0)
		{
			if (reader.BaseStream.Position + 2 > num3)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789418u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage("Custom field data ontainer header has no custom field guid count"));
				throw new WinProjException(wpTraceContext, "Custom field data ontainer header has no custom field pid count for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Custom field data ontainer header has no custom field pid count for container " + containerID);
			}
			ushort num15 = reader.ReadUInt16();
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789419u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read cf pids guid map count = " + num15));
			}
			if (0 > num15)
			{
				throw new WinProjException(wpTraceContext, "negative number of cf pids guid map count " + num15 + " for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "negative number of cf pids guid map count " + num15 + " for container " + containerID);
			}
			if (0 < num15)
			{
				for (ushort num16 = 0; num16 < num15; num16++)
				{
					if (reader.BaseStream.Position + 2 > num3)
					{
						throw new WinProjException(wpTraceContext, "Custom field container header has no room for pid #" + (num16 + 1) + " in container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Custom field container header has no room for pid #" + (num16 + 1) + " in container " + containerID);
					}
					ushort num17 = reader.ReadUInt16();
					int num18 = containerInfo.CustomPIDMask | num17;
					if (ContainerID.Project == containerID)
					{
						num18 = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(num18);
					}
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789420u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read cf pid guid map pid[" + num16 + "] pid = " + num18));
					}
					if (reader.BaseStream.Position + WinProjConsts.SizeOfGuid > num3)
					{
						throw new WinProjException(wpTraceContext, "Custom field container header has no room for the guid for pid #" + (num16 + 1) + " for container " + containerID, PSErrorID.ActiveCacheInvalidDataFormat, "Custom field container header has no room for the guid for pid #" + (num16 + 1) + " for container " + containerID);
					}
					Guid guid = new Guid(reader.ReadBytes(WinProjConsts.SizeOfGuid));
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789421u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read cfGuidMap[" + num16 + "] Guid = " + guid));
					}
					dictionary2[num18] = guid;
				}
			}
		}
		int containerDataStartOffset = (int)reader.BaseStream.Position;
		return new P12ContainerHeader(wpTraceContext, containerInfo, num2, num, containerDataStartOffset, num3, num4, array, array2, dictionary, dictionary2);
	}

	internal void WriteTo(WinProjTraceContext wpTraceContext, BinaryWriter writer)
	{
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789422u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Writing container header for " + _containerInfo.ContainerID));
		}
		writer.Seek(0, SeekOrigin.End);
		_containerStartOffset = (int)writer.BaseStream.Position;
		writer.Write(_containerSize);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789423u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _containerSize = " + _containerSize));
		}
		writer.Write((ushort)_containerInfo.ContainerID);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789424u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _containerID = " + (ushort)_containerInfo.ContainerID));
		}
		writer.Write(_flags);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789425u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _flags = 0x" + _flags.ToString("X8")));
		}
		if (HasBoolPids)
		{
			if (_boolPids == null)
			{
				throw new ArgumentNullException("boolPids");
			}
			if (0 >= _boolPids.Length)
			{
				throw new ArgumentOutOfRangeException("boolPids");
			}
			writer.Write((ushort)_boolPids.Length);
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789426u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote BoolPidsCount = " + _boolPids.Length));
			}
			for (int i = 0; i < _boolPids.Length; i++)
			{
				writer.Write((ushort)(0xFFFF & _boolPids[i]));
				if (wpTraceContext.ShouldTraceVerbose)
				{
					wpTraceContext.Context.Error.SendTraceTag(959789427u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote boolPid = " + (ushort)(0xFFFF & _boolPids[i])));
				}
			}
		}
		if (HasFixedPids)
		{
			if (_fixedPids == null)
			{
				throw new ArgumentNullException("fixedPids");
			}
			if (0 >= _fixedPids.Length)
			{
				throw new ArgumentOutOfRangeException("fixedPids");
			}
			writer.Write((ushort)_fixedPids.Length);
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789428u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote FixedPidsCount = " + _fixedPids.Length));
			}
			if (0 < _fixedPids.Length)
			{
				for (int j = 0; j < _fixedPids.Length; j++)
				{
					writer.Write((ushort)(0xFFFF & _fixedPids[j]));
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789429u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _fixedPid = " + (ushort)(0xFFFF & _fixedPids[j])));
					}
				}
			}
		}
		if (HasPidVarTypes)
		{
			if (_pidVarTypes == null)
			{
				throw new ArgumentNullException("pidVarTypes");
			}
			if (0 >= _pidVarTypes.Count)
			{
				throw new ArgumentOutOfRangeException("pidVarTypes");
			}
			writer.Write((ushort)_pidVarTypes.Count);
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789430u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote PidVarTypes count = " + _pidVarTypes.Count));
			}
			if (0 < _pidVarTypes.Count)
			{
				foreach (KeyValuePair<int, VarEnum> pidVarType in _pidVarTypes)
				{
					writer.Write((ushort)(0xFFFF & pidVarType.Key));
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789431u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote pidVarTypes pid = " + (ushort)(0xFFFF & pidVarType.Key)));
					}
					writer.Write((short)pidVarType.Value);
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959789432u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote pidVarTypes VarType = " + (short)pidVarType.Value));
					}
				}
			}
		}
		if (!HasCustomData)
		{
			return;
		}
		if (_customFieldGuids == null)
		{
			throw new ArgumentNullException("_customFieldGuids");
		}
		if (0 > _customFieldGuids.Count)
		{
			throw new ArgumentOutOfRangeException("_customFieldGuids");
		}
		writer.Write((ushort)_customFieldGuids.Count);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959789433u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _customFieldGuids count = " + _customFieldGuids.Count));
		}
		if (0 >= _customFieldGuids.Count)
		{
			return;
		}
		foreach (KeyValuePair<int, Guid> customFieldGuid in _customFieldGuids)
		{
			writer.Write((ushort)(0xFFFF & customFieldGuid.Key));
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959789434u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _customFieldGuids pid = " + (ushort)(0xFFFF & customFieldGuid.Key)));
			}
			writer.Write(customFieldGuid.Value.ToByteArray());
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959799600u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote _customFieldGuids guid = " + customFieldGuid.Value));
			}
		}
	}

	internal void WriteContainerSize(WinProjTraceContext wpTraceContext, BinaryWriter writer)
	{
		writer.Seek(_containerStartOffset, SeekOrigin.Begin);
		int num = (int)(writer.BaseStream.Length - _containerStartOffset);
		writer.Write(num);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959799601u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Wrote containerSize = " + num));
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("P12ContainerHeader[cntr=");
		stringBuilder.Append(_containerInfo.ContainerID);
		stringBuilder.Append(",size=");
		stringBuilder.Append(_containerSize);
		stringBuilder.Append(",dataStartOffset=");
		stringBuilder.Append(_containerDataStartOffset);
		stringBuilder.Append(",flags=");
		stringBuilder.Append(_flags.ToString("X"));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	private void ApplyMask(bool val, uint mask)
	{
		_flags = WinProjUtility.ApplyMask(val, _flags, mask);
	}
}
