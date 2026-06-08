using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("60643D7E-D9AF-4E8A-BADB-97B3F7F70755")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueJob : Microsoft.Office.ConversionServices.Service.QueueJob
{
	private WordServiceApplication m_serviceApp;

	private WordServiceApplicationProxy m_serviceAppProxy;

	public override string DisplayName => ResourceHelper.GetString(LocStringId.QueueJobTitle);

	public override string TypeName => ResourceHelper.GetString(LocStringId.QueueJobTypeName);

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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		m_serviceAppProxy = m_serviceApp.FindProxy(throwIfNotFound: true);
		Log.TraceTag(1832024171u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Using {1:T}", this, m_serviceAppProxy);
		if ((int)((SPPersistedObject)m_serviceAppProxy).Status != 0)
		{
			Log.TraceTag(1832024172u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Canceling execution because {1:T} is not online (Status={2})", this, m_serviceAppProxy, ((SPPersistedObject)m_serviceAppProxy).Status);
			return false;
		}
		return true;
	}

	protected override bool EnsureServiceApp()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		m_serviceApp = ((WordService)(object)((SPJobDefinition)this).Service).FindApplication((WordServiceApplication app) => (SPPersistedObject)(object)app.QueueJob == (SPPersistedObject)(object)this, throwIfNotFound: true);
		Log.TraceTag(1832024173u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Using {1:T}", this, m_serviceApp);
		if ((int)((SPPersistedObject)m_serviceApp).Status != 0)
		{
			Log.TraceTag(1832024174u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Canceling execution because {1:T} is not online (Status={2})", this, m_serviceApp, ((SPPersistedObject)m_serviceApp).Status);
			return false;
		}
		return true;
	}
}
