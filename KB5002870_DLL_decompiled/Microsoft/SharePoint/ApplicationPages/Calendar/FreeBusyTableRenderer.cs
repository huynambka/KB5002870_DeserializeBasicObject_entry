using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class FreeBusyTableRenderer
{
	private const string c_FreeBusyRootDivId = "FreeBusyRootDiv";

	private const string c_cssFreeBusyHeadSpan = "ms-fb-head";

	private const string c_cssFreeBusyBodySpan = "ms-fb-body";

	private const string c_cssFreeBusySelectTr = "ms-fb-select";

	private const string c_cssFreeBusySummaryTr = "ms-fb-summary";

	private const string c_cssFreeBusyEntityTr = "ms-fb-entity";

	private const string c_cssFreeBusyBorderCell = "ms-fb-border";

	private const string c_cssFreeBusyRootDiv = "ms-fb-root";

	private const string c_cssFreeBusyTimeDiv = "ms-fb-time";

	private const string c_cssFreeBusyEntityNameDiv = "ms-fb-name";

	private DateOptions m_dateOptions;

	internal bool Time24 { get; set; }

	protected DateOptions DateOptions => m_dateOptions;

	internal FreeBusyTableRenderer(DateOptions dateOpt)
	{
		m_dateOptions = dateOpt;
	}

	internal void Render(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "FreeBusyRootDiv");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-root");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderHeadPart(writer);
		RenderBodyPart(writer);
		writer.RenderEndTag();
		writer.Flush();
	}

	internal void Render(StringBuilder sb)
	{
		Render(new HtmlTextWriter(new StringWriter(sb, CultureInfo.InvariantCulture)));
	}

	private void RenderHeadPart(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-head");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-time");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.RenderBeginTag(HtmlTextWriterTag.Th);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
		RenderTime(writer, "&#160;", "<span>&#160;</span>", bAMPMFirst: false);
		writer.RenderEndTag();
		writer.RenderEndTag();
		RenderEntityHeadSelectTR(writer);
		RenderEntityHeadAllAttendeesTR(writer);
		RenderEntityHeadEntityTR(writer);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderEntityHeadEntityTR(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-entity");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderEntityHeadSelectTR(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-select");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.Write("<div></div>");
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderEntityHeadAllAttendeesTR(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-summary");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPResource.GetString("FreeBusyAllAttendees"));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderBodyPart(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-body");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		RenderBodyHeader(writer);
		RenderEntityBodyTR(writer, "ms-fb-select");
		RenderEntityBodyTR(writer, "ms-fb-summary");
		RenderEntityBodyTR(writer, "ms-fb-entity");
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderEntityBodyTR(HtmlTextWriter writer, string cssClass)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClass);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		int num = 0;
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				if (num == 47)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-border");
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.RenderEndTag();
				num++;
			}
		}
		writer.RenderEndTag();
	}

	private void RenderBodyHeader(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-time");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		for (int i = 0; i < 24; i++)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			bool bAMPMFirst = false;
			string ampm = "";
			string time;
			if (Time24)
			{
				time = i.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				time = DateOptions.Get12Hours()[i];
				if (i % 12 == 0)
				{
					ampm = ((i < 12) ? DateOptions.AMDesignator : DateOptions.PMDesignator);
				}
				bAMPMFirst = DateOptions.TimePattern12Hour != null && DateOptions.TimePattern12Hour[0] == 't';
			}
			RenderTime(writer, ampm, time, bAMPMFirst);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}

	private void RenderTime(HtmlTextWriter writer, string ampm, string time, bool bAMPMFirst)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		if (bAMPMFirst)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Sup);
			writer.Write(ampm);
			writer.RenderEndTag();
			writer.Write(time);
		}
		else
		{
			writer.Write(time);
			writer.RenderBeginTag(HtmlTextWriterTag.Sup);
			writer.Write(ampm);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}
}
