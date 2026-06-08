using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkflowTimerPage : OperationsPage
{
	protected ServerSelector Selector;

	protected TextBox timer_batchsize;

	private SPWorkflowTimerServiceInstance m_LocalTimerInstance;

	private SPWorkflowTimerServiceInstance ServiceInstance
	{
		get
		{
			if ((SPPersistedObject)(object)m_LocalTimerInstance == (SPPersistedObject)null)
			{
				SPServer currentItem = ((ContextSelector<SPServer>)(object)Selector).CurrentItem;
				if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
				{
					m_LocalTimerInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)currentItem.ServiceInstances).GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);
				}
			}
			return m_LocalTimerInstance;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		m_LocalTimerInstance = null;
		((ContextSelector<SPServer>)(object)Selector).CurrentId = SPRequestParameterUtility.GetValue<string>(base.Request, "ServerId");
		if (!base.IsPostBack)
		{
			InitPropertyValues();
		}
	}

	protected virtual void InitPropertyValues()
	{
		m_LocalTimerInstance = null;
		if ((SPPersistedObject)(object)ServiceInstance != (SPPersistedObject)null)
		{
			timer_batchsize.Text = ServiceInstance.BatchSize.ToString(base.Web.Locale);
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (Page.IsValid && (SPPersistedObject)(object)ServiceInstance != (SPPersistedObject)null)
		{
			ServiceInstance.BatchSize = int.Parse(timer_batchsize.Text);
			((SPPersistedObject)ServiceInstance).Update();
			RedirectToOperationsPage();
		}
	}
}
