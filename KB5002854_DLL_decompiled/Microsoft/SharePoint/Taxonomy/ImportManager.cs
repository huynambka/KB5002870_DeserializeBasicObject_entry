using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ImportManager
{
	private const int DefaultBatchSize = 100;

	private string delimiterAsString;

	private TermStore termStore;

	private int batchSize = 100;

	private char Delimiter => DelimiterAsString[0];

	private string DelimiterAsString
	{
		get
		{
			if (delimiterAsString == null)
			{
				try
				{
					delimiterAsString = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
					if (delimiterAsString.Length != 1)
					{
						delimiterAsString = ",";
						ULS.SendTraceTag(1107536u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Found multi-character csv separator.  CurrentCulture.LCID is {0}, Separator is {1}", CultureInfo.CurrentCulture.LCID, CultureInfo.CurrentCulture.TextInfo.ListSeparator);
					}
				}
				catch (Exception)
				{
					delimiterAsString = ",";
				}
			}
			return delimiterAsString;
		}
		set
		{
			delimiterAsString = value;
		}
	}

	public int BatchSize
	{
		get
		{
			return batchSize;
		}
		set
		{
			batchSize = value;
		}
	}

	public TermStore TermStore => termStore;

	internal ImportManager(TermStore termStore)
	{
		this.termStore = termStore;
	}

	private ImportManager()
	{
	}

	public TermSet ImportTermSet(Group parentGroup, TextReader reader, out bool allTermsAdded, out string errorMessage)
	{
		ULS.SendTraceTag(926038384u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: ImportManager.ImportTermSet(Group, TextReader, Boolean&, String&)");
		errorMessage = string.Empty;
		if (parentGroup == null)
		{
			throw new ArgumentNullException("parentGroup");
		}
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		Security.CheckPermissions(TaxonomyRights.EditTermSet, parentGroup.Acl, TermStore, parentGroup, null);
		if (parentGroup.IsSystemGroup)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotCreateTermSetInSystemGroup"));
		}
		TermSet termSet = null;
		int lcid = TermStore.DefaultLanguage;
		int num = -1;
		allTermsAdded = true;
		bool flag = true;
		try
		{
			string text = null;
			while (string.IsNullOrEmpty(errorMessage) && (text = reader.ReadLine()) != null)
			{
				num = checked(num + 1);
				if (num == 0)
				{
					string[] separator = new string[1] { DelimiterAsString };
					string[] array = new string[1] { "," };
					int num2 = text.Split(separator, StringSplitOptions.None).Length;
					int num3 = text.Split(array, StringSplitOptions.None).Length;
					if (num3 > num2)
					{
						DelimiterAsString = array[0];
					}
					if (!text.Contains(DelimiterAsString))
					{
						throw new ArgumentException(Resources.GetString("ErrorInvalidImportCsvFormat"), "reader");
					}
				}
				else
				{
					if (num > 1 && string.IsNullOrEmpty(text.Trim()))
					{
						continue;
					}
					List<string> entries = ParseLineIntoEntries(text);
					if (termSet == null)
					{
						if (num != 1)
						{
							return null;
						}
						termSet = CreateEmptyImportTermSet(parentGroup, entries, out errorMessage);
					}
					if (string.IsNullOrEmpty(errorMessage))
					{
						lcid = GetImportLcid(lcid, num, entries);
						if (!AddTermToImportTermSet(entries, termSet, lcid, checked(num + 1)))
						{
							allTermsAdded = false;
						}
						if (num % batchSize == 0)
						{
							TermStore.CommitAll();
						}
					}
				}
			}
			if (flag && string.IsNullOrEmpty(errorMessage) && num % batchSize != 0)
			{
				TermStore.CommitAll();
			}
		}
		catch
		{
			flag = false;
		}
		checked
		{
			if (!flag || !string.IsNullOrEmpty(errorMessage))
			{
				ULS.SendTraceTag(926038385u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during term set import");
				if (!string.IsNullOrEmpty(errorMessage))
				{
					errorMessage += '\n';
				}
				if (termSet != null)
				{
					try
					{
						termSet.Delete();
						TermStore.CommitAll();
					}
					catch
					{
						ULS.SendTraceTag(926038386u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered while trying to clean up data from failed term set import");
						errorMessage += Resources.GetFormattedString("ErrorTermSetImportFailedAndCleanupFailed", num + 1);
					}
				}
				else
				{
					errorMessage += Resources.GetFormattedString("ErrorTermSetImportFailed", num + 1);
				}
			}
			ULS.SendTraceTag(926038387u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: ImportManager.ImportTermSet(Group, TextReader, Boolean&, String&)");
			return termSet;
		}
	}

	private List<string> ParseLineIntoEntries(string line)
	{
		List<string> list = new List<string>();
		char[] array = line.ToCharArray();
		string text = string.Empty;
		bool flag = false;
		checked
		{
			for (int i = 0; i < line.Length; i++)
			{
				if (!flag && string.IsNullOrEmpty(text))
				{
					if (char.IsWhiteSpace(array[i]))
					{
						continue;
					}
					if (array[i] == '"')
					{
						flag = true;
						continue;
					}
				}
				if (flag && array[i] == '"')
				{
					if (i + 1 >= line.Length || array[i + 1] != '"')
					{
						if (i + 1 >= line.Length || array[i + 1] == Delimiter)
						{
							flag = false;
							continue;
						}
						return null;
					}
					i++;
				}
				if (flag || array[i] != Delimiter)
				{
					text += array[i];
					continue;
				}
				text = text.Trim();
				list.Add(text);
				text = string.Empty;
			}
			text = text.Trim();
			list.Add(text);
			return list;
		}
	}

	private static TermSet CreateEmptyImportTermSet(Group parentGroup, List<string> entries, out string errorMessage)
	{
		TermSet termSet = null;
		errorMessage = string.Empty;
		if (0 < entries.Count)
		{
			string text = entries[0];
			if (text.Length > 255)
			{
				text = text.Substring(0, 255);
			}
			text = TaxonomyItem.NormalizeName(text);
			try
			{
				CommonValidator.ValidateName(text, "termSetName");
			}
			catch (ArgumentNullException)
			{
				errorMessage = Resources.GetString("ErrorTermSetNameEmpty");
				return null;
			}
			catch (ArgumentException ex2)
			{
				errorMessage = ex2.Message;
				return null;
			}
			string text2 = text;
			int num = 0;
			bool flag;
			do
			{
				flag = false;
				num = checked(num + 1);
				foreach (TermSet termSet2 in parentGroup.TermSets)
				{
					if (text2.Equals(termSet2.Name, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					text2 = text + num.ToString(NumberFormatInfo.InvariantInfo);
				}
			}
			while (flag);
			text = TaxonomyItem.NormalizeName(text2);
			try
			{
				CommonValidator.ValidateName(text, "termSetName");
			}
			catch (ArgumentNullException)
			{
				errorMessage = Resources.GetString("ErrorTermSetNameEmpty");
				return null;
			}
			catch (ArgumentException)
			{
				errorMessage = Resources.GetString("ErrorTermSetNameInUse");
				return null;
			}
			termSet = parentGroup.CreateTermSet(text);
			string text3 = entries[1];
			if (text3.Length > 1000)
			{
				text3 = text3.Substring(0, 1000);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				try
				{
					CommonValidator.ValidateDescription(text3, "termSetDescription");
					termSet.Description = text3;
				}
				catch (ArgumentException)
				{
					errorMessage = Resources.GetString("ErrorTermSetDescriptionInvalidForImport");
					return null;
				}
			}
		}
		return termSet;
	}

	private static bool AddTermToImportTermSet(List<string> entries, TermSet importTermSet, int lcid, int lineNumber)
	{
		TermSetItem termSetItem = null;
		Term term = null;
		int num = 0;
		bool flag = true;
		bool result = false;
		bool flag2 = false;
		if (entries == null || entries.Count <= 5)
		{
			return false;
		}
		checked
		{
			for (num = 0; num < entries.Count - 5; num++)
			{
				if (!flag)
				{
					break;
				}
				string text = entries[5 + num];
				if (string.IsNullOrEmpty(text))
				{
					if (flag2)
					{
						result = true;
					}
					break;
				}
				if (text.Length > 255)
				{
					text = text.Substring(0, 255);
				}
				text = TaxonomyItem.NormalizeName(text);
				try
				{
					CommonValidator.ValidateName(text, "name");
				}
				catch (ArgumentNullException)
				{
					ULS.SendTraceTag(1717777267u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import.  A name on line {0} is null.", lineNumber);
					flag = false;
					break;
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1717777268u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import.  The name {0} is not valid on line {1}.", text, lineNumber);
					flag = false;
					break;
				}
				termSetItem = ((term != null) ? ((TermSetItem)term) : ((TermSetItem)importTermSet));
				term = null;
				foreach (Term term2 in termSetItem.Terms)
				{
					if (term2.SharedTerm.DefaultLabels.ContainsKey(lcid) && term2.SharedTerm.DefaultLabels[lcid] == text)
					{
						term = term2;
						break;
					}
				}
				if (term == null && termSetItem != null)
				{
					term = termSetItem.CreateTerm(text, lcid);
					flag2 = true;
					if (num == entries.Count - 5 - 1)
					{
						result = true;
					}
				}
			}
			if (flag && term != null)
			{
				try
				{
					if (!string.IsNullOrEmpty(entries[3]))
					{
						term.IsAvailableForTagging = bool.Parse(entries[3]);
					}
					else
					{
						ULS.SendTraceTag(1717777269u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The available for tagging entry on line {0} is null or empty.", lineNumber);
					}
				}
				catch (ArgumentNullException)
				{
					ULS.SendTraceTag(1717777270u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import.  The available for tagging entry on line {0} is not valid.", lineNumber);
					flag = false;
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1717777271u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import.  The available for tagging entry on line {0} is not valid.", lineNumber);
					flag = false;
				}
				string text2 = entries[4];
				if (text2.Length > 1000)
				{
					text2 = text2.Substring(0, 1000);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						CommonValidator.ValidateDescription(text2, "description");
						term.SetDescription(entries[4], lcid);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1717777272u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import.  The description {0} on line {1} is not valid.", text2, lineNumber);
						flag = false;
					}
				}
				if (!flag)
				{
					result = false;
					Guid id = term.Id;
					try
					{
						term.Delete();
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(1714843763u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error encountered during import when attempting to delete invalid term with id '{0}' on line {1}.  The error was {2}.  ", id, lineNumber, ex6.ToString());
					}
				}
			}
			return result;
		}
	}

	private int GetImportLcid(int lcid, int lineNum, List<string> entries)
	{
		if (lineNum != 1)
		{
			return lcid;
		}
		if (entries == null || entries.Count <= 2)
		{
			return TermStore.DefaultLanguage;
		}
		try
		{
			lcid = Convert.ToInt32(entries[2], NumberFormatInfo.InvariantInfo);
		}
		catch (FormatException)
		{
			lcid = TermStore.DefaultLanguage;
		}
		catch (OverflowException)
		{
			lcid = TermStore.DefaultLanguage;
		}
		try
		{
			TermStore.ValidateLanguage(lcid);
		}
		catch (ArgumentOutOfRangeException)
		{
			try
			{
				CultureInfo.GetCultureInfo(lcid);
				TermStore.AddLanguage(lcid);
				TermStore.CommitAll();
			}
			catch (ArgumentOutOfRangeException)
			{
				lcid = TermStore.DefaultLanguage;
			}
			catch (ArgumentException)
			{
				lcid = TermStore.DefaultLanguage;
			}
		}
		return lcid;
	}
}
