using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class P12StreamHeader
{
	internal const int ExpectedSize = 10;

	internal const uint ShouldOverwriteProjectMask = 1u;

	internal const uint IsExternallyEditedProjectMask = 2u;

	private WinProjTraceContext _wpTraceContext;

	private short _version;

	private int _crc;

	private uint _flags;

	internal short Version => _version;

	internal int CRC => _crc;

	internal uint Flags => _flags;

	internal bool ShouldOverwriteProject
	{
		get
		{
			return 0 != (1 & _flags);
		}
		set
		{
			ApplyMask(value, 1u);
		}
	}

	internal bool IsExternallyEditedProject
	{
		get
		{
			return 0 != (2 & _flags);
		}
		set
		{
			ApplyMask(value, 2u);
		}
	}

	internal P12StreamHeader(WinProjTraceContext wpTraceContext, short version, int crc, uint flags)
	{
		_wpTraceContext = wpTraceContext;
		_version = version;
		_crc = crc;
		_flags = flags;
	}

	internal void WriteTo(BinaryWriter writer)
	{
		writer.Write(_version);
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800697u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage("Wrote stream version = " + _version));
		}
		writer.Write(_crc);
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800698u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage("Wrote CRC = " + _crc));
		}
		writer.Write(_flags);
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800880u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage("Wrote flags = 0x" + _flags.ToString("X8")));
		}
	}

	internal static P12StreamHeader ReadFrom(WinProjTraceContext wpTraceContext, MemoryStream stream, BinaryReader reader)
	{
		if (stream.Length < 10)
		{
			throw new WinProjException(wpTraceContext, "Data stream size " + stream.Length + " is less than the minimum stream header size", PSErrorID.ActiveCacheInvalidDataFormat, "Data stream size " + stream.Length + " is less than the minimum stream header size");
		}
		short num = reader.ReadInt16();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800881u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read Stream version = " + num));
		}
		if (!WinProjUtility.IsSupportedDataFormatVersion(wpTraceContext.Context, num))
		{
			wpTraceContext.Error.AddGeneralErrorTag(959800882u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, num);
			throw new WinProjException(wpTraceContext, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, num);
		}
		int num2 = reader.ReadInt32();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800883u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read Stream CRC = " + num2));
		}
		uint flags = reader.ReadUInt32();
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800884u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Read Stream flags = 0x" + flags.ToString("X8")));
		}
		return new P12StreamHeader(wpTraceContext, num, num2, flags);
	}

	private void ApplyMask(bool val, uint mask)
	{
		_flags = WinProjUtility.ApplyMask(val, _flags, mask);
	}
}
