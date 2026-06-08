using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EventsAddModPage : PJWebPage
{
	protected TextBox _assemblyName;

	protected TextBox _name;

	protected TextBox _className;

	protected TextBox _description;

	protected TextBox _order;

	protected TextBox _endpointUrl;

	protected PWAButton _saveBtnTop;

	protected PWAButton _saveBtn;

	protected PWAButton _cancelBtnTop;

	protected PWAButton _cancelBtn;

	protected HtmlInputHidden _isUpdate;

	protected HtmlInputHidden _updateUID;

	protected HtmlInputHidden _eventIdHidden;

	protected Label _sourceName;

	protected Label _eventName;

	protected int _errID;

	protected string _errEnum = string.Empty;

	protected int _eventId;

	protected PageProperty idPageProperty;

	protected bool IsUpdate => _isUpdate.Value == "update";

	protected Guid UpdateUID
	{
		get
		{
			if (_updateUID.Value != null)
			{
				return new Guid(_updateUID.Value);
			}
			return Guid.Empty;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EventsAddMod;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_EVENTSADDMOD");
		_saveBtn.AccessKey = "S";
		_saveBtnTop.AccessKey = "S";
		_cancelBtn.AccessKey = "C";
		_cancelBtnTop.AccessKey = "C";
		AddClientIDReferences();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (((Page)(object)this).Request["operation"] != "update" && ((Page)(object)this).Request["operation"] != "create")
			{
				base.PjContext.RedirectPWAPage("Admin/Events.aspx?" + base.PjContext.SiteIdParameter);
				return;
			}
			_isUpdate.Value = ((Page)(object)this).Request["operation"];
			if (IsUpdate)
			{
				if (((Page)(object)this).Request["rowid"] == null)
				{
					_errID = 2;
					return;
				}
				Guid eventHandlerUid;
				try
				{
					eventHandlerUid = new Guid(((Page)(object)this).Request["rowid"]);
				}
				catch (FormatException)
				{
					_errID = 2;
					return;
				}
				_updateUID.Value = ((Page)(object)this).Request["rowid"];
				EventHandlersDataSet eventHandlersDataSet = base.PjContext.InProc.Events.ElevatedReadEventHandlerAssociation(eventHandlerUid);
				EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet.EventHandlers.FindByEventHandlerUid(eventHandlerUid);
				if (eventHandlersRow == null)
				{
					return;
				}
				_name.Text = eventHandlersRow.Name;
				_assemblyName.Text = (eventHandlersRow.IsAssemblyNameNull() ? null : eventHandlersRow.AssemblyName);
				_className.Text = (eventHandlersRow.IsClassNameNull() ? null : eventHandlersRow.ClassName);
				_description.Text = eventHandlersRow.Description;
				_order.Text = eventHandlersRow.Order.ToString(Thread.CurrentThread.CurrentCulture);
				_endpointUrl.Text = (eventHandlersRow.IsEndpointUrlNull() ? null : eventHandlersRow.EndpointUrl);
				_eventId = eventHandlersRow.EventId;
			}
			else
			{
				_eventId = int.Parse(((Page)(object)this).Request["eventId"], Thread.CurrentThread.CurrentCulture);
			}
			_eventIdHidden.Value = _eventId.ToString(Thread.CurrentThread.CurrentCulture);
			_sourceName.Text = SPHttpUtility.HtmlEncode(PSEventNameMap.GetSourceName((PSEventID)_eventId));
			_eventName.Text = SPHttpUtility.HtmlEncode(PSEventNameMap.GetEventName((PSEventID)_eventId));
		}
		else
		{
			_eventId = int.Parse(_eventIdHidden.Value, Thread.CurrentThread.CurrentCulture);
		}
		idPageProperty.Title = PJUtility.FormatString(GetLocalizedString(IsUpdate ? "ADMIN_EVENTSADDMOD_EDIT_PAGE_TITLE_TXT" : "ADMIN_EVENTSADDMOD_NEW_PAGE_TITLE_TXT"));
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("EventsAddMod");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_name);
		AddClientIDReference(_assemblyName);
		AddClientIDReference(_className);
		AddClientIDReference(_description);
		AddClientIDReference(_order);
		AddClientIDReference(_endpointUrl);
		AddClientIDReference(_saveBtn);
		AddClientIDReference(_cancelBtn);
		AddClientIDReference(_isUpdate);
		AddClientIDReference(_updateUID);
	}

	protected void SaveBtn_Click(object sender, CommandEventArgs e)
	{
		try
		{
			if (IsUpdate)
			{
				UpdateHandler();
			}
			else
			{
				CreateHandler();
			}
			byte[] array = new byte[8];
			byte[] d = array;
			Guid guid = new Guid(_eventId, 0, 0, d);
			if (base.CallbackScript != null)
			{
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Events.aspx?id=" + guid.ToString() + "&" + base.PjContext.SiteIdParameter));
			}
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			_errID = (int)pSClientError.GetAllErrors()[0].ErrId;
			_errEnum = pSClientError.GetAllErrors()[0].ErrId.ToString();
			base.CallbackScript.AddScript(string.Format(CultureInfo.InvariantCulture, "showStatusError(getErrorMessage({0}, PJUnescape(\"{1}\")));", new object[2]
			{
				_errID,
				PJUtility.PJEscape(_errEnum)
			}));
		}
	}

	protected void CancelBtn_Click(object sender, CommandEventArgs e)
	{
		byte[] array = new byte[8];
		byte[] d = array;
		Guid guid = new Guid(_eventId, 0, 0, d);
		if (base.CallbackScript != null)
		{
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Events.aspx?id=" + guid.ToString() + "&" + base.PjContext.SiteIdParameter));
		}
	}

	private void CreateHandler()
	{
		EventHandlersDataSet eventHandlersDataSet = new EventHandlersDataSet();
		EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet.EventHandlers.NewEventHandlersRow();
		eventHandlersRow.EventHandlerUid = PSUtility.NewSequentialUid();
		eventHandlersRow.Name = _name.Text;
		eventHandlersRow.AssemblyName = (string.IsNullOrEmpty(_assemblyName.Text) ? null : _assemblyName.Text);
		eventHandlersRow.ClassName = (string.IsNullOrEmpty(_className.Text) ? null : _className.Text);
		eventHandlersRow.EventId = _eventId;
		eventHandlersRow.Description = _description.Text;
		eventHandlersRow.Order = int.Parse(_order.Text, Thread.CurrentThread.CurrentCulture);
		eventHandlersRow.EndpointUrl = (string.IsNullOrEmpty(_endpointUrl.Text) ? null : _endpointUrl.Text);
		eventHandlersDataSet.EventHandlers.AddEventHandlersRow(eventHandlersRow);
		base.PjContext.InProc.Events.ElevatedCreateEventHandlerAssociations(eventHandlersDataSet);
	}

	private void UpdateHandler()
	{
		Guid eventHandlerUid = new Guid(_updateUID.Value);
		EventHandlersDataSet eventHandlersDataSet = base.PjContext.InProc.Events.ElevatedReadEventHandlerAssociation(eventHandlerUid);
		EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet.EventHandlers.FindByEventHandlerUid(eventHandlerUid);
		if (eventHandlersRow != null)
		{
			eventHandlersRow.Name = _name.Text;
			eventHandlersRow.AssemblyName = (string.IsNullOrEmpty(_assemblyName.Text) ? null : _assemblyName.Text);
			eventHandlersRow.ClassName = (string.IsNullOrEmpty(_className.Text) ? null : _className.Text);
			eventHandlersRow.EventId = _eventId;
			eventHandlersRow.Description = _description.Text;
			eventHandlersRow.Order = int.Parse(_order.Text, Thread.CurrentThread.CurrentCulture);
			eventHandlersRow.EndpointUrl = (string.IsNullOrEmpty(_endpointUrl.Text) ? null : _endpointUrl.Text);
			base.PjContext.InProc.Events.ElevatedUpdateEventHandlerAssociations(eventHandlersDataSet);
		}
	}
}
