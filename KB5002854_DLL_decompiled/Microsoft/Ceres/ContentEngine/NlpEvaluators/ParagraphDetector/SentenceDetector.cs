using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.ParagraphDetector;

internal static class SentenceDetector
{
	internal struct Interval
	{
		internal int Begin { get; set; }

		internal int End { get; set; }

		internal int Length => End - Begin;

		internal void Define(int x, int y)
		{
			Begin = x;
			End = y;
		}

		internal Interval(int x, int y)
		{
			this = default(Interval);
			Begin = x;
			End = y;
		}
	}

	private static readonly char[] specialBoundariesCharacters;

	private static readonly BitArray specialBoundariesArray;

	private static readonly UnicodeCategory[] unicodeCategoryArray;

	static SentenceDetector()
	{
		specialBoundariesCharacters = new char[26]
		{
			';', '՜', '՞', '\u05b9', '؟', '۔', '܁', '܂', '።', '፧',
			'᠃', '᠉', '•', '‣', '‼', '⁉', '❢', '❣', '。', '﹒',
			'﹖', '﹗', '！', '．', '？', '｡'
		};
		specialBoundariesArray = new BitArray(65536);
		unicodeCategoryArray = new UnicodeCategory[65536];
		for (int i = 0; i < specialBoundariesCharacters.Length; i++)
		{
			specialBoundariesArray[specialBoundariesCharacters[i]] = true;
		}
		for (int j = 0; j < unicodeCategoryArray.Length; j++)
		{
			unicodeCategoryArray[j] = CharUnicodeInfo.GetUnicodeCategory((char)j);
		}
	}

