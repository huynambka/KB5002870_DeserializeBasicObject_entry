using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(UserControlContainerDesigner))]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DelegateControl : SPControl
{
	private string m_prefixHtml;

	private string m_suffixHtml;

	private ITemplate m_Template_Controls;

	private string m_sScope;

	private string m_sControlId;

	private bool m_fAllowMultipleControls;

	private bool m_fUseAdminMode;

	public string Scope
	{
		get
		{
			return m_sScope;
		}
		set
		{
			m_sScope = value;
		}
	}

	public string ControlId
	{
		get
		{
			return m_sControlId;
		}
		set
		{
			m_sControlId = value;
		}
	}

	public bool AllowMultipleControls
	{
		get
		{
			return m_fAllowMultipleControls;
		}
		set
		{
			m_fAllowMultipleControls = value;
		}
	}

	public string PrefixHtml
	{
		get
		{
			return m_prefixHtml;
		}
		set
		{
			m_prefixHtml = value;
		}
	}

	public string SuffixHtml
	{
		get
		{
			return m_suffixHtml;
		}
		set
		{
			m_suffixHtml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Controls
	{
		get
		{
			return m_Template_Controls;
		}
		set
		{
			m_Template_Controls = value;
		}
	}

	internal bool UseAdminMode
	{
		get
		{
			return m_fUseAdminMode;
		}
		set
		{
			m_fUseAdminMode = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		DeltaPage deltaPage = Page as DeltaPage;
		if (!DeltaPage.IsStartPage && (deltaPage == null || !deltaPage.IsClientRender))
		{
			EnsureChildControls();
			base.OnInit(e);
		}
		else
		{
			Controls.Clear();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		CreateChildControlsInternal();
	}

	internal void CreateChildControlsInternal()
	{
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(946892661u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: No context web available. Skipping child control creation.");
		}
		else
		{
			CreateChildControlsInternal(contextWeb, availableProvider);
		}
	}

	internal void CreateChildControlsInternal(SPWeb web)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6568065u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: No web available. Skipping child control creation.");
			return;
		}
		SPElementProvider elempvdr = new SPElementProvider();
		CreateChildControlsInternal(web, elempvdr);
	}

	private void CreateChildControlsInternal(SPWeb web, SPElementProvider elempvdr)
	{
		bool flag = false;
		if (AllowMultipleControls)
		{
			List<SPControlElement> list = elempvdr.QueryForControlElements(web, Scope, ControlId);
			if ((list != null) & (list.Count > 0))
			{
				flag = true;
				Controls.Clear();
				foreach (SPControlElement item in list)
				{
					Control control = BuildCustomControlResilient(item, web);
					if (control != null)
					{
						AddControlResilient(control);
					}
				}
			}
		}
		else
		{
			SPControlElement sPControlElement = elempvdr.QueryForTopControlElement(web, Scope, ControlId);
			if (sPControlElement != null)
			{
				flag = true;
				Controls.Clear();
				Control control2 = BuildCustomControlResilient(sPControlElement, web);
				if (control2 != null)
				{
					AddControlResilient(control2);
				}
			}
		}
		if (!flag && Template_Controls != null)
		{
			Template_Controls.InstantiateIn(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter htmltwOutput)
	{
		if (HasControls())
		{
			if (!string.IsNullOrEmpty(PrefixHtml))
			{
				htmltwOutput.Write(PrefixHtml);
			}
			RenderChildren(htmltwOutput);
			if (!string.IsNullOrEmpty(SuffixHtml))
			{
				htmltwOutput.Write(SuffixHtml);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter htmltwOutput)
	{
		RenderChildrenResilient(htmltwOutput);
	}

	internal void AddControlResilient(Control ctl)
	{
		try
		{
			Controls.Add(ctl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947088433u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while adding control '{0}': {1}", ctl.ToString(), ex);
			try
			{
				Controls.Remove(ctl);
			}
			catch
			{
			}
		}
	}

	internal void RenderChildrenResilient(HtmlTextWriter htmltwOutput)
	{
		if (!HasControls())
		{
			return;
		}
		foreach (Control control in Controls)
		{
			try
			{
				control.RenderControl(htmltwOutput);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947088434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while rendering child control '{0}': {1}", control.ToString(), ex);
			}
		}
	}

	internal Control BuildCustomControlResilient(SPControlElement ctlelemDefinition, SPWeb web)
	{
		Control result = null;
		try
		{
			result = ctlelemDefinition.BuildCustomControl(Page, web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947088435u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while building custom control '{0}': {1}", ctlelemDefinition.ToString(), ex);
		}
		return result;
	}

	internal void CallFormInitForChildren(object objOfInterest)
	{
		if (objOfInterest == null)
		{
			return;
		}
		try
		{
			foreach (Control control in Controls)
			{
				if (control is IFormDelegateControlSource formDelegateControlSource)
				{
					formDelegateControlSource.OnFormInit(objOfInterest);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959852897u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: Exception thrown in OnFormInit() method of child control for ControlId='{0}'. Exception: {1}", ControlId, ex);
			throw;
		}
	}

	internal void CallFormSaveForChildren(object objOfInterest)
	{
		if (objOfInterest == null)
		{
			return;
		}
		SPSite sPSite = objOfInterest as SPSite;
		bool administratorOperationMode = false;
		try
		{
			if (sPSite != null && UseAdminMode)
			{
				administratorOperationMode = sPSite.AdministratorOperationMode;
				sPSite.AdministratorOperationMode = true;
			}
			foreach (Control control in Controls)
			{
				if (control is IFormDelegateControlSource formDelegateControlSource)
				{
					formDelegateControlSource.OnFormSave(objOfInterest);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959852898u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: Exception thrown in OnFormSave() method of child control for ControlId='{0}'. Exception: {1}", ControlId, ex);
			throw;
		}
		finally
		{
			if (sPSite != null && UseAdminMode)
			{
				sPSite.AdministratorOperationMode = administratorOperationMode;
			}
		}
	}
}
