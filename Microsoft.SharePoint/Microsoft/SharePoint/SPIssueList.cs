using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C6 RID: 5318
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPIssueList : SPList
	{
		// Token: 0x0600D7DE RID: 55262 RVA: 0x005517D1 File Offset: 0x0054F9D1
		internal SPIssueList(SPListCollection lists, object[,] arrListProps, uint iRow)
			: base(lists, arrListProps, iRow)
		{
		}

		// Token: 0x0600D7DF RID: 55263 RVA: 0x005517DC File Offset: 0x0054F9DC
		public bool CreateIssueReport(string Category, string Status, uint AssignedToUserId, uint CreatedByUserId, string StartDate, string EndDate, SPIssueList.ReportType type, out uint rowsCount, out uint colsCount, out object reportdata)
		{
			return this.CreateIssueReport(Category, Status, AssignedToUserId, CreatedByUserId, StartDate, EndDate, type, true, out rowsCount, out colsCount, out reportdata);
		}

		// Token: 0x0600D7E0 RID: 55264 RVA: 0x00551801 File Offset: 0x0054FA01
		[Obsolete("CreateIssueReport is no longer supported; It always returns true, 0 rowsCount, 0 colsCount, null reportdata.", false)]
		public bool CreateIssueReport(string Category, string Status, uint AssignedToUserId, uint CreatedByUserId, string StartDate, string EndDate, SPIssueList.ReportType type, bool bUseIntlDate, out uint rowsCount, out uint colsCount, out object reportdata)
		{
			rowsCount = 0U;
			colsCount = 0U;
			reportdata = null;
			return true;
		}

		// Token: 0x1700421A RID: 16922
		// (get) Token: 0x0600D7E1 RID: 55265 RVA: 0x00551810 File Offset: 0x0054FA10
		// (set) Token: 0x0600D7E2 RID: 55266 RVA: 0x00551824 File Offset: 0x0054FA24
		public bool EnableAssignedToEmail
		{
			get
			{
				return (base.Flags & 64UL) != 0UL;
			}
			set
			{
				if (value)
				{
					base.Flags |= 64UL;
					this.m_ListAttributesDict["EnableAssignToEmail"] = 1;
					return;
				}
				base.Flags &= (ulong)(-65);
				this.m_ListAttributesDict["EnableAssignToEmail"] = 0;
			}
		}

		// Token: 0x0600D7E3 RID: 55267 RVA: 0x00551884 File Offset: 0x0054FA84
		protected internal override void SetAttributesForPropertiesXML(XmlTextWriter w)
		{
			base.SetAttributesForPropertiesXML(w);
			w.WriteAttributeString("EnableAssignedToEmail", this.EnableAssignedToEmail.ToString());
		}

		// Token: 0x020014C7 RID: 5319
		public enum ReportType
		{
			// Token: 0x04008826 RID: 34854
			ByCategory,
			// Token: 0x04008827 RID: 34855
			ByOwner,
			// Token: 0x04008828 RID: 34856
			CreationTimeline,
			// Token: 0x04008829 RID: 34857
			StatusTimeline
		}
	}
}
