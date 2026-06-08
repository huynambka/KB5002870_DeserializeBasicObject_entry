using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal class GhostExcelTemplateReport : ExcelTemplateReport, IReportingGalleryReport
{
	private ReportingGallery m_rg;

	private Guid m_id;

	private string m_strCategory;

	private string m_strSubcategory;

	private string m_strQueryBuilder;

	private Hashtable m_defaultQuery;

	private Hashtable m_defaultInjectionParams;

	public Guid Id => m_id;

	public string Category => m_strCategory;

	public string Subcategory => m_strSubcategory;

	public string IconUrl => SPUtility.MapToIcon(m_rg.Web, TemplateExtension, string.Empty);

	public string QueryBuilder => m_strQueryBuilder;

	public override Hashtable DefaultQuery
	{
		get
		{
			if (m_defaultQuery != null)
			{
				return (Hashtable)m_defaultQuery.Clone();
			}
			return null;
		}
	}

	public override Hashtable DefaultInjectionParameters
	{
		get
		{
			if (m_defaultInjectionParams != null)
			{
				return (Hashtable)m_defaultInjectionParams.Clone();
			}
			return null;
		}
	}

	public GhostExcelTemplateReport(ReportingGallery rg, Guid id, string strReportName, string strCategory, string strSubcategory, string strReportDescription, string strTemplateFileName, string strQueryClass, string strReportGeneratorClass, string strQueryBulder, Hashtable defaultQuery, Hashtable defaultInjectionParams)
		: base(rg.Web.Site, strReportName, strReportDescription, strTemplateFileName, strQueryClass, strReportGeneratorClass)
	{
		m_rg = rg;
		m_id = id;
		m_strCategory = strCategory;
		m_strSubcategory = strSubcategory;
		m_strQueryBuilder = strQueryBulder;
		m_defaultQuery = defaultQuery;
		m_defaultInjectionParams = defaultInjectionParams;
	}
}