	internal static IEnumerable<Interval> GetSentences(string input)
	{
		if (input.Length == 0)
		{
			yield break;
		}
		TextElementEnumerator charEnum = StringInfo.GetTextElementEnumerator(input);
		int begin = -1;
		int previous = 0;
		while (charEnum.MoveNext())
		{
			UnicodeCategory unicodeCategory = unicodeCategoryArray[(uint)input[charEnum.ElementIndex]];
			if (unicodeCategory != UnicodeCategory.SpaceSeparator && unicodeCategory != UnicodeCategory.LineSeparator && unicodeCategory != UnicodeCategory.ParagraphSeparator && unicodeCategory != UnicodeCategory.Control && unicodeCategory != UnicodeCategory.Format)
			{
				begin = charEnum.ElementIndex;
				break;
			}
			previous = charEnum.ElementIndex;
		}
		if (begin == -1)
		{
			yield break;
		}
		Interval interval = default(Interval);
		int current = charEnum.ElementIndex;
		Interval previousToken = new Interval(current, current);
		Interval nextToken = new Interval(current, current);
		bool foundCandidate = false;
		bool firstTime = true;
		bool keepGoing;
		do
		{
			UnicodeCategory prevCat = unicodeCategoryArray[(uint)input[previous]];
			UnicodeCategory currCat = unicodeCategoryArray[(uint)input[current]];
			if (firstTime || (!IsLetterOrDigit(prevCat) && IsLetterOrDigit(currCat)))
			{
				previousToken.Begin = current;
			}
			if (firstTime || (IsLetterOrDigit(prevCat) && !IsLetterOrDigit(currCat)))
			{
				previousToken.End = current;
			}
			char currentChar = input[current];
			if (firstTime)
			{
				firstTime = false;
			}
			else
			{
				switch (currentChar)
				{
				case '.':
					if (current + 1 < input.Length)
					{
						if (unicodeCategoryArray[(uint)input[current + 1]] != UnicodeCategory.DecimalDigitNumber)
						{
							foundCandidate = true;
						}
						break;
					}
					interval.Define(begin, current + 1);
					yield return interval;
					yield break;
				case '!':
				case '?':
					if (current + 1 < input.Length)
					{
						if (unicodeCategoryArray[(uint)input[current + 1]] == UnicodeCategory.SpaceSeparator || input[current + 1] == '"' || input[current + 1] == '」')
						{
							foundCandidate = true;
						}
						break;
					}
					interval.Define(begin, current + 1);
					yield return interval;
					yield break;
				case '\n':
					if (current + 1 < input.Length)
					{
						if (input[current + 1] == '\n')
						{
							foundCandidate = true;
						}
						break;
					}
					interval.Define(begin, current + 1);
					yield return interval;
					yield break;
				default:
					if (specialBoundariesArray[currentChar])
					{
						foundCandidate = true;
						if (current + 1 == input.Length)
						{
							interval.Define(begin, current + 1);
							yield return interval;
							yield break;
						}
					}
					break;
				}
			}
			if (foundCandidate)
			{
				foundCandidate = false;
				switch (currentChar)
				{
				case '.':
				{
					bool flag2 = false;
					if (previousToken.Begin < previousToken.End && previousToken.End < current && IsLetterOrDigit(unicodeCategoryArray[(uint)input[current + 1]]))
					{
						flag2 = true;
					}
					else
					{
						GetNextToken(input, current, ref nextToken);
						if (nextToken.Begin < input.Length)
						{
							if (previousToken.Begin < previousToken.End && nextToken.Begin < nextToken.End && nextToken.Begin - previousToken.End == 1)
							{
								if (previousToken.End - previousToken.Begin <= 1 || nextToken.End - nextToken.Begin <= 1 || nextToken.End >= input.Length || unicodeCategoryArray[(uint)input[nextToken.End]] != UnicodeCategory.SpaceSeparator || previousToken.Begin <= 0 || unicodeCategoryArray[(uint)input[previousToken.Begin - 1]] != UnicodeCategory.SpaceSeparator || !IsAllLower(input, previousToken) || !IsCapitalized(input, nextToken))
								{
									flag2 = true;
								}
							}
							else if (IsNonFinalAbbreviation(input, previousToken))
							{
								flag2 = true;
							}
							else if (IsMediallyAbreviation(input, previousToken) && unicodeCategoryArray[(uint)input[nextToken.Begin]] != UnicodeCategory.UppercaseLetter)
							{
								flag2 = true;
							}
						}
					}
					if (!flag2)
					{
						break;
					}
					keepGoing = charEnum.MoveNext();
					previous = (keepGoing ? current : previous);
					current = (keepGoing ? charEnum.ElementIndex : current);
					continue;
				}
				case '!':
				case '?':
				{
					bool flag = false;
					GetNextToken(input, current, ref nextToken);
					if (nextToken.Begin >= input.Length)
					{
						break;
					}
					if (unicodeCategoryArray[(uint)input[nextToken.Begin]] == UnicodeCategory.LowercaseLetter)
					{
						flag = true;
					}
					if (!flag)
					{
						break;
					}
					keepGoing = charEnum.MoveNext();
					previous = (keepGoing ? current : previous);
					current = (keepGoing ? charEnum.ElementIndex : current);
					continue;
				}
				}
				keepGoing = charEnum.MoveNext();
				previous = (keepGoing ? current : previous);
				current = (keepGoing ? charEnum.ElementIndex : current);
				while (keepGoing && (input[current] == '.' || input[current] == '!' || input[current] == '?'))
				{
					keepGoing = charEnum.MoveNext();
					previous = (keepGoing ? current : previous);
					current = (keepGoing ? charEnum.ElementIndex : current);
				}
				while (keepGoing && (input[current] == '"' || input[current] == '」' || unicodeCategoryArray[(uint)input[current]] == UnicodeCategory.FinalQuotePunctuation))
				{
					keepGoing = charEnum.MoveNext();
					previous = (keepGoing ? current : previous);
					current = (keepGoing ? charEnum.ElementIndex : current);
				}
				if (!keepGoing)
				{
					interval.Define(begin, current + 1);
					yield return interval;
					break;
				}
				int newEnd = current;
				while (newEnd > 0 && (unicodeCategoryArray[(uint)input[newEnd - 1]] == UnicodeCategory.Control || unicodeCategoryArray[(uint)input[newEnd - 1]] == UnicodeCategory.SpaceSeparator))
				{
					newEnd--;
				}
				interval.Define(begin, newEnd);
				yield return interval;
				int? howManyToSkip = HowManyNonWordElements(input, current);
				if (howManyToSkip.HasValue)
				{
					for (int i = 0; i < howManyToSkip; i++)
					{
						charEnum.MoveNext();
					}
					previous = current;
					current = charEnum.ElementIndex;
					begin = current;
					continue;
				}
				break;
			}
			keepGoing = charEnum.MoveNext();
			if (!keepGoing)
			{
				while (unicodeCategoryArray[(uint)input[current]] == UnicodeCategory.SpaceSeparator || unicodeCategoryArray[(uint)input[current]] == UnicodeCategory.Control)
				{
					current--;
				}
				interval.Define(begin, current + 1);
				yield return interval;
			}
			previous = (keepGoing ? current : previous);
			current = (keepGoing ? charEnum.ElementIndex : current);
		}
		while (keepGoing);
	}

