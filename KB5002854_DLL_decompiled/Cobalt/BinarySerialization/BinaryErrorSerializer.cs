using System;
using System.Globalization;
using System.IO;
using Cobalt.Base;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

namespace Cobalt.BinarySerialization;

public static class BinaryErrorSerializer
{
	public const uint StreamObjectType = 77u;

	private static readonly ArrayGuid GuidUnknownErrorType = new ArrayGuid(new Guid("{ 0xa5fda7ab, 0xcaac, 0x48fb, { 0xa6, 0xa1, 0xce, 0xb7, 0xe, 0xda, 0xdb, 0xcc } }"));

	private static readonly ArrayGuid GuidCellErrorType = new ArrayGuid(new Guid("{ 0x5a66a756, 0x87ce, 0x4290, { 0xa3, 0x8b, 0xc6, 0x1c, 0x5b, 0xa0, 0x5a, 0x67 } }"));

	private static readonly ArrayGuid GuidCsiErrorType = new ArrayGuid(new Guid("{ 0x7afeaebf, 0x33d, 0x4828, { 0x9c, 0x31, 0x39, 0x77, 0xaf, 0xe5, 0x82, 0x49 } }"));

	private static readonly ArrayGuid GuidWin32ErrorType = new ArrayGuid(new Guid("{ 0x32c39011, 0x6e39, 0x46c4, { 0xab, 0x78, 0xdb, 0x41, 0x92, 0x9d, 0x67, 0x9e } }"));

	private static readonly ArrayGuid GuidHResultErrorType = new ArrayGuid(new Guid("{ 0x8454c8f2, 0xe401, 0x405a, { 0xa1, 0x98, 0xa1, 0xb, 0x69, 0x91, 0xb5, 0x6e } }"));

	public static void Serialize(FssHttpError error, StreamObjectWriter streamObjectWriter)
	{
		ErrorSO errorSO = new ErrorSO();
		if (error.ErrorType == typeof(FssHttpError.CsiError))
		{
			errorSO.ErrorType = GuidCsiErrorType;
			streamObjectWriter.Write(errorSO);
			CsiErrorSO csiErrorSO = new CsiErrorSO();
			csiErrorSO.CsiErrorCode = checked((uint)error.AsCsiError);
			CsiErrorSO streamObject = csiErrorSO;
			streamObjectWriter.WriteSingle(streamObject);
		}
		else if (error.ErrorType == typeof(FssHttpError.HResultError))
		{
			errorSO.ErrorType = GuidHResultErrorType;
			streamObjectWriter.Write(errorSO);
			HResultErrorSO hResultErrorSO = new HResultErrorSO();
			hResultErrorSO.HResultErrorCode = (uint)error.AsHResultError;
			HResultErrorSO streamObject2 = hResultErrorSO;
			streamObjectWriter.WriteSingle(streamObject2);
		}
		else if (error.ErrorType == typeof(FssHttpError.Win32Error))
		{
			errorSO.ErrorType = GuidWin32ErrorType;
			streamObjectWriter.Write(errorSO);
			Win32ErrorSO win32ErrorSO = new Win32ErrorSO();
			win32ErrorSO.Win32ErrorCode = (uint)error.AsWin32Error;
			Win32ErrorSO streamObject3 = win32ErrorSO;
			streamObjectWriter.WriteSingle(streamObject3);
		}
		else
		{
			errorSO.ErrorType = GuidCellErrorType;
			streamObjectWriter.Write(errorSO);
			CellErrorSO cellErrorSO = new CellErrorSO();
			cellErrorSO.CellErrorCode = checked((uint)FssHttpError.MapFromFssHttpError(error, forBinaryProtocol: true).RawErrorValue);
			CellErrorSO streamObject4 = cellErrorSO;
			streamObjectWriter.WriteSingle(streamObject4);
		}
		if (error.SupplementalMessage != null)
		{
			ErrorSupplementalMessageSO errorSupplementalMessageSO = new ErrorSupplementalMessageSO();
			errorSupplementalMessageSO.StringError = error.SupplementalMessage;
			ErrorSupplementalMessageSO streamObject5 = errorSupplementalMessageSO;
			streamObjectWriter.WriteSingle(streamObject5);
		}
		if (error.ChainedError != null)
		{
			Serialize(error.ChainedError, streamObjectWriter);
		}
		streamObjectWriter.WriteEnd(errorSO);
	}

