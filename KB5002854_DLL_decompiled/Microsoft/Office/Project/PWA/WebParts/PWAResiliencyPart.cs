using System;
using System.Collections;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PWAResiliencyPart : WebPart
{
	private bool _pwaWebPartHasException;

	private Exception _pwaWebPartException;

	private string _pwaWebPartErrorMessage;

	private string _pwaWebPartAdditionalMessage;

	private bool _processingAspEvent;

	private Hashtable _processingAspEventHashtable;

	protected bool PwaWebPartHasException
	{
		get
		{
			if (!_pwaWebPartHasException && string.IsNullOrEmpty(_pwaWebPartErrorMessage))
			{
				return _pwaWebPartException != null;
			}
			return true;
		}
		set
		{
			if (!_pwaWebPartHasException)
			{
				_pwaWebPartHasException = value;
			}
		}
	}

	protected Exception PwaWebPartException
	{
		get
		{
			return _pwaWebPartException;
		}
		set
		{
			if (_pwaWebPartException == null)
			{
				_pwaWebPartException = value;
			}
			((Control)(object)this).Controls.Clear();
		}
	}

	protected string PwaWebPartErrorMessage
	{
		get
		{
			return _pwaWebPartErrorMessage;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_pwaWebPartErrorMessage = value;
			}
		}
	}

	protected string PwaWebPartAdditionalErrorMessage
	{
		get
		{
			return _pwaWebPartAdditionalMessage;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_pwaWebPartAdditionalMessage = value;
			}
		}
	}

	protected Guid PwaWebPartExceptionUid
	{
		get
		{
			if (PjContext != null)
			{
				return PjContext.ContextInfo.UlsCorrelationUid;
			}
			ULS.SendTraceTag(2418645u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAResilienceyBasePart.Get_PwaWebPartExceptionUid : PJ Context Not initialized, returning the correlation");
			return PJContext.EnsureUlsCorrelationIsSet();
		}
	}

	protected bool IgnoreThreadAbortDuringRender { get; set; }

	protected internal abstract PJContext PjContext { get; set; }

	private bool IsHandleGeneralException(Exception ex)
	{
		if (ex is UserUnlicensedException)
		{
			return true;
		}
		if (ex is SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			if (pSClientError.HasGeneralErrors)
			{
				PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
				for (int i = 0; i < allGeneralErrors.Length; i++)
				{
					PSErrorID errId = allGeneralErrors[i].ErrId;
					if (errId == PSErrorID.GeneralSecurityAccessDenied || errId == PSErrorID.GeneralNotLicensed)
					{
						return true;
					}
				}
			}
		}
		if (PwaWebPartErrorMessage != PJUtility.GetLocalizedString("WEBPARTS_PWAPART_BLANKPSIURL_ERR", ((Part)(object)this).Title) && PwaWebPartErrorMessage != PJUtility.GetLocalizedString("WEBPARTS_PWAPART_INVALIDPSIURL_ERR", ((Part)(object)this).Title))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnInit(EventArgs e)
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopBegin("OnInit");
			((Control)(object)this).Page.LoadComplete += PageLoadComplete_ResiliencyCallback;
			PWA_OnInit(e);
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1114565u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex2, "Webpart {0} failed in OnInit. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
			}
			else
			{
				ULS.SendTraceTag(1114566u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in OnInit, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopEnd();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnLoad(EventArgs e)
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopBegin("OnLoad");
			PWA_OnLoad(e);
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1114568u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex2, "Webpart {0} failed in OnLoad. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
				string text = ProcessErrorMessage(PwaWebPartException.Message);
				if (!string.IsNullOrWhiteSpace(text))
				{
					PwaWebPartAdditionalErrorMessage += text;
				}
			}
			else
			{
				ULS.SendTraceTag(1114569u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in OnLoad, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopEnd();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnPreRender(EventArgs e)
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopBegin("OnPreRender");
			PWA_OnPreRender(e);
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1114571u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex2, "Webpart {0} failed in OnPreRender. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
			}
			else
			{
				ULS.SendTraceTag(1114572u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in OnPreRender, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopEnd();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnDataBinding(EventArgs e)
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopCustomBegin("OnDataBinding");
			PWA_OnDataBinding(e);
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1114574u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex2, "Webpart {0} failed in OnDataBinding. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
			}
			else
			{
				ULS.SendTraceTag(1114575u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in OnDataBinding, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopCustomEnd("OnDataBinding");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void CreateChildControls()
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopCustomBegin("CreateChildControls");
			PWA_CreateChildControls();
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1114577u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, ex2, "Webpart {0} failed in CreateChildControls. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
			}
			else
			{
				ULS.SendTraceTag(1114578u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in CreateChildControls, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopCustomEnd("CreateChildControls");
		}
	}

	protected void PageLoadComplete_ResiliencyCallback(object sender, EventArgs e)
	{
		if (PwaWebPartHasException)
		{
			return;
		}
		try
		{
			PreventRecursiveLoopBegin("PageLoadComplete");
			PWA_PageLoadComplete(sender, e);
		}
		catch (Exception ex)
		{
			Exception ex2 = (PwaWebPartException = ex);
			if (IsHandleGeneralException(ex2))
			{
				GeneralExceptionHandler.SendTraceTag(1593600u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex2, "Webpart {0} failed in PageLoadComplete. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
			}
			else
			{
				ULS.SendTraceTag(1593601u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in PageLoadComplete, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex2);
			}
		}
		finally
		{
			PreventRecursiveLoopEnd();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void Render(HtmlTextWriter writer)
	{
		if (!PwaWebPartHasException)
		{
			try
			{
				PreventRecursiveLoopBegin("Render");
				PWA_Render(writer);
				return;
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException) || !IgnoreThreadAbortDuringRender)
				{
					PwaWebPartException = ex;
					if (IsHandleGeneralException(ex))
					{
						GeneralExceptionHandler.SendTraceTag(1114580u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, ex, "Webpart {0} failed in Render. Unique ID: {1}", ((object)this).GetType().Name, PwaWebPartExceptionUid);
					}
					else
					{
						ULS.SendTraceTag(1114581u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Web Part {0} failed in Render, because the PSI url is invalid. Exception Unique ID: {1} and Exception = {2}", ((object)this).GetType().Name, PwaWebPartExceptionUid, ex);
					}
					RenderPwaWebPartErrorInfo(writer);
				}
				return;
			}
			finally
			{
				PreventRecursiveLoopEnd();
			}
		}
		RenderPwaWebPartErrorInfo(writer);
	}

	protected virtual void PWA_OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
	}

	protected virtual void PWA_OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
	}

	protected virtual void PWA_OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
	}

	protected virtual void PWA_OnDataBinding(EventArgs e)
	{
		((WebPart)this).OnDataBinding(e);
	}

	protected virtual void PWA_CreateChildControls()
	{
		((Control)this).CreateChildControls();
	}

	protected virtual void PWA_Render(HtmlTextWriter writer)
	{
		AspNet_Render(writer);
	}

	protected abstract void PWA_PageLoadComplete(object sender, EventArgs e);

	protected void AspNet_Render(HtmlTextWriter writer)
	{
		((WebPart)this).Render(writer);
	}

	protected virtual void RenderPwaWebPartErrorInfo(HtmlTextWriter writer)
	{
		if (PwaWebPartException is UserUnlicensedException)
		{
			PJUtility.RenderLicenseError(writer);
			return;
		}
		writer.WriteBreak();
		if (!string.IsNullOrEmpty(PwaWebPartErrorMessage))
		{
			writer.Write(PJUtility.FormatString(PwaWebPartErrorMessage, PwaWebPartExceptionUid));
		}
		else
		{
			if (!string.IsNullOrEmpty(PwaWebPartAdditionalErrorMessage))
			{
				writer.Write(PwaWebPartAdditionalErrorMessage);
				writer.WriteBreak();
			}
			WriteDefaultErrorMessage(writer);
		}
		writer.WriteBreak();
	}

	private void WriteDefaultErrorMessage(HtmlTextWriter writer)
	{
		writer.Write(PJUtility.GetLocalizedString("SHARED_ERROR_WEBPART_RESILIENCY_DEFAULT_ERROR_MESSAGE_ROW_1"));
		writer.WriteBreak();
		writer.WriteBreak();
		writer.Write(PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERROR_WEBPART_RESILIENCY_DEFAULT_ERROR_MESSAGE_ROW_2"), PwaWebPartExceptionUid));
		writer.WriteBreak();
		writer.WriteBreak();
		writer.Write(PJUtility.GetLocalizedString("SHARED_ERROR_WEBPART_RESILIENCY_DEFAULT_ERROR_MESSAGE_ROW_3"));
	}

	private void PreventRecursiveLoopBegin(string methodName)
	{
		_processingAspEvent = true;
	}

	private void PreventRecursiveLoopEnd()
	{
		_processingAspEvent = false;
	}

	private void PreventRecursiveLoopCustomBegin(string methodName)
	{
		if (_processingAspEventHashtable == null)
		{
			_processingAspEventHashtable = new Hashtable();
		}
		if (!_processingAspEventHashtable.ContainsKey(methodName))
		{
			_processingAspEventHashtable[methodName] = true;
		}
		else
		{
			_processingAspEventHashtable[methodName] = true;
		}
	}

	private void PreventRecursiveLoopCustomEnd(string methodName)
	{
		_processingAspEventHashtable[methodName] = false;
	}

	private static string ProcessErrorMessage(string errorMessage)
	{
		if (string.IsNullOrWhiteSpace(errorMessage))
		{
			return null;
		}
		if (errorMessage.IndexOf("GeneralSecurityAccessDenied", StringComparison.OrdinalIgnoreCase) > -1)
		{
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED");
		}
		return null;
	}
}
