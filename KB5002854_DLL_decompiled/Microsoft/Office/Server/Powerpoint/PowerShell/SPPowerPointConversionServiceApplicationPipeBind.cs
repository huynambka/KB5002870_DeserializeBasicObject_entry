using System;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.PowerPoint.PowerShell;

internal sealed class SPPowerPointConversionServiceApplicationPipeBind : SPCmdletPipeBind<PowerPointConversionServiceApplication>
{
	private PowerPointConversionServiceApplication m_application;

	private string m_name;

	private Guid m_id;

	public SPPowerPointConversionServiceApplicationPipeBind(PowerPointConversionServiceApplication application)
		: base(application)
	{
		m_application = application;
	}

	public SPPowerPointConversionServiceApplicationPipeBind(string name)
	{
		if (!Guid.TryParse(name, out m_id))
		{
			m_name = name;
		}
	}

	public SPPowerPointConversionServiceApplicationPipeBind(Guid id)
	{
		m_id = id;
	}

	public override PowerPointConversionServiceApplication Read()
	{
		if ((SPPersistedObject)(object)m_application == (SPPersistedObject)null)
		{
			PowerPointConversionService local = PowerPointConversionService.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				if (m_name != null)
				{
					m_application = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<PowerPointConversionServiceApplication>(m_name);
				}
				else
				{
					_ = m_id;
					m_application = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<PowerPointConversionServiceApplication>(m_id);
				}
			}
		}
		return m_application;
	}

	protected override void Discover(PowerPointConversionServiceApplication instance)
	{
		if ((SPPersistedObject)(object)instance == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("instance");
		}
		m_id = ((SPPersistedObject)instance).Id;
	}
}
