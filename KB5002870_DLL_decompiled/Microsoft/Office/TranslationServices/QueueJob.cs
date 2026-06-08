using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("48b4d05a-8731-4f5d-b88f-aadb6d9182e9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueJob : Microsoft.Office.ConversionServices.Service.QueueJob
{
	private TranslationServiceApplication m_serviceApp;

	private TranslationServiceApplicationProxy m_serviceAppProxy;

	public override string DisplayName => ResourceHelper.FormatString(LocStringId.QueueJobTitle, ((SPPersistedObject)this).Name);

	public override string Description => ResourceHelper.GetString(LocStringId.QueueJobDescription);

	protected override ConversionServiceApplication ServiceApp => m_serviceApp;

	protected override ConversionServiceApplicationProxy ServiceAppProxy => m_serviceAppProxy;

	public QueueJob()
	{
	}

	internal QueueJob(string name, SPService service)
		: base(name, service)
	{
	}

	protected override bool EnsureServiceAppProxy()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(4534882u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In QueueJob.EnsureServiceAppProxy(): Farm is '{0}', m_serviceApp.Name is '{1}'", ((SPPersistedObject)this).Farm, ((SPPersistedObject)m_serviceApp).Name);
		m_serviceAppProxy = TranslationServiceProxy.FindProxy(((SPPersistedObject)this).Farm, ((SPPersistedObject)m_serviceApp).Name);
		Log.TraceTag(1832482157u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Using {1:T}", this, m_serviceAppProxy);
		Log.TraceTag(4534883u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In QueueJob.EnsureServiceAppProxy(): m_serviceAppProxy is '{0}'", m_serviceAppProxy);
		if ((SPPersistedObject)(object)m_serviceAppProxy == (SPPersistedObject)null || (int)((SPPersistedObject)m_serviceAppProxy).Status != 0)
		{
			if ((SPPersistedObject)(object)m_serviceAppProxy != (SPPersistedObject)null)
			{
				Log.TraceTag(1832482158u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Canceling execution because {1:T} is not online (Status={2})", this, m_serviceAppProxy, ((SPPersistedObject)m_serviceAppProxy).Status);
			}
			else
			{
				Log.TraceTag(18655392u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Canceling execution because m_serviceAppProxy is null", this);
			}
			return false;
		}
		Log.TraceTag(4534912u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In QueueJob.EnsureServiceAppProxy(): Everything is good, returning true");
		return true;
	}

	protected override bool EnsureServiceApp()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<TranslationServiceApplication> enumerable = from app in ((IEnumerable)((SPJobDefinition)this).Service.Applications).OfType<TranslationServiceApplication>()
			where (SPPersistedObject)(object)app.QueueJob == (SPPersistedObject)(object)this
			select app;
		if (enumerable == null)
		{
			return false;
		}
		m_serviceApp = enumerable.First();
		Log.TraceTag(1832482159u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Using {1:T}", this, m_serviceApp);
		if ((int)((SPPersistedObject)m_serviceApp).Status != 0)
		{
			Log.TraceTag(1832482160u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Canceling execution because {1:T} is not online (Status={2})", this, m_serviceApp, ((SPPersistedObject)m_serviceApp).Status);
			return false;
		}
		return true;
	}
}
