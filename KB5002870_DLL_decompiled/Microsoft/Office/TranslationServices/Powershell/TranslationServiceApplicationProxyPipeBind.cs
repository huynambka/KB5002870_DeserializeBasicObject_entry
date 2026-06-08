using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

internal sealed class TranslationServiceApplicationProxyPipeBind : SPCmdletPipeBind<TranslationServiceApplicationProxy>
{
	private Guid m_id;

	private string m_name;

	public TranslationServiceApplicationProxyPipeBind(TranslationServiceApplicationProxy app)
	{
		m_id = ((SPPersistedObject)app).Id;
	}

	public TranslationServiceApplicationProxyPipeBind(Guid guid)
	{
		m_id = guid;
	}

	public TranslationServiceApplicationProxyPipeBind(string name)
	{
		if (!Guid.TryParse(name, out m_id))
		{
			m_name = name;
		}
	}

	public override TranslationServiceApplicationProxy Read()
	{
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<TranslationServiceProxy>();
		TranslationServiceApplicationProxy result = null;
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			if (m_id != Guid.Empty)
			{
				result = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<TranslationServiceApplicationProxy>(m_id);
			}
			else if (m_name != null)
			{
				result = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<TranslationServiceApplicationProxy>(m_name);
			}
		}
		return result;
	}

	protected override void Discover(TranslationServiceApplicationProxy instance)
	{
	}
}
