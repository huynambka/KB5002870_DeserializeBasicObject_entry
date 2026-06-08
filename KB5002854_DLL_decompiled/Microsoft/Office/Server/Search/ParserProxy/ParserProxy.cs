using System;
using System.Runtime.InteropServices;
using Microsoft.Ceres.DocParsing.External.Client;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.ParserProxy;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("0FF1CE16-0045-0000-0000-000000000000")]
[ProgId("OSearch16.ParserProxy")]
internal class ParserProxy : MarshalByRefObject, IParserProxy
{
	public ulong Parse(string filePath, uint docId, string formatId, out string fileParsedContent, out string fileFormat, out string errorMessage)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ulong num = 0uL;
		fileParsedContent = string.Empty;
		fileFormat = string.Empty;
		errorMessage = string.Empty;
		try
		{
			Client val = new Client();
			ParsingClientConfiguration val2 = new ParsingClientConfiguration(180000, 0);
			val2.DocId = docId;
			if (!string.IsNullOrEmpty(formatId))
			{
				val2.FormatId = formatId;
			}
			num = (ulong)val.Parse(filePath, val2, ref fileParsedContent, ref fileFormat, ref errorMessage);
			if (num != 0)
			{
				ulong num2 = num;
				num = ConvertErrorCode(num);
				ULS.SendTraceTag(6345238u, ULSCat.msoulscat_SEARCH_FilterDaemon, ULSTraceLevel.High, "ParserProxy::Parse: ErrorCode {0} Translated To 0x{1:X} ErrorMessage {2}", num2, num, errorMessage);
			}
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			num = 2147810848uL;
			ULS.SendTraceTag(6104732u, ULSCat.msoulscat_SEARCH_FilterDaemon, ULSTraceLevel.High, "ParserProxy::Parse: exception thrown : {0}", ex.Message);
		}
		return num;
	}

	internal ulong ConvertErrorCode(ulong ulErrorCode)
	{
		if ((long)ulErrorCode <= 303002L)
		{
			if ((long)ulErrorCode <= 301003L)
			{
				if ((long)ulErrorCode <= 300001L)
				{
					if ((long)ulErrorCode < 300000L)
					{
						goto IL_027e;
					}
					switch (ulErrorCode - 300000)
					{
					case 0uL:
					case 1uL:
						goto IL_01cf;
					}
				}
				if ((long)ulErrorCode <= 301003L && (long)ulErrorCode >= 301001L)
				{
					switch (ulErrorCode - 301001)
					{
					case 0uL:
						break;
					case 1uL:
						return 327457uL;
					case 2uL:
						return 327456uL;
					default:
						goto IL_027e;
					}
					goto IL_01cf;
				}
			}
			else
			{
				if ((long)ulErrorCode <= 302003L)
				{
					if ((long)ulErrorCode < 302001L)
					{
						goto IL_027e;
					}
					switch (ulErrorCode - 302001)
					{
					case 0uL:
						return 2147810850uL;
					case 1uL:
						return 2147810879uL;
					case 2uL:
						return 327474uL;
					}
				}
				if ((long)ulErrorCode <= 303002L && (long)ulErrorCode >= 303001L)
				{
					switch (ulErrorCode - 303001)
					{
					case 0uL:
					case 1uL:
						return 2147810848uL;
					}
				}
			}
		}
		else if ((long)ulErrorCode <= 306009L)
		{
			if ((long)ulErrorCode <= 304004L)
			{
				if ((long)ulErrorCode < 304001L)
				{
					goto IL_027e;
				}
				switch (ulErrorCode - 304001)
				{
				case 0uL:
					return 2147810875uL;
				case 1uL:
					return 2147810848uL;
				case 2uL:
					return 2147810848uL;
				case 3uL:
					return 2147810853uL;
				}
			}
			if ((long)ulErrorCode <= 306009L && (long)ulErrorCode >= 306001L)
			{
				switch (ulErrorCode - 306001)
				{
				case 0uL:
					return 2147810863uL;
				case 1uL:
					return 2147810864uL;
				case 2uL:
					return 2147810865uL;
				case 3uL:
					return 2147810866uL;
				case 4uL:
					return 2147810867uL;
				case 5uL:
					return 2147810868uL;
				case 6uL:
					return 2147810869uL;
				case 7uL:
					return 2147810870uL;
				case 8uL:
					return 2147810871uL;
				}
			}
		}
		else
		{
			if ((long)ulErrorCode <= 308004L)
			{
				if ((long)ulErrorCode < 308002L)
				{
					goto IL_027e;
				}
				switch (ulErrorCode - 308002)
				{
				case 0uL:
					return 327458uL;
				case 1uL:
					return 327462uL;
				case 2uL:
					return 327472uL;
				}
			}
			if ((long)ulErrorCode <= 309003L && (long)ulErrorCode >= 309001L)
			{
				switch (ulErrorCode - 309001)
				{
				case 0uL:
					return 327459uL;
				case 2uL:
					return 327463uL;
				}
			}
		}
		goto IL_027e;
		IL_027e:
		ULS.SendTraceTag(6564044u, ULSCat.msoulscat_SEARCH_FilterDaemon, ULSTraceLevel.High, "ParserProxy::ConvertErrorCode: unrecognised error : {0}", ulErrorCode);
		return 2147810848uL;
		IL_01cf:
		return 2147810848uL;
	}
}
