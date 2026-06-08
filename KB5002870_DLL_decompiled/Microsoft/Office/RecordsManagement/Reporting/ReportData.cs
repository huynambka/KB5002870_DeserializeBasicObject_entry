using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal class ReportData : IReportData, IPushReportData, IDisposable
{
	private ReportBase m_report;

	private Hashtable m_query;

	private IReportDataSource m_reportDataSrc;

	private IReportGenerator m_reportGenerator;

	private byte[] m_rgbReport;

	private Stream m_stmReport;

	private int m_iCurrentReportNumber;

	private int m_iNextReportRowNumber;

	private ReportBase.ReportNameGenerator m_reportNameGenerator;

	private ReportBase.ReportPostProcessor m_reportPostProcessor;

	private ReportBase.ReportParametersInitializer m_reportParametersInitializer;

	public Stream ReportStream
	{
		get
		{
			if (m_stmReport == null)
			{
				if (m_reportGenerator != null)
				{
					m_stmReport = m_reportGenerator.OpenReportStream();
				}
				else if (m_rgbReport != null)
				{
					m_stmReport = new MemoryStream(m_rgbReport, writable: false);
				}
			}
			return m_stmReport;
		}
	}

	public ReportData(ReportBase.ReportNameGenerator reportNameGenerator, ReportBase.ReportPostProcessor reportPostProcessor, ReportBase.ReportParametersInitializer reportParametersInitializer, ReportBase reportToInitialize)
	{
		if (reportNameGenerator == null || reportToInitialize == null)
		{
			throw new ArgumentNullException("reportNameGenerator | reportToInitialize");
		}
		m_iCurrentReportNumber = -1;
		m_reportNameGenerator = reportNameGenerator;
		m_reportPostProcessor = reportPostProcessor;
		m_reportParametersInitializer = reportParametersInitializer;
		m_report = reportToInitialize;
		ExcelTemplateReport excelTemplateReport = (ExcelTemplateReport)reportToInitialize;
		if (excelTemplateReport == null)
		{
			throw new InvalidCastException("reportToInitialize");
		}
		IReportingInjection reportingInjection = null;
		EnsureReportGenerator(ref reportingInjection);
	}

	public void WriteNextRow(string[] rgstrColData)
	{
		if (m_reportGenerator == null)
		{
			throw new ArgumentNullException("m_reportGenerator");
		}
		if (rgstrColData == null)
		{
			throw new ArgumentNullException("rgstrColData");
		}
		IReportingInjection reportingInjection = null;
		int maxRows = m_reportGenerator.MaxRows;
		if (m_iNextReportRowNumber >= maxRows || (m_iNextReportRowNumber == 0 && m_iCurrentReportNumber == -1))
		{
			if (m_iNextReportRowNumber >= maxRows)
			{
				EndPushReport();
			}
			m_iCurrentReportNumber++;
			m_iNextReportRowNumber = 0;
			string strReportName = m_reportNameGenerator(m_iCurrentReportNumber);
			m_report.ReportName = ReportBase.TrimReportName(strReportName);
			CloseCurrentReport();
			EnsureReportGenerator(ref reportingInjection);
			Hashtable injectionParameters = GetInjectionParameters();
			m_reportGenerator.StartReport(m_report.GetTemplateStream(), injectionParameters);
		}
		m_reportGenerator.InjectDataRow(rgstrColData);
		m_iNextReportRowNumber++;
	}

	public void EndPushReport()
	{
		m_reportGenerator.EndReport();
		if (m_reportPostProcessor != null)
		{
			m_reportPostProcessor(ReportStream, (ExcelTemplateReport)m_report);
		}
	}

	private Hashtable GetInjectionParameters()
	{
		Hashtable hashtable = m_report.DefaultInjectionParameters;
		if (hashtable == null)
		{
			hashtable = new Hashtable();
		}
		hashtable["FileName"] = m_report.FileName;
		hashtable["Site Url"] = m_report.Site.Url;
		if (m_reportParametersInitializer != null)
		{
			Hashtable hashtable2 = m_reportParametersInitializer();
			IDictionaryEnumerator enumerator = hashtable2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				hashtable[enumerator.Key] = enumerator.Value;
			}
		}
		return hashtable;
	}

	public ReportData(ReportBase report, Hashtable query)
	{
		if (report == null)
		{
			throw new ArgumentNullException("report");
		}
		m_report = report;
		m_query = ((query != null) ? query : m_report.DefaultQuery);
	}

	public void Dispose()
	{
		CloseCurrentReport();
		if (m_reportDataSrc != null)
		{
			m_reportDataSrc.Dispose();
			m_reportDataSrc = null;
		}
	}

	private void CloseCurrentReport()
	{
		m_rgbReport = null;
		if (m_stmReport != null)
		{
			m_stmReport.Close();
			m_stmReport = null;
		}
		if (m_reportGenerator != null)
		{
			m_reportGenerator.Dispose();
			m_reportGenerator = null;
		}
	}

	private void EnsureReportDataSource(ref IReportingQuery reportingQuery)
	{
		if (m_reportDataSrc != null || reportingQuery != null)
		{
			return;
		}
		try
		{
			object obj = Utility.CreateInstanceOfType<object>(m_report.QueryAssembly, m_report.QueryClass, fThrowOnError: true, fCacheInstances: false);
			m_reportDataSrc = obj as IReportDataSource;
			reportingQuery = obj as IReportingQuery;
			if (m_reportDataSrc == null && reportingQuery == null)
			{
				throw new InvalidCastException();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRptCantLoadDataSource_sss.Send(m_report.QueryClass, m_report.QueryAssembly, ex.ToString());
			throw;
		}
	}

	private void EnsureReportGenerator(ref IReportingInjection reportingInjection)
	{
		try
		{
			object obj = Utility.CreateInstanceOfType<object>(m_report.InjectionAssembly, m_report.InjectionClass, fThrowOnError: true, fCacheInstances: false);
			m_reportGenerator = obj as IReportGenerator;
			reportingInjection = obj as IReportingInjection;
			if (m_reportGenerator == null && reportingInjection == null)
			{
				throw new InvalidCastException();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRptCantLoadGenerator_sss.Send(m_report.InjectionClass, m_report.InjectionAssembly, ex.ToString());
			throw;
		}
	}

	private static bool FCanGenerateReportOld(IReportingQuery reportingQuery, IReportingInjection reportingInjection)
	{
		if (reportingQuery != null)
		{
			return reportingInjection != null;
		}
		return false;
	}

	private bool FCanGenerateReport()
	{
		if (m_reportDataSrc != null)
		{
			return m_reportGenerator != null;
		}
		return false;
	}

	public bool GenerateNextReport()
	{
		IReportingQuery reportingQuery = null;
		IReportingInjection reportingInjection = null;
		bool flag = m_reportDataSrc == null;
		CloseCurrentReport();
		EnsureReportDataSource(ref reportingQuery);
		EnsureReportGenerator(ref reportingInjection);
		if (!FCanGenerateReport() || FCanGenerateReportOld(reportingQuery, reportingInjection))
		{
			throw new InvalidCastException();
		}
		try
		{
			Hashtable hashtable = m_report.DefaultInjectionParameters;
			if (hashtable == null)
			{
				hashtable = new Hashtable();
			}
			hashtable["FileName"] = m_report.FileName;
			hashtable["Site Url"] = m_report.Site.Url;
			if (FCanGenerateReport())
			{
				int minRows = m_reportGenerator.MinRows;
				int maxRows = m_reportGenerator.MaxRows;
				int i = 0;
				if (flag)
				{
					m_reportDataSrc.StartQuery(m_report.Site, m_query);
				}
				m_reportDataSrc.StartReport(hashtable);
				m_reportGenerator.StartReport(m_report.GetTemplateStream(), hashtable);
				for (; i < maxRows; i++)
				{
					if (!m_reportDataSrc.HasMoreData)
					{
						break;
					}
					string[] nextDataRow = m_reportDataSrc.GetNextDataRow();
					if (nextDataRow == null)
					{
						break;
					}
					m_reportGenerator.InjectDataRow(nextDataRow);
				}
				m_reportGenerator.EndReport();
				if (i < minRows)
				{
					throw new ReportEmptyException();
				}
				return m_reportDataSrc.HasMoreData;
			}
			object[][,] array = reportingQuery.RetrieveData(m_report.Site, m_query);
			if (array == null || array.Length == 0 || (reportingInjection is ExcelInjector && array[0].GetLength(0) <= 1))
			{
				throw new ReportEmptyException();
			}
			m_rgbReport = reportingInjection.InjectData(m_report.Template, array, hashtable);
			return false;
		}
		catch (OutOfMemoryException ex)
		{
			ULSEvent.eventDlcRptOutOfMemory_ss.Send(m_report.ReportName, ex.ToString());
			throw;
		}
	}

	public void TransmitReport(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.Response.Clear();
		context.Response.ContentType = m_report.HttpContentType;
		context.Response.AppendHeader("Content-Disposition", "attachment; filename=\"" + SPHttpUtility.UrlEncodeFilenameForHttpHeader(Path.GetFileName(m_report.FileName)) + "\"");
		if (ReportStream != null)
		{
			context.Response.AppendHeader("Content-Length", ReportStream.Length.ToString(CultureInfo.InvariantCulture));
			ReportStream.Position = 0L;
			byte[] array = new byte[4096];
			while (true)
			{
				int num = ReportStream.Read(array, 0, array.Length);
				if (num <= 0)
				{
					break;
				}
				if (num != array.Length)
				{
					Array.Resize(ref array, num);
				}
				context.Response.BinaryWrite(array);
			}
			context.Response.Flush();
			context.Response.End();
			return;
		}
		throw new InvalidOperationException();
	}

	public byte[] GetBytes()
	{
		if (m_rgbReport == null)
		{
			if (m_reportGenerator == null)
			{
				throw new InvalidOperationException();
			}
			Stream reportStream = ReportStream;
			long position = reportStream.Position;
			ReportStream.Seek(0L, SeekOrigin.Begin);
			m_rgbReport = new byte[checked((int)reportStream.Length)];
			reportStream.Read(m_rgbReport, 0, m_rgbReport.Length);
			reportStream.Seek(position, SeekOrigin.Begin);
		}
		return m_rgbReport;
	}
}
