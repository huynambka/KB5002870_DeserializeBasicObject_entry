using System;
using System.Net;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class TraceEvent
{
	internal unsafe TraceEventNativeMethods.EVENT_RECORD* eventRecord;

	internal IntPtr userData;

	internal TraceEventID eventID;

	protected internal TraceEventOpcode opcode;

	protected internal string opcodeName;

	protected internal TraceEventTask task;

	protected internal string taskName;

	protected internal Guid taskGuid;

	protected internal Guid providerGuid;

	protected internal string providerName;

	protected internal string[] payloadNames;

	public unsafe int EventDataLength => eventRecord->UserDataLength;

	public unsafe int Version => eventRecord->EventHeader.Version;

	public unsafe int PointerSize
	{
		get
		{
			if ((eventRecord->EventHeader.Flags & 0x40) == 0)
			{
				return 4;
			}
			return 8;
		}
	}

	public unsafe Guid ActivityId => eventRecord->EventHeader.ActivityId;

	public unsafe long TimeStamp100ns => eventRecord->EventHeader.TimeStamp;

	public DateTime TimeStamp => DateTime.FromFileTime(TimeStamp100ns);

	protected IntPtr DataStart => userData;

	public abstract string[] PayloadNames { get; }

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

	protected int SkipAsciiString(int offset)
	{
		IntPtr dataStart = DataStart;
		while (TraceEventRawReaders.ReadByte(dataStart, offset) != 0)
		{
			offset++;
		}
		offset++;
		return offset;
	}

	protected int SkipUnicodeString(int offset)
	{
		IntPtr dataStart = DataStart;
		while (TraceEventRawReaders.ReadInt16(dataStart, offset) != 0)
		{
			offset += 2;
		}
		offset += 2;
		return offset;
	}

	protected int SkipSID(int offset)
	{
		IntPtr dataStart = DataStart;
		if (TraceEventRawReaders.ReadInt32(dataStart, offset) == 0)
		{
			return offset + 4;
		}
		int num = HostOffset(8, 2);
		int num2 = TraceEventRawReaders.ReadByte(dataStart, offset + (num + 1));
		return offset + num + 8 + 4 * num2;
	}

	protected int HostOffset(int offset, int numPointers)
	{
		return offset + (PointerSize - 4) * numPointers;
	}

	protected string GetAsciiStringAt(int offset)
	{
		if (offset >= EventDataLength)
		{
			throw new InvalidOperationException(SPResource.GetString("ReadPastTheEndOfEvent"));
		}
		return TraceEventRawReaders.ReadAsciiString(DataStart, offset);
	}

	protected string GetFixedUnicodeStringAt(int charCount, int offset)
	{
		StringBuilder stringBuilder = new StringBuilder();
		char c;
		for (int i = 0; i < charCount; stringBuilder.Append(c), i++)
		{
			c = (char)GetInt16At(offset + i * 2);
			switch (c)
			{
			default:
				if (char.IsWhiteSpace(c))
				{
					continue;
				}
				Console.WriteLine("Warning: Found unprintable chars in string truncating to " + stringBuilder.ToString());
				break;
			case ' ':
			case '!':
			case '"':
			case '#':
			case '$':
			case '%':
			case '&':
			case '\'':
			case '(':
			case ')':
			case '*':
			case '+':
			case ',':
			case '-':
			case '.':
			case '/':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '[':
			case '\\':
			case ']':
			case '^':
			case '_':
			case '`':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
			case '{':
			case '|':
			case '}':
			case '~':
				continue;
			case '\0':
				break;
			}
			break;
		}
		return stringBuilder.ToString();
	}

	protected IPAddress GetIPAddrV6At(int offset)
	{
		byte[] array = new byte[16];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TraceEventRawReaders.ReadByte(DataStart, offset + i);
		}
		return new IPAddress(array);
	}

	protected Guid GetGuidAt(int offset)
	{
		return new Guid(GetInt32At(offset), (short)GetInt16At(offset + 4), (short)GetInt16At(offset + 6), (byte)GetByteAt(offset + 8), (byte)GetByteAt(offset + 9), (byte)GetByteAt(offset + 10), (byte)GetByteAt(offset + 11), (byte)GetByteAt(offset + 12), (byte)GetByteAt(offset + 13), (byte)GetByteAt(offset + 14), (byte)GetByteAt(offset + 15));
	}

	protected internal string GetUnicodeStringAt(int offset)
	{
		if (offset >= EventDataLength)
		{
			throw new InvalidOperationException(SPResource.GetString("ReadPastTheEndOfEvent"));
		}
		return TraceEventRawReaders.ReadUnicodeString(DataStart, offset);
	}

	protected internal int GetByteAt(int offset)
	{
		return TraceEventRawReaders.ReadByte(DataStart, offset);
	}

	protected internal int GetInt16At(int offset)
	{
		return TraceEventRawReaders.ReadInt16(DataStart, offset);
	}

	protected internal int GetInt32At(int offset)
	{
		return TraceEventRawReaders.ReadInt32(DataStart, offset);
	}

	protected long GetInt64At(int offset)
	{
		return TraceEventRawReaders.ReadInt64(DataStart, offset);
	}

	protected long GetIntPtrAt(int offset)
	{
		if (PointerSize == 4)
		{
			return GetInt32At(offset);
		}
		return GetInt64At(offset);
	}

	protected Address GetHostPointer(int offset)
	{
		if (PointerSize == 4)
		{
			return (Address)(uint)GetInt32At(offset);
		}
		return (Address)GetInt64At(offset);
	}

	protected float GetSingleAt(int offset)
	{
		return TraceEventRawReaders.ReadSingle(DataStart, offset);
	}

	protected double GetDoubleAt(int offset)
	{
		return TraceEventRawReaders.ReadDouble(DataStart, offset);
	}

	public abstract void Dispatch();

	public abstract object PayloadValue(int index);
}
