using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Notes : Table
{
	private RichTextBox rtf;

	private byte[] _rtfdata;

	private Guid _taskguid;

	private HtmlTextArea displaydiv;

	private HtmlTextArea inputbox;

	private TableCell cutoffcell;

	private bool _readOnly;

	private string _pwaSitePath;

	private static readonly object _OnNotesEntered = new object();

	public string PWASitePath
	{
		get
		{
			return _pwaSitePath;
		}
		set
		{
			_pwaSitePath = value;
		}
	}

	public byte[] RTFData
	{
		get
		{
			return _rtfdata;
		}
		set
		{
			_rtfdata = value;
		}
	}

	public Guid TaskGuid
	{
		get
		{
			return _taskguid;
		}
		set
		{
			_taskguid = value;
		}
	}

	public string SubmitNote
	{
		get
		{
			return inputbox.InnerText;
		}
		set
		{
			inputbox.InnerText = value;
		}
	}

	public bool ReadOnly
	{
		get
		{
			return _readOnly;
		}
		set
		{
			_readOnly = value;
		}
	}

	public HtmlTextArea DisplayDiv => displaydiv;

	public HtmlTextArea InputBox => inputbox;

	public event EventHandler NotesEntered
	{
		add
		{
			base.Events.AddHandler(_OnNotesEntered, value);
		}
		remove
		{
			base.Events.RemoveHandler(_OnNotesEntered, value);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		rtf = new RichTextBox();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		displaydiv = new HtmlTextArea();
		inputbox = new HtmlTextArea();
		if ((object)base.Events[_OnNotesEntered] != null)
		{
			inputbox.ServerChange += base.Events[_OnNotesEntered] as EventHandler;
		}
		base.Attributes.Add("class", "NotesControl");
		displaydiv.Attributes.Add("class", "ReadOnlyNotesControl");
		displaydiv.Rows = 10;
		displaydiv.ID = "idNotesControlDisplay";
		displaydiv.Attributes.Add("readonly", "1");
		displaydiv.Attributes.Add("title", PJUtility.GetLocalizedString("WEBCONTROLS_NOTES_HISTORY"));
		tableCell.Height = Unit.Parse("100%", CultureInfo.InvariantCulture);
		inputbox.Attributes.Add("class", "NotesControl");
		inputbox.Attributes.Add("title", PJUtility.GetLocalizedString("WEBCONTROLS_NOTES_CURRENT"));
		if (_readOnly)
		{
			inputbox.Attributes.Add("readonly", "1");
		}
		inputbox.Rows = 4;
		inputbox.ID = "idNotesControlInputbox";
		TableRow tableRow2 = new TableRow();
		cutoffcell = new TableCell();
		tableRow2.Cells.Add(cutoffcell);
		Rows.Add(tableRow2);
		Rows.Add(tableRow);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(displaydiv);
		tableCell.Controls.Add(inputbox);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (_rtfdata != null)
		{
			string format = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? "<a href=\"javascript:PJ_NavigatePWAPage('Statusing/LoadNote.aspx?taskid={0}', '{1}');\">{2}</a> {3}" : "<a href=\"javascript:PJ_NavigatePWAPage('Statusing/LoadNote.aspx?taskid={0}', unescape(\"{1}\"));\">{2}</a> {3}");
			string text = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? _pwaSitePath : PJUtility.PJEscape(_pwaSitePath));
			cutoffcell.Text = PJUtility.FormatString(format, _taskguid.ToString(), text, PJUtility.GetLocalizedString("WEBCONTROLS_NOTES_CLICK_HERE"), PJUtility.GetLocalizedString("WEBCONTROLS_NOTES_DOWNLOAD_RTF_LINK"));
			string text2 = new string(new ASCIIEncoding().GetChars(_rtfdata));
			rtf.Rtf = text2;
			displaydiv.Value = rtf.Text;
		}
	}
}
