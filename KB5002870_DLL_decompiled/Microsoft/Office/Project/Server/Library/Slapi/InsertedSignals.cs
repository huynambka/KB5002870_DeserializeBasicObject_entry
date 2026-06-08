using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class InsertedSignals : SPSimpleUsageEvent
{
	internal string InsertionPoint;

	internal int NumberOfSignals;

	internal long NumberOfCharactersInBatch;

	internal string Exception;

	internal int NumberOfWrittenSignals;

	internal DateTime InsertionTime;

	internal long DurationInMilliseconds;

	internal bool IsClientError;

	internal string SignalsSource;

	internal int NumberOfDifferentUsers;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("InsertionPoint", InsertionPoint);
			dictionary.Add("NumberOfSignals", NumberOfSignals);
			dictionary.Add("NumberOfCharactersInBatch", NumberOfCharactersInBatch);
			dictionary.Add("Exception", Exception);
			dictionary.Add("NumberOfWrittenSignals", NumberOfWrittenSignals);
			dictionary.Add("InsertionTime", InsertionTime);
			dictionary.Add("DurationInMilliseconds", DurationInMilliseconds);
			dictionary.Add("IsClientError", IsClientError);
			dictionary.Add("SignalsSource", SignalsSource);
			dictionary.Add("NumberOfDifferentUsers", NumberOfDifferentUsers);
			return dictionary;
		}
	}

	public InsertedSignals(string pInsertionPoint, int pNumberOfSignals, long pNumberOfCharactersInBatch, string pException, int pNumberOfWrittenSignals, DateTime pInsertionTime, long pDurationInMilliseconds, bool pIsClientError, string pSignalsSource, int pNumberOfDifferentUsers)
	{
		InsertionPoint = pInsertionPoint;
		NumberOfSignals = pNumberOfSignals;
		NumberOfCharactersInBatch = pNumberOfCharactersInBatch;
		Exception = pException;
		NumberOfWrittenSignals = pNumberOfWrittenSignals;
		InsertionTime = pInsertionTime;
		DurationInMilliseconds = pDurationInMilliseconds;
		IsClientError = pIsClientError;
		SignalsSource = pSignalsSource;
		NumberOfDifferentUsers = pNumberOfDifferentUsers;
	}

	internal InsertedSignals()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("InsertedSignals", PropertyDictionary);
	}

	public static void WriteLog(string pInsertionPoint, int pNumberOfSignals, long pNumberOfCharactersInBatch, string pException, int pNumberOfWrittenSignals, DateTime pInsertionTime, long pDurationInMilliseconds, bool pIsClientError, string pSignalsSource, int pNumberOfDifferentUsers)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("InsertionPoint", pInsertionPoint);
		dictionary.Add("NumberOfSignals", pNumberOfSignals);
		dictionary.Add("NumberOfCharactersInBatch", pNumberOfCharactersInBatch);
		dictionary.Add("Exception", pException);
		dictionary.Add("NumberOfWrittenSignals", pNumberOfWrittenSignals);
		dictionary.Add("InsertionTime", pInsertionTime);
		dictionary.Add("DurationInMilliseconds", pDurationInMilliseconds);
		dictionary.Add("IsClientError", pIsClientError);
		dictionary.Add("SignalsSource", pSignalsSource);
		dictionary.Add("NumberOfDifferentUsers", pNumberOfDifferentUsers);
		SPSimpleUsageEventLog.WriteLog("InsertedSignals", dictionary);
	}
}
