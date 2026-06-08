using System;
using System.IO;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal class ExcelTemplateReport : ReportBase
{
	private string m_strReportName;

	private string m_strReportDescription;

	private string m_strTemplateFileName;

	private string m_strQueryClass;

	private string m_strReportGeneratorClass;

	protected internal sealed override string DefaultReportName => m_strReportName;

	public sealed override string Description => m_strReportDescription;

	internal string TemplateFileName => m_strTemplateFileName;

	public sealed override string TemplateExtension => Path.GetExtension(m_strTemplateFileName);

	public sealed override string HttpContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

	public sealed override string QueryClass => m_strQueryClass;

	public sealed override string InjectionClass => m_strReportGeneratorClass;

	public ExcelTemplateReport(SPSite site, string strTemplateFileName, string strQueryClass, string strReportGeneratorClass)
		: this(site, Path.GetFileNameWithoutExtension(strTemplateFileName), string.Empty, strTemplateFileName, strQueryClass, strReportGeneratorClass)
	{
	}

	public ExcelTemplateReport(SPSite site, string strReportName, string strReportDescription, string strTemplateFileName, string strQueryClass, string strReportGeneratorClass)
		: base(site)
	{
		if (!File.Exists(strTemplateFileName))
		{
			throw new ArgumentException("strTemplateFileName");
		}
		if (string.IsNullOrEmpty(strQueryClass))
		{
			throw new ArgumentNullException("strQueryClass");
		}
		if (string.IsNullOrEmpty(strReportGeneratorClass))
		{
			throw new ArgumentNullException("strReportGeneratorClass");
		}
		m_strReportName = strReportName;
		m_strReportDescription = strReportDescription;
		m_strTemplateFileName = strTemplateFileName;
		m_strQueryClass = strQueryClass;
		m_strReportGeneratorClass = strReportGeneratorClass;
	}

	internal sealed override Stream GetTemplateStream()
	{
		Stream stm = null;
		SecurityContext.RunAsProcess(delegate
		{
			stm = File.OpenRead(m_strTemplateFileName);
		});
		return stm;
	}
}
