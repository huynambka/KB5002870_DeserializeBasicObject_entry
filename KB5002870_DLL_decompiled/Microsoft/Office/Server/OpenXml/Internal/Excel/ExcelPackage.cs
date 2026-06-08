using System;

namespace Microsoft.Office.Server.OpenXml.Internal.Excel;

internal class ExcelPackage : OfficePackage
{
	public static readonly string SpreadsheetMLNS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

	public static MetroPartType ChartPartType = (MetroPartType)208;

	public static MetroContentType ChartContentType = (MetroContentType)14;

	public static MetroPartType DrawingPartType = (MetroPartType)22;

	public static MetroContentType DrawingContentType = (MetroContentType)25;

	public static MetroPartType TableXmlPartType = (MetroPartType)168;

	public static MetroContentType TableXmlContentType = (MetroContentType)222;

	public static MetroPartType WorksheetXmlPartType = (MetroPartType)172;

	public static MetroContentType WorksheetXmlContentType = (MetroContentType)230;

	private OfficePart m_partWorkbook = null;

	private ExcelStringTable m_xlstrtbl = null;

	public ExcelStringTable StringTable
	{
		get
		{
			if (m_xlstrtbl == null)
			{
				m_xlstrtbl = new ExcelStringTable(this);
			}
			return m_xlstrtbl;
		}
	}

	public OfficePart WorkbookPart
	{
		get
		{
			string strRelId = null;
			if (m_partWorkbook == null)
			{
				m_partWorkbook = EnsureRelatedPart((MetroPartType)134, (MetroContentType)120, out strRelId);
			}
			return m_partWorkbook;
		}
	}

	internal unsafe ExcelPackage(IByteStream* pibs)
		: base(OfficeApplication.Excel, pibs)
	{
	}

	protected override void DisposeCore()
	{
		ExcelStringTable xlstrtbl = m_xlstrtbl;
		if (xlstrtbl != null)
		{
			((IDisposable)xlstrtbl).Dispose();
			m_xlstrtbl = null;
		}
		OfficePart partWorkbook = m_partWorkbook;
		if (partWorkbook != null)
		{
			((IDisposable)partWorkbook).Dispose();
			m_partWorkbook = null;
		}
		base.DisposeCore();
	}

	public override void Save()
	{
		m_xlstrtbl?.Save();
		base.Save();
	}
}
