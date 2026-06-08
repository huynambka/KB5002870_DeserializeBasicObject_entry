using System;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[ToolboxData("<{0}:LMTControl runat=server />")]
public class LMTControl : FloatableControl
{
	private string labelText;

	private string timeFormat;

	private string dateFormat;

	private string calendarName;

	private int timeZoneIndex;

	private string timeZoneText;

	private int timeZoneOffset;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Label text")]
	[Localizable(false)]
	public string LabelText
	{
		get
		{
			if (labelText != null)
			{
				return labelText;
			}
			return string.Empty;
		}
		set
		{
			labelText = value;
			if (labelText != null)
			{
				labelText = labelText.Trim();
			}
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Format of Last Modified time.")]
	[Localizable(false)]
	public string TimeFormat
	{
		get
		{
			if (timeFormat != null)
			{
				return timeFormat;
			}
			return string.Empty;
		}
		set
		{
			timeFormat = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Format of Last Modified Date.")]
	[Localizable(false)]
	public string DateFormat
	{
		get
		{
			if (dateFormat != null)
			{
				return dateFormat;
			}
			return string.Empty;
		}
		set
		{
			dateFormat = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("The name of the calendar used to represent the Last Modified date if not default for culture (currently only \"Japanese\" is allowed).")]
	[Localizable(false)]
	public string CalendarName
	{
		get
		{
			if (calendarName != null)
			{
				return calendarName;
			}
			return string.Empty;
		}
		set
		{
			if (value != null)
			{
				value = value.Trim();
				if (!value.Equals("Japanese", StringComparison.OrdinalIgnoreCase))
				{
					value = calendarName;
				}
			}
			calendarName = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Time Zone index")]
	[Localizable(false)]
	public int TimeZoneIndex
	{
		get
		{
			return timeZoneIndex;
		}
		set
		{
			timeZoneIndex = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Time Zone text")]
	[Localizable(false)]
	public string TimeZoneText
	{
		get
		{
			if (timeZoneText != null)
			{
				return timeZoneText;
			}
			return string.Empty;
		}
		set
		{
			timeZoneText = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("Time zone offset (in minutes) from GMT")]
	[Localizable(false)]
	public int TimeZoneOffset
	{
		get
		{
			return timeZoneOffset;
		}
		set
		{
			timeZoneOffset = value;
		}
	}

	public LMTControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		if (!Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height))
		{
			if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
				writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
			}
		}
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderBeginTag(writer);
		if (!Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.RenderEndTag();
		}
		base.RenderEndTag(writer);
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		try
		{
			SPWeb web = SPContext.Current.Web;
			string text = HttpUtility.HtmlEncode(LabelText);
			if (web == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(DateFormat) && string.IsNullOrEmpty(TimeFormat))
			{
				output.Write(text);
				return;
			}
			DateTime lmt = DateTime.UtcNow;
			if (!base.DesignMode)
			{
				string fileName = Context.Request.Path;
				if (fileName.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					fileName = fileName.Substring(1);
				}
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val = new SPSite(web.Url);
					try
					{
						SPWeb rootWeb = val.RootWeb;
						try
						{
							SPFile file = rootWeb.GetFile(fileName);
							lmt = file.TimeLastModified;
						}
						finally
						{
							((IDisposable)rootWeb)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
			}
			lmt = lmt.AddMinutes(TimeZoneOffset);
			string format = DateFormat + " " + TimeFormat;
			string text2 = FormatDate(lmt, format, web.Locale.Name, CalendarName);
			text2 = text2.Replace("TZ", TimeZoneText);
			output.Write(text + " " + text2);
		}
		catch (Exception)
		{
		}
	}

	public static string FormatDate(DateTime dt, string format, string cultureName, string calendar)
	{
		CultureInfo cultureInfo = new CultureInfo(cultureName);
		if (calendar != null && calendar.Equals("Japanese", StringComparison.OrdinalIgnoreCase))
		{
			cultureInfo.DateTimeFormat.Calendar = new JapaneseCalendar();
		}
		return dt.ToString(format, cultureInfo);
	}
}
