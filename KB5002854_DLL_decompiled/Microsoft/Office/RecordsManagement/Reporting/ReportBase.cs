using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

public abstract class ReportBase
{
	public delegate string ReportNameGenerator(int reportNo);

	internal delegate void ReportPostProcessor(Stream reportStream, ReportBase excelTemplateReport);

	internal delegate Hashtable ReportParametersInitializer();

	private SPSite m_site;

	private string m_strFileName;

	private string m_strReportFileName;

	private static Guid s_guidUseSPResourcePath = new Guid("{36AD3049-B60A-4D76-BCAB-7A9C27062F62}");

	public SPSite Site => m_site;

	public string ReportName
	{
		get
		{
			if (string.IsNullOrEmpty(m_strReportFileName))
			{
				return DefaultReportName;
			}
			return m_strReportFileName;
		}
		internal set
		{
			m_strReportFileName = value;
			m_strFileName = null;
		}
	}

	protected internal abstract string DefaultReportName { get; }

	public abstract string Description { get; }

	public abstract string TemplateExtension { get; }

	public abstract string HttpContentType { get; }

	public virtual string QueryAssembly => Utility.PolicyAssemblyFullyQualifiedName;

	public abstract string QueryClass { get; }

	public virtual Hashtable DefaultQuery => null;

	public virtual string InjectionAssembly => Utility.PolicyAssemblyFullyQualifiedName;

	public abstract string InjectionClass { get; }

	public virtual Hashtable DefaultInjectionParameters => null;

	[PoundPercentUnsafe("Use FileNamePath instead", "c61647fc-d31b-4b74-b562-1dc6045eec87")]
	public string FileName
	{
		get
		{
			if (m_strFileName == null)
			{
				m_strFileName = GetReportFileName(ReportName, TemplateExtension);
			}
			return m_strFileName;
		}
	}