	private static bool IsNonFinalAbbreviation(string input, Interval token)
	{
		int num = token.End - token.Begin;
		if (num == 1)
		{
			return true;
		}
		int num2 = "ADA ADM AGST ALA AMB AMP APP ARC ARIZ ASSN ASSOC ASS ATH ATTY AUG AVE Ada Adm Agst Ala Amb Amp App Arc Ariz Assn Assoc Ass Ath Atty Aug Ave BRIG BROS Brig Bros CALIF CAL CAPT CAP CA CDR CERT CFR CF CHMN CH CIE CMDRS CMDR COE  COLO COLS COL COMMS COMM CONN CORP COS CO CPL CPT Calif Cal Capt Cap Ca Cdr Cert Cfr Cf Chmn Ch Cie Cmdrs Cmdr Coe Colo Cols Col Comms Comm Conn Corp Cos Co Cpl Cpt DEC DEL DEPT DEP DIA DIST DOCR DOCTR DOC DRS DR Dec Del Dept Dep Dia Dist Docr Doctr Doc Drs Dr EQNS EQN ETA Eqns Eqn Eta FEB FEDS FED FIGS FIG FR FT Feb Feds Fed Figs Fig Fr Ft GAP GENL GENS GEN GEO GLA GOVR GOVS GOV GRE Gap Genl Gens Gen Geo Gla Govr Govs Gov Gre HAP HON Hap Hon ID ILL INC IND Id Ill Inc Ind JAN JAS JR Jan Jas Jr KAN Kan LTDA LTD LT Ltda Ltd Lt MAJ MAR MASS MEQ MESSRS MFG MICH MINN MISS MMES MONT MRS MR MSEC MS MT Maj Mar Mass Meq Messrs Mfg Mich Minn Miss Mmes Mont Mrs Mr Msec Ms Mt NAM NEV NOV NO Nam Nev Nov No OCT OKLA ORE OSO Oct Okla Ore Oso PFAU PFC PHIL PH PONT PRES PROFS PROF PTE PT PVT Pfau Pfc Phil Ph Pont Pres Profs Prof Pte Pt Pvt RAK REC REF REPS REP REVD REVS REV ROBT RTE RT Rak Rec Ref Reps Rep Revd Revs Rev Robt Rte Rt SEC SENS SEN SEPT SEQ SE SGTS SGT STAT STE ST SUPT SUP Sec Sens Sen Sept Seq Se Sgts Sgt Stat Ste Sr Sra St Supt Sup TENN TER TEX TUL Tenn Ter Tex Tul URN Urn VAR VIZ VOL VS Var Viz Vol Vs WASH WIS WM Wash Wis Wm ada adm agst ala amb amp app arc ariz assn assoc ass ath atty aug ave brig bros calif cal capt cap ca cdr cert cfr cf chmn ch cie cmdrs cmdr coe colo cols col comms comm conn corp cos co cpl cpt dec del dept dep dia dist docr doctr doc drs dr eqns eqn eta feb feds fed figs fig fr ft gap genl gens gen geo gla govr govs gov gre hap hon id ill inc ind jan jas jr kan ltda ltd lt maj mar mass meq messrs mfg mich minn miss mmes mont mrs mr msec ms mt nam nev nov no oct okla ore oso pfau pfc phil ph pont pres profs prof pte pt pvt rak rec ref reps rep revd revs rev robt rte rt sec sens sen sept seq se sgts sgt stat ste st supt sup tenn ter tex tul urn var viz vol vs wash wis wm".IndexOf(input.Substring(token.Begin, token.Length), StringComparison.Ordinal);
		if (num2 == -1)
		{
			return false;
		}
		return true;
	}

	private static bool IsMediallyAbreviation(string input, Interval token)
	{
		string text = input.Substring(token.Begin, token.Length);
		if (text.Equals("Jr") || text.Equals("ETC") || text.Equals("Etc") || text.Equals("etc"))
		{
			return true;
		}
		return false;
	}

	private static bool IsCapitalized(string input, Interval token)
	{
		if (unicodeCategoryArray[(uint)input[token.Begin]] != UnicodeCategory.UppercaseLetter)
		{
			return false;
		}
		token.Begin++;
		return IsAllLower(input, token);
	}

	private static bool IsAllLower(string input, Interval token)
	{
		if (token.Begin >= token.End)
		{
			return false;
		}
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(input, token.Begin);
		while (textElementEnumerator.MoveNext() && textElementEnumerator.ElementIndex < token.End)
		{
			if (unicodeCategoryArray[(uint)input[textElementEnumerator.ElementIndex]] != UnicodeCategory.LowercaseLetter)
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsLetterOrDigit(UnicodeCategory category)
	{
		if (category != UnicodeCategory.UppercaseLetter && category != UnicodeCategory.LowercaseLetter && category != UnicodeCategory.TitlecaseLetter && category != UnicodeCategory.ModifierLetter && category != UnicodeCategory.OtherLetter)
		{
			return category == UnicodeCategory.DecimalDigitNumber;
		}
		return true;
	}

	private static void GetNextToken(string input, int current, ref Interval nextToken)
	{
		int? num = HowManyNonWordElements(input, current);
		if (!num.HasValue)
		{
			nextToken.Define(input.Length, input.Length);
			return;
		}
		current += num.Value;
		int x = current;
		while (current < input.Length && IsLetterOrDigit(unicodeCategoryArray[(uint)input[current]]))
		{
			current++;
		}
		nextToken.Define(x, current);
	}

	private static int? HowManyNonWordElements(string input, int current)
	{
		int num = current;
		while (current < input.Length)
		{
			UnicodeCategory unicodeCategory = unicodeCategoryArray[(uint)input[current]];
			if (IsLetterOrDigit(unicodeCategory) || unicodeCategory == UnicodeCategory.OpenPunctuation || unicodeCategory == UnicodeCategory.InitialQuotePunctuation || input[current].Equals('"'))
			{
				break;
			}
			current = ((unicodeCategory != UnicodeCategory.Surrogate) ? (current + 1) : (current + 2));
		}
		if (current >= input.Length)
		{
			return null;
		}
		return current - num;
	}
}
