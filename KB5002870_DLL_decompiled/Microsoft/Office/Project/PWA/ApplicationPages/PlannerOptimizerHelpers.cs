using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class PlannerOptimizerHelpers
{
	private AnalysisDataSet dsAnalysis;

	public PlannerOptimizerHelpers(AnalysisDataSet _dsAnalysis)
	{
		dsAnalysis = _dsAnalysis;
	}

	public string CreateForcedTree(PJContext context, Dictionary<string, byte> decisionColumnBackgrounds)
	{
		Guid guid = (dsAnalysis.Analysis[0].IsFORCE_IN_ALIAS_LT_UIDNull() ? Guid.Empty : dsAnalysis.Analysis[0].FORCE_IN_ALIAS_LT_UID);
		Guid guid2 = (dsAnalysis.Analysis[0].IsFORCE_OUT_ALIAS_LT_UIDNull() ? Guid.Empty : dsAnalysis.Analysis[0].FORCE_OUT_ALIAS_LT_UID);
		List<Guid> list = new List<Guid>(2);
		if (!guid.Equals(Guid.Empty))
		{
			list.Add(guid);
		}
		if (!guid2.Equals(Guid.Empty))
		{
			list.Add(guid2);
		}
		LookupTableDataSet lookupTableDataSet = null;
		if (list.Count > 0)
		{
			try
			{
				lookupTableDataSet = PJContext.Current.PSI.LookupTableWebService.ReadLookupTablesByUids(list.ToArray(), autoCheckOut: false, PJContext.Current.PageLCID);
			}
			catch (SoapException ex)
			{
				ULS.SendExceptionTag(835856u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ex, "Cannot load lookup table information for forced in/out settings");
				ULS.SendTraceTag(835857u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "Could not load lookup table for forced in/out settings. Will try to recover by loading lookup tables individually");
				lookupTableDataSet = HandleLookupTableException(ex, list);
			}
		}
		TextConverter textConv = new TextConverter(context);
		TPModelProducer tPModelProducer = new TPModelProducer();
		decisionColumnBackgrounds.Add(Optimizer.ForceInUid.ToString(), 1);
		string localizedString = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FIN");
		tPModelProducer.Insert(localizedString, localizedString, Optimizer.ForceInUid.ToString(null, CultureInfo.InvariantCulture), null);
		LookupTableDataSet.LookupTablesRow lt = lookupTableDataSet?.LookupTables.FindByLT_UID(guid);
		AddForceInForceOutLeafItemsToModel(tPModelProducer, lt, Optimizer.ForceInUid, guid, decisionColumnBackgrounds, 1, textConv);
		string localizedString2 = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FOUT");
		tPModelProducer.Insert(localizedString2, localizedString2, Optimizer.ForceOutUid.ToString(null, CultureInfo.InvariantCulture), null);
		decisionColumnBackgrounds.Add(Optimizer.ForceOutUid.ToString(), 2);
		lt = lookupTableDataSet?.LookupTables.FindByLT_UID(guid2);
		AddForceInForceOutLeafItemsToModel(tPModelProducer, lt, Optimizer.ForceOutUid, guid2, decisionColumnBackgrounds, 2, textConv);
		string localizedString3 = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FAUTO");
		tPModelProducer.Insert(localizedString3, localizedString3, Optimizer.AutoUid.ToString(null, CultureInfo.InvariantCulture), null);
		decisionColumnBackgrounds.Add(Optimizer.AutoUid.ToString(), 0);
		return tPModelProducer.SerializeModel();
	}

	private void AddForceInForceOutLeafItemsToModel(TPModelProducer model, LookupTableDataSet.LookupTablesRow lt, Guid forceInOutGuid, Guid ltUid, Dictionary<string, byte> decisionColumnBackgrounds, byte decisionColumnBackgroundValue, TextConverter textConv)
	{
		if (lt == null)
		{
			return;
		}
		CustomField.Type cFType = CustomFieldUtil.GetCFType(lt);
		LookupTableDataSet.LookupTableTreesRow[] lookupTableTreesRows = lt.GetLookupTableTreesRows();
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow in lookupTableTreesRows)
		{
			if (lookupTableTreesRow.LT_UID == ltUid)
			{
				string text = ((!lookupTableTreesRow.IsLT_VALUE_DESCNull() && !string.IsNullOrEmpty(lookupTableTreesRow.LT_VALUE_DESC)) ? (" - " + textConv.String.ToString(lookupTableTreesRow.LT_VALUE_DESC)) : "");
				string displayString = CustomFieldUtil.GetLookupTableRowValue(lookupTableTreesRow, CustomFieldUtil.GetSequenceFromCFType(cFType), PJContext.Current.ServerCurrency, PJContext.Current) + text;
				decisionColumnBackgrounds.Add(lookupTableTreesRow.LT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture), decisionColumnBackgroundValue);
				if (cFType != CustomField.Type.TEXT || lookupTableTreesRow.IsLT_VALUE_FULLNull())
				{
					model.Insert(displayString, CustomFieldUtil.GetLookupTableRowValue(lookupTableTreesRow, CustomFieldUtil.GetSequenceFromCFType(cFType), PJContext.Current.ServerCurrency, PJContext.Current), lookupTableTreesRow.LT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture), lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull() ? forceInOutGuid.ToString(null, CultureInfo.InvariantCulture) : lookupTableTreesRow.LT_PARENT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture));
				}
				else
				{
					model.Insert(displayString, lookupTableTreesRow.LT_VALUE_FULL, lookupTableTreesRow.LT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture), lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull() ? forceInOutGuid.ToString(null, CultureInfo.InvariantCulture) : lookupTableTreesRow.LT_PARENT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture));
				}
			}
		}
	}

	private LookupTableDataSet HandleLookupTableException(SoapException exception, List<Guid> ltUids)
	{
		if (ltUids == null)
		{
			throw new ArgumentNullException("ltUids", "Lookup table array cannot be null");
		}
		if (ltUids.Count == 0)
		{
			throw new ArgumentException("Lookup table array cannot be empty", "ltUids");
		}
		if (ltUids.Any((Guid g) => g == Guid.Empty))
		{
			throw new ArgumentException("Lookup table array cannot contain any empty guids", "ltUids");
		}
		PSClientError pSClientError = new PSClientError(exception);
		if (pSClientError.GetAllErrors().All((PSErrorInfo errInfo) => errInfo.ErrId == PSErrorID.GeneralItemDoesNotExist) && pSClientError.Count == ltUids.Count)
		{
			return null;
		}
		if (ltUids.Count < 2)
		{
			return null;
		}
		Guid guid = ltUids[0];
		Guid guid2 = ltUids[1];
		bool flag = pSClientError.GetArrayItemErrors("Array", guid)?.All((PSErrorInfo t) => t.ErrId == PSErrorID.GeneralItemDoesNotExist) ?? false;
		bool flag2 = pSClientError.GetArrayItemErrors("Array", guid2)?.All((PSErrorInfo t) => t.ErrId == PSErrorID.GeneralItemDoesNotExist) ?? false;
		if (flag && !flag2)
		{
			return ReadSingleLookupTableAlias(guid2, string.Format(CultureInfo.InvariantCulture, "Cannot load lookup table for forced out setting - lookup table Uid: {0}", new object[1] { guid2 }));
		}
		if (!flag && flag2)
		{
			return ReadSingleLookupTableAlias(guid, string.Format(CultureInfo.InvariantCulture, "Cannot load lookup table for forced in settings: {0}", new object[1] { guid }));
		}
		return null;
	}

	private LookupTableDataSet ReadSingleLookupTableAlias(Guid ltUid, string errorMessage)
	{
		try
		{
			return PJContext.Current.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { ltUid }, autoCheckOut: false, PJContext.Current.PageLCID);
		}
		catch (SoapException ex)
		{
			ULS.SendExceptionTag(835858u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ex, errorMessage);
			return null;
		}
	}
}
