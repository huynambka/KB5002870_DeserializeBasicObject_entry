using System;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.Storage;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal class ConversionStoreItem : StoreItem
{
	private ViewFormat m_conversionFormat;

	private string m_outputFileName;

	public ViewFormat ConversionFormat => m_conversionFormat;

	public override OutputFormat OutputFormat => ViewFormatHelper.GetOutputFormat(m_conversionFormat, (string)null, false);

	public override string ItemName => m_outputFileName;

	public ConversionStoreItem(ViewFormat format)
		: this(format, GetOutputFileName(format))
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_0002: Unknown result type (might be due to invalid IL or missing references)


	public ConversionStoreItem(ViewFormat format, string fileName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_conversionFormat = format;
		m_outputFileName = fileName;
	}

	private static string GetOutputFileName(ViewFormat format)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		if ((int)format != 4)
		{
			switch (format - 14)
			{
			default:
				switch (format - 33)
				{
				case 2:
					break;
				case 0:
					return "output.ppsx";
				case 1:
					return "output.potx";
				default:
					goto end_IL_0008;
				}
				goto case 1;
			case 1:
				return "output.pptx";
			case 4:
				return "output.pdf";
			case 0:
				return "output.png";
			case 2:
			case 3:
				break;
				end_IL_0008:
				break;
			}
			throw new ArgumentException("Specified format is not supported", "format");
		}
		return "output.xps";
	}
}
