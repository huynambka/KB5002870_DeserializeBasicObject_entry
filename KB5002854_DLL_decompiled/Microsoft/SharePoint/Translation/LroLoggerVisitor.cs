using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

internal class LroLoggerVisitor : RecordVisitor
{
	private const int SpecificSuccessThreshold = 5;

	private RecordOperation JobType { get; set; }

	private IVariationsLog LroLogger { get; set; }

	private List<string> ListItemSuccesses { get; set; }

	private List<string> ListItemWarnings { get; set; }

	private List<string> ListItemErrors { get; set; }

	private List<string> TermSetItemSuccesses { get; set; }

	private List<string> TermSetItemWarnings { get; set; }

	private List<string> TermSetItemErrors { get; set; }

	internal LroLoggerVisitor(IVariationsLog lroLogger, RecordOperation jobType)
	{
		CommonUtilities.ConfirmNotNull((object)lroLogger, "lroLogger");
		if (jobType != RecordOperation.Export && jobType != RecordOperation.Import)
		{
			throw new ArgumentOutOfRangeException("jobType");
		}
		JobType = jobType;
		LroLogger = lroLogger;
		ListItemSuccesses = new List<string>();
		ListItemWarnings = new List<string>();
		ListItemErrors = new List<string>();
		TermSetItemSuccesses = new List<string>();
		TermSetItemWarnings = new List<string>();
		TermSetItemErrors = new List<string>();
	}

	internal override void Visit(Record record)
	{
	}

	internal override void Visit(ListItemRecord record)
	{
		if (ShouldStoreRecord(record))
		{
			SaveLogStringFromRecord(record, ListItemSuccesses, ListItemWarnings, ListItemErrors);
		}
	}

	internal override void Visit(TermSetItemRecord record)
	{
		if (ShouldStoreRecord(record))
		{
			SaveLogStringFromRecord(record, TermSetItemSuccesses, TermSetItemWarnings, TermSetItemErrors);
		}
	}

	internal void WriteToLog()
	{
		bool autoCommit = LroLogger.AutoCommit;
		LroLogger.AutoCommit = false;
		try
		{
			bool flag = false;
			flag |= WriteLogStrings(ListItemSuccesses, ListItemWarnings, ListItemErrors, "TranslationExportItemsExportedSuccessfully", "TranslationImportItemsImportedSuccessfully");
			if (flag | WriteLogStrings(TermSetItemSuccesses, TermSetItemWarnings, TermSetItemErrors, "TranslationExportTermsExported", "TranslationImportTermsImported"))
			{
				LroLogger.Update();
			}
		}
		finally
		{
			LroLogger.AutoCommit = autoCommit;
		}
	}

	private bool ShouldStoreRecord(Record record)
	{
		if (record.Operation != JobType && record.Operation != RecordOperation.Instantiate)
		{
			return false;
		}
		if (record.Operation == RecordOperation.Instantiate && record.Result == RecordResult.Success)
		{
			return false;
		}
		return true;
	}

	private static void SaveLogStringFromRecord(Record record, List<string> successes, List<string> warnings, List<string> errors)
	{
		string text = null;
		ListItemRecord listItemRecord = record as ListItemRecord;
		TermSetItemRecord termSetItemRecord = record as TermSetItemRecord;
		if (listItemRecord != null)
		{
			text = RecordVisitor.ConvertToLogString(listItemRecord);
		}
		else if (termSetItemRecord != null)
		{
			text = RecordVisitor.ConvertToLogString(termSetItemRecord);
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (record.Result == RecordResult.Success)
			{
				successes.Add(text);
			}
			else if (record.Result == RecordResult.Warning)
			{
				warnings.Add(text);
			}
			else
			{
				errors.Add(text);
			}
		}
	}

	private bool WriteLogStrings(List<string> successes, List<string> warnings, List<string> errors, string bulkExportId, string bulkImportId)
	{
		if (successes.Count == 0 && warnings.Count == 0 && errors.Count == 0)
		{
			return false;
		}
		foreach (string warning in warnings)
		{
			LroLogger.AddSuccess(warning);
		}
		if (successes.Count <= 5)
		{
			foreach (string success in successes)
			{
				LroLogger.AddSuccess(success);
			}
		}
		else
		{
			string resourceName = ((JobType == RecordOperation.Export) ? bulkExportId : bulkImportId);
			LroLogger.AddSuccess(TranslationResources.GetFormattedString(resourceName, successes.Count));
		}
		foreach (string error in errors)
		{
			LroLogger.AddError(error);
		}
		successes.Clear();
		warnings.Clear();
		errors.Clear();
		return true;
	}
}
