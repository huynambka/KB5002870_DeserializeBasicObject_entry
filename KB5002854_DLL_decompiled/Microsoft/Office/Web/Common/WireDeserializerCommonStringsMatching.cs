using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class WireDeserializerCommonStringsMatching
{
	private static long _commonStringMatchingHitCounter = 0L;

	private static long _commonStringMatchingMissCounter = 0L;

	private static Timer _commonStringMatchingSuccessRateTimer = new Timer(delegate
	{
		LogCommonStringMatchingSuccessRatio();
	}, null, TimeSpan.FromMinutes(5.0), TimeSpan.FromMinutes(5.0));

	internal const int MaxCommonStringLength = 37;

	internal unsafe static bool TryGetCommonString(char* charPtr, int length, out string result)
	{
		switch (length)
		{
		case 1:
			checked
			{
				switch (*charPtr)
				{
				case 'C':
					_commonStringMatchingHitCounter++;
					result = "C";
					return true;
				case 'D':
					_commonStringMatchingHitCounter++;
					result = "D";
					return true;
				case 'G':
					_commonStringMatchingHitCounter++;
					result = "G";
					return true;
				case 'h':
					_commonStringMatchingHitCounter++;
					result = "h";
					return true;
				case 'I':
					_commonStringMatchingHitCounter++;
					result = "I";
					return true;
				case 'L':
					_commonStringMatchingHitCounter++;
					result = "L";
					return true;
				case 'M':
					_commonStringMatchingHitCounter++;
					result = "M";
					return true;
				case 'S':
					_commonStringMatchingHitCounter++;
					result = "S";
					return true;
				case 'T':
					_commonStringMatchingHitCounter++;
					result = "T";
					return true;
				case 'V':
					_commonStringMatchingHitCounter++;
					result = "V";
					return true;
				case 'w':
					_commonStringMatchingHitCounter++;
					result = "w";
					return true;
				}
				break;
			}
		case 2:
		{
			uint num74 = *(uint*)charPtr;
			checked
			{
				if (num74 == 6553673)
				{
					_commonStringMatchingHitCounter++;
					result = "Id";
					return true;
				}
				break;
			}
		}
		case 3:
			switch (*(uint*)charPtr)
			{
			case 7077953u:
			{
				char c37 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)2 * (nint)2)));
				checked
				{
					if (c37 == 't')
					{
						_commonStringMatchingHitCounter++;
						result = "Alt";
						return true;
					}
					break;
				}
			}
			case 7274580u:
			{
				char c35 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)2 * (nint)2)));
				checked
				{
					if (c35 == 'p')
					{
						_commonStringMatchingHitCounter++;
						result = "Top";
						return true;
					}
					break;
				}
			}
			case 7471187u:
			{
				char c36 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)2 * (nint)2)));
				checked
				{
					if (c36 == 'c')
					{
						_commonStringMatchingHitCounter++;
						result = "Src";
						return true;
					}
					break;
				}
			}
			case 7471219u:
			{
				char c34 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)2 * (nint)2)));
				checked
				{
					if (c34 == 's')
					{
						_commonStringMatchingHitCounter++;
						result = "srs";
						return true;
					}
					break;
				}
			}
			}
			break;
		case 4:
			checked
			{
				switch (unchecked((ulong)(*(long*)charPtr)))
				{
				case 27866516622213188uL:
					_commonStringMatchingHitCounter++;
					result = "Desc";
					return true;
				case 28147948649119820uL:
					_commonStringMatchingHitCounter++;
					result = "Lcid";
					return true;
				case 28147948649119852uL:
					_commonStringMatchingHitCounter++;
					result = "lcid";
					return true;
				case 28147987304611927uL:
					_commonStringMatchingHitCounter++;
					result = "Word";
					return true;
				case 28429402151780429uL:
					_commonStringMatchingHitCounter++;
					result = "Mode";
					return true;
				case 28429436511125574uL:
					_commonStringMatchingHitCounter++;
					result = "File";
					return true;
				case 28429440805568590uL:
					_commonStringMatchingHitCounter++;
					result = "Name";
					return true;
				case 28429445101060172uL:
					_commonStringMatchingHitCounter++;
					result = "Line";
					return true;
				case 28429453692043348uL:
					_commonStringMatchingHitCounter++;
					result = "Type";
					return true;
				case 28429496640667731uL:
					_commonStringMatchingHitCounter++;
					result = "Size";
					return true;
				case 30399765643788360uL:
					_commonStringMatchingHitCounter++;
					result = "Html";
					return true;
				case 31525648370171987uL:
					_commonStringMatchingHitCounter++;
					result = "Skip";
					return true;
				case 32651535391719500uL:
					_commonStringMatchingHitCounter++;
					result = "Left";
					return true;
				case 32651569752113222uL:
					_commonStringMatchingHitCounter++;
					result = "Font";
					return true;
				case 34058901685993538uL:
					_commonStringMatchingHitCounter++;
					result = "Body";
					return true;
				}
				break;
			}
		case 5:
			switch ((ulong)(*(long*)charPtr))
			{
			case 23644250238550089uL:
			{
				char c32 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c32 == 'L')
					{
						_commonStringMatchingHitCounter++;
						result = "IsRTL";
						return true;
					}
					break;
				}
			}
			case 27866439313784915uL:
			{
				char c24 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c24 == 'k')
					{
						_commonStringMatchingHitCounter++;
						result = "Stack";
						return true;
					}
					break;
				}
			}
			case 29273839966421074uL:
			{
				char c28 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c28 == 't')
					{
						_commonStringMatchingHitCounter++;
						result = "Right";
						return true;
					}
					break;
				}
			}
			case 29555314943524940uL:
			{
				char c20 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c20 == 'n')
					{
						_commonStringMatchingHitCounter++;
						result = "Login";
						return true;
					}
					break;
				}
			}
			case 29555340712935500uL:
			{
				char c30 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c30 == 't')
					{
						_commonStringMatchingHitCounter++;
						result = "Limit";
						return true;
					}
					break;
				}
			}
			case 30399761347838019uL:
			{
				char c26 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c26 == 's')
					{
						_commonStringMatchingHitCounter++;
						result = "Cells";
						return true;
					}
					break;
				}
			}
			case 30399787118297175uL:
			{
				char c22 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c22 == 'd')
					{
						_commonStringMatchingHitCounter++;
						result = "World";
						return true;
					}
					break;
				}
			}
			case 30399795707838548uL:
			{
				char c33 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c33 == 'e')
					{
						_commonStringMatchingHitCounter++;
						result = "Title";
						return true;
					}
					break;
				}
			}
			case 30681150425858127uL:
			{
				char c31 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c31 == 'l')
					{
						_commonStringMatchingHitCounter++;
						result = "OoXml";
						return true;
					}
					break;
				}
			}
			case 30681287864811599uL:
			{
				char c29 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c29 == 'l')
					{
						_commonStringMatchingHitCounter++;
						result = "Ooxml";
						return true;
					}
					break;
				}
			}
			case 30962767134654534uL:
			{
				char c27 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c27 == 'c')
					{
						_commonStringMatchingHitCounter++;
						result = "FSync";
						return true;
					}
					break;
				}
			}
			case 32088581144248405uL:
			{
				char c25 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c25 == 's')
					{
						_commonStringMatchingHitCounter++;
						result = "Users";
						return true;
					}
					break;
				}
			}
			case 32651526802047063uL:
			{
				char c23 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c23 == 'h')
					{
						_commonStringMatchingHitCounter++;
						result = "Width";
						return true;
					}
					break;
				}
			}
			case 32933036137971798uL:
			{
				char c21 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c21 == 'e')
					{
						_commonStringMatchingHitCounter++;
						result = "Value";
						return true;
					}
					break;
				}
			}
			case 32933053318692937uL:
			{
				char c19 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (c19 == 't')
					{
						_commonStringMatchingHitCounter++;
						result = "Input";
						return true;
					}
					break;
				}
			}
			}
			break;
		case 6:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27866349117636693uL:
			{
				uint num63 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num63 == 6553705)
					{
						_commonStringMatchingHitCounter++;
						result = "UXLcid";
						return true;
					}
					break;
				}
			}
			case 28429415035764816uL:
			{
				uint num71 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num71 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "PageId";
						return true;
					}
					break;
				}
			}
			case 28429436511125574uL:
			{
				uint num55 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num55 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "FileId";
						return true;
					}
					break;
				}
			}
			case 28429466575372354uL:
			{
				uint num67 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num67 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "BaseId";
						return true;
					}
					break;
				}
			}
			case 28992373579382856uL:
			{
				uint num59 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num59 == 7602280)
					{
						_commonStringMatchingHitCounter++;
						result = "Height";
						return true;
					}
					break;
				}
			}
			case 28992373579841606uL:
			{
				uint num73 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num73 == 7602280)
					{
						_commonStringMatchingHitCounter++;
						result = "Flight";
						return true;
					}
					break;
				}
			}
			case 29273685347926089uL:
			{
				uint num69 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num69 == 7602273)
					{
						_commonStringMatchingHitCounter++;
						result = "InChat";
						return true;
					}
					break;
				}
			}
			case 29273895801782337uL:
			{
				uint num65 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num65 == 7471215)
					{
						_commonStringMatchingHitCounter++;
						result = "Author";
						return true;
					}
					break;
				}
			}
			case 30118247717077068uL:
			{
				uint num61 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num61 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "LockId";
						return true;
					}
					break;
				}
			}
			case 30399761347838019uL:
			{
				uint num57 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num57 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "CellId";
						return true;
					}
					break;
				}
			}
			case 30962664056815683uL:
			{
				uint num53 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num53 == 6619239)
					{
						_commonStringMatchingHitCounter++;
						result = "Change";
						return true;
					}
					break;
				}
			}
			case 31244005890261065uL:
			{
				uint num72 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num72 == 6553708)
					{
						_commonStringMatchingHitCounter++;
						result = "IsBold";
						return true;
					}
					break;
				}
			}
			case 31244212048625733uL:
			{
				uint num70 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num70 == 7536754)
					{
						_commonStringMatchingHitCounter++;
						result = "Errors";
						return true;
					}
					break;
				}
			}
			case 32088649863462995uL:
			{
				uint num68 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num68 == 6619235)
					{
						_commonStringMatchingHitCounter++;
						result = "Source";
						return true;
					}
					break;
				}
			}
			case 32370038940172370uL:
			{
				uint num66 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num66 == 7209071)
					{
						_commonStringMatchingHitCounter++;
						result = "Reason";
						return true;
					}
					break;
				}
			}
			case 32370060415074383uL:
			{
				uint num64 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num64 == 7602277)
					{
						_commonStringMatchingHitCounter++;
						result = "Offset";
						return true;
					}
					break;
				}
			}
			case 32651513917866067uL:
			{
				uint num62 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num62 == 7536757)
					{
						_commonStringMatchingHitCounter++;
						result = "Status";
						return true;
					}
					break;
				}
			}
			case 32651561161785414uL:
			{
				uint num60 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num60 == 7471205)
					{
						_commonStringMatchingHitCounter++;
						result = "Filter";
						return true;
					}
					break;
				}
			}
			case 32651574047080530uL:
			{
				uint num58 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num58 == 6553673)
					{
						_commonStringMatchingHitCounter++;
						result = "RootId";
						return true;
					}
					break;
				}
			}
			case 32651595521916994uL:
			{
				uint num56 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num56 == 7143535)
					{
						_commonStringMatchingHitCounter++;
						result = "Bottom";
						return true;
					}
					break;
				}
			}
			case 32933036137971798uL:
			{
				uint num54 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num54 == 7536741)
					{
						_commonStringMatchingHitCounter++;
						result = "Values";
						return true;
					}
					break;
				}
			}
			case 32933036138889283uL:
			{
				uint num52 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num52 == 7209069)
					{
						_commonStringMatchingHitCounter++;
						result = "Column";
						return true;
					}
					break;
				}
			}
			}
			break;
		case 7:
			switch ((ulong)(*(long*)charPtr))
			{
			case 21392519143424087uL:
			{
				uint num39 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num39 == 7209065)
				{
					char c6 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c6 == 'k')
						{
							_commonStringMatchingHitCounter++;
							result = "WebLink";
							return true;
						}
					}
				}
				break;
			}
			case 21674054250397761uL:
			{
				uint num48 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num48 == 6553711)
				{
					char c15 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c15 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "AppMode";
							return true;
						}
					}
				}
				break;
			}
			case 23644379087372353uL:
			{
				uint num41 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num41 == 7340153)
				{
					char c8 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c8 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "AppType";
							return true;
						}
					}
				}
				break;
			}
			case 23644396266979393uL:
			{
				uint num45 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num45 == 7864421)
				{
					char c12 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c12 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "AltText";
							return true;
						}
					}
				}
				break;
			}
			case 23644409151160402uL:
			{
				uint num50 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num50 == 7864421)
				{
					char c17 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c17 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "RawText";
							return true;
						}
					}
				}
				break;
			}
			case 28147948649709651uL:
			{
				uint num44 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num44 == 4784229)
				{
					char c11 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c11 == 'D')
						{
							_commonStringMatchingHitCounter++;
							result = "SlideID";
							return true;
						}
					}
				}
				break;
			}
			case 28429427920732239uL:
			{
				uint num51 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num51 == 7602275)
				{
					char c18 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c18 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Objects";
							return true;
						}
					}
				}
				break;
			}
			case 28429440806092884uL:
			{
				uint num47 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num47 == 7667791)
				{
					char c14 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c14 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "TimeOut";
							return true;
						}
					}
				}
				break;
			}
			case 28992339220168777uL:
			{
				uint num42 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num42 == 4784229)
				{
					char c9 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c9 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ImageId";
							return true;
						}
					}
				}
				break;
			}
			case 31244212048625733uL:
			{
				uint num38 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num38 == 4784242)
				{
					char c5 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c5 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ErrorId";
							return true;
						}
					}
				}
				break;
			}
			case 32088435115360329uL:
			{
				uint num49 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num49 == 7536737)
				{
					char c16 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c16 == 'h')
						{
							_commonStringMatchingHitCounter++;
							result = "IsCrash";
							return true;
						}
					}
				}
				break;
			}
			case 32370038940631107uL:
			{
				uint num46 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num46 == 4784243)
				{
					char c13 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c13 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ClassId";
							return true;
						}
					}
				}
				break;
			}
			case 32370116249583693uL:
			{
				uint num43 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num43 == 6750305)
				{
					char c10 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c10 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "Message";
							return true;
						}
					}
				}
				break;
			}
			case 32933057613070450uL:
			{
				uint num40 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num40 == 7536741)
				{
					char c7 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c7 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "request";
							return true;
						}
					}
				}
				break;
			}
			case 32933066203005010uL:
			{
				uint num37 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num37 == 7602284)
				{
					char c4 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)6 * (nint)2)));
					checked
					{
						if (c4 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Results";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 8:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303497949970508uL:
			{
				ulong num29 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num29 == 30962724186423412L)
					{
						_commonStringMatchingHitCounter++;
						result = "Location";
						return true;
					}
					break;
				}
			}
			case 27303570963759213uL:
			{
				ulong num34 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num34 == 27303570963497060L)
					{
						_commonStringMatchingHitCounter++;
						result = "metadata";
						return true;
					}
					break;
				}
			}
			case 27866495148687443uL:
			{
				ulong num36 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num36 == 28710885718032452L)
					{
						_commonStringMatchingHitCounter++;
						result = "SyncDiff";
						return true;
					}
					break;
				}
			}
			case 28429393561714757uL:
			{
				ulong num32 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num32 == 30399787116593252L)
					{
						_commonStringMatchingHitCounter++;
						result = "EmbedUrl";
						return true;
					}
					break;
				}
			}
			case 28429415035764816uL:
				checked
				{
					switch (unchecked((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2))))))
					{
					case 28147948650299463uL:
						_commonStringMatchingHitCounter++;
						result = "PageGuid";
						return true;
					case 28429440805568590uL:
						_commonStringMatchingHitCounter++;
						result = "PageName";
						return true;
					case 30399765643788360uL:
						_commonStringMatchingHitCounter++;
						result = "PageHtml";
						return true;
					case 32370051825664069uL:
						_commonStringMatchingHitCounter++;
						result = "PageEnds";
						return true;
					}
					break;
				}
			case 28429427920732239uL:
			{
				ulong num27 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num27 == 28147811211280483L)
					{
						_commonStringMatchingHitCounter++;
						result = "ObjectId";
						return true;
					}
					break;
				}
			}
			case 28429436511125574uL:
			{
				ulong num35 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num35 == 28429440805568590L)
					{
						_commonStringMatchingHitCounter++;
						result = "FileName";
						return true;
					}
					break;
				}
			}
			case 28710885718032452uL:
			{
				ulong num33 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num33 == 30399765643788360L)
					{
						_commonStringMatchingHitCounter++;
						result = "DiffHtml";
						return true;
					}
					break;
				}
			}
			case 29555379367379026uL:
			{
				ulong num31 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num31 == 30962724186423411L)
					{
						_commonStringMatchingHitCounter++;
						result = "Revision";
						return true;
					}
					break;
				}
			}
			case 30962681236357203uL:
			{
				ulong num30 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num30 == 31244173393920097L)
					{
						_commonStringMatchingHitCounter++;
						result = "Scenario";
						return true;
					}
					break;
				}
			}
			case 32088581144248405uL:
			{
				ulong num28 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num28 == 28429440805568590L)
					{
						_commonStringMatchingHitCounter++;
						result = "UserName";
						return true;
					}
					break;
				}
			}
			case 32370116249321552uL:
			{
				ulong num26 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				checked
				{
					if (num26 == 28147987304611959L)
					{
						_commonStringMatchingHitCounter++;
						result = "Password";
						return true;
					}
					break;
				}
			}
			case 32651612701130836uL:
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)))))
				{
				case 32370094775795794uL:
					checked
					{
						_commonStringMatchingHitCounter++;
						result = "TextRuns";
						return true;
					}
				case 32651548277211221uL:
					checked
					{
						_commonStringMatchingHitCounter++;
						result = "TextUnit";
						return true;
					}
				}
				break;
			}
			break;
		case 9:
			switch ((ulong)(*(long*)charPtr))
			{
			case 23362891226087502uL:
			{
				ulong num661 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num661 == 28429402151387244L)
				{
					char c129 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c129 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "NumSlides";
							return true;
						}
					}
				}
				break;
			}
			case 27866447903785043uL:
			{
				ulong num675 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num675 == 28429402151125093L)
				{
					char c143 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c143 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "Succeeded";
							return true;
						}
					}
				}
				break;
			}
			case 28429307662762057uL:
			{
				ulong num664 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num664 == 30399748460904567L)
				{
					char c132 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c132 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "IsNewFile";
							return true;
						}
					}
				}
				break;
			}
			case 28429333432565865uL:
			{
				ulong num670 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num670 == 28429419330863201L)
				{
					char c138 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c138 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "isTeacher";
							return true;
						}
					}
				}
				break;
			}
			case 28429466574585965uL:
			{
				ulong num678 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num678 == 30681189078401138L)
				{
					char c146 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c146 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "mUserName";
							return true;
						}
					}
				}
				break;
			}
			case 28429470871257166uL:
			{
				ulong num669 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num669 == 30118299256684642L)
				{
					char c137 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c137 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Notebooks";
							return true;
						}
					}
				}
				break;
			}
			case 28710885718032452uL:
			{
				ulong num679 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num679 == 32088624092872787L)
				{
					char c147 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c147 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "DiffScore";
							return true;
						}
					}
				}
				break;
			}
			case 28710920078164035uL:
			{
				ulong num673 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num673 == 32651522507079788L)
				{
					char c141 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c141 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Conflicts";
							return true;
						}
					}
				}
				break;
			}
			case 28710924373327952uL:
			{
				ulong num666 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num666 == 20548107098652777L)
				{
					char c134 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c134 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ProfileId";
							return true;
						}
					}
				}
				break;
			}
			case 28992373579841601uL:
			{
				ulong num660 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num660 == 30962681237012590L)
				{
					char c128 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c128 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "Alignment";
							return true;
						}
					}
				}
				break;
			}
			case 28992412234088525uL:
			{
				ulong num676 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num676 == 30962698414456933L)
				{
					char c144 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c144 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "MergeHint";
							return true;
						}
					}
				}
				break;
			}
			case 29555302057967693uL:
			{
				ulong num672 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num672 == 31525717088141409L)
				{
					char c140 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c140 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "MediaType";
							return true;
						}
					}
				}
				break;
			}
			case 30681274979450964uL:
			{
				ulong num667 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num667 == 29555289173655650L)
				{
					char c135 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c135 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "Thumbnail";
							return true;
						}
					}
				}
				break;
			}
			case 30962664056815683uL:
			{
				ulong num663 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num663 == 28147811210297447L)
				{
					char c131 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c131 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "ChangeIds";
							return true;
						}
					}
				}
				break;
			}
			case 31525691319451730uL:
			{
				ulong num680 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num680 == 28429466576224367L)
				{
					char c148 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c148 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Responses";
							return true;
						}
					}
				}
				break;
			}
			case 31525717090107459uL:
			{
				ulong num677 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num677 == 32651453787996276L)
				{
					char c145 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c145 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "CryptoStr";
							return true;
						}
					}
				}
				break;
			}
			case 32088563963461715uL:
			{
				ulong num674 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num674 == 27303377690427491L)
				{
					char c142 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c142 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "SearchGal";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144051791uL:
			{
				ulong num671 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num671 == 31244173394051169L)
				{
					char c139 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c139 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "Operation";
							return true;
						}
					}
				}
				break;
			}
			case 32651453788258409uL:
			{
				ulong num668 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num668 == 30962681236422773L)
				{
					char c136 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c136 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "isStudent";
							return true;
						}
					}
				}
				break;
			}
			case 32651569752113219uL:
			{
				ulong num665 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num665 == 20548171523948645L)
				{
					char c133 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c133 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ContextId";
							return true;
						}
					}
				}
				break;
			}
			case 32933057613070418uL:
			{
				ulong num662 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num662 == 20548171523620965L)
				{
					char c130 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c130 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "RequestId";
							return true;
						}
					}
				}
				break;
			}
			case 33495998977146955uL:
			{
				ulong num659 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num659 == 28992352104546412L)
				{
					char c127 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (c127 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "Knowledge";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 10:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18296217088360531uL:
			{
				ulong num627 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num627 == 28429462280601700L)
				{
					uint num628 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num628 == 7536755)
						{
							_commonStringMatchingHitCounter++;
							result = "SIPAddress";
							return true;
						}
					}
				}
				break;
			}
			case 18296354529411155uL:
			{
				ulong num647 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num647 == 28429462280601700L)
				{
					uint num648 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num648 == 7536755)
						{
							_commonStringMatchingHitCounter++;
							result = "SipAddress";
							return true;
						}
					}
				}
				break;
			}
			case 19703759477473358uL:
			{
				ulong num631 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num631 == 20548107098652777L)
				{
					uint num632 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num632 == 7536740)
						{
							_commonStringMatchingHitCounter++;
							result = "NewFileIds";
							return true;
						}
					}
				}
				break;
			}
			case 21392592157605960uL:
			{
				ulong num639 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num639 == 30962681236357225L)
				{
					uint num640 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num640 == 6619251)
						{
							_commonStringMatchingHitCounter++;
							result = "HasLicense";
							return true;
						}
					}
				}
				break;
			}
			case 27303562371792969uL:
			{
				ulong num619 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num619 == 32651406542700653L)
				{
					uint num620 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num620 == 7077997)
						{
							_commonStringMatchingHitCounter++;
							result = "IFrameHtml";
							return true;
						}
					}
				}
				break;
			}
			case 27303562373562448uL:
			{
				ulong num637 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num637 == 31525614010892391L)
				{
					uint num638 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num638 == 7536744)
						{
							_commonStringMatchingHitCounter++;
							result = "Paragraphs";
							return true;
						}
					}
				}
				break;
			}
			case 28429324842631241uL:
			{
				ulong num621 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num621 == 30962586747142241L)
				{
					uint num622 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num622 == 7929964)
						{
							_commonStringMatchingHitCounter++;
							result = "IsReadOnly";
							return true;
						}
					}
				}
				break;
			}
			case 28429415035764816uL:
			{
				ulong num645 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num645 == 28992412233826388L)
				{
					uint num646 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num646 == 7602277)
						{
							_commonStringMatchingHitCounter++;
							result = "PageTarget";
							return true;
						}
					}
				}
				break;
			}
			case 29273822786879553uL:
			{
				ulong num633 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num633 == 27303364806180975L)
				{
					uint num634 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num634 == 6357108)
						{
							_commonStringMatchingHitCounter++;
							result = "AnchorData";
							return true;
						}
					}
				}
				break;
			}
			case 29555332121559110uL:
			{
				ulong num625 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num625 == 27584964336812144L)
				{
					uint num626 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num626 == 6619244)
						{
							_commonStringMatchingHitCounter++;
							result = "FSkippable";
							return true;
						}
					}
				}
				break;
			}
			case 31244010185228361uL:
			{
				ulong num649 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num649 == 29555336417771630L)
				{
					uint num650 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num650 == 7602275)
						{
							_commonStringMatchingHitCounter++;
							result = "IsConflict";
							return true;
						}
					}
				}
				break;
			}
			case 31244186278625347uL:
			{
				ulong num643 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num643 == 28147970122252402L)
				{
					uint num644 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num644 == 7864421)
						{
							_commonStringMatchingHitCounter++;
							result = "ColorIndex";
							return true;
						}
					}
				}
				break;
			}
			case 31525674140434512uL:
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)))))
				{
				case 29555370778296421uL:
				{
					uint num642 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num642 == 7536741)
						{
							_commonStringMatchingHitCounter++;
							result = "Properties";
							return true;
						}
						break;
					}
				}
				case 34058970405666917uL:
				{
					uint num641 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num641 == 6553673)
						{
							_commonStringMatchingHitCounter++;
							result = "PropertyId";
							return true;
						}
						break;
					}
				}
				}
				break;
			case 32651513917866067uL:
			{
				ulong num635 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num635 == 31244010185228405L)
				{
					uint num636 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num636 == 6619236)
						{
							_commonStringMatchingHitCounter++;
							result = "StatusCode";
							return true;
						}
					}
				}
				break;
			}
			case 32651535391719500uL:
			{
				ulong num629 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num629 == 28429402151714889L)
				{
					uint num630 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num630 == 7602286)
						{
							_commonStringMatchingHitCounter++;
							result = "LeftIndent";
							return true;
						}
					}
				}
				break;
			}
			case 32651574047080530uL:
			{
				ulong num623 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num623 == 30399761347838019L)
				{
					uint num624 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num624 == 6553673)
						{
							_commonStringMatchingHitCounter++;
							result = "RootCellId";
							return true;
						}
					}
				}
				break;
			}
			case 32933057613070418uL:
			{
				ulong num617 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num617 == 23925871244148837L)
				{
					uint num618 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num618 == 7078002)
						{
							_commonStringMatchingHitCounter++;
							result = "RequestUrl";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 11:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303570963497028uL:
			{
				ulong num603 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num603 != 30681274979713104L)
				{
					break;
				}
				uint num604 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num604 == 6619234)
				{
					char c119 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c119 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "DataPlumber";
							return true;
						}
					}
				}
				break;
			}
			case 27866516622213188uL:
			{
				ulong num605 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num605 != 32651578341654642L)
				{
					break;
				}
				uint num606 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num606 == 7471215)
				{
					char c120 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c120 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Descriptors";
							return true;
						}
					}
				}
				break;
			}
			case 28147794031345769uL:
			{
				ulong num587 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num587 != 32651513916751989L)
				{
					break;
				}
				uint num588 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num588 == 7274601)
				{
					char c111 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c111 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "isEducation";
							return true;
						}
					}
				}
				break;
			}
			case 28429436510863442uL:
			{
				ulong num615 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num615 != 21392532029243489L)
				{
					break;
				}
				uint num616 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num616 == 6488175)
				{
					char c125 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c125 == 'k')
						{
							_commonStringMatchingHitCounter++;
							result = "ReleaseLock";
							return true;
						}
					}
				}
				break;
			}
			case 28429453690732612uL:
			{
				ulong num581 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num581 != 30962681236422766L)
				{
					break;
				}
				uint num582 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num582 == 5177460)
				{
					char c108 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c108 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "DependentOn";
							return true;
						}
					}
				}
				break;
			}
			case 28992364990496851uL:
			{
				ulong num595 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num595 != 29555370778361957L)
				{
					break;
				}
				uint num596 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num596 == 7209071)
				{
					char c115 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c115 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "Suggestions";
							return true;
						}
					}
				}
				break;
			}
			case 29273895800471632uL:
			{
				ulong num607 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num607 != 32651453787996244L)
				{
					break;
				}
				uint num608 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num608 == 7602273)
				{
					char c121 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c121 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "PathToState";
							return true;
						}
					}
				}
				break;
			}
			case 29555302057967698uL:
			{
				ulong num591 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num591 != 32651522506817650L)
				{
					break;
				}
				uint num592 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num592 == 7471189)
				{
					char c113 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c113 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "RedirectUrl";
							return true;
						}
					}
				}
				break;
			}
			case 29555379367968837uL:
			{
				ulong num613 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num613 != 30681244915138674L)
				{
					break;
				}
				uint num614 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num614 == 7209061)
				{
					char c124 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c124 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "Environment";
							return true;
						}
					}
				}
				break;
			}
			case 30399761347575875uL:
			{
				ulong num597 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num597 != 21392592158720101L)
				{
					break;
				}
				uint num598 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num598 == 7536745)
				{
					char c116 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c116 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "CallersList";
							return true;
						}
					}
				}
				break;
			}
			case 30962526618583113uL:
			{
				ulong num583 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num583 != 30681292159713391L)
				{
					break;
				}
				uint num584 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num584 == 7667823)
				{
					char c109 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c109 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "IsAnonymous";
							return true;
						}
					}
				}
				break;
			}
			case 30962612517929033uL:
			{
				ulong num611 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num611 != 30399787117641828L)
				{
					break;
				}
				uint num612 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num612 == 7209065)
				{
					char c123 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c123 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "IsUnderline";
							return true;
						}
					}
				}
				break;
			}
			case 31525562471350345uL:
			{
				ulong num599 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num599 != 27866512327245936L)
				{
					break;
				}
				uint num600 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num600 == 7536737)
				{
					char c117 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c117 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "IsUppercase";
							return true;
						}
					}
				}
				break;
			}
			case 32088563963461715uL:
			{
				ulong num589 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num589 != 32932920174313571L)
				{
					break;
				}
				uint num590 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num590 == 7471205)
				{
					char c112 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c112 == 'y')
						{
							_commonStringMatchingHitCounter++;
							result = "SearchQuery";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144051791uL:
			{
				ulong num579 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num579 != 31244173394051169L)
				{
					break;
				}
				uint num580 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num580 == 4784238)
				{
					char c107 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c107 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "OperationId";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144248405uL:
			{
				ulong num609 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num609 != 29273822786027587L)
				{
					break;
				}
				uint num610 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num610 == 4784229)
				{
					char c122 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c122 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "UserCacheId";
							return true;
						}
					}
				}
				break;
			}
			case 32369987401482313uL:
			{
				ulong num601 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num601 != 30399576665096293L)
				{
					break;
				}
				uint num602 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num602 == 7209071)
				{
					char c118 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c118 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "IsUserAlone";
							return true;
						}
					}
				}
				break;
			}
			case 32651522506817619uL:
			{
				ulong num593 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num593 != 19985195800133737L)
				{
					break;
				}
				uint num594 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num594 == 6881397)
				{
					char c114 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c114 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "SectionGuid";
							return true;
						}
					}
				}
				break;
			}
			case 32933057612939329uL:
			{
				ulong num585 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num585 != 21392532029177961L)
				{
					break;
				}
				uint num586 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num586 == 6488175)
				{
					char c110 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c110 == 'k')
						{
							_commonStringMatchingHitCounter++;
							result = "AcquireLock";
							return true;
						}
					}
				}
				break;
			}
			case 33214481051025488uL:
			{
				ulong num577 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num577 != 20266709430894697L)
				{
					break;
				}
				uint num578 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num578 == 7143540)
				{
					char c106 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)10 * (nint)2)));
					checked
					{
						if (c106 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "PreviewHtml";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 12:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303536604020818uL:
			{
				ulong num571 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num571 == 28429479460798580L)
				{
					ulong num572 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num572 == 29273895800471632L)
						{
							_commonStringMatchingHitCounter++;
							result = "RelativePath";
							return true;
						}
					}
				}
				break;
			}
			case 27303553783627843uL:
			{
				ulong num557 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num557 == 29555336417968226L)
				{
					ulong num558 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num558 == 32370056120303732L)
						{
							_commonStringMatchingHitCounter++;
							result = "Capabilities";
							return true;
						}
					}
				}
				break;
			}
			case 27866439313653844uL:
			{
				ulong num575 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num575 == 32651531095179371L)
				{
					ulong num576 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num576 == 32370047530369138L)
						{
							_commonStringMatchingHitCounter++;
							result = "TrackMetrics";
							return true;
						}
					}
				}
				break;
			}
			case 28429397856026721uL:
			{
				ulong num547 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num547 == 32651505327865971L)
				{
					ulong num548 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num548 == 30962681236881519L)
						{
							_commonStringMatchingHitCounter++;
							result = "access_token";
							return true;
						}
					}
				}
				break;
			}
			case 28429427920732239uL:
			{
				ulong num563 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num563 == 32088452295295075L)
				{
					ulong num564 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num564 == 32370103365730415L)
						{
							_commonStringMatchingHitCounter++;
							result = "ObjectGroups";
							return true;
						}
					}
				}
				break;
			}
			case 28429453691977797uL:
			{
				ulong num545 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num545 == 28429440806092914L)
				{
					ulong num546 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num546 == 28147811211280494L)
						{
							_commonStringMatchingHitCounter++;
							result = "ExperimentId";
							return true;
						}
					}
				}
				break;
			}
			case 28429466575372354uL:
			{
				ulong num565 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num565 == 29555379367379026L)
				{
					ulong num566 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num566 == 30962724186423411L)
						{
							_commonStringMatchingHitCounter++;
							result = "BaseRevision";
							return true;
						}
					}
				}
				break;
			}
			case 28429470871257198uL:
			{
				ulong num553 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num553 == 30118299256684642L)
				{
					ulong num554 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num554 == 28429453692043348L)
						{
							_commonStringMatchingHitCounter++;
							result = "notebookType";
							return true;
						}
					}
				}
				break;
			}
			case 29273822786027587uL:
			{
				ulong num539 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num539 == 30962724183933029L)
				{
					ulong num540 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num540 == 30399774233591924L)
						{
							_commonStringMatchingHitCounter++;
							result = "CacheControl";
							return true;
						}
					}
				}
				break;
			}
			case 29555289173590085uL:
			{
				ulong num569 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num569 == 28147927172055148L)
				{
					ulong num570 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num570 == 32370116249583730L)
						{
							_commonStringMatchingHitCounter++;
							result = "EmailAddress";
							return true;
						}
					}
				}
				break;
			}
			case 29555379367379026uL:
			{
				ulong num559 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num559 == 30962724186423411L)
				{
					ulong num560 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num560 == 32651591226556492L)
						{
							_commonStringMatchingHitCounter++;
							result = "RevisionList";
							return true;
						}
					}
				}
				break;
			}
			case 30118247717077068uL:
			{
				ulong num551 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num551 == 32088581144445007L)
				{
					ulong num552 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num552 == 28429402151387250L)
						{
							_commonStringMatchingHitCounter++;
							result = "LockOverride";
							return true;
						}
					}
				}
				break;
			}
			case 30681274979450964uL:
			{
				ulong num541 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num541 == 29555289173655650L)
				{
					ulong num542 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num542 == 30399787116593260L)
						{
							_commonStringMatchingHitCounter++;
							result = "ThumbnailUrl";
							return true;
						}
					}
				}
				break;
			}
			case 30962664057471060uL:
			{
				ulong num573 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num573 == 29555370777706611L)
				{
					ulong num574 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num574 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "TransitionId";
							return true;
						}
					}
				}
				break;
			}
			case 30962698416095309uL:
			{
				ulong num567 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num567 == 32651591226032205L)
				{
					ulong num568 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num568 == 28147811211149413L)
						{
							_commonStringMatchingHitCounter++;
							result = "MainMasterId";
							return true;
						}
					}
				}
				break;
			}
			case 31244023070130249uL:
			{
				ulong num561 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num561 == 32088581143265388L)
				{
					ulong num562 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num562 == 30399761347838019L)
						{
							_commonStringMatchingHitCounter++;
							result = "IsFolderCell";
							return true;
						}
					}
				}
				break;
			}
			case 31244199160578118uL:
			{
				ulong num555 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num555 == 31807106165375092L)
				{
					ulong num556 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num556 == 32651591226294389L)
						{
							_commonStringMatchingHitCounter++;
							result = "FBootRequest";
							return true;
						}
					}
				}
				break;
			}
			case 31244216342741074uL:
			{
				ulong num549 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num549 == 29555370778493036L)
				{
					ulong num550 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num550 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "ResolutionId";
							return true;
						}
					}
				}
				break;
			}
			case 31525678435598419uL:
			{
				ulong num543 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num543 == 32370120545402991L)
				{
					ulong num544 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num544 == 32651513917079619L)
						{
							_commonStringMatchingHitCounter++;
							result = "SupportsChat";
							return true;
						}
					}
				}
				break;
			}
			case 32651513917079619uL:
			{
				ulong num537 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num537 == 28429462280863828L)
				{
					ulong num538 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num538 == 28147811210231905L)
						{
							_commonStringMatchingHitCounter++;
							result = "ChatThreadId";
							return true;
						}
					}
				}
				break;
			}
			case 32651569752113219uL:
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)))))
				{
				case 18577846686318693uL:
				{
					ulong num536 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num536 == 32370056121024633L)
						{
							_commonStringMatchingHitCounter++;
							result = "ContentBytes";
							return true;
						}
						break;
					}
				}
				case 21955546406846565uL:
				{
					ulong num535 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					checked
					{
						if (num535 == 32370056119976047L)
						{
							_commonStringMatchingHitCounter++;
							result = "ContentNodes";
							return true;
						}
						break;
					}
				}
				}
				break;
			}
			break;
		case 13:
			switch ((ulong)(*(long*)charPtr))
			{
			case 19703720823816274uL:
			{
				ulong num523 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num523 != 27303540899840111L)
				{
					break;
				}
				ulong num524 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num524 == 30962698417340532L)
				{
					char c100 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c100 == 'g')
						{
							_commonStringMatchingHitCounter++;
							result = "RunFormatting";
							return true;
						}
					}
				}
				break;
			}
			case 22236956959375445uL:
			{
				ulong num527 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num527 != 31525553880498286L)
				{
					break;
				}
				ulong num528 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num528 == 28429436511322213L)
				{
					char c102 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c102 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "UseOneSpeller";
							return true;
						}
					}
				}
				break;
			}
			case 27303519424741445uL:
			{
				ulong num513 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num513 != 30681206259646574L)
				{
					break;
				}
				ulong num514 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num514 == 20548171523293285L)
				{
					char c94 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c94 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "EnhancementId";
							return true;
						}
					}
				}
				break;
			}
			case 28429427920732239uL:
			{
				ulong num531 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num531 != 31525553881481315L)
				{
					break;
				}
				ulong num532 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num532 == 20548107098062945L)
				{
					char c104 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c104 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ObjectSpaceId";
							return true;
						}
					}
				}
				break;
			}
			case 28429466575372354uL:
			{
				ulong num511 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num511 != 29555379367379026L)
				{
					break;
				}
				ulong num512 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num512 == 30962724186423411L)
				{
					char c93 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c93 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "BaseRevisions";
							return true;
						}
					}
				}
				break;
			}
			case 28992339220168777uL:
			{
				ulong num521 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num521 != 27866495145017445L)
				{
					break;
				}
				ulong num522 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num522 == 20548162933424232L)
				{
					char c99 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c99 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ImageAnchorId";
							return true;
						}
					}
				}
				break;
			}
			case 28992412234088525uL:
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)))))
				{
				case 29273685347270757uL:
				{
					ulong num516 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					if (num516 == 28429415036616801L)
					{
						char c96 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
						checked
						{
							if (c96 == 's')
							{
								_commonStringMatchingHitCounter++;
								result = "MergedChanges";
								return true;
							}
						}
					}
					break;
				}
				case 32088645566660709uL:
				{
					ulong num515 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					if (num515 == 28992356400496737L)
					{
						char c95 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
						checked
						{
							if (c95 == 'y')
							{
								_commonStringMatchingHitCounter++;
								result = "MergeStrategy";
								return true;
							}
						}
					}
					break;
				}
				}
				break;
			case 30399714103066707uL:
			{
				ulong num529 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num529 != 19703690758586473L)
				{
					break;
				}
				ulong num530 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num530 == 31244220637577313L)
				{
					char c103 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c103 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "ScalingFactor";
							return true;
						}
					}
				}
				break;
			}
			case 30399722694377541uL:
			{
				ulong num519 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num519 != 31244173393985653L)
				{
					break;
				}
				ulong num520 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num520 == 33777431002480750L)
				{
					char c98 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c98 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "ExclusionText";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144248405uL:
			{
				ulong num533 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num533 != 32370116249583699L)
				{
					break;
				}
				ulong num534 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num534 == 20548145753555049L)
				{
					char c105 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c105 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "UserSessionId";
							return true;
						}
					}
				}
				break;
			}
			case 32088649863463001uL:
			{
				ulong num525 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num525 != 29555379367379026L)
				{
					break;
				}
				ulong num526 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num526 == 30962724186423411L)
				{
					char c101 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c101 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "YourRevisions";
							return true;
						}
					}
				}
				break;
			}
			case 32651548277211209uL:
			{
				ulong num517 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num517 != 22518461999677545L)
				{
					break;
				}
				ulong num518 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num518 == 20548089919176801L)
				{
					char c97 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c97 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "InitialParaId";
							return true;
						}
					}
				}
				break;
			}
			case 34058828671811657uL:
			{
				ulong num509 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num509 != 32088594028101742L)
				{
					break;
				}
				ulong num510 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num510 == 32933049023725679L)
				{
					char c92 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (c92 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "IsSynchronous";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 14:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18859257238782032uL:
			{
				ulong num461 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num461 != 28429470871191663L)
				{
					break;
				}
				ulong num462 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num462 == 28429333432631416L)
				{
					uint num463 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num463 == 7602296)
						{
							_commonStringMatchingHitCounter++;
							result = "PreContextText";
							return true;
						}
					}
				}
				break;
			}
			case 27303562373562448uL:
			{
				ulong num464 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num464 != 31525614010892391L)
				{
					break;
				}
				ulong num465 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num465 == 28147970122252392L)
				{
					uint num466 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num466 == 7864421)
						{
							_commonStringMatchingHitCounter++;
							result = "ParagraphIndex";
							return true;
						}
					}
				}
				break;
			}
			case 27866512327901254uL:
			{
				ulong num491 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num491 != 27303562372710501L)
				{
					break;
				}
				ulong num492 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num492 == 31244160509083758L)
				{
					uint num493 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num493 == 7143538)
						{
							_commonStringMatchingHitCounter++;
							result = "ForceTransform";
							return true;
						}
					}
				}
				break;
			}
			case 28429466575372354uL:
			{
				ulong num479 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num479 != 29555379367379026L)
				{
					break;
				}
				ulong num480 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num480 == 30962724186423411L)
				{
					uint num481 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num481 == 6553673)
						{
							_commonStringMatchingHitCounter++;
							result = "BaseRevisionId";
							return true;
						}
					}
				}
				break;
			}
			case 28429470871584833uL:
			{
				ulong num485 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num485 != 28429470871322733L)
				{
					break;
				}
				ulong num486 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num486 == 30399714102214756L)
				{
					uint num487 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num487 == 6619253)
						{
							_commonStringMatchingHitCounter++;
							result = "AttemptedValue";
							return true;
						}
					}
				}
				break;
			}
			case 28992412234088525uL:
			{
				ulong num500 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num500 != 28429324841648229L)
				{
					break;
				}
				ulong num501 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num501 == 29555366482739318L)
				{
					uint num502 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num502 == 7209071)
						{
							_commonStringMatchingHitCounter++;
							result = "MergedRevision";
							return true;
						}
					}
				}
				break;
			}
			case 29273754067730505uL:
			{
				ulong num467 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num467 != 29555370778427509L)
				{
					break;
				}
				ulong num468 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num468 == 31244014479409262L)
				{
					uint num469 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num469 == 7209079)
						{
							_commonStringMatchingHitCounter++;
							result = "IsShuttingDown";
							return true;
						}
					}
				}
				break;
			}
			case 29555306353131604uL:
			{
				ulong num497 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num497 != 33214481048928370L)
				{
					break;
				}
				ulong num498 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num498 == 31244173393985641L)
				{
					uint num499 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num499 == 7536750)
						{
							_commonStringMatchingHitCounter++;
							result = "TheirRevisions";
							return true;
						}
					}
				}
				break;
			}
			case 30118247716159554uL:
			{
				ulong num476 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num476 != 28429329137401973L)
				{
					break;
				}
				ulong num477 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num477 == 32088581144445042L)
				{
					uint num478 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num478 == 6553673)
						{
							_commonStringMatchingHitCounter++;
							result = "BackupServerId";
							return true;
						}
					}
				}
				break;
			}
			case 30962560978321481uL:
			{
				ulong num503 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num503 != 32651586931327091L)
				{
					break;
				}
				ulong num504 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num504 == 29555370777313345L)
				{
					uint num505 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num505 == 7209071)
						{
							_commonStringMatchingHitCounter++;
							result = "IsInsertAction";
							return true;
						}
					}
				}
				break;
			}
			case 31244010185228361uL:
			{
				ulong num488 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num488 != 29273895801782369L)
				{
					break;
				}
				ulong num489 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num489 == 27584964336943215L)
				{
					uint num490 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num490 == 6619244)
						{
							_commonStringMatchingHitCounter++;
							result = "IsCoauthorable";
							return true;
						}
					}
				}
				break;
			}
			case 31244199163723856uL:
			{
				ulong num473 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num473 != 28992395054481510L)
				{
					break;
				}
				ulong num474 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num474 == 29555314943459397L)
				{
					uint num475 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num475 == 6619246)
						{
							_commonStringMatchingHitCounter++;
							result = "ProofingEngine";
							return true;
						}
					}
				}
				break;
			}
			case 31525678435598419uL:
			{
				ulong num506 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num506 != 32370120545402991L)
				{
					break;
				}
				ulong num507 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num507 == 27303545193955410L)
				{
					uint num508 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num508 == 6619245)
						{
							_commonStringMatchingHitCounter++;
							result = "SupportsRename";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144248405uL:
			{
				ulong num494 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num494 != 29555370777313345L)
				{
					break;
				}
				ulong num495 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num495 == 34058832966451311L)
				{
					uint num496 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num496 == 6619248)
						{
							_commonStringMatchingHitCounter++;
							result = "UserActionType";
							return true;
						}
					}
				}
				break;
			}
			case 32651591226032208uL:
			{
				ulong num482 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num482 != 29555216158556261L)
				{
					break;
				}
				ulong num483 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num483 == 32088649863790691L)
				{
					uint num484 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num484 == 7536741)
						{
							_commonStringMatchingHitCounter++;
							result = "PastedPictures";
							return true;
						}
					}
				}
				break;
			}
			case 32933049023332435uL:
			{
				ulong num470 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num470 != 27303373395198060L)
				{
					break;
				}
				ulong num471 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num471 == 33214386561351785L)
				{
					uint num472 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num472 == 7471205)
						{
							_commonStringMatchingHitCounter++;
							result = "ShouldFailOver";
							return true;
						}
					}
				}
				break;
			}
			case 32933070497841217uL:
			{
				ulong num458 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num458 != 27303416345395297L)
				{
					break;
				}
				ulong num459 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num459 == 32651406542700647L)
				{
					uint num460 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num460 == 7077997)
						{
							_commonStringMatchingHitCounter++;
							result = "ActualPageHtml";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 15:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303570963497028uL:
			{
				ulong num455 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num455 != 22518449115889749L)
				{
					break;
				}
				ulong num456 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num456 != 32933070497841257L)
				{
					break;
				}
				uint num457 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num457 == 6619250)
				{
					char c91 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c91 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "DataUriPictures";
							return true;
						}
					}
				}
				break;
			}
			case 28147987304611927uL:
			{
				ulong num434 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num434 != 32088581144051791L)
				{
					break;
				}
				ulong num435 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num435 != 31244173394051169L)
				{
					break;
				}
				uint num436 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num436 == 4784238)
				{
					char c84 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c84 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "WordOperationId";
							return true;
						}
					}
				}
				break;
			}
			case 28429415035764816uL:
			{
				ulong num418 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num418 != 24488816901619785L)
				{
					break;
				}
				ulong num419 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num419 != 20266645007368297L)
				{
					break;
				}
				uint num420 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num420 == 7602281)
				{
					char c78 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c78 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "PageIdsWithHits";
							return true;
						}
					}
				}
				break;
			}
			case 28429423626420291uL:
			{
				ulong num449 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num449 != 30962569568321646L)
				{
					break;
				}
				ulong num450 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num450 != 28429436512043119L)
				{
					break;
				}
				uint num451 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num451 == 6750308)
				{
					char c89 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c89 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "ClientKnowledge";
							return true;
						}
					}
				}
				break;
			}
			case 29555302057967698uL:
			{
				ulong num437 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num437 != 32651522506817650L)
				{
					break;
				}
				ulong num438 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num438 != 32370124839977027L)
				{
					break;
				}
				uint num439 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num439 == 6619252)
				{
					char c85 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c85 == 'r')
						{
							_commonStringMatchingHitCounter++;
							result = "RedirectCluster";
							return true;
						}
					}
				}
				break;
			}
			case 29555379367379026uL:
			{
				ulong num440 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num440 != 30962724186423411L)
				{
					break;
				}
				ulong num441 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num441 != 32933057613070418L)
				{
					break;
				}
				uint num442 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num442 == 7536741)
				{
					char c86 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c86 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "RevisionRequest";
							return true;
						}
					}
				}
				break;
			}
			case 30118247716159554uL:
			{
				ulong num452 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num452 != 28429329137401973L)
				{
					break;
				}
				ulong num453 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num453 != 31244173393985651L)
				{
					break;
				}
				uint num454 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num454 == 4784238)
				{
					char c90 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c90 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "BackupSessionId";
							return true;
						}
					}
				}
				break;
			}
			case 30399778528428097uL:
			{
				ulong num428 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num428 != 32651513916751977L)
				{
					break;
				}
				ulong num429 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num429 != 21674045660397673L)
				{
					break;
				}
				uint num430 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num430 == 6553711)
				{
					char c82 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c82 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "ApplicationMode";
							return true;
						}
					}
				}
				break;
			}
			case 30962664057471047uL:
			{
				ulong num443 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num443 != 27303506538004596L)
				{
					break;
				}
				ulong num444 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num444 != 27866447900377188L)
				{
					break;
				}
				uint num445 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num445 == 7536741)
				{
					char c87 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c87 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "GrantReadAccess";
							return true;
						}
					}
				}
				break;
			}
			case 32370111954878534uL:
			{
				ulong num425 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num425 != 29555336416526452L)
				{
					break;
				}
				ulong num426 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num426 != 30962560977404004L)
				{
					break;
				}
				uint num427 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num427 == 6619236)
				{
					char c81 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c81 == 'x')
						{
							_commonStringMatchingHitCounter++;
							result = "FirstSlideIndex";
							return true;
						}
					}
				}
				break;
			}
			case 32651569752113219uL:
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)))))
				{
				case 21674071430135909uL:
				{
					ulong num423 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					if (num423 != 28429470871519329L)
					{
						break;
					}
					uint num424 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					if (num424 == 4784242)
					{
						char c80 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
						checked
						{
							if (c80 == 'd')
							{
								_commonStringMatchingHitCounter++;
								result = "ContentMasterId";
								return true;
							}
						}
					}
					break;
				}
				case 32651522506555506uL:
				{
					ulong num421 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
					if (num421 != 32370111954616406L)
					{
						break;
					}
					uint num422 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					if (num422 == 7274601)
					{
						char c79 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
						checked
						{
							if (c79 == 'n')
							{
								_commonStringMatchingHitCounter++;
								result = "ContractVersion";
								return true;
							}
						}
					}
					break;
				}
				}
				break;
			case 32651591226949712uL:
			{
				ulong num446 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num446 != 32651569752113219L)
				{
					break;
				}
				ulong num447 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num447 != 23644396267765861L)
				{
					break;
				}
				uint num448 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num448 == 7864421)
				{
					char c88 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c88 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "PostContextText";
							return true;
						}
					}
				}
				break;
			}
			case 32932997484183620uL:
			{
				ulong num431 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num431 != 32651569751457901L)
				{
					break;
				}
				ulong num432 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num432 != 32651569752113219L)
				{
					break;
				}
				uint num433 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num433 == 7209061)
				{
					char c83 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c83 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "DocumentContent";
							return true;
						}
					}
				}
				break;
			}
			case 32933057613070418uL:
			{
				ulong num415 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num415 != 19140796640067685L)
				{
					break;
				}
				ulong num416 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num416 != 20266636416516201L)
				{
					break;
				}
				uint num417 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num417 == 7143540)
				{
					char c77 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)14 * (nint)2)));
					checked
					{
						if (c77 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "RequestDiffHtml";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 16:
			switch ((ulong)(*(long*)charPtr))
			{
			case 14355563122196585uL:
			{
				ulong num409 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num409 != 32932928760905782L)
				{
					break;
				}
				ulong num410 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num410 == 32088572554313826L)
				{
					ulong num411 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num411 == 32088581143134313L)
						{
							_commonStringMatchingHitCounter++;
							result = "isO365Subscriber";
							return true;
						}
					}
				}
				break;
			}
			case 21673998416085074uL:
			{
				ulong num385 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num385 != 29555319237705825L)
				{
					break;
				}
				ulong num386 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num386 == 28147811210297454L)
				{
					ulong num387 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num387 == 32651569751720008L)
						{
							_commonStringMatchingHitCounter++;
							result = "RtcMachineIdHint";
							return true;
						}
					}
				}
				break;
			}
			case 28429423626420291uL:
			{
				ulong num400 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num400 != 31525476572069998L)
				{
					break;
				}
				ulong num401 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num401 == 32088581142347888L)
				{
					ulong num402 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num402 == 30962724186423411L)
						{
							_commonStringMatchingHitCounter++;
							result = "ClientAppVersion";
							return true;
						}
					}
				}
				break;
			}
			case 28429427920732239uL:
			{
				ulong num397 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num397 != 27303364806312035L)
				{
					break;
				}
				ulong num398 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num398 == 30399580958949492L)
				{
					ulong num399 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num399 == 28147811210100847L)
						{
							_commonStringMatchingHitCounter++;
							result = "ObjectDataBlobId";
							return true;
						}
					}
				}
				break;
			}
			case 28429453691977797uL:
			{
				ulong num412 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num412 != 28147931470364771L)
				{
					break;
				}
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)))))
				{
				case 28429415035764816uL:
				{
					ulong num414 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num414 == 30399765643788360L)
						{
							_commonStringMatchingHitCounter++;
							result = "ExpectedPageHtml";
							return true;
						}
						break;
					}
				}
				case 28429470870339660uL:
				{
					ulong num413 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num413 == 28147811211280499L)
						{
							_commonStringMatchingHitCounter++;
							result = "ExpectedLatestId";
							return true;
						}
						break;
					}
				}
				}
				break;
			}
			case 28429470870339660uL:
			{
				ulong num391 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num391 != 28429324842696819L)
				{
					break;
				}
				ulong num392 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num392 == 29555366482739318L)
				{
					ulong num393 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num393 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "LatestRevisionId";
							return true;
						}
					}
				}
				break;
			}
			case 30681086001610825uL:
			{
				ulong num403 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num403 != 19703682168193121L)
				{
					break;
				}
				ulong num404 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num404 == 22518466295562354L)
				{
					ulong num405 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num405 == 28429470871519329L)
						{
							_commonStringMatchingHitCounter++;
							result = "IsImageFromPaste";
							return true;
						}
					}
				}
				break;
			}
			case 30681249210105946uL:
			{
				ulong num388 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num388 != 30399653973590117L)
				{
					break;
				}
				ulong num389 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num389 == 24488756772077673L)
				{
					ulong num390 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num390 == 29273895800668265L)
						{
							_commonStringMatchingHitCounter++;
							result = "ZoomedSlideWidth";
							return true;
						}
					}
				}
				break;
			}
			case 30962664057471047uL:
			{
				ulong num406 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num406 != 29555362186592372L)
				{
					break;
				}
				ulong num407 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num407 == 27866301873848436L)
				{
					ulong num408 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num408 == 32370116249583715L)
						{
							_commonStringMatchingHitCounter++;
							result = "GrantWriteAccess";
							return true;
						}
					}
				}
				break;
			}
			case 32651569752113219uL:
			{
				ulong num394 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num394 != 18859321663029349L)
				{
					break;
				}
				ulong num395 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num395 == 32088645568430191L)
				{
					ulong num396 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num396 == 28147811210756207L)
						{
							_commonStringMatchingHitCounter++;
							result = "ContentControlId";
							return true;
						}
					}
				}
				break;
			}
			case 32651612701130830uL:
			{
				ulong num382 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num382 != 28429415035764816L)
				{
					break;
				}
				ulong num383 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num383 == 28429329137336404L)
				{
					ulong num384 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					checked
					{
						if (num384 == 29273822787141729L)
						{
							_commonStringMatchingHitCounter++;
							result = "NextPageToSearch";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 17:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18859317367210071uL:
			{
				ulong num376 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num376 != 28992395053957224L)
				{
					break;
				}
				ulong num377 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num377 != 29836781328400485L)
				{
					break;
				}
				ulong num378 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num378 == 28429470870470757L)
				{
					char c75 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c75 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "WasChangeRejected";
							return true;
						}
					}
				}
				break;
			}
			case 22518470590136397uL:
			{
				ulong num358 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num358 != 28992339220496481L)
				{
					break;
				}
				ulong num359 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num359 != 29273878620602482L)
				{
					break;
				}
				ulong num360 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num360 == 30962749956620355L)
				{
					char c69 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c69 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "MinParagraphCount";
							return true;
						}
					}
				}
				break;
			}
			case 28429462280405072uL:
			{
				ulong num379 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num379 != 28429329137664110L)
				{
					break;
				}
				ulong num380 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num380 != 31244173394051171L)
				{
					break;
				}
				ulong num381 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num381 == 30681189078401134L)
				{
					char c76 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c76 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "ParentSectionName";
							return true;
						}
					}
				}
				break;
			}
			case 28429470870339660uL:
			{
				ulong num370 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num370 != 28429324842696819L)
				{
					break;
				}
				ulong num371 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num371 != 29555366482739318L)
				{
					break;
				}
				ulong num372 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num372 == 28147811210887279L)
				{
					char c73 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c73 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "LatestRevisionIds";
							return true;
						}
					}
				}
				break;
			}
			case 29555362187509837uL:
			{
				ulong num361 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num361 != 32088443705294964L)
				{
					break;
				}
				ulong num362 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num362 != 23081437723820146L)
				{
					break;
				}
				ulong num363 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num363 == 32088624093724773L)
				{
					char c70 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c70 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "MeritsErrorReport";
							return true;
						}
					}
				}
				break;
			}
			case 29555366482477124uL:
			{
				ulong num364 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num364 != 23081377593622642L)
				{
					break;
				}
				ulong num365 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num365 != 32370073301024869L)
				{
					break;
				}
				ulong num366 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num366 == 20548145753555049L)
				{
					char c71 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c71 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "DesiredRevisionId";
							return true;
						}
					}
				}
				break;
			}
			case 30681249210105946uL:
			{
				ulong num373 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num373 != 30399653973590117L)
				{
					break;
				}
				ulong num374 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num374 != 20266632121417833L)
				{
					break;
				}
				ulong num375 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num375 == 29273839966421093L)
				{
					char c74 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c74 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "ZoomedSlideHeight";
							return true;
						}
					}
				}
				break;
			}
			case 30962664057471047uL:
			{
				ulong num355 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num355 != 33214481048928372L)
				{
					break;
				}
				ulong num356 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num356 != 18296384593920105L)
				{
					break;
				}
				ulong num357 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num357 == 32370056119910499L)
				{
					char c68 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c68 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "GrantReviewAccess";
							return true;
						}
					}
				}
				break;
			}
			case 31525614010892359uL:
			{
				ulong num367 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num367 != 27303506537218152L)
				{
					break;
				}
				ulong num368 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num368 != 28429462281715828L)
				{
					break;
				}
				ulong num369 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num369 == 28147974417547379L)
				{
					char c72 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c72 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "GraphFeaturesNode";
							return true;
						}
					}
				}
				break;
			}
			case 33214481051025488uL:
			{
				ulong num352 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num352 != 20266709430894697L)
				{
					break;
				}
				ulong num353 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num353 != 21674037070332020L)
				{
					break;
				}
				ulong num354 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num354 == 30399748462739567L)
				{
					char c67 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (c67 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "PreviewHtmlMobile";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 18:
			switch ((ulong)(*(long*)charPtr))
			{
			case 19140796639150151uL:
			{
				ulong num320 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num320 != 30681274979123311L)
				{
					break;
				}
				ulong num321 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num321 != 19422271616450661L)
				{
					break;
				}
				ulong num322 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num322 == 29555233338425454L)
				{
					uint num323 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num323 == 6619245)
						{
							_commonStringMatchingHitCounter++;
							result = "GetDocumentEndTime";
							return true;
						}
					}
				}
				break;
			}
			case 27303416345854025uL:
			{
				ulong num332 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num332 != 32651406542700647L)
				{
					break;
				}
				ulong num333 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num333 != 28147794030887021L)
				{
					break;
				}
				ulong num334 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num334 == 27584964337074281L)
				{
					uint num335 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num335 == 6619244)
						{
							_commonStringMatchingHitCounter++;
							result = "IsPageHtmlEditable";
							return true;
						}
					}
				}
				break;
			}
			case 28429436511125574uL:
			{
				ulong num324 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num324 != 32088581144379473L)
				{
					break;
				}
				ulong num325 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num325 != 28992373578203257L)
				{
					break;
				}
				ulong num326 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num326 == 32933070497710190L)
				{
					uint num327 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num327 == 6619250)
						{
							_commonStringMatchingHitCounter++;
							result = "FileQuerySignature";
							return true;
						}
					}
				}
				break;
			}
			case 28429462280405072uL:
			{
				ulong num312 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num312 != 31244057429934190L)
				{
					break;
				}
				ulong num313 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num313 != 31244143328297076L)
				{
					break;
				}
				ulong num314 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num314 == 27303407755395183L)
				{
					uint num315 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num315 == 6619245)
						{
							_commonStringMatchingHitCounter++;
							result = "ParentNotebookName";
							return true;
						}
					}
				}
				break;
			}
			case 28429479460274259uL:
			{
				ulong num336 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num336 != 31244014479933524L)
				{
					break;
				}
				ulong num337 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num337 != 28429324842958947L)
				{
					break;
				}
				ulong num338 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num338 == 30962724186882163L)
				{
					uint num339 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num339 == 6619251)
						{
							_commonStringMatchingHitCounter++;
							result = "SaveToDocxResponse";
							return true;
						}
					}
				}
				break;
			}
			case 29555293468688461uL:
			{
				ulong num340 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num340 != 29555241928425580L)
				{
					break;
				}
				ulong num341 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num341 != 31244203459018853L)
				{
					break;
				}
				ulong num342 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num342 == 30962560978387058L)
				{
					uint num343 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num343 == 7274598)
						{
							_commonStringMatchingHitCounter++;
							result = "MobileViewportInfo";
							return true;
						}
					}
				}
				break;
			}
			case 30399761347838019uL:
			{
				ulong num316 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num316 != 27303502245003349L)
				{
					break;
				}
				ulong num317 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num317 != 28429324841713780L)
				{
					break;
				}
				ulong num318 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num318 == 32370056121090161L)
				{
					uint num319 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num319 == 7536756)
						{
							_commonStringMatchingHitCounter++;
							result = "CellUpdateRequests";
							return true;
						}
					}
				}
				break;
			}
			case 32088645569085509uL:
			{
				ulong num328 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num328 != 32088636975808609L)
				{
					break;
				}
				ulong num329 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num329 != 27303381986050159L)
				{
					break;
				}
				ulong num330 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num330 == 29555336417640558L)
				{
					uint num331 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num331 == 6750318)
						{
							_commonStringMatchingHitCounter++;
							result = "ExtraErrorHandling";
							return true;
						}
					}
				}
				break;
			}
			case 32933057612939329uL:
			{
				ulong num308 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num308 != 21392532029177961L)
				{
					break;
				}
				ulong num309 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num309 != 19422232961024111L)
				{
					break;
				}
				ulong num310 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num310 == 29555233338425454L)
				{
					uint num311 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num311 == 6619245)
						{
							_commonStringMatchingHitCounter++;
							result = "AcquireLockEndTime";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 19:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303562373562448uL:
			{
				ulong num276 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num276 != 31525614010892391L)
				{
					break;
				}
				ulong num277 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num277 != 32088624090972264L)
				{
					break;
				}
				ulong num278 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num278 != 32651595520999533L)
				{
					break;
				}
				uint num279 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num279 == 7209065)
				{
					char c59 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c59 == 'g')
						{
							_commonStringMatchingHitCounter++;
							result = "ParagraphFormatting";
							return true;
						}
					}
				}
				break;
			}
			case 28429466576224329uL:
			{
				ulong num280 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num280 != 28147931470364786L)
				{
					break;
				}
				ulong num281 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num281 != 32651569752113219L)
				{
					break;
				}
				ulong num282 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num282 != 20548171523293285L)
				{
					break;
				}
				uint num283 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num283 == 6684782)
				{
					char c60 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c60 == 'o')
						{
							_commonStringMatchingHitCounter++;
							result = "InsertedContentInfo";
							return true;
						}
					}
				}
				break;
			}
			case 29555289174179905uL:
			{
				ulong num300 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num300 != 30399718397902956L)
				{
					break;
				}
				ulong num301 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num301 != 30399748460904549L)
				{
					break;
				}
				ulong num302 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num302 != 27866447900377189L)
				{
					break;
				}
				uint num303 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num303 == 7536741)
				{
					char c65 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c65 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "AvailableFileAccess";
							return true;
						}
					}
				}
				break;
			}
			case 30118316435898436uL:
			{
				ulong num304 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num304 != 24207329040728180L)
				{
					break;
				}
				ulong num305 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num305 != 31525708499320937L)
				{
					break;
				}
				ulong num306 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num306 != 20548171523555439L)
				{
					break;
				}
				uint num307 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num307 == 6684782)
				{
					char c66 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c66 == 'o')
						{
							_commonStringMatchingHitCounter++;
							result = "DesktopViewportInfo";
							return true;
						}
					}
				}
				break;
			}
			case 30399722693722185uL:
			{
				ulong num292 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num292 != 28147931469316213L)
				{
					break;
				}
				ulong num293 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num293 != 32651548276555845L)
				{
					break;
				}
				ulong num294 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num294 != 28147948649709651L)
				{
					break;
				}
				uint num295 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num295 == 4784229)
				{
					char c63 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c63 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "IncludedEditSlideId";
							return true;
						}
					}
				}
				break;
			}
			case 31244010185228361uL:
			{
				ulong num284 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num284 != 29273895801782369L)
				{
					break;
				}
				ulong num285 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num285 != 30962698417209455L)
				{
					break;
				}
				ulong num286 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num286 != 20829646497054823L)
				{
					break;
				}
				uint num287 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num287 == 6881391)
				{
					char c61 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c61 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "IsCoauthoringAtJoin";
							return true;
						}
					}
				}
				break;
			}
			case 32651591226032204uL:
			{
				ulong num288 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num288 != 28429479460274259L)
				{
					break;
				}
				ulong num289 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num289 != 33214481048928356L)
				{
					break;
				}
				ulong num290 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num290 != 31244173393985641L)
				{
					break;
				}
				uint num291 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num291 == 4784238)
				{
					char c62 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c62 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "LastSavedRevisionId";
							return true;
						}
					}
				}
				break;
			}
			case 33214519705534531uL:
			{
				ulong num296 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num296 != 29555366483329125L)
				{
					break;
				}
				ulong num297 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num297 != 29555164619604079L)
				{
					break;
				}
				ulong num298 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num298 != 32651522506817650L)
				{
					break;
				}
				uint num299 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num299 == 7274601)
				{
					char c64 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c64 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "ConversionDirection";
							return true;
						}
					}
				}
				break;
			}
			case 33214536884748371uL:
			{
				ulong num272 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num272 != 28429324842565733L)
				{
					break;
				}
				ulong num273 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num273 != 30962724186882163L)
				{
					break;
				}
				ulong num274 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num274 != 32651453787340915L)
				{
					break;
				}
				uint num275 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num275 == 7471201)
				{
					char c58 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)18 * (nint)2)));
					checked
					{
						if (c58 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "ServerResponseStart";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 20:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18859257238847573uL:
			{
				ulong num248 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num248 != 28429470871191663L)
				{
					break;
				}
				ulong num249 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num249 != 27303575259709560L)
				{
					break;
				}
				ulong num250 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num250 == 32370056118796396L)
				{
					ulong num251 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num251 == 32370120545009781L)
						{
							_commonStringMatchingHitCounter++;
							result = "UseContextualResults";
							return true;
						}
					}
				}
				break;
			}
			case 19140796639150151uL:
			{
				ulong num260 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num260 != 30681274979123311L)
				{
					break;
				}
				ulong num261 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num261 != 23362921290399845L)
				{
					break;
				}
				ulong num262 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num262 == 32651586931064948L)
				{
					ulong num263 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num263 == 28429440806092884L)
						{
							_commonStringMatchingHitCounter++;
							result = "GetDocumentStartTime";
							return true;
						}
					}
				}
				break;
			}
			case 23362921289809991uL:
			{
				ulong num252 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num252 != 28429402151387244L)
				{
					break;
				}
				ulong num253 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num253 != 31807106165375091L)
				{
					break;
				}
				ulong num254 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num254 == 32651591226294389L)
				{
					ulong num255 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num255 == 28429453692043348L)
						{
							_commonStringMatchingHitCounter++;
							result = "GetSlidesRequestType";
							return true;
						}
					}
				}
				break;
			}
			case 27303497949970508uL:
			{
				ulong num237 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num237 != 27585024463405164L)
				{
					break;
				}
				switch ((ulong)(*(long*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)))))
				{
				case 18859321662898273uL:
				{
					ulong num242 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					if (num242 == 32651591227342956L)
					{
						ulong num243 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
						checked
						{
							if (num243 == 28147811211149413L)
							{
								_commonStringMatchingHitCounter++;
								result = "LocalCobaltClusterId";
								return true;
							}
						}
					}
					break;
				}
				case 21674071430004833uL:
				{
					ulong num240 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					if (num240 == 29555319237705825L)
					{
						ulong num241 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
						checked
						{
							if (num241 == 28147811210297454L)
							{
								_commonStringMatchingHitCounter++;
								result = "LocalCobaltMachineId";
								return true;
							}
						}
					}
					break;
				}
				case 23362921290268769uL:
				{
					ulong num238 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
					if (num238 == 29555366483394661L)
					{
						ulong num239 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
						checked
						{
							if (num239 == 28147811210887279L)
							{
								_commonStringMatchingHitCounter++;
								result = "LocalCobaltSessionId";
								return true;
							}
						}
					}
					break;
				}
				}
				break;
			}
			case 28710881423654992uL:
			{
				ulong num264 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num264 != 29273822787272805L)
				{
					break;
				}
				ulong num265 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num265 != 28147948649709651L)
				{
					break;
				}
				ulong num266 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num266 == 23081240152834149L)
				{
					ulong num267 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num267 == 28429415036616801L)
						{
							_commonStringMatchingHitCounter++;
							result = "PrefetchSlideIDRange";
							return true;
						}
					}
				}
				break;
			}
			case 29555297762738263uL:
			{
				ulong num268 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num268 != 27303545191858281L)
				{
					break;
				}
				ulong num269 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num269 != 28147931469840482L)
				{
					break;
				}
				ulong num270 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num270 == 32933057613070418L)
				{
					ulong num271 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num271 == 32370120545468517L)
						{
							_commonStringMatchingHitCounter++;
							result = "WaciiEnabledRequests";
							return true;
						}
					}
				}
				break;
			}
			case 32370116249583699uL:
			{
				ulong num244 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num244 != 23362895520661609L)
				{
					break;
				}
				ulong num245 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num245 != 32651586931064948L)
				{
					break;
				}
				ulong num246 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num246 == 31244160508756041L)
				{
					ulong num247 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num247 == 30962724187078730L)
						{
							_commonStringMatchingHitCounter++;
							result = "SessionStartInfoJson";
							return true;
						}
					}
				}
				break;
			}
			case 32933057612939329uL:
			{
				ulong num256 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num256 != 21392532029177961L)
				{
					break;
				}
				ulong num257 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num257 != 23362882634973295L)
				{
					break;
				}
				ulong num258 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num258 == 32651586931064948L)
				{
					ulong num259 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num259 == 28429440806092884L)
						{
							_commonStringMatchingHitCounter++;
							result = "AcquireLockStartTime";
							return true;
						}
					}
				}
				break;
			}
			case 33214536884748371uL:
			{
				ulong num233 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num233 != 27303416345788517L)
				{
					break;
				}
				ulong num234 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num234 != 32651453787340903L)
				{
					break;
				}
				ulong num235 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num235 == 23644391972536417L)
				{
					ulong num236 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
					checked
					{
						if (num236 == 28429397855895666L)
						{
							_commonStringMatchingHitCounter++;
							result = "ServerPageStatsTrace";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 21:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18859257238782032uL:
			{
				ulong num225 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num225 != 28429479461126255L)
				{
					break;
				}
				ulong num226 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num226 != 31244173393985650L)
				{
					break;
				}
				ulong num227 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num227 != 32651513915310190L)
				{
					break;
				}
				ulong num228 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num228 == 33777431002480744L)
				{
					char c56 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (c56 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "PreConversionMathText";
							return true;
						}
					}
				}
				break;
			}
			case 28429466575372354uL:
			{
				ulong num229 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num229 != 22799898322600004L)
				{
					break;
				}
				ulong num230 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num230 != 34058961814880373L)
				{
					break;
				}
				ulong num231 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num231 != 30962689826685011L)
				{
					break;
				}
				ulong num232 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num232 == 32088649863790689L)
				{
					char c57 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (c57 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "BaseDocQuerySignature";
							return true;
						}
					}
				}
				break;
			}
			case 32651574047080530uL:
			{
				ulong num221 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num221 != 28429427920732239L)
				{
					break;
				}
				ulong num222 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num222 != 28429264713154659L)
				{
					break;
				}
				ulong num223 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num223 != 29555362187378803L)
				{
					break;
				}
				ulong num224 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num224 == 32088624093986928L)
				{
					char c55 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (c55 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "RootObjectDescriptors";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 22:
			switch ((ulong)(*(long*)charPtr))
			{
			case 30399722693722185uL:
			{
				ulong num211 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num211 != 28147931469316213L)
				{
					break;
				}
				ulong num212 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num212 != 32651548276555845L)
				{
					break;
				}
				ulong num213 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num213 != 28147948649709651L)
				{
					break;
				}
				ulong num214 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num214 == 28147970122252389L)
				{
					uint num215 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num215 == 7864421)
						{
							_commonStringMatchingHitCounter++;
							result = "IncludedEditSlideIndex";
							return true;
						}
					}
				}
				break;
			}
			case 31525648370171987uL:
			{
				ulong num216 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num216 != 28429415035764816L)
				{
					break;
				}
				ulong num217 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num217 != 30399765643788360L)
				{
					break;
				}
				ulong num218 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num218 != 28429324842303561L)
				{
					break;
				}
				ulong num219 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num219 == 30962724186882163L)
				{
					uint num220 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num220 == 6619251)
						{
							_commonStringMatchingHitCounter++;
							result = "SkipPageHtmlInResponse";
							return true;
						}
					}
				}
				break;
			}
			case 32651513917079619uL:
			{
				ulong num206 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num206 != 28429462280863828L)
				{
					break;
				}
				ulong num207 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num207 != 29555164618948705L)
				{
					break;
				}
				ulong num208 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num208 != 33214523999715443L)
				{
					break;
				}
				ulong num209 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num209 == 23925892718919781L)
				{
					uint num210 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num210 == 6881394)
						{
							_commonStringMatchingHitCounter++;
							result = "ChatThreadDiscoveryUri";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 23:
			switch ((ulong)(*(long*)charPtr))
			{
			case 18859334547079250uL:
			{
				ulong num196 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num196 != 23362886930530405L)
				{
					break;
				}
				ulong num197 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num197 != 27303562374479988L)
				{
					break;
				}
				ulong num198 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num198 != 32088443704377447L)
				{
					break;
				}
				ulong num199 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num199 != 18859313073160306L)
				{
					break;
				}
				uint num200 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num200 == 6553711)
				{
					char c53 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c53 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "RawCellStorageErrorCode";
							return true;
						}
					}
				}
				break;
			}
			case 27303536604020804uL:
			{
				ulong num191 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num191 != 23081377593622649L)
				{
					break;
				}
				ulong num192 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num192 != 32370073301024869L)
				{
					break;
				}
				ulong num193 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num193 != 23081420543950953L)
				{
					break;
				}
				ulong num194 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num194 != 31244203458756709L)
				{
					break;
				}
				uint num195 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num195 == 7536750)
				{
					char c52 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c52 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "DelayedRevisionResponse";
							return true;
						}
					}
				}
				break;
			}
			case 28429342022500425uL:
			{
				ulong num181 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num181 != 31244173393985650L)
				{
					break;
				}
				ulong num182 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num182 != 32370073298010222L)
				{
					break;
				}
				ulong num183 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num183 != 34058961815535732L)
				{
					break;
				}
				ulong num184 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num184 != 27584964336681029L)
				{
					break;
				}
				uint num185 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num185 == 6619244)
				{
					char c50 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c50 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "IsVersionHistoryEnabled";
							return true;
						}
					}
				}
				break;
			}
			case 29555379367379026uL:
			{
				ulong num201 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num201 != 30962724186423411L)
				{
					break;
				}
				ulong num202 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num202 != 31244083198689353L)
				{
					break;
				}
				ulong num203 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num203 != 28429432215633997L)
				{
					break;
				}
				ulong num204 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num204 != 32088636978954307L)
				{
					break;
				}
				uint num205 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num205 == 7209061)
				{
					char c54 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c54 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "RevisionIdToMakeCurrent";
							return true;
						}
					}
				}
				break;
			}
			case 30399761347838019uL:
			{
				ulong num186 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num186 != 31244083198689353L)
				{
					break;
				}
				ulong num187 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num187 != 21392570683293776L)
				{
					break;
				}
				ulong num188 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num188 != 23081446314016865L)
				{
					break;
				}
				ulong num189 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num189 != 32370073301024869L)
				{
					break;
				}
				uint num190 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num190 == 7274601)
				{
					char c51 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c51 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "CellIdToPinLastRevision";
							return true;
						}
					}
				}
				break;
			}
			case 31525678435598419uL:
			{
				ulong num176 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num176 != 32370120545402991L)
				{
					break;
				}
				ulong num177 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num177 != 30399714103197778L)
				{
					break;
				}
				ulong num178 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num178 != 28429440806092916L)
				{
					break;
				}
				ulong num179 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num179 != 30962664056815683L)
				{
					break;
				}
				uint num180 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num180 == 6619246)
				{
					char c49 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c49 == 'l')
						{
							_commonStringMatchingHitCounter++;
							result = "SupportsRealtimeChannel";
							return true;
						}
					}
				}
				break;
			}
			case 32088572553986117uL:
			{
				ulong num171 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num171 != 29555370778165369L)
				{
					break;
				}
				ulong num172 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num172 != 28429329137270895L)
				{
					break;
				}
				ulong num173 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num173 != 31244173393985651L)
				{
					break;
				}
				ulong num174 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num174 != 32088645566660718L)
				{
					break;
				}
				uint num175 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num175 == 7209065)
				{
					char c48 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)22 * (nint)2)));
					checked
					{
						if (c48 == 'g')
						{
							_commonStringMatchingHitCounter++;
							result = "EncryptionSessionString";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 24:
			switch ((ulong)(*(long*)charPtr))
			{
			case 22236995614212178uL:
			{
				ulong num156 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num156 != 31244212046397550L)
				{
					break;
				}
				ulong num157 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num157 != 28429436511125606L)
				{
					break;
				}
				ulong num158 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num158 != 28429445100798023L)
				{
					break;
				}
				ulong num159 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num159 == 29555370777182322L)
				{
					ulong num160 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num160 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "RunOnProfileGenerationId";
							return true;
						}
					}
				}
				break;
			}
			case 28429453691977797uL:
			{
				ulong num161 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num161 != 28147931470364771L)
				{
					break;
				}
				ulong num162 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num162 != 28429470870339660L)
				{
					break;
				}
				ulong num163 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num163 != 28429324842696819L)
				{
					break;
				}
				ulong num164 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num164 == 29555366482739318L)
				{
					ulong num165 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num165 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "ExpectedLatestRevisionId";
							return true;
						}
					}
				}
				break;
			}
			case 29555366482477124uL:
			{
				ulong num166 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num166 != 23081377593622642L)
				{
					break;
				}
				ulong num167 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num167 != 32370073301024869L)
				{
					break;
				}
				ulong num168 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num168 != 20548145753555049L)
				{
					break;
				}
				ulong num169 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num169 == 28429462280536174L)
				{
					ulong num170 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num170 == 32651569751457901L)
						{
							_commonStringMatchingHitCounter++;
							result = "DesiredRevisionIncrement";
							return true;
						}
					}
				}
				break;
			}
			case 33214481051025488uL:
			{
				ulong num151 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num151 != 32370124840173673L)
				{
					break;
				}
				ulong num152 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num152 != 28429470870339660L)
				{
					break;
				}
				ulong num153 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num153 != 28429324842696819L)
				{
					break;
				}
				ulong num154 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num154 == 29555366482739318L)
				{
					ulong num155 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
					checked
					{
						if (num155 == 28147811210887279L)
						{
							_commonStringMatchingHitCounter++;
							result = "PreviousLatestRevisionId";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 25:
			switch ((ulong)(*(long*)charPtr))
			{
			case 19140732215558229uL:
			{
				ulong num136 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num136 != 30681274979123311L)
				{
					break;
				}
				ulong num137 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num137 != 23362921290399845L)
				{
					break;
				}
				ulong num138 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num138 != 29555366483394661L)
				{
					break;
				}
				ulong num139 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num139 != 28429329137270895L)
				{
					break;
				}
				ulong num140 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num140 == 27866473673654386L)
				{
					char c45 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (c45 == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "UseDocumentSessionService";
							return true;
						}
					}
				}
				break;
			}
			case 27585024465633348uL:
			{
				ulong num131 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num131 != 27866516623261798L)
				{
					break;
				}
				ulong num132 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num132 != 24488756773126241L)
				{
					break;
				}
				ulong num133 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num133 != 23362869751185513L)
				{
					break;
				}
				ulong num134 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num134 != 27866512328294511L)
				{
					break;
				}
				ulong num135 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num135 == 31525614008467557L)
				{
					char c44 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (c44 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "DeobfuscateWithSourceMaps";
							return true;
						}
					}
				}
				break;
			}
			case 29273895800471629uL:
			{
				ulong num146 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num146 != 32651612701130836L)
				{
					break;
				}
				ulong num147 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num147 != 22518470590922834L)
				{
					break;
				}
				ulong num148 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num148 != 28429453691388018L)
				{
					break;
				}
				ulong num149 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num149 != 28429423626944626L)
				{
					break;
				}
				ulong num150 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num150 == 32370073298272371L)
				{
					char c47 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (c47 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "MathTextRunPropertiesList";
							return true;
						}
					}
				}
				break;
			}
			case 31525678435598419uL:
			{
				ulong num141 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num141 != 32370120545402991L)
				{
					break;
				}
				ulong num142 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num142 != 28147970124087379L)
				{
					break;
				}
				ulong num143 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num143 != 24488765362667625L)
				{
					break;
				}
				ulong num144 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num144 != 31244010185293925L)
				{
					break;
				}
				ulong num145 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num145 == 30962681237471342L)
				{
					char c46 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (c46 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "SupportsSendingWetContent";
							return true;
						}
					}
				}
				break;
			}
			case 32651591226032204uL:
			{
				ulong num126 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num126 != 31244220638756929L)
				{
					break;
				}
				ulong num127 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num127 != 28429479460274259L)
				{
					break;
				}
				ulong num128 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num128 != 31244212048625733L)
				{
					break;
				}
				ulong num129 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num129 != 31525631188664434L)
				{
					break;
				}
				ulong num130 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num130 == 28429470871453807L)
				{
					char c43 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (c43 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "LastAutoSaveErrorReported";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 26:
			switch ((ulong)(*(long*)charPtr))
			{
			case 29555216159539273uL:
			{
				ulong num120 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num120 != 32088649863790691L)
				{
					break;
				}
				ulong num121 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num121 != 32370038938796133L)
				{
					break;
				}
				ulong num122 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num122 != 27303360510361716L)
				{
					break;
				}
				ulong num123 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num123 != 30399731282935918L)
				{
					break;
				}
				ulong num124 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num124 == 29555370777182316L)
				{
					uint num125 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (num125 == 7209071)
						{
							_commonStringMatchingHitCounter++;
							result = "IsPicturePasteCancellation";
							return true;
						}
					}
				}
				break;
			}
			case 32651569752113219uL:
			{
				ulong num114 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num114 != 20548171523948645L)
				{
					break;
				}
				ulong num115 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num115 != 22518474883727460L)
				{
					break;
				}
				ulong num116 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num116 != 27303399165657193L)
				{
					break;
				}
				ulong num117 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num117 != 28429324842696819L)
				{
					break;
				}
				ulong num118 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num118 == 29555366482739318L)
				{
					uint num119 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
					checked
					{
						if (num119 == 7209071)
						{
							_commonStringMatchingHitCounter++;
							result = "ContextIdToPinLastRevision";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 27:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303497949970508uL:
			{
				ulong num93 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num93 != 27585024463405164L)
				{
					break;
				}
				ulong num94 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num94 != 23362921290268769L)
				{
					break;
				}
				ulong num95 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num95 != 29555366483394661L)
				{
					break;
				}
				ulong num96 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num96 != 27303381985788015L)
				{
					break;
				}
				ulong num97 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num97 != 27866439310508147L)
				{
					break;
				}
				uint num98 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num98 == 7667819)
				{
					char c41 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)26 * (nint)2)));
					checked
					{
						if (c41 == 'p')
						{
							_commonStringMatchingHitCounter++;
							result = "LocalCobaltSessionHasBackup";
							return true;
						}
					}
				}
				break;
			}
			case 28429453691977797uL:
			{
				ulong num99 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num99 != 28147931470364771L)
				{
					break;
				}
				ulong num100 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num100 != 32088572553986121L)
				{
					break;
				}
				ulong num101 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num101 != 30962681237012581L)
				{
					break;
				}
				ulong num102 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num102 != 18296337349017716L)
				{
					break;
				}
				ulong num103 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num103 != 31244173394051171L)
				{
					break;
				}
				uint num104 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num104 == 4784238)
				{
					char c42 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)26 * (nint)2)));
					checked
					{
						if (c42 == 'd')
						{
							_commonStringMatchingHitCounter++;
							result = "ExpectedIncrementalActionId";
							return true;
						}
					}
				}
				break;
			}
			case 32651591226032204uL:
			{
				ulong num87 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num87 != 33495998977146955L)
				{
					break;
				}
				ulong num88 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num88 != 28992339218268270L)
				{
					break;
				}
				ulong num89 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num89 != 32651513917472873L)
				{
					break;
				}
				ulong num90 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num90 != 23081420543950953L)
				{
					break;
				}
				ulong num91 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num91 != 32370073301024869L)
				{
					break;
				}
				uint num92 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num92 == 7274601)
				{
					char c40 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)26 * (nint)2)));
					checked
					{
						if (c40 == 'n')
						{
							_commonStringMatchingHitCounter++;
							result = "LastKnownPaginationRevision";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 29:
			switch ((ulong)(*(long*)charPtr))
			{
			case 27303506540101699uL:
			{
				ulong num81 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num81 != 32088452294312052L)
				{
					break;
				}
				ulong num82 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num82 != 21674019890659425L)
				{
					break;
				}
				ulong num83 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num83 != 28429415036878949L)
				{
					break;
				}
				ulong num84 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num84 != 30399778527707218L)
				{
					break;
				}
				ulong num85 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num85 != 28429324843024481L)
				{
					break;
				}
				ulong num86 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num86 == 32370056121090161L)
				{
					char c39 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
					checked
					{
						if (c39 == 't')
						{
							_commonStringMatchingHitCounter++;
							result = "CreateGraphMergeReplayRequest";
							return true;
						}
					}
				}
				break;
			}
			case 32088581144445007uL:
			{
				ulong num75 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num75 != 28147927174676594L)
				{
					break;
				}
				ulong num76 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num76 != 32088435115032677L)
				{
					break;
				}
				ulong num77 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num77 != 31807123347472489L)
				{
					break;
				}
				ulong num78 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num78 != 34058832965861493L)
				{
					break;
				}
				ulong num79 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num79 != 31525536700629104L)
				{
					break;
				}
				ulong num80 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num80 == 30962724186423412L)
				{
					char c38 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
					checked
					{
						if (c38 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "OverriddenCritiqueTypeOptions";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		case 31:
		{
			ulong num651 = *(ulong*)charPtr;
			if (num651 != 28147948649709651L)
			{
				break;
			}
			ulong num652 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
			if (num652 != 27303519422972005L)
			{
				break;
			}
			ulong num653 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
			if (num653 != 21392592157868144L)
			{
				break;
			}
			ulong num654 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
			if (num654 != 20548171523620961L)
			{
				break;
			}
			ulong num655 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
			if (num655 != 32933049022939246L)
			{
				break;
			}
			ulong num656 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
			if (num656 != 29555233338425454L)
			{
				break;
			}
			ulong num657 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
			if (num657 != 32651591226294381L)
			{
				break;
			}
			uint num658 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
			if (num658 == 7143521)
			{
				char c126 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)30 * (nint)2)));
				checked
				{
					if (c126 == 'p')
					{
						_commonStringMatchingHitCounter++;
						result = "SlideShapesLastInboundTimestamp";
						return true;
					}
				}
			}
			break;
		}
		case 32:
		{
			ulong num344 = *(ulong*)charPtr;
			if (num344 != 28429466576224329L)
			{
				break;
			}
			ulong num345 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
			if (num345 != 31244048839999602L)
			{
				break;
			}
			ulong num346 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
			if (num346 != 29555370777182307L)
			{
				break;
			}
			ulong num347 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
			if (num347 != 29555246223982703L)
			{
				break;
			}
			ulong num348 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
			if (num348 != 31244010184507508L)
			{
				break;
			}
			ulong num349 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
			if (num349 != 30962681237471342L)
			{
				break;
			}
			ulong num350 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
			if (num350 == 30962724183933044L)
			{
				ulong num351 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
				checked
				{
					if (num351 == 30399774233591924L)
					{
						_commonStringMatchingHitCounter++;
						result = "InsertLocationWithContentControl";
						return true;
					}
				}
			}
			break;
		}
		case 34:
		{
			ulong num105 = *(ulong*)charPtr;
			if (num105 != 31525678435598419L)
			{
				break;
			}
			ulong num106 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
			if (num106 != 32370120545402991L)
			{
				break;
			}
			ulong num107 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
			if (num107 != 28429397856157778L)
			{
				break;
			}
			ulong num108 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
			if (num108 != 30962698417471593L)
			{
				break;
			}
			ulong num109 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
			if (num109 != 32651531095834727L)
			{
				break;
			}
			ulong num110 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
			if (num110 != 32651569752113219L)
			{
				break;
			}
			ulong num111 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
			if (num111 != 19703746593161317L)
			{
				break;
			}
			ulong num112 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
			if (num112 == 24488791132536946L)
			{
				uint num113 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)32 * (nint)2)));
				checked
				{
					if (num113 == 6488161)
					{
						_commonStringMatchingHitCounter++;
						result = "SupportsReceivingWetContentFromWac";
						return true;
					}
				}
			}
			break;
		}
		case 35:
		{
			ulong num17 = *(ulong*)charPtr;
			if (num17 != 31244194868035657L)
			{
				break;
			}
			ulong num18 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
			if (num18 != 31244010184310898L)
			{
				break;
			}
			ulong num19 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
			if (num19 != 29555336417771630L)
			{
				break;
			}
			ulong num20 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
			if (num20 != 20548167228719203L)
			{
				break;
			}
			ulong num21 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
			if (num21 != 32370038938533998L)
			{
				break;
			}
			ulong num22 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
			if (num22 != 32088581142151284L)
			{
				break;
			}
			ulong num23 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
			if (num23 != 23081437723164790L)
			{
				break;
			}
			ulong num24 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
			if (num24 != 32370073301024869L)
			{
				break;
			}
			uint num25 = *(uint*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)32 * (nint)2)));
			if (num25 == 7274601)
			{
				char c3 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)34 * (nint)2)));
				checked
				{
					if (c3 == 'n')
					{
						_commonStringMatchingHitCounter++;
						result = "IgnoreConflictsInLastServerRevision";
						return true;
					}
				}
			}
			break;
		}
		case 37:
			switch ((ulong)(*(long*)charPtr))
			{
			case 32933049023332435uL:
			{
				ulong num9 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num9 != 28429329136615532L)
				{
					break;
				}
				ulong num10 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num10 != 31525562470367342L)
				{
					break;
				}
				ulong num11 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num11 != 28429470870339684L)
				{
					break;
				}
				ulong num12 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num12 != 29555370778099790L)
				{
					break;
				}
				ulong num13 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num13 != 27303497949577318L)
				{
					break;
				}
				ulong num14 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num14 != 30962724186423412L)
				{
					break;
				}
				ulong num15 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
				if (num15 != 32932928764641359L)
				{
					break;
				}
				ulong num16 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)32 * (nint)2)));
				if (num16 == 32370056119910499L)
				{
					char c2 = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)36 * (nint)2)));
					checked
					{
						if (c2 == 's')
						{
							_commonStringMatchingHitCounter++;
							result = "ShouldSendUpdateNotificationOnSuccess";
							return true;
						}
					}
				}
				break;
			}
			case 32933049023332467uL:
			{
				ulong num = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)4 * (nint)2)));
				if (num != 28429329136615532L)
				{
					break;
				}
				ulong num2 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)8 * (nint)2)));
				if (num2 != 28429303366811758L)
				{
					break;
				}
				ulong num3 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)12 * (nint)2)));
				if (num3 != 23081381888721010L)
				{
					break;
				}
				ulong num4 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)16 * (nint)2)));
				if (num4 != 27303536604741733L)
				{
					break;
				}
				ulong num5 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)20 * (nint)2)));
				if (num5 != 30962586748125305L)
				{
					break;
				}
				ulong num6 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)24 * (nint)2)));
				if (num6 != 31244212048625733L)
				{
					break;
				}
				ulong num7 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)28 * (nint)2)));
				if (num7 != 28429479459094642L)
				{
					break;
				}
				ulong num8 = *(ulong*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)32 * (nint)2)));
				if (num8 == 28147948650102898L)
				{
					char c = *(char*)checked(unchecked((nuint)charPtr) + unchecked((nuint)checked((nint)36 * (nint)2)));
					checked
					{
						if (c == 'e')
						{
							_commonStringMatchingHitCounter++;
							result = "shouldSendMergeReplaysOnErrorOverride";
							return true;
						}
					}
				}
				break;
			}
			}
			break;
		}
		checked
		{
			_commonStringMatchingMissCounter++;
			result = null;
			return false;
		}
	}

	private static void LogCommonStringMatchingSuccessRatio()
	{
		long num = Interlocked.Exchange(ref _commonStringMatchingHitCounter, 0L);
		long num2 = Interlocked.Exchange(ref _commonStringMatchingMissCounter, 0L);
		if (num != 0L || num2 != 0L)
		{
			long num3 = checked(num + num2);
			Dictionary<string, object> fields = new Dictionary<string, object>
			{
				{ "ClassName", "WireDeserializerCommonStringsMatching" },
				{
					"Total",
					num3.ToString()
				},
				{
					"Misses",
					num2.ToString()
				},
				{
					"Hits",
					num.ToString()
				}
			};
			Log.TraceTag(37046279u, (LogCategory)445, Log.Level.Info, DataMiningLoggingUtils.FormatValuesWithoutFriendlyText(fields));
		}
	}
}
