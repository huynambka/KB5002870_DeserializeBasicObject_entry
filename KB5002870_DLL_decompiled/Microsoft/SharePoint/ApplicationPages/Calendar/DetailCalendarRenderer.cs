using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal abstract class DetailCalendarRenderer : AjaxCalendarTableRenderer
{
	protected const string c_cssDetailTable = "ms-acal-detail";

	protected const string c_cssAlldayRow = "ms-acal-allday";

	protected const string c_cssTimeCell = "ms-acal-detailtime";

	protected const string c_cssHourCell00 = "ms-acal-hour00";

	protected const string c_cssHourCell30 = "ms-acal-hour30";

	internal int WorkDayStartHour { get; set; }

	internal int WorkDayEndHour { get; set; }

	internal bool Time24 { get; set; }

	protected abstract int NumberOfDays { get; }

	public DetailCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
	}

	protected bool IsWorkHour(int hour)
	{
		if (hour >= WorkDayStartHour)
		{
			return hour < WorkDayEndHour;
		}
		return false;
	}

	protected bool IsHourVisible(int hour)
	{
		if (hour >= WorkDayStartHour - 1)
		{
			return hour < WorkDayEndHour + 2;
		}
		return false;
	}

	protected void RenderBodyRows(int startJDay)
	{
		RenderAlldayRow();
		RenderHourRows(startJDay);
	}

	private void RenderHourRows(int startJDay)
	{
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				string value = ((j == 0) ? "ms-acal-hour00" : "ms-acal-hour30");
				if (!IsHourVisible(i))
				{
					base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, value);
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				if (j == 0)
				{
					base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
					if (base.CanUserCreateItem)
					{
						base.Writer.AddAttribute("evtid", "click_time");
						base.Writer.AddAttribute("time", i.ToString(CultureInfo.InvariantCulture));
						base.Writer.AddAttribute("href", "javascript:void(0);");
						base.Writer.RenderBeginTag(HtmlTextWriterTag.A);
						RenderTime(i);
						base.Writer.RenderEndTag();
					}
					else
					{
						RenderTime(i);
					}
					base.Writer.RenderEndTag();
				}
				else
				{
					base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
					base.Writer.RenderEndTag();
				}
				for (int k = 0; k < NumberOfDays; k++)
				{
					if (!base.DateOptions.IsWorkDay((startJDay + k + 1) % 7) || !IsWorkHour(i))
					{
						base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
					}
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
					base.Writer.RenderEndTag();
				}
				base.Writer.RenderEndTag();
			}
		}
	}

	protected void RenderTime(int ihour)
	{
		string text;
		string hour;
		if (Time24)
		{
			text = ihour.ToString(CultureInfo.InvariantCulture);
			hour = text;
		}
		else
		{
			text = base.DateOptions.Get12Hours()[ihour];
			hour = ((ihour < 12) ? base.DateOptions.AMDesignator : base.DateOptions.PMDesignator);
			hour = ((base.DateOptions.TimePattern12Hour == null || base.DateOptions.TimePattern12Hour[0] != 't') ? (text + " " + hour) : (hour + " " + text));
		}
		if (ihour == 12 || ihour == WorkDayStartHour - 1)
		{
			RenderTimeHiddenSpan(text);
			RenderTimeSpan(hour);
		}
		else
		{
			RenderTimeSpan(text);
			RenderTimeHiddenSpan(hour);
		}
	}

	private void RenderTimeSpan(string hour)
	{
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
		base.Writer.Write(hour);
		base.Writer.RenderEndTag();
	}

	private void RenderTimeHiddenSpan(string hour)
	{
		base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
		base.Writer.Write(hour);
		base.Writer.RenderEndTag();
	}

	private void RenderAlldayRow()
	{
		base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-allday");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		for (int i = 0; i < NumberOfDays; i++)
		{
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
			base.Writer.RenderEndTag();
		}
		base.Writer.RenderEndTag();
	}
}
