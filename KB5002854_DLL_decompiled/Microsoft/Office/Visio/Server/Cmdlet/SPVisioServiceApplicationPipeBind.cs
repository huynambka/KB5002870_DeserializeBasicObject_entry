using System;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

internal class SPVisioServiceApplicationPipeBind : SPCmdletPipeBind<VisioGraphicsServiceApplication>
{
	private Guid serviceApplicationId;

	private string serviceApplicationName;

	public Guid ServiceApplicationId => serviceApplicationId;

	public string ServiceApplicationName => serviceApplicationName;

	public SPVisioServiceApplicationPipeBind(string applicationName)
	{
		if (!string.IsNullOrEmpty(applicationName))
		{
			applicationName = applicationName.Trim();
			try
			{
				serviceApplicationId = new Guid(applicationName);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			if (serviceApplicationId == Guid.Empty)
			{
				serviceApplicationName = applicationName;
			}
		}
	}

	public SPVisioServiceApplicationPipeBind(Guid applicationId)
	{
		serviceApplicationId = applicationId;
	}

	public SPVisioServiceApplicationPipeBind(VisioGraphicsServiceApplication instance)
		: base(instance)
	{
	}

	public override VisioGraphicsServiceApplication Read()
	{
		VisioGraphicsServiceApplication result = null;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("FarmNotFound"));
		}
		if (serviceApplicationId != Guid.Empty)
		{
			result = local.GetObject(serviceApplicationId) as VisioGraphicsServiceApplication;
		}
		else if (!string.IsNullOrEmpty(serviceApplicationName))
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsService>();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("VisioServiceNotFound"));
			}
			result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<VisioGraphicsServiceApplication>(serviceApplicationName);
		}
		return result;
	}

	protected override void Discover(VisioGraphicsServiceApplication instance)
	{
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			serviceApplicationId = ((SPPersistedObject)instance).Id;
		}
	}
}
