using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016CB RID: 5835
	[SubsetCallableType]
	[ClientCallableType(Name = "TimeZoneCollection", ServerTypeId = "117cbf47-7e74-4165-b26b-c24180ab2095", CollectionChildItemType = typeof(SPTimeZone), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/RegionalSettings/TimeZones")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPTimeZoneCollection : SPBaseCollection
	{
		// Token: 0x0600ED88 RID: 60808 RVA: 0x005D1330 File Offset: 0x005CF530
		internal SPTimeZoneCollection(object[,] rgTz)
		{
			this.m_rgTimeZones = new ArrayList();
			int length = rgTz.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				ushort num = Convert.ToUInt16(rgTz[0, i], CultureInfo.InvariantCulture);
				string text = Convert.ToString(rgTz[1, i], CultureInfo.InvariantCulture);
				this.m_rgTimeZones.Add(new SPTimeZone(num, text));
			}
		}

		// Token: 0x170048AF RID: 18607
		// (get) Token: 0x0600ED89 RID: 60809 RVA: 0x005D139B File Offset: 0x005CF59B
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgTimeZones.Count;
			}
		}

		// Token: 0x170048B0 RID: 18608
		public SPTimeZone this[int index]
		{
			get
			{
				return (SPTimeZone)this.m_rgTimeZones[index];
			}
		}

		// Token: 0x0600ED8B RID: 60811 RVA: 0x005D13BC File Offset: 0x005CF5BC
		[ClientCallableMethod(CacheReturnValue = true)]
		internal SPTimeZone GetById(int id)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPTimeZone sptimeZone = this[i];
				if (sptimeZone.Id == id)
				{
					return sptimeZone;
				}
			}
			throw new ArgumentOutOfRangeException("id");
		}

		// Token: 0x0600ED8C RID: 60812 RVA: 0x005D13F8 File Offset: 0x005CF5F8
		internal TimeZoneInfo GetTimeZoneInfoById(int id)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPTimeZone sptimeZone = this[i];
				if (sptimeZone.Id == id)
				{
					return TimeZoneInfo.FindSystemTimeZoneById(sptimeZone.KeyName);
				}
			}
			throw new ArgumentOutOfRangeException("id");
		}

		// Token: 0x170048B1 RID: 18609
		// (get) Token: 0x0600ED8D RID: 60813 RVA: 0x005D143D File Offset: 0x005CF63D
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600ED8E RID: 60814 RVA: 0x005D1440 File Offset: 0x005CF640
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600ED8F RID: 60815 RVA: 0x005D1449 File Offset: 0x005CF649
		internal override void Undirty()
		{
		}

		// Token: 0x0400951F RID: 38175
		private ArrayList m_rgTimeZones;
	}
}