	public SPResourcePath FileNamePath
	{
		get
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "ReportBase.FileNameSwitch"))
			{
				return SPResourcePath.FromDecodedUrl(FileName);
			}
			return SPResourcePath.FromLegacyUrl(FileName);
		}
	}

	public virtual byte[] Template
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	protected ReportBase(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
	}

	internal abstract Stream GetTemplateStream();

	public IReportData GetReportData(Hashtable query)
	{
		return new ReportData(this, query);
	}

	internal IPushReportData GetPushReportData(ReportNameGenerator reportNameGenerator, ReportPostProcessor reportPostProcessor, ReportParametersInitializer reportParametersInitializer)
	{
		return new ReportData(reportNameGenerator, reportPostProcessor, reportParametersInitializer, this);
	}

	public void GenerateAndTransmitReport(Hashtable query, HttpContext context)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using IReportData reportData = GetReportData(query);
			if (reportData.GenerateNextReport())
			{
				ULSEvent.eventDlcRptReportIncomplete_s.Send(ReportName);
			}
			reportData.TransmitReport(context);
		}
		catch (OutOfMemoryException ex)
		{
			throw new SPException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_TooManyResults, CultureInfo.CurrentUICulture), (Exception)ex);
		}
	}

	public int AggregateReports(Hashtable query, SPFolder folder, ReportNameGenerator reportNameGenerator)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		if (reportNameGenerator == null)
		{
			throw new ArgumentNullException("reportNameGenerator");
		}
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		int num = 0;
		using (IReportData reportData = GetReportData(query))
		{
			try
			{
				bool flag;
				do
				{
					ReportName = reportNameGenerator(num);
					flag = reportData.GenerateNextReport();
					SPFile val = folder.Files.Add(FileName, reportData.ReportStream);
					if ((int)val.CheckOutType != 2)
					{
						try
						{
							val.CheckIn(string.Empty);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(930773623u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Unable to checkin report {0} ({1}).", FileName, ex.Message);
						}
					}
					num++;
				}
				while (flag);
			}
			catch (ReportEmptyException)
			{
			}
		}
		return num;
	}

	internal int AggregateReports(Hashtable query, DirectoryInfo folder, ReportNameGenerator reportNameGenerator)
	{
		if (reportNameGenerator == null)
		{
			throw new ArgumentNullException("reportNameGenerator");
		}
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (!folder.Exists)
		{
			throw new FileNotFoundException(folder.FullName);
		}
		int num = 0;
		using (IReportData reportData = GetReportData(query))
		{
			try
			{
				bool flag;
				do
				{
					ReportName = reportNameGenerator(num);
					flag = reportData.GenerateNextReport();
					using (FileStream destination = File.OpenWrite(Path.Combine(folder.FullName, FileName)))
					{
						reportData.ReportStream.Position = 0L;
						reportData.ReportStream.CopyTo(destination);
					}
					num++;
				}
				while (flag);
			}
			catch (ReportEmptyException)
			{
			}
		}
		return num;
	}

	internal static string TrimReportName(string strReportName)
	{
		if (string.IsNullOrEmpty(strReportName))
		{
			throw new ArgumentNullException("strReportName");
		}
		strReportName = strReportName.Trim();
		if (strReportName.Length > 120)
		{
			strReportName = strReportName.Substring(0, 120);
			strReportName = strReportName.TrimEnd();
		}
		return strReportName;
	}

	internal static string GetReportFileName(string strReportName, bool encodeSpace)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildReportFileName(stringBuilder, strReportName, encodeSpace);
		return stringBuilder.ToString();
	}

	internal static string GetReportFileName(string strReportName, string strTemplateExtension)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildReportFileName(stringBuilder, strReportName, encodeSpace: true);
		if (!string.IsNullOrEmpty(strTemplateExtension))
		{
			if (strTemplateExtension[0] != '.')
			{
				stringBuilder.Append('.');
			}
			stringBuilder.Append(strTemplateExtension);
		}
		return stringBuilder.ToString();
	}

	private static void BuildReportFileName(StringBuilder sbReturn, string strReportName, bool encodeSpace)
	{
		if (string.IsNullOrEmpty(strReportName))
		{
			throw new ArgumentNullException("strReportName");
		}
		foreach (char c in strReportName)
		{
			switch (c)
			{
			case '/':
				sbReturn.Append('-');
				break;
			case '[':
				sbReturn.Append('(');
				break;
			case ']':
				sbReturn.Append(')');
				break;
			case ' ':
				sbReturn.Append(encodeSpace ? '_' : ' ');
				break;
			default:
				sbReturn.Append(c);
				break;
			case '"':
			case '#':
			case '%':
			case '&':
			case '\'':
			case ',':
			case ':':
			case '<':
			case '>':
			case '?':
			case '\\':
				break;
			}
		}
	}

	internal static string GenerateReportFileName(PolicyResourceManager.Ids idsReportNameTemplate, string strReportId, DateTime timeStamp, int reportNo)
	{
		if (string.IsNullOrEmpty(strReportId))
		{
			throw new ArgumentNullException("strReportId");
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		if (idsReportNameTemplate != PolicyResourceManager.Ids.IDS_Null)
		{
			stringBuilder.Append(TrimReportName(Utility.GetResourceString(idsReportNameTemplate, strReportId)));
		}
		else
		{
			stringBuilder.Append(TrimReportName(strReportId));
		}
		if (timeStamp > DateTime.MinValue)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(timeStamp.ToString("s", CultureInfo.InvariantCulture));
		}
		if (reportNo > 0)
		{
			stringBuilder.Append(" (");
			stringBuilder.Append((reportNo + 1).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}

	internal static string StrPrettyPrint(object oStr)
	{
		if (oStr != null)
		{
			if (oStr is string result)
			{
				return result;
			}
			if (oStr is Guid)
			{
				return StrPrettyPrintGuid(oStr);
			}
			if (oStr is DateTime dateTime)
			{
				if (dateTime.Kind == DateTimeKind.Local)
				{
					dateTime = dateTime.ToUniversalTime();
				}
				return dateTime.ToOADate().ToString(CultureInfo.InvariantCulture);
			}
			if (oStr is int num)
			{
				return num.ToString(CultureInfo.InvariantCulture);
			}
			if (oStr is double num2)
			{
				return num2.ToString(CultureInfo.InvariantCulture);
			}
			return oStr.ToString();
		}
		return string.Empty;
	}

	internal static string StrPrettyPrintYesNo(bool b)
	{
		return Utility.GetSharePointResourceString(b ? "Yes" : "No");
	}

	internal static string StrPrettyPrintGuid(object oId)
	{
		if (oId != null)
		{
			return ((oId is Guid) ? ((Guid)oId) : new Guid(oId.ToString())).ToString("B", CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	internal static string StrPrettyDateInWebLocale(SPWeb web, DateTime dt, SPDateFormat dateFormat)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
		{
			return SPUtility.FormatDate(web, dt, dateFormat);
		}
		return string.Empty;
	}

	internal static string StrPrettyDateInWebLocale(SPWeb web, DateTime dt)
	{
		if (dt == DateTime.MinValue || dt == DateTime.MaxValue)
		{
			return string.Empty;
		}
		SPRegionalSettings val = ((web.CurrentUser != null) ? web.CurrentUser.RegionalSettings : null);
		if (val == null)
		{
			val = web.RegionalSettings;
		}
		if (dt.Kind == DateTimeKind.Local)
		{
			dt = dt.ToUniversalTime();
		}
		dt = val.TimeZone.UTCToLocalTime(dt);
		return StrPrettyPrint(dt);
	}
}
