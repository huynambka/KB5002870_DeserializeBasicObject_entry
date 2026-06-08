using System;
using System.Net;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019B8 RID: 6584
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class TraceEvent
	{
		// Token: 0x17005257 RID: 21079
		// (get) Token: 0x06010991 RID: 67985 RVA: 0x0065E974 File Offset: 0x0065CB74
		public unsafe int EventDataLength
		{
			get
			{
				return (int)this.eventRecord->UserDataLength;
			}
		}

		// Token: 0x17005258 RID: 21080
		// (get) Token: 0x06010992 RID: 67986 RVA: 0x0065E981 File Offset: 0x0065CB81
		public unsafe int Version
		{
			get
			{
				return (int)this.eventRecord->EventHeader.Version;
			}
		}

		// Token: 0x17005259 RID: 21081
		// (get) Token: 0x06010993 RID: 67987 RVA: 0x0065E993 File Offset: 0x0065CB93
		public unsafe int PointerSize
		{
			get
			{
				if ((this.eventRecord->EventHeader.Flags & 64) == 0)
				{
					return 4;
				}
				return 8;
			}
		}

		// Token: 0x1700525A RID: 21082
		// (get) Token: 0x06010994 RID: 67988 RVA: 0x0065E9AD File Offset: 0x0065CBAD
		public unsafe Guid ActivityId
		{
			get
			{
				return this.eventRecord->EventHeader.ActivityId;
			}
		}

		// Token: 0x1700525B RID: 21083
		// (get) Token: 0x06010995 RID: 67989 RVA: 0x0065E9BF File Offset: 0x0065CBBF
		public unsafe long TimeStamp100ns
		{
			get
			{
				return this.eventRecord->EventHeader.TimeStamp;
			}
		}

		// Token: 0x1700525C RID: 21084
		// (get) Token: 0x06010996 RID: 67990 RVA: 0x0065E9D1 File Offset: 0x0065CBD1
		public DateTime TimeStamp
		{
			get
			{
				return DateTime.FromFileTime(this.TimeStamp100ns);
			}
		}

		// Token: 0x1700525D RID: 21085
		// (get) Token: 0x06010997 RID: 67991 RVA: 0x0065E9DE File Offset: 0x0065CBDE
		protected IntPtr DataStart
		{
			get
			{
				return this.userData;
			}
		}

		// Token: 0x06010998 RID: 67992 RVA: 0x0065E9E8 File Offset: 0x0065CBE8
		protected TraceEvent(int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
		{
			this.eventID = (TraceEventID)eventID;
			this.task = (TraceEventTask)task;
			this.taskName = taskName;
			this.taskGuid = taskGuid;
			this.opcode = (TraceEventOpcode)opcode;
			this.opcodeName = opcodeName;
			this.providerGuid = providerGuid;
			this.providerName = providerName;
		}

		// Token: 0x06010999 RID: 67993 RVA: 0x0065EA3C File Offset: 0x0065CC3C
		protected int SkipAsciiString(int offset)
		{
			IntPtr dataStart = this.DataStart;
			while (TraceEventRawReaders.ReadByte(dataStart, offset) != 0)
			{
				offset++;
			}
			offset++;
			return offset;
		}

		// Token: 0x0601099A RID: 67994 RVA: 0x0065EA68 File Offset: 0x0065CC68
		protected int SkipUnicodeString(int offset)
		{
			IntPtr dataStart = this.DataStart;
			while (TraceEventRawReaders.ReadInt16(dataStart, offset) != 0)
			{
				offset += 2;
			}
			offset += 2;
			return offset;
		}

		// Token: 0x0601099B RID: 67995 RVA: 0x0065EA94 File Offset: 0x0065CC94
		protected int SkipSID(int offset)
		{
			IntPtr dataStart = this.DataStart;
			if (TraceEventRawReaders.ReadInt32(dataStart, offset) == 0)
			{
				return offset + 4;
			}
			int num = this.HostOffset(8, 2);
			int num2 = (int)TraceEventRawReaders.ReadByte(dataStart, offset + (num + 1));
			return offset + num + 8 + 4 * num2;
		}

		// Token: 0x0601099C RID: 67996 RVA: 0x0065EAD5 File Offset: 0x0065CCD5
		protected int HostOffset(int offset, int numPointers)
		{
			return offset + (this.PointerSize - 4) * numPointers;
		}

		// Token: 0x0601099D RID: 67997 RVA: 0x0065EAE3 File Offset: 0x0065CCE3
		protected string GetAsciiStringAt(int offset)
		{
			if (offset >= this.EventDataLength)
			{
				throw new InvalidOperationException(SPResource.GetString("ReadPastTheEndOfEvent", new object[0]));
			}
			return TraceEventRawReaders.ReadAsciiString(this.DataStart, offset);
		}

		// Token: 0x0601099E RID: 67998 RVA: 0x0065EB10 File Offset: 0x0065CD10
		protected string GetFixedUnicodeStringAt(int charCount, int offset)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < charCount; i++)
			{
				char c = (char)this.GetInt16At(offset + i * 2);
				if (c == '\0')
				{
					break;
				}
				if ((c < ' ' || c > '~') && !char.IsWhiteSpace(c))
				{
					Console.WriteLine("Warning: Found unprintable chars in string truncating to " + stringBuilder.ToString());
					break;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601099F RID: 67999 RVA: 0x0065EB78 File Offset: 0x0065CD78
		protected IPAddress GetIPAddrV6At(int offset)
		{
			byte[] array = new byte[16];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = TraceEventRawReaders.ReadByte(this.DataStart, offset + i);
			}
			return new IPAddress(array);
		}

		// Token: 0x060109A0 RID: 68000 RVA: 0x0065EBB4 File Offset: 0x0065CDB4
		protected Guid GetGuidAt(int offset)
		{
			return new Guid(this.GetInt32At(offset), (short)this.GetInt16At(offset + 4), (short)this.GetInt16At(offset + 6), (byte)this.GetByteAt(offset + 8), (byte)this.GetByteAt(offset + 9), (byte)this.GetByteAt(offset + 10), (byte)this.GetByteAt(offset + 11), (byte)this.GetByteAt(offset + 12), (byte)this.GetByteAt(offset + 13), (byte)this.GetByteAt(offset + 14), (byte)this.GetByteAt(offset + 15));
		}

		// Token: 0x060109A1 RID: 68001 RVA: 0x0065EC38 File Offset: 0x0065CE38
		protected internal string GetUnicodeStringAt(int offset)
		{
			if (offset >= this.EventDataLength)
			{
				throw new InvalidOperationException(SPResource.GetString("ReadPastTheEndOfEvent", new object[0]));
			}
			return TraceEventRawReaders.ReadUnicodeString(this.DataStart, offset);
		}

		// Token: 0x060109A2 RID: 68002 RVA: 0x0065EC65 File Offset: 0x0065CE65
		protected internal int GetByteAt(int offset)
		{
			return (int)TraceEventRawReaders.ReadByte(this.DataStart, offset);
		}

		// Token: 0x060109A3 RID: 68003 RVA: 0x0065EC73 File Offset: 0x0065CE73
		protected internal int GetInt16At(int offset)
		{
			return (int)TraceEventRawReaders.ReadInt16(this.DataStart, offset);
		}

		// Token: 0x060109A4 RID: 68004 RVA: 0x0065EC81 File Offset: 0x0065CE81
		protected internal int GetInt32At(int offset)
		{
			return TraceEventRawReaders.ReadInt32(this.DataStart, offset);
		}

		// Token: 0x060109A5 RID: 68005 RVA: 0x0065EC8F File Offset: 0x0065CE8F
		protected long GetInt64At(int offset)
		{
			return TraceEventRawReaders.ReadInt64(this.DataStart, offset);
		}

		// Token: 0x060109A6 RID: 68006 RVA: 0x0065EC9D File Offset: 0x0065CE9D
		protected long GetIntPtrAt(int offset)
		{
			if (this.PointerSize == 4)
			{
				return (long)this.GetInt32At(offset);
			}
			return this.GetInt64At(offset);
		}

		// Token: 0x060109A7 RID: 68007 RVA: 0x0065ECB8 File Offset: 0x0065CEB8
		protected Address GetHostPointer(int offset)
		{
			if (this.PointerSize == 4)
			{
				return (Address)this.GetInt32At(offset);
			}
			return (Address)this.GetInt64At(offset);
		}

		// Token: 0x060109A8 RID: 68008 RVA: 0x0065ECD3 File Offset: 0x0065CED3
		protected float GetSingleAt(int offset)
		{
			return TraceEventRawReaders.ReadSingle(this.DataStart, offset);
		}

		// Token: 0x060109A9 RID: 68009 RVA: 0x0065ECE1 File Offset: 0x0065CEE1
		protected double GetDoubleAt(int offset)
		{
			return TraceEventRawReaders.ReadDouble(this.DataStart, offset);
		}

		// Token: 0x060109AA RID: 68010
		public abstract void Dispatch();

		// Token: 0x1700525E RID: 21086
		// (get) Token: 0x060109AB RID: 68011
		public abstract string[] PayloadNames { get; }

		// Token: 0x060109AC RID: 68012
		public abstract object PayloadValue(int index);

		// Token: 0x0400AA2C RID: 43564
		internal unsafe TraceEventNativeMethods.EVENT_RECORD* eventRecord;

		// Token: 0x0400AA2D RID: 43565
		internal IntPtr userData;

		// Token: 0x0400AA2E RID: 43566
		internal TraceEventID eventID;

		// Token: 0x0400AA2F RID: 43567
		protected internal TraceEventOpcode opcode;

		// Token: 0x0400AA30 RID: 43568
		protected internal string opcodeName;

		// Token: 0x0400AA31 RID: 43569
		protected internal TraceEventTask task;

		// Token: 0x0400AA32 RID: 43570
		protected internal string taskName;

		// Token: 0x0400AA33 RID: 43571
		protected internal Guid taskGuid;

		// Token: 0x0400AA34 RID: 43572
		protected internal Guid providerGuid;

		// Token: 0x0400AA35 RID: 43573
		protected internal string providerName;

		// Token: 0x0400AA36 RID: 43574
		protected internal string[] payloadNames;
	}
}
