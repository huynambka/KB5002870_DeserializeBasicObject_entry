using System;
using System.Collections;
using System.Globalization;
using System.IO;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class Report : ReportBase, IReportingGalleryReport
{
	private SPListItem m_itemMetadata;

	private SPListItem m_itemTemplate;

	private GhostExcelTemplateReport m_ghostedReport;

	protected internal sealed override string DefaultReportName
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.ReportName);
			}
			return m_ghostedReport.DefaultReportName;
		}
	}

	public sealed override string Description
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.Description);
			}
			return m_ghostedReport.Description;
		}
	}

	public string IconUrl
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.IconUrl);
			}
			return m_ghostedReport.IconUrl;
		}
	}

	public Guid TemplateId
	{
		get
		{
			if (m_ghostedReport != null)
			{
				throw new InvalidOperationException();
			}
			return new Guid(GetMetadataStringField(ReportingGallery.Fields.TemplateId));
		}
	}

	public Guid Id
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return m_itemMetadata.UniqueId;
			}
			return m_ghostedReport.Id;
		}
	}

	public string Category
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.Category);
			}
			return m_ghostedReport.Category;
		}
	}

	public string Subcategory
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.Subcategory);
			}
			return m_ghostedReport.Subcategory;
		}
	}

	public CultureInfo Locale
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return new CultureInfo((int)m_itemMetadata[ReportingGallery.m_rgguidFieldIds[6]]);
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public sealed override Hashtable DefaultQuery
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return ReportingGallery.DeserializeQuery(GetMetadataStringField(ReportingGallery.Fields.DefaultQuery));
			}
			return m_ghostedReport.DefaultQuery;
		}
	}

	public sealed override string QueryAssembly
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.QueryAssembly);
			}
			return m_ghostedReport.QueryAssembly;
		}
	}

	public sealed override string QueryClass
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.QueryClass);
			}
			return m_ghostedReport.QueryClass;
		}
	}

	public string QueryBuilder
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.QueryBuilder);
			}
			return m_ghostedReport.QueryBuilder;
		}
	}

	public sealed override Hashtable DefaultInjectionParameters
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return ReportingGallery.DeserializeInjectionParameters(GetMetadataStringField(ReportingGallery.Fields.DefaultInjectionParameters));
			}
			return m_ghostedReport.DefaultInjectionParameters;
		}
	}

	public sealed override string InjectionAssembly
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.InjectionAssembly);
			}
			return m_ghostedReport.InjectionAssembly;
		}
	}

	public sealed override string InjectionClass
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.InjectionClass);
			}
			return m_ghostedReport.InjectionClass;
		}
	}

	public sealed override string HttpContentType
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return GetMetadataStringField(ReportingGallery.Fields.HttpContentType);
			}
			return m_ghostedReport.HttpContentType;
		}
	}

	public sealed override byte[] Template
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return m_itemTemplate.File.OpenBinary();
			}
			return m_ghostedReport.Template;
		}
	}

	public sealed override string TemplateExtension
	{
		get
		{
			if (m_ghostedReport == null)
			{
				return Path.GetExtension(m_itemTemplate.File.Url);
			}
			return m_ghostedReport.TemplateExtension;
		}
	}

	public Report(SPSite site, string name, string category, string subcategory, CultureInfo locale)
		: base(site)
	{
		ReportingGallery reportingGallery = new ReportingGallery(site);
		m_itemMetadata = reportingGallery.GetGalleryItem(name, category, subcategory, locale);
		if (m_itemMetadata == null)
		{
			m_ghostedReport = reportingGallery.GetGhostedReportByCategoryAndName(name, category, subcategory);
			if (m_ghostedReport == null)
			{
				throw new FileNotFoundException(string.Join(" - ", category, subcategory, name));
			}
			return;
		}
		try
		{
			m_itemTemplate = reportingGallery.GetTemplate(TemplateId);
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRptCantLoadTemplate_sss.Send(TemplateId.ToString("B", CultureInfo.InvariantCulture), base.ReportName, ex.ToString());
			throw;
		}
	}

	public Report(SPSite site, Guid reportId)
		: base(site)
	{
		ReportingGallery reportingGallery = new ReportingGallery(site);
		m_itemMetadata = reportingGallery.GetGalleryItem(reportId);
		if (m_itemMetadata == null)
		{
			m_ghostedReport = reportingGallery.GetGhostedReportById(reportId);
			if (m_ghostedReport == null)
			{
				throw new FileNotFoundException(reportId.ToString());
			}
			return;
		}
		try
		{
			m_itemTemplate = reportingGallery.GetTemplate(TemplateId);
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRptCantLoadTemplate_sss.Send(TemplateId.ToString("B", CultureInfo.InvariantCulture), base.ReportName, ex.ToString());
			throw;
		}
	}

	internal Report(ReportingGallery rg, SPListItem itemMetadata)
		: base((itemMetadata != null) ? itemMetadata.Web.Site : null)
	{
		m_itemMetadata = itemMetadata;
		if (m_itemMetadata == null)
		{
			throw new ArgumentNullException("itemMetadata");
		}
		try
		{
			m_itemTemplate = rg.GetTemplate(TemplateId);
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRptCantLoadTemplate_sss.Send(TemplateId.ToString("B", CultureInfo.InvariantCulture), base.ReportName, ex.ToString());
			throw;
		}
	}

	internal Report(GhostExcelTemplateReport ghostedReport)
		: base(ghostedReport?.Site)
	{
		if (ghostedReport == null)
		{
			throw new ArgumentNullException("ghostedReport");
		}
		m_ghostedReport = ghostedReport;
	}

	private string GetMetadataStringField(ReportingGallery.Fields fieldId)
	{
		return m_itemMetadata[ReportingGallery.m_rgguidFieldIds[(int)fieldId]]?.ToString();
	}

	internal sealed override Stream GetTemplateStream()
	{
		if (m_ghostedReport == null)
		{
			return m_itemTemplate.File.OpenBinaryStream();
		}
		return m_ghostedReport.GetTemplateStream();
	}

	[Obsolete("Please use GetReportData.", false)]
	public byte[] Generate(Hashtable query)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using IReportData reportData = GetReportData(query);
			if (reportData.GenerateNextReport())
			{
				ULSEvent.eventDlcRptReportIncomplete_s.Send(base.ReportName);
			}
			return reportData.GetBytes();
		}
		catch (OutOfMemoryException ex)
		{
			throw new SPException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_TooManyResults, CultureInfo.CurrentUICulture), (Exception)ex);
		}
	}
}
