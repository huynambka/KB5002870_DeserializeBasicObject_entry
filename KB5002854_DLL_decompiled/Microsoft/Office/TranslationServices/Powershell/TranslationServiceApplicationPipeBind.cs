using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

internal sealed class TranslationServiceApplicationPipeBind : SPCmdletPipeBind<TranslationServiceApplication>
{
	private Guid m_id;

	private string m_name;

	public TranslationServiceApplicationPipeBind(TranslationServiceApplication app)
	{
		m_id = ((SPPersistedObject)app).Id;
	}

	public TranslationServiceApplicationPipeBind(Guid value)
	{
		m_id = value;
	}

	public TranslationServiceApplicationPipeBind(string name)
	{
		if (!Guid.TryParse(name, out m_id))
		{
			m_name = name;
		}
	}

	public override TranslationServiceApplication Read()
	{
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		TranslationServiceApplication result = null;
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			if (m_id != Guid.Empty)
			{
				result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(m_id);
			}
			else if (m_name != null)
			{
				result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(m_name);
			}
		}
		return result;
	}

	protected override void Discover(TranslationServiceApplication instance)
	{
	}
}