	public static FssHttpError Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 77u);
		ErrorSO errorSO = streamObjectParser.SeekNext<ErrorSO>(77u);
		FssHttpError fssHttpError = null;
		FssHttpError fssHttpError2 = null;
		string text = string.Empty;
		while (streamObjectParser.MoveNext())
		{
			switch (streamObjectParser.TypeIdOfCurrent)
			{
			case 102u:
			{
				if (errorSO.ErrorType != GuidCellErrorType)
				{
					throw new IOException("Invalid error serialization.");
				}
				CellErrorSO cellErrorSO = streamObjectParser.Current<CellErrorSO>();
				fssHttpError = new FssHttpError((ErrorValue)checked((uint)cellErrorSO.CellErrorCode));
				break;
			}
			case 75u:
			{
				if (errorSO.ErrorType != GuidCsiErrorType)
				{
					throw new IOException("Invalid error serialization.");
				}
				CsiErrorSO csiErrorSO = streamObjectParser.Current<CsiErrorSO>();
				fssHttpError = new FssHttpError((FssHttpError.CsiError)checked((int)csiErrorSO.CsiErrorCode));
				break;
			}
			case 73u:
			{
				if (errorSO.ErrorType != GuidWin32ErrorType)
				{
					throw new IOException("Invalid error serialization.");
				}
				Win32ErrorSO win32ErrorSO = streamObjectParser.Current<Win32ErrorSO>();
				try
				{
					fssHttpError = new FssHttpError((FssHttpError.Win32Error)win32ErrorSO.Win32ErrorCode);
				}
				catch (OverflowException)
				{
					fssHttpError = new FssHttpError(FssHttpError.Win32Error.Unmapped);
				}
				break;
			}
			case 82u:
			{
				if (errorSO.ErrorType != GuidHResultErrorType)
				{
					throw new IOException("Invalid error serialization.");
				}
				HResultErrorSO hResultErrorSO = streamObjectParser.Current<HResultErrorSO>();
				try
				{
					fssHttpError = new FssHttpError((FssHttpError.HResultError)hResultErrorSO.HResultErrorCode);
				}
				catch (OverflowException)
				{
					fssHttpError = new FssHttpError(FssHttpError.HResultError.Unmapped);
				}
				break;
			}
			case 78u:
			{
				ErrorSupplementalMessageSO errorSupplementalMessageSO = streamObjectParser.Current<ErrorSupplementalMessageSO>();
				text += errorSupplementalMessageSO.StringError;
				break;
			}
			case 77u:
				if (fssHttpError2 != null)
				{
					throw new IOException("Invalid error serialization.");
				}
				fssHttpError2 = Deserialize(streamObjectParser);
				break;
			case 100u:
			{
				ErrorSupplementalFilenameSO errorSupplementalFilenameSO = streamObjectParser.Current<ErrorSupplementalFilenameSO>();
				if (!string.IsNullOrWhiteSpace(errorSupplementalFilenameSO.Filename))
				{
					text += string.Format(CultureInfo.InvariantCulture, "[File:{0}]", new object[1] { errorSupplementalFilenameSO.Filename });
				}
				if (!string.IsNullOrWhiteSpace(errorSupplementalFilenameSO.Data))
				{
					text += string.Format(CultureInfo.InvariantCulture, "[Data:{0}]", new object[1] { errorSupplementalFilenameSO.Data });
				}
				break;
			}
			}
		}
		if (fssHttpError == null)
		{
			throw new IOException("Invalid error serialization.");
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			fssHttpError.SupplementalMessage = text;
		}
		fssHttpError.ChainedError = fssHttpError2;
		return fssHttpError;
	}
}
