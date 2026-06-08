using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class ChangeLog : ArrayList, ISerializable, ICloneable
{
	private const byte currentVersion = 12;

	private const uint s_wtype_null = 0u;

	private static readonly int headerSize = 17 + Marshal.SizeOf(typeof(Guid));

	private static readonly int sizeOfGuid = ByteArray.SizeOfGuid;

	private int entityID;

	private int flags;

	private Guid guid;

	private Guid[] delegationID;

	public int Flags
	{
		get
		{
			return flags;
		}
		set
		{
			flags = value;
		}
	}

	public Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public int EntityID
	{
		get
		{
			return entityID;
		}
		set
		{
			entityID = value;
		}
	}

	public new Change this[int i]
	{
		get
		{
			return (Change)base[i];
		}
		set
		{
			base[i] = value;
		}
	}

	public Guid[] DelegationID
	{
		get
		{
			return (Guid[])((delegationID == null) ? null : delegationID.Clone());
		}
		set
		{
			delegationID = (Guid[])value.Clone();
		}
	}

	public ChangeLog()
		: base(0)
	{
	}

	public ChangeLog(int entityID, Guid guid)
		: base(0)
	{
		this.guid = guid;
		this.entityID = entityID;
	}

	public ChangeLog(int capacity, int entityID, Guid guid)
		: base(capacity)
	{
		this.guid = guid;
		this.entityID = entityID;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public new ChangeLog Clone()
	{
		ChangeLog changeLog = new ChangeLog(entityID, guid);
		changeLog.flags = flags;
		if (delegationID != null && 0 < delegationID.Length)
		{
			changeLog.delegationID = new Guid[delegationID.Length];
			for (int i = 0; i < delegationID.Length; i++)
			{
				ref Guid reference = ref changeLog.delegationID[i];
				reference = delegationID[i];
			}
		}
		for (int j = 0; j < Count; j++)
		{
			changeLog.Add(this[j]);
		}
		return changeLog;
	}

	public override int Add(object value)
	{
		if (value is Change)
		{
			return base.Add(value);
		}
		throw new ArgumentException("Value must be of type Change.", "value");
	}

	public int Add(uint pid, object value)
	{
		return Add(pid, value, null);
	}

	public int Add(uint pid, object value, object previousValue)
	{
		return base.Add(new Change(pid, value, previousValue));
	}

	public void Add(ChangeLog changes)
	{
		if (changes != null)
		{
			for (int i = 0; i < changes.Count; i++)
			{
				base.Add(changes[i]);
			}
		}
	}

	public void Add(uint pid, DateTime start, DateTime end, object value)
	{
		base.Add(new Change(pid, new PeriodData(start, end, value), null));
	}

	protected ChangeLog(SerializationInfo info, StreamingContext context)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		int @int = info.GetInt32("count");
		ByteArray val = new ByteArray((byte[])info.GetValue("bytes", typeof(Array)));
		int num = 0;
		byte byteFromOffset = val.GetByteFromOffset(num);
		num++;
		if (byteFromOffset != 12)
		{
			throw new NotSupportedException("Change log is corrupt or has the wrong version.");
		}
		entityID = (int)val.GetUInt32FromOffset(num);
		num += 4;
		guid = val.GetGuidFromOffset(num);
		num += sizeOfGuid;
		@int = (int)val.GetUInt32FromOffset(num);
		num += 4;
		int uInt32FromOffset = (int)val.GetUInt32FromOffset(num);
		num += 4;
		flags = (int)val.GetUInt32FromOffset(num);
		num += 4;
		ULS.ShipAssertTag(926316342u, ULSCat.msoulscat_PS_ProjectOperations, num == headerSize);
		Capacity = @int;
		ULS.ShipAssertTag(926316343u, ULSCat.msoulscat_PS_ProjectOperations, @int >= 0);
		FromBytesCore(val, num, uInt32FromOffset, @int);
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		ByteArray val = ToBytes();
		info.AddValue("count", val.Data.Length);
		info.AddValue("bytes", val.Data, typeof(Array));
	}

	public static ChangeLog FromBytes(ByteArray bytes)
	{
		try
		{
			if (bytes == null || bytes.Data == null)
			{
				return null;
			}
			int num = 0;
			byte byteFromOffset = bytes.GetByteFromOffset(num);
			num++;
			if (byteFromOffset != 12)
			{
				throw new NotSupportedException("Change log is corrupt or has the wrong version: " + byteFromOffset + ", expected: " + (byte)12);
			}
			int uInt32FromOffset = (int)bytes.GetUInt32FromOffset(num);
			num += 4;
			Guid guidFromOffset = bytes.GetGuidFromOffset(num);
			num += sizeOfGuid;
			int uInt32FromOffset2 = (int)bytes.GetUInt32FromOffset(num);
			num += 4;
			int uInt32FromOffset3 = (int)bytes.GetUInt32FromOffset(num);
			num += 4;
			int uInt32FromOffset4 = (int)bytes.GetUInt32FromOffset(num);
			num += 4;
			ULS.ShipAssertTag(926316344u, ULSCat.msoulscat_PS_ProjectOperations, num == headerSize);
			ULS.ShipAssertTag(926316345u, ULSCat.msoulscat_PS_ProjectOperations, uInt32FromOffset2 >= 0);
			ChangeLog changeLog = new ChangeLog(uInt32FromOffset2, uInt32FromOffset, guidFromOffset);
			changeLog.flags = uInt32FromOffset4;
			changeLog.FromBytesCore(bytes, num, uInt32FromOffset3, uInt32FromOffset2);
			return changeLog;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946105904u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			ULSEvent.eventULS6657.Send(ex.GetStringForULS());
			throw;
		}
	}

	private void FromBytesCore(ByteArray bytes, int offset, int delegationCount, int count)
	{
		if (!Validate(bytes, offset, delegationCount, count))
		{
			throw new InvalidOperationException("Validation failed while deserializing the ChangeLog");
		}
		if (delegationCount > 0)
		{
			delegationID = new Guid[delegationCount];
			for (uint num = 0u; num < delegationCount; num++)
			{
				ref Guid reference = ref delegationID[num];
				reference = bytes.GetGuidFromOffset(offset);
				offset += sizeOfGuid;
			}
		}
		else
		{
			delegationID = null;
		}
		for (uint num2 = 0u; num2 < count; num2++)
		{
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			uint uInt32FromOffset2 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			object value = GetValue(bytes, uInt32FromOffset2, allowComplex: true, ref offset);
			uInt32FromOffset2 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			object value2 = GetValue(bytes, uInt32FromOffset2, allowComplex: true, ref offset);
			Add(uInt32FromOffset, value, value2);
		}
	}

	protected bool Validate(ByteArray bytes, int offset, int delegationCount, int count)
	{
		ULS.SendTraceTag(4518860u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.VerboseEx, "Validating Changelog. [ByteArraySize={0}][Offset={1}][DelegationCount={2}][Count={3}]", bytes.Data.Length, offset, delegationCount, count);
		int num = bytes.Data.Length - offset;
		num -= delegationCount * sizeOfGuid;
		if (num < 0)
		{
			ULS.SendTraceTag(4518861u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Validation failed while deserializing a ChangeLog. The delegationCount specified was higher than the available bytes. [DelegationCount={0}][ByteArraySize={1}][Offset={2}]", delegationCount, bytes.Data.Length, offset);
			return false;
		}
		int num2 = 4;
		int num3 = 4;
		int num4 = 0;
		int num5 = 4;
		int num6 = 0;
		int num7 = num2 + num3 + num4 + num5 + num6;
		int num8 = num / num7;
		if (count > num8)
		{
			ULS.SendTraceTag(4518862u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Validation failed while deserializing a ChangeLog. The PID count specified was higher than the max bounds for PIDs for this byte array. [TotalLengthInBytes={0}][Count={1}]", num, count);
			return false;
		}
		ULS.SendTraceTag(4518863u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.VerboseEx, "Validation for ChangeLog succeeded. [ByteArraySize={0}][Offset={1}][DelegationCount={2}][Count={3}]", bytes.Data.Length, offset, delegationCount, count);
		return true;
	}

	public ByteArray ToBytes()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		int num = CountBytes();
		ByteArray val = new ByteArray(num);
		FillBytes(val, num);
		return val;
	}

	private int CountBytes()
	{
		int num = headerSize;
		if (delegationID != null)
		{
			num += delegationID.Length * sizeOfGuid;
		}
		for (int i = 0; i < Count; i++)
		{
			Change change = this[i];
			num += 4;
			num += 4;
			num += CountBytes(change.Value, allowComplex: true);
			num += 4;
			num += CountBytes(change.PreviousValue, allowComplex: true);
		}
		ULS.ShipAssertTag(926316385u, ULSCat.msoulscat_PS_ProjectOperations, num > 0);
		return num;
	}

	private static int CountBytes(object value, bool allowComplex)
	{
		int num = 0;
		if (value == null)
		{
			num += 4;
		}
		else
		{
			Type type = value.GetType();
			if (type == typeof(RelTime) || type == typeof(int) || type == typeof(DateTime))
			{
				num += 4;
			}
			else if (type == typeof(bool))
			{
				num++;
			}
			else if (type == typeof(double))
			{
				num += 8;
			}
			else if (type == typeof(decimal))
			{
				num += 16;
			}
			else if (type == typeof(string))
			{
				string text = (string)value;
				num += ByteArray.SetUnicodeStringWithLengthFromOffset((ByteArray)null, -1, text);
			}
			else if (type == typeof(Guid))
			{
				num += sizeOfGuid;
			}
			else if (type == typeof(LookupTableValueData))
			{
				ULS.ShipAssertTag(930112108u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
				num += sizeOfGuid + 4 + CountBytes(((LookupTableValueData)value).LTValue, allowComplex: false);
			}
			else if (type == typeof(List<LookupTableValueData>))
			{
				ULS.ShipAssertTag(930112109u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
				num += 4;
				if (value is List<LookupTableValueData> list && 0 < list.Count)
				{
					for (int i = 0; i < list.Count; i++)
					{
						num += CountBytes(list[i], allowComplex: true);
					}
				}
			}
			else if (type == typeof(CustomFieldChangeData))
			{
				ULS.ShipAssertTag(926316386u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
				CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)value;
				num += sizeOfGuid + 4 + 4 + CountBytes(customFieldChangeData.CFName, allowComplex: false) + CountBytes(customFieldChangeData.Value, allowComplex: true);
			}
			else if (type == typeof(PeriodData))
			{
				ULS.ShipAssertTag(926316387u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
				num += 12 + CountBytes(((PeriodData)value).Value, allowComplex: false);
			}
			else
			{
				num = 0;
				ULS.ShipAssertTag(926316389u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unrecognized change value type.");
			}
		}
		return num;
	}

	private void FillBytes(ByteArray bytes, int byteCount)
	{
		int num = 0;
		bytes.SetByteFromOffset(num, (byte)12);
		num++;
		bytes.SetUInt32FromOffset(num, (uint)entityID);
		num += 4;
		bytes.SetGuidFromOffset(num, guid);
		num += sizeOfGuid;
		bytes.SetUInt32FromOffset(num, (uint)Count);
		num += 4;
		bytes.SetUInt32FromOffset(num, (delegationID != null) ? ((uint)delegationID.Length) : 0u);
		num += 4;
		bytes.SetUInt32FromOffset(num, (uint)Flags);
		num += 4;
		ULS.ShipAssertTag(926316390u, ULSCat.msoulscat_PS_ProjectOperations, num == headerSize);
		if (delegationID != null)
		{
			for (int i = 0; i < delegationID.Length; i++)
			{
				bytes.SetGuidFromOffset(num, delegationID[i]);
				num += sizeOfGuid;
			}
		}
		for (int j = 0; j < Count; j++)
		{
			Change change = this[j];
			bytes.SetUInt32FromOffset(num, change.Pid);
			num += 4;
			if (change.Pid == uint.MaxValue)
			{
				ULS.ShipAssertTag(930112110u, ULSCat.msoulscat_PS_ProjectOperations, change.Value is CustomFieldChangeData, "CustomFieldChangeData expected.");
			}
			bytes.SetUInt32FromOffset(num, GetChangeType(change.Value));
			num += 4;
			FillBytes(bytes, change.Value, allowComplex: true, ref num);
			bytes.SetUInt32FromOffset(num, GetChangeType(change.PreviousValue));
			num += 4;
			FillBytes(bytes, change.PreviousValue, allowComplex: true, ref num);
		}
		ULS.ShipAssertTag(926316392u, ULSCat.msoulscat_PS_ProjectOperations, num == byteCount, "Expected " + byteCount.ToString(CultureInfo.InvariantCulture) + " bytes, wrote " + num.ToString(CultureInfo.InvariantCulture));
	}

	private void FillBytes(ByteArray bytes, object value, bool allowComplex, ref int offset)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			bytes.SetUInt32FromOffset(offset, 0u);
			offset += 4;
			return;
		}
		Type type = value.GetType();
		if (type == typeof(RelTime))
		{
			bytes.SetUInt32FromOffset(offset, (uint)((RelTime)value).Units);
			offset += 4;
		}
		else if (type == typeof(string))
		{
			string text = (string)value;
			offset += bytes.SetUnicodeStringWithLengthFromOffset(offset, text);
		}
		else if (type == typeof(int))
		{
			bytes.SetUInt32FromOffset(offset, (uint)(int)value);
			offset += 4;
		}
		else if (type == typeof(DateTime))
		{
			uint num = GeneralConvert.WinProjDateFromDateTime((DateTime)value);
			bytes.SetUInt32FromOffset(offset, num);
			offset += 4;
		}
		else if (type == typeof(bool))
		{
			bytes.SetByteFromOffset(offset, Convert.ToByte(value, CultureInfo.InvariantCulture));
			offset++;
		}
		else if (type == typeof(double))
		{
			bytes.SetDoubleFromOffset(offset, (double)value);
			offset += 8;
		}
		else if (type == typeof(decimal))
		{
			bytes.SetDecimalFromOffset(offset, (decimal)value);
			offset += 16;
		}
		else if (type == typeof(Guid))
		{
			bytes.SetGuidFromOffset(offset, (Guid)value);
			offset += sizeOfGuid;
		}
		else if (type == typeof(LookupTableValueData))
		{
			ULS.ShipAssertTag(930112111u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
			LookupTableValueData lookupTableValueData = (LookupTableValueData)value;
			bytes.SetGuidFromOffset(offset, lookupTableValueData.LTGuid);
			offset += sizeOfGuid;
			bytes.SetUInt32FromOffset(offset, GetChangeType(lookupTableValueData.LTValue));
			offset += 4;
			FillBytes(bytes, lookupTableValueData.LTValue, allowComplex: false, ref offset);
		}
		else if (type == typeof(List<LookupTableValueData>))
		{
			ULS.ShipAssertTag(930112112u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
			List<LookupTableValueData> list = (List<LookupTableValueData>)value;
			int num2 = list?.Count ?? 0;
			bytes.SetUInt32FromOffset(offset, (uint)num2);
			offset += 4;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					FillBytes(bytes, list[i], allowComplex: true, ref offset);
				}
			}
		}
		else if (type == typeof(CustomFieldChangeData))
		{
			ULS.ShipAssertTag(926316393u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
			CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)value;
			bytes.SetGuidFromOffset(offset, customFieldChangeData.Pid);
			offset += sizeOfGuid;
			bytes.SetUInt32FromOffset(offset, GetChangeType(customFieldChangeData.Value));
			offset += 4;
			bytes.SetUInt32FromOffset(offset, (uint)customFieldChangeData.CFType);
			offset += 4;
			FillBytes(bytes, customFieldChangeData.CFName, allowComplex: false, ref offset);
			FillBytes(bytes, customFieldChangeData.Value, allowComplex: true, ref offset);
		}
		else if (type == typeof(PeriodData))
		{
			ULS.ShipAssertTag(926316394u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex);
			PeriodData periodData = (PeriodData)value;
			uint num3 = GeneralConvert.WinProjDateFromDateTime(periodData.Start);
			bytes.SetUInt32FromOffset(offset, num3);
			offset += 4;
			uint num4 = GeneralConvert.WinProjDateFromDateTime(periodData.End);
			bytes.SetUInt32FromOffset(offset, num4);
			offset += 4;
			uint changeType = GetChangeType(periodData.Value);
			bytes.SetUInt32FromOffset(offset, changeType);
			offset += 4;
			FillBytes(bytes, periodData.Value, allowComplex: false, ref offset);
		}
	}

	private static uint GetChangeType(object value)
	{
		uint result = 9u;
		if (value == null)
		{
			result = 0u;
		}
		else
		{
			Type type = value.GetType();
			if (type == typeof(RelTime) || type == typeof(int))
			{
				result = 3u;
			}
			else if (type == typeof(DateTime))
			{
				result = 6u;
			}
			else if (type == typeof(bool))
			{
				result = 4u;
			}
			else if (type == typeof(double))
			{
				result = 11u;
			}
			else if (type == typeof(decimal))
			{
				result = 17u;
			}
			else if (type == typeof(string))
			{
				result = 8u;
			}
			else if (type == typeof(Guid))
			{
				result = 5u;
			}
			else if (type == typeof(LookupTableValueData))
			{
				result = 14u;
			}
			else if (type == typeof(List<LookupTableValueData>))
			{
				result = 16u;
			}
			else if (type == typeof(CustomFieldChangeData))
			{
				result = 15u;
			}
			else if (type == typeof(PeriodData))
			{
				result = 12u;
			}
			else
			{
				ULS.ShipAssertTag(926316396u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unrecognized changed type.");
			}
		}
		return result;
	}

	private static object GetValue(ByteArray bytes, uint type, bool allowComplex, ref int offset)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		switch (type)
		{
		case 0u:
		{
			uint uInt32FromOffset8 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			ULS.ShipAssertTag(926316397u, ULSCat.msoulscat_PS_ProjectOperations, uInt32FromOffset8 == 0, "Value for null field must be zero.");
			break;
		}
		case 8u:
		{
			int num = 0;
			bool flag = false;
			string unicodeStringWithLengthFromOffset = bytes.GetUnicodeStringWithLengthFromOffset(offset, ref num, ref flag);
			offset += num;
			result = unicodeStringWithLengthFromOffset;
			break;
		}
		case 3u:
		{
			uint uInt32FromOffset10 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			result = (object)new RelTime((int)uInt32FromOffset10);
			break;
		}
		case 6u:
		{
			uint uInt32FromOffset9 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			result = GeneralConvert.DateTimeFromWinProjDate(uInt32FromOffset9);
			break;
		}
		case 4u:
			result = Convert.ToBoolean(bytes.GetByteFromOffset(offset));
			offset++;
			break;
		case 1u:
		case 2u:
		case 11u:
			result = bytes.GetDoubleFromOffset(offset);
			offset += 8;
			break;
		case 17u:
			result = bytes.GetDecimalFromOffset(offset);
			offset += 16;
			break;
		case 5u:
			result = bytes.GetGuidFromOffset(offset);
			offset += sizeOfGuid;
			break;
		case 16u:
		{
			ULS.ShipAssertTag(930112113u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex, "Read custom field data when we weren't supposed to.");
			int uInt32FromOffset7 = (int)bytes.GetUInt32FromOffset(offset);
			offset += 4;
			List<LookupTableValueData> list = new List<LookupTableValueData>(uInt32FromOffset7);
			for (int i = 0; i < uInt32FromOffset7; i++)
			{
				list.Add((LookupTableValueData)GetValue(bytes, 14u, allowComplex: true, ref offset));
			}
			result = list;
			break;
		}
		case 14u:
		{
			ULS.ShipAssertTag(930112114u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex, "Read custom field data when we weren't supposed to.");
			Guid guidFromOffset2 = bytes.GetGuidFromOffset(offset);
			offset += sizeOfGuid;
			uint uInt32FromOffset6 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			object value3 = GetValue(bytes, uInt32FromOffset6, allowComplex: false, ref offset);
			result = new LookupTableValueData(guidFromOffset2, value3);
			break;
		}
		case 15u:
		{
			ULS.ShipAssertTag(926316398u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex, "Read custom field data when we weren't supposed to.");
			Guid guidFromOffset = bytes.GetGuidFromOffset(offset);
			offset += sizeOfGuid;
			uint uInt32FromOffset4 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			uint uInt32FromOffset5 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			string cfName = (string)GetValue(bytes, 8u, allowComplex: false, ref offset);
			object value2 = GetValue(bytes, uInt32FromOffset4, allowComplex: true, ref offset);
			result = new CustomFieldChangeData(guidFromOffset, value2, cfName, (CustomField.LocalType)uInt32FromOffset5);
			break;
		}
		case 12u:
		{
			ULS.ShipAssertTag(926316399u, ULSCat.msoulscat_PS_ProjectOperations, allowComplex, "Read period data when we weren't supposed to.");
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			uint uInt32FromOffset2 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			uint uInt32FromOffset3 = bytes.GetUInt32FromOffset(offset);
			offset += 4;
			object value = GetValue(bytes, uInt32FromOffset3, allowComplex: false, ref offset);
			result = new PeriodData(GeneralConvert.DateTimeFromWinProjDate(uInt32FromOffset), GeneralConvert.DateTimeFromWinProjDate(uInt32FromOffset2), value);
			break;
		}
		default:
			ULS.ShipAssertTag(926316401u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unrecognized change value type.");
			break;
		}
		return result;
	}

	private bool SameSequence(int dupSize)
	{
		if (2 * dupSize > Count)
		{
			return false;
		}
		for (int num = dupSize - 1; num >= 0; num--)
		{
			if (!this[num].Equals(this[dupSize + num]))
			{
				return false;
			}
		}
		return true;
	}

	internal ChangeLog Simplify()
	{
		bool flag = true;
		int num = Count;
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		while (flag)
		{
			flag = false;
			for (int num2 = num / 2; num2 > 0; num2--)
			{
				if (SameSequence(num2))
				{
					flag = true;
					list.Add(new KeyValuePair<int, int>(2 * num2, num - 2 * num2));
					num = num2;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new KeyValuePair<int, int>(0, num));
			}
		}
		ChangeLog changeLog = new ChangeLog(EntityID, Guid);
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			for (int i = 0; i < list[num3].Value; i++)
			{
				changeLog.Add(this[list[num3].Key + i]);
			}
		}
		return changeLog;
	}

	public override string ToString()
	{
		return "Count =  " + base.Count.ToString(CultureInfo.InvariantCulture);
	}
}
