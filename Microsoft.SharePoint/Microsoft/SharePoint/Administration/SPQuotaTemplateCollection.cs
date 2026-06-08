using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000994 RID: 2452
	[Guid("5A09CC15-125E-412e-8950-F96F7F67235F")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPQuotaTemplateCollection : SPBaseCollection
	{
		// Token: 0x17001CC9 RID: 7369
		// (get) Token: 0x0600657F RID: 25983 RVA: 0x002FCD05 File Offset: 0x002FAF05
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_QuotaTemplates.Count;
			}
		}

		// Token: 0x17001CCA RID: 7370
		public SPQuotaTemplate this[int iIndex]
		{
			get
			{
				return this.m_QuotaTemplates[iIndex];
			}
		}

		// Token: 0x17001CCB RID: 7371
		public SPQuotaTemplate this[string name]
		{
			get
			{
				if (name == null)
				{
					return null;
				}
				for (int i = 0; i < this.m_QuotaTemplates.Count; i++)
				{
					if (SPUtility.StsCompareStrings(name, this.m_QuotaTemplates[i].Name))
					{
						return this.m_QuotaTemplates[i];
					}
				}
				return null;
			}
			set
			{
				if (SPUtility.StsCompareStrings(SPResource.GetString("NotApplicable", new object[0]), name))
				{
					throw new SPException(SPResource.GetString("InvalidQuotaTemplateName", new object[0]));
				}
				SPQuotaTemplate spquotaTemplate = null;
				int num = 0;
				for (int i = 0; i < this.m_QuotaTemplates.Count; i++)
				{
					if (SPUtility.StsCompareStrings(name, this.m_QuotaTemplates[i].Name))
					{
						spquotaTemplate = this.m_QuotaTemplates[i];
						num = i;
					}
				}
				if (spquotaTemplate == null)
				{
					do
					{
						if (value.QuotaID == 0)
						{
							value.QuotaID = (ushort)new Random().Next(1, 65535);
						}
						foreach (SPQuotaTemplate spquotaTemplate2 in this.m_QuotaTemplates)
						{
							if (spquotaTemplate2.QuotaID == value.QuotaID)
							{
								value.QuotaID = 0;
							}
						}
					}
					while (value.QuotaID == 0);
					this.m_QuotaTemplates.Add(value);
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"QuotaID",
							Convert.ToString(value.QuotaID)
						},
						{
							"StorageMaximumLevel",
							Convert.ToString(value.StorageMaximumLevel)
						},
						{
							"StorageWarningLevel",
							Convert.ToString(value.StorageWarningLevel)
						},
						{
							"UserCodeMaximumLevel",
							Convert.ToString(value.UserCodeMaximumLevel)
						},
						{
							"UserCodeWarningLevel",
							Convert.ToString(value.UserCodeWarningLevel)
						}
					};
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.New", value.Name, dictionary);
				}
				else
				{
					value.QuotaID = spquotaTemplate.QuotaID;
					Dictionary<string, string> dictionary2 = new Dictionary<string, string> { 
					{
						"QuotaID",
						Convert.ToString(value.QuotaID)
					} };
					if (this.m_QuotaTemplates[num].StorageMaximumLevel != value.StorageMaximumLevel)
					{
						dictionary2.Add("StorageMaximumLevel", Convert.ToString(value.StorageMaximumLevel));
					}
					if (this.m_QuotaTemplates[num].StorageWarningLevel != value.StorageWarningLevel)
					{
						dictionary2.Add("StorageWarningLevel", Convert.ToString(value.StorageWarningLevel));
					}
					if (this.m_QuotaTemplates[num].UserCodeMaximumLevel != value.UserCodeMaximumLevel)
					{
						dictionary2.Add("UserCodeMaximumLevel", Convert.ToString(value.UserCodeMaximumLevel));
					}
					if (this.m_QuotaTemplates[num].UserCodeWarningLevel != value.UserCodeWarningLevel)
					{
						dictionary2.Add("UserCodeWarningLevel", Convert.ToString(value.UserCodeWarningLevel));
					}
					if (dictionary2.Count > 1)
					{
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.Update", value.Name, dictionary2);
					}
					this.m_QuotaTemplates[num] = value;
				}
				this.UpdateDB();
			}
		}

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x06006583 RID: 25987 RVA: 0x002FD030 File Offset: 0x002FB230
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006584 RID: 25988 RVA: 0x002FD033 File Offset: 0x002FB233
		public void Add(SPQuotaTemplate qt)
		{
			this[qt.Name] = qt;
		}

		// Token: 0x06006585 RID: 25989 RVA: 0x002FD044 File Offset: 0x002FB244
		public void Delete(string name)
		{
			SPQuotaTemplate spquotaTemplate = this[name];
			if (spquotaTemplate != null)
			{
				this.m_QuotaTemplates.Remove(spquotaTemplate);
				this.UpdateDB();
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Quota.Remove", spquotaTemplate.Name, null);
			}
		}

		// Token: 0x06006586 RID: 25990 RVA: 0x002FD080 File Offset: 0x002FB280
		public void Clear()
		{
			this.m_QuotaTemplates.Clear();
			this.UpdateDB();
		}

		// Token: 0x06006587 RID: 25991 RVA: 0x002FD093 File Offset: 0x002FB293
		internal void SetService(SPWebService svc)
		{
			this.m_Service = svc;
		}

		// Token: 0x06006588 RID: 25992 RVA: 0x002FD09C File Offset: 0x002FB29C
		internal override object ItemAtIndex(int iIndex)
		{
			return this.m_QuotaTemplates[iIndex];
		}

		// Token: 0x06006589 RID: 25993 RVA: 0x002FD0AA File Offset: 0x002FB2AA
		internal override void Undirty()
		{
		}

		// Token: 0x0600658A RID: 25994 RVA: 0x002FD0AC File Offset: 0x002FB2AC
		private void UpdateDB()
		{
			this.m_Service.Update();
		}

		// Token: 0x04003C84 RID: 15492
		[Persisted]
		private List<SPQuotaTemplate> m_QuotaTemplates = new List<SPQuotaTemplate>();

		// Token: 0x04003C85 RID: 15493
		private SPWebService m_Service;
	}
}
