using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal static class ExecuteUtil
{
	internal static ModelOperationResult ExecuteXmla(string xmlaRequest, Database db, Model model, TxManager txManager)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (xmlaRequest == null)
		{
			throw new ArgumentNullException("xmlaRequest");
		}
		if (!TryExecuteXmla(xmlaRequest, db, model, txManager, out var xmlaResults))
		{
			throw new OperationException(TomSR.Exception_ExecuteXmlaFailed(xmlaResults.GetAggregatedMessage()), xmlaResults, xmlaRequest);
		}
		ObjectImpact impact = model.CompleteModelChanges(txManager);
		ModelOperationResult modelOperationResult = new ModelOperationResult();
		modelOperationResult.Impact = impact;
		modelOperationResult.XmlaResults = xmlaResults;
		return modelOperationResult;
	}

	internal static bool TryExecuteXmla(string xmlaRequest, Database db, Model model, TxManager txManager, out XmlaResultCollection xmlaResults)
	{
		xmlaResults = null;
		if (!string.IsNullOrEmpty(xmlaRequest))
		{
			long impactSinceVersion = 0L;
			if (db.Parent.IsInTransactionInternal())
			{
				impactSinceVersion = -1L;
			}
			else if (model != null)
			{
				impactSinceVersion = model.Version;
			}
			ImpactDataSet impactDataSet = null;
			xmlaResults = RunCommand(xmlaRequest, new List<IXmlaParameter>(), !model.Server.CaptureXml, impactSinceVersion, db.Parent, out impactDataSet);
			if (!model.Server.CaptureXml)
			{
				_ = xmlaResults.ContainsErrors;
				if (xmlaResults.ContainsErrors)
				{
					return false;
				}
				StringComparerInfo stringComparer = DdlUtil.GetStringComparer(model.Culture, model.Collation);
				ServerImpact serverImpact = impactDataSet.ConvertToServerImpact(stringComparer);
				if (serverImpact.IsUnknown)
				{
					Model model2 = DdlUtil.DiscoverModel(db);
					model.CopyFrom(model2, CopyFlags.IncludeObjectIds);
					model.Version = model2.Version;
				}
				else
				{
					model.ApplyImpact(serverImpact);
				}
			}
		}
		return true;
	}

	internal static string GetSaveModelChangesScriptAsBatch(SaveOptions saveOptions, Database db, TxManager txManager)
	{
		IEnumerable<XElement> saveModelChangesScriptAsCommandSequence = GetSaveModelChangesScriptAsCommandSequence(saveOptions, db, txManager);
		string result = null;
		if (saveModelChangesScriptAsCommandSequence.Any())
		{
			XElement batchElement = DdlUtil.GetBatchElement(isTransactional: true);
			batchElement.Add(saveModelChangesScriptAsCommandSequence);
			try
			{
				result = batchElement.ToString();
			}
			catch (ArgumentException ex)
			{
				throw new InvalidOperationException(TomSR.Exception_FailedToGenerateXmlaRequest(ex.Message), ex);
			}
		}
		return result;
	}

	internal static IEnumerable<XElement> GetSaveModelChangesScriptAsCommandSequence(SaveOptions saveOptions, Database db, TxManager txManager)
	{
		bool forceSequencePoint = (saveOptions.SaveFlags & SaveFlags.ForceValidation) == SaveFlags.ForceValidation;
		ObjectChangelist cl = ObjectChangelist.Empty;
		if (!(txManager.CurrentSavepoint.Name == "Synced"))
		{
			if (!(txManager.CurrentSavepoint.Name == "Modified"))
			{
				throw Utils.CreateOopsException("We don't expect other save points except Synced and Modified");
			}
			cl = GetChangelistFromCurrentSavepoint(db, txManager);
		}
		if (cl.IsEmpty && !forceSequencePoint)
		{
			yield break;
		}
		IEnumerable<XElement> tabularRequests = DdlUtil.GetTabularRequests(((NamedComponent)db).ID, db.CompatibilityLevel, cl, saveOptions);
		foreach (XElement item in tabularRequests)
		{
			yield return item;
		}
	}

	internal static IEnumerable<string> GetSaveModelChangesScriptAsCommandTextSequence(SaveOptions saveOptions, Database db, TxManager txManager)
	{
		IEnumerable<XElement> commands = GetSaveModelChangesScriptAsCommandSequence(saveOptions, db, txManager);
		foreach (XElement command in commands)
		{
			string commandAsString;
			try
			{
				commandAsString = command.ToString();
			}
			catch (ArgumentException ex)
			{
				throw new InvalidOperationException(TomSR.Exception_FailedToGenerateXmlaRequest(ex.Message), ex);
			}
			yield return commandAsString;
		}
	}

	internal static ObjectChangelist GetChangelistFromCurrentSavepoint(Database db, TxManager txManager)
	{
		if (txManager == null || txManager.CurrentSavepoint == null)
		{
			return ObjectChangelist.Empty;
		}
		TxSavepoint currentSavepoint = txManager.CurrentSavepoint;
		return currentSavepoint.GetDeltaFromPrevious();
	}

	internal static XmlaResultCollection RunCommand(string commandText, IEnumerable<IXmlaParameter> parameters, bool requestImpact, long impactSinceVersion, Server server, out ImpactDataSet impactDataSet)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (requestImpact)
		{
			dictionary["ReturnAffectedObjects"] = XmlConvert.ToString(impactSinceVersion);
		}
		XmlaResultCollection result = default(XmlaResultCollection);
		if (requestImpact)
		{
			AmoDataReader val = server.ExecuteReader(commandText, ref result, (IDictionary)dictionary, true);
			try
			{
				if (val != null)
				{
					AmoDataAdapter val2 = new AmoDataAdapter(val);
					DataSet dataSet = new DataSet();
					((DataAdapter)(object)val2).Fill(dataSet);
					impactDataSet = new ImpactDataSet(dataSet, val.TopLevelAttributes);
					result = val.Results;
				}
				else
				{
					impactDataSet = null;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			result = server.Execute(commandText);
			impactDataSet = null;
		}
		return result;
	}
}
