using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.EvaluatorModeProvisioning;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharedEvaluatorModeProvisioner : SPEvaluatorModeProvisioner
{
	internal enum OfficeServerProduct
	{
		OfficeServer,
		ProjectServer,
		InfoPathFormsServer,
		SearchServer,
		WacServer,
		WSSServer
	}

	private const string DefaultDatabaseInstance = "SharePoint";

	internal const string STSDefaultSiteTemplate = "STS";

	private SPFarm m_LocalFarm;

	private SPFarm LocalFarm
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_LocalFarm)
			{
				m_LocalFarm = SPFarm.Local;
				if ((SPPersistedObject)null == (SPPersistedObject)(object)m_LocalFarm)
				{
					Tracer.TraceLogError("SPFarm.Local is null");
					throw new InvalidOperationException(StringResourceManager.GetString("LocalFarmNotFound"));
				}
			}
			return m_LocalFarm;
		}
	}

	public SharedEvaluatorModeProvisioner(string provisionerName, SharedEvaluatorModeProvisioning parent, TraceListener listener)
		: base(provisionerName, (SPEvaluatorModeProvisioning)(object)parent, listener)
	{
		Construction(listener);
		Tracer.Enter("SharedEvaluatorModeProvisioner.SharedEvaluatorModeProvisioner");
		Tracer.Leave("SharedEvaluatorModeProvisioner.SharedEvaluatorModeProvisioner");
	}

	public override bool IsProvisioned()
	{
		Tracer.Enter("SharedEvaluatorModeProvisioner.IsProvisioned");
		bool flag = false;
		ApplyDefaultTemplate();
		flag = ((SPEvaluatorModeProvisioner)this).IsProvisioned();
		Tracer.Leave("SharedEvaluatorModeProvisioner.IsProvisioned");
		return flag;
	}

	public override void Provision()
	{
		Tracer.Enter("SharedEvaluatorModeProvisioner.Provision");
		ApplyDefaultTemplate();
		Tracer.TraceLogInfo("Site template used for provisioning is {0}", ((SPEvaluatorModeProvisioner)this).SiteTemplate);
		Tracer.TraceLogInfo("Calling SPEvalProvisioner.Provision()");
		((SPEvaluatorModeProvisioner)this).Provision();
		Tracer.TraceLogInfo("SPEvalProvisioner.Provision() succeeded");
		Tracer.Leave("SharedEvaluatorModeProvisioner.Provision");
	}

	internal static bool IsOfficeServerProductInstalled(OfficeServerProduct product)
	{
		Tracer.Enter("SharedEvaluatorModeProvisioner.IsOfficeServerProductInstalled");
		bool flag = false;
		Tracer.TraceLogInfo("Searching for product {0}", product);
		switch (product)
		{
		case OfficeServerProduct.OfficeServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.OfficeServer))
			{
				flag = true;
			}
			break;
		case OfficeServerProduct.ProjectServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.ProjectServer))
			{
				flag = true;
			}
			break;
		case OfficeServerProduct.InfoPathFormsServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.InfoPathFormsServer))
			{
				flag = true;
			}
			break;
		case OfficeServerProduct.SearchServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.SearchServer))
			{
				flag = true;
			}
			break;
		case OfficeServerProduct.WacServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.WacServer))
			{
				flag = true;
			}
			break;
		case OfficeServerProduct.WSSServer:
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.WSSServer))
			{
				flag = true;
			}
			break;
		default:
			Tracer.TraceLogError("The OfficeServerProduct is unknown");
			throw new ArgumentException(StringResourceManager.GetString("Exception_sharedevaluatormodeprovisioner_cs0"));
		}
		if (flag)
		{
			Tracer.TraceLogInfo("Product {0} is installed", product);
		}
		else
		{
			Tracer.TraceLogInfo("Product {0} is NOT installed", product);
		}
		Tracer.Leave("SharedEvaluatorModeProvisioner.IsOfficeServerProductInstalled");
		return flag;
	}

	internal static bool IsOfficeServerProductInstalled(Guid product)
	{
		Tracer.Enter("SharedEvaluatorModeProvisioner.IsOfficeServerProductInstalled");
		bool flag = false;
		Tracer.TraceLogInfo("Searching for product {0}", product.ToString());
		foreach (Guid officeProduct in OfficeServerProducts.OfficeProductList)
		{
			if (product.Equals(officeProduct))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Tracer.TraceLogInfo("Product {0} is installed", product);
		}
		else
		{
			Tracer.TraceLogInfo("Product {0} is NOT installed", product);
		}
		Tracer.Leave("SharedEvaluatorModeProvisioner.IsOfficeServerProductInstalled");
		return flag;
	}

	private void ApplyDefaultTemplate()
	{
		if (string.IsNullOrEmpty(((SPEvaluatorModeProvisioner)this).SiteTemplate))
		{
			Tracer.TraceLogInfo("The site template is null, so will use defaults...");
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.OfficeServer))
			{
				Tracer.TraceLogInfo("Office server is installed, so will not use any template");
				((SPEvaluatorModeProvisioner)this).SiteTemplate = null;
				((SPEvaluatorModeProvisioner)this).ProvisioningAssemblyTemplate = null;
			}
			else
			{
				Tracer.TraceLogInfo("Office server is NOT installed, so will use the {0} template", "STS");
				((SPEvaluatorModeProvisioner)this).SiteTemplate = "STS";
				((SPEvaluatorModeProvisioner)this).ProvisioningAssemblyTemplate = null;
			}
		}
		if (string.IsNullOrEmpty(((SPEvaluatorModeProvisioner)this).SiteTitle))
		{
			((SPEvaluatorModeProvisioner)this).SiteTitle = StringResourceManager.GetString("EvalProvisioningOfficeServerTitle");
		}
	}

	private void Construction(TraceListener listener)
	{
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		if (Tracer.Listener == null)
		{
			Tracer.Listener = listener;
		}
		((SPEvaluatorModeProvisioner)this).SiteTemplate = null;
		((SPEvaluatorModeProvisioner)this).ProvisioningAssemblyTemplate = null;
		ApplyDefaultTemplate();
		((SPEvaluatorModeProvisioner)this).DatabaseInstanceName = "SharePoint";
	}
}
