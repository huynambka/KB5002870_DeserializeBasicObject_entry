using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ImportanceMatrix : PJServerCallBack
{
	private bool bSaving;

	private AnalysisDataSet dsAnalysis;

	private Guid analysisUid;

	private string DataChangeList;

	protected override void ProcessRequest()
	{
		try
		{
			ExtractFormValues();
			UpdateAnalysisDSet();
			PerformPSIAction();
		}
		catch (SoapException e)
		{
			AppendErrorList(new PSClientError(e).GetAllErrors());
		}
		catch
		{
			AppendErrorList("-1");
		}
	}

	protected void ExtractFormValues()
	{
		try
		{
			bSaving = GetInputAsBoolean("idSaving");
			DataChangeList = GetInputAsString("idDataGridChangeList");
			string inputAsString = GetInputAsString("idXmlAnalysis");
			dsAnalysis = new AnalysisDataSet();
			if (inputAsString.Length > 0)
			{
				using StringReader reader = new StringReader(inputAsString);
				dsAnalysis.ReadXml(reader);
				dsAnalysis.AcceptChanges();
			}
			analysisUid = dsAnalysis.Analysis[0].ANALYSIS_UID;
		}
		catch (Exception)
		{
			throw new ArgumentException(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_FORMINPUT"));
		}
	}

	protected void UpdateAnalysisDSet()
	{
		if (DataChangeList.Length <= 0)
		{
			return;
		}
		string[] array = DataChangeList.Split('\n', '\r');
		Dictionary<Guid, Dictionary<Guid, Guid>> dictionary = new Dictionary<Guid, Dictionary<Guid, Guid>>(dsAnalysis.AnalysisProjects.Count);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length == 0)
			{
				continue;
			}
			string[] array2 = array[i].Split('\t');
			if (array2.Length != 3)
			{
				continue;
			}
			Guid key = new Guid(array2[0]);
			Guid key2 = new Guid(array2[1]);
			Guid value = new Guid(array2[2]);
			if (dictionary.TryGetValue(key, out var value2))
			{
				if (value2.ContainsKey(key2))
				{
					value2[key2] = value;
				}
				else
				{
					value2.Add(key2, value);
				}
			}
			else
			{
				value2 = new Dictionary<Guid, Guid>();
				value2.Add(key2, value);
				dictionary.Add(key, value2);
			}
		}
		foreach (Guid key3 in dictionary.Keys)
		{
			foreach (Guid key4 in dictionary[key3].Keys)
			{
				Guid lT_STRUCT_UID = dictionary[key3][key4];
				AnalysisDataSet.AnalysisProjectImpactRow analysisProjectImpactRow = dsAnalysis.AnalysisProjectImpact.FindByANALYSIS_UIDPROJ_UIDDRIVER_UID(analysisUid, key3, key4);
				if (analysisProjectImpactRow == null)
				{
					if (!lT_STRUCT_UID.Equals(Guid.Empty))
					{
						analysisProjectImpactRow = dsAnalysis.AnalysisProjectImpact.NewAnalysisProjectImpactRow();
						analysisProjectImpactRow.ANALYSIS_UID = analysisUid;
						analysisProjectImpactRow.PROJ_UID = key3;
						analysisProjectImpactRow.DRIVER_UID = key4;
						analysisProjectImpactRow.LT_STRUCT_UID = lT_STRUCT_UID;
						dsAnalysis.AnalysisProjectImpact.AddAnalysisProjectImpactRow(analysisProjectImpactRow);
					}
				}
				else if (lT_STRUCT_UID.Equals(Guid.Empty))
				{
					analysisProjectImpactRow.Delete();
				}
				else
				{
					analysisProjectImpactRow.LT_STRUCT_UID = lT_STRUCT_UID;
				}
			}
		}
	}

	protected void PerformPSIAction()
	{
		Guid jobUid = PSUtility.NewSequentialUid();
		base.PjContext.PSI.PortfolioAnalysesWebService.QueueUpdateAnalysis(dsAnalysis, forceRefreshPlannerData: false, jobUid);
		SetData("jobUid", jobUid.ToString());
		if (bSaving)
		{
			dsAnalysis.AcceptChanges();
			SetData("projectsHavePriorities", (dsAnalysis.AnalysisProjectImpact.Count > 0) ? "true" : "false");
			SetData("idAnalysis", GetAnalysisXml());
		}
	}

	protected string GetAnalysisXml()
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		stringWriter.Write("<ROOT>");
		dsAnalysis.Analysis.WriteXml(stringWriter);
		dsAnalysis.AnalysisProjects.WriteXml(stringWriter);
		dsAnalysis.AnalysisProjectImpact.WriteXml(stringWriter);
		stringWriter.Write("</ROOT>");
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}
}
