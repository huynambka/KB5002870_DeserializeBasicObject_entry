using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5A09CC15-125E-412e-8950-F96F7F67235F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPQuotaTemplateCollection : SPBaseCollection
{
	[Persisted]
	private List<SPQuotaTemplate> m_QuotaTemplates = new List<SPQuotaTemplate>();

	private SPWebService m_Service;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_QuotaTemplates.Count;
		}
	}

	public SPQuotaTemplate this[int iIndex] => m_QuotaTemplates[iIndex];

	public SPQuotaTemplate this[string name]
	{
		get
		{
			if (name == null)
			{
				return null;
			}
			for (int i = 0; i < m_QuotaTemplates.Count; i++)
			{
				if (SPUtility.StsCompareStrings(name, m_QuotaTemplates[i].Name))
				{
					return m_QuotaTemplates[i];
				}
			}
			return null;
		}
		set
		{
			if (SPUtility.StsCompareStrings(SPResource.GetString("NotApplicable"), name))
			{
				throw new SPException(SPResource.GetString("InvalidQuotaTemplateName"));
			}
			SPQuotaTemplate sPQuotaTemplate = null;
			int index = 0;
			for (int i = 0; i < m_QuotaTemplates.Count; i++)
			{
				if (SPUtility.StsCompareStrings(name, m_QuotaTemplates[i].Name))
				{
					sPQuotaTemplate = m_QuotaTemplates[i];
					index = i;
				}
			}
			if (sPQuotaTemplate == null)
			{
				do
				{
					if (value.QuotaID == 0)
					{
						value.QuotaID = (ushort)new Random().Next(1, 65535);
					}
					foreach (SPQuotaTemplate quotaTemplate in m_QuotaTemplates)
					{
						if (quotaTemplate.QuotaID == value.QuotaID)
						{
							value.QuotaID = 0;
						}
					}
				}
				while (value.QuotaID == 0);
				m_QuotaTemplates.Add(value);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("QuotaID", Convert.ToString(value.QuotaID));
				dictionary.Add("StorageMaximumLevel", Convert.ToString(value.StorageMaximumLevel));
				dictionary.Add("StorageWarningLevel", Convert.ToString(value.StorageWarningLevel));
				dictionary.Add("UserCodeMaximumLevel", Convert.ToString(value.UserCodeMaximumLevel));
				dictionary.Add("UserCodeWarningLevel", Convert.ToString(value.UserCodeWarningLevel));
				Dictionary<string, string> details = dictionary;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.New", value.Name, details);
			}
			else
			{
				value.QuotaID = sPQuotaTemplate.QuotaID;
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("QuotaID", Convert.ToString(value.QuotaID));
				Dictionary<string, string> dictionary3 = dictionary2;
				if (m_QuotaTemplates[index].StorageMaximumLevel != value.StorageMaximumLevel)
				{
					dictionary3.Add("StorageMaximumLevel", Convert.ToString(value.StorageMaximumLevel));
				}
				if (m_QuotaTemplates[index].StorageWarningLevel != value.StorageWarningLevel)
				{
					dictionary3.Add("StorageWarningLevel", Convert.ToString(value.StorageWarningLevel));
				}
				if (m_QuotaTemplates[index].UserCodeMaximumLevel != value.UserCodeMaximumLevel)
				{
					dictionary3.Add("UserCodeMaximumLevel", Convert.ToString(value.UserCodeMaximumLevel));
				}
				if (m_QuotaTemplates[index].UserCodeWarningLevel != value.UserCodeWarningLevel)
				{
					dictionary3.Add("UserCodeWarningLevel", Convert.ToString(value.UserCodeWarningLevel));
				}
				if (dictionary3.Count > 1)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.Update", value.Name, dictionary3);
				}
				m_QuotaTemplates[index] = value;
			}
			UpdateDB();
		}
	}

	internal override bool IsDirty => false;

	public void Add(SPQuotaTemplate qt)
	{
		this[qt.Name] = qt;
	}

	public void Delete(string name)
	{
		SPQuotaTemplate sPQuotaTemplate = this[name];
		if (sPQuotaTemplate != null)
		{
			m_QuotaTemplates.Remove(sPQuotaTemplate);
			UpdateDB();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.Remove", sPQuotaTemplate.Name, null);
		}
	}

	public void Clear()
	{
		m_QuotaTemplates.Clear();
		UpdateDB();
	}

	internal void SetService(SPWebService svc)
	{
		m_Service = svc;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return m_QuotaTemplates[iIndex];
	}

	internal override void Undirty()
	{
	}

	private void UpdateDB()
	{
		m_Service.Update();
	}
}
