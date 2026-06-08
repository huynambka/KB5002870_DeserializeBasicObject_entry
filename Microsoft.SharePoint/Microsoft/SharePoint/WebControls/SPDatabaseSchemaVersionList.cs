using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DB RID: 9179
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPDatabaseSchemaVersionList : Control
	{
		// Token: 0x17006C15 RID: 27669
		// (get) Token: 0x060168BC RID: 92348 RVA: 0x0089FAFF File Offset: 0x0089DCFF
		// (set) Token: 0x060168BD RID: 92349 RVA: 0x0089FB07 File Offset: 0x0089DD07
		public SPDatabase Database
		{
			get
			{
				return this.m_database;
			}
			set
			{
				this.m_database = value;
			}
		}

		// Token: 0x060168BE RID: 92350 RVA: 0x0089FB10 File Offset: 0x0089DD10
		internal static string Status(SPDatabase database, bool bNeedsUpgrade, bool bChildrenNeedsUpgrade, TriState tIsBackwardsCompatible)
		{
			if (SPManager.FindActiveSessionByObject(database) != null || database.Status == SPObjectStatus.Upgrading)
			{
				return string.Format(CultureInfo.InvariantCulture, "<a id=\"upgstatus_{0}\" href=\"UpgradeStatus.aspx\">{1}</a>", new object[]
				{
					database.Name,
					SPResource.GetString("DatabaseStatusUpgradeInProcess", new object[0])
				});
			}
			if (tIsBackwardsCompatible == TriState.NA)
			{
				return SPResource.GetString("DatabaseStatusUpgradeNotSupported", new object[0]);
			}
			if (bNeedsUpgrade)
			{
				if (tIsBackwardsCompatible == TriState.True)
				{
					return SPResource.GetString("DatabaseStatusUpgradeCompatible", new object[0]);
				}
				return SPResource.GetString("DatabaseStatusUpgradeIncompatible", new object[0]);
			}
			else
			{
				if (bChildrenNeedsUpgrade)
				{
					return SPResource.GetString("DatabaseStatusPartiallyUpgraded", new object[0]);
				}
				return SPResource.GetString("DatabaseStatusNoAction", new object[0]);
			}
		}

		// Token: 0x060168BF RID: 92351 RVA: 0x0089FBCC File Offset: 0x0089DDCC
		protected override void Render(HtmlTextWriter output)
		{
			if (this.Database != null)
			{
				bool flag = false;
				SPManager instance = SPManager.Instance;
				List<Type> list = new List<Type>();
				List<Version> list2 = new List<Version>();
				List<Version> list3 = new List<Version>();
				try
				{
					instance.GetObjectSchemaVersions(this.Database, list, list2, list3);
				}
				catch (SqlException)
				{
					flag = true;
				}
				List<string> list4 = new List<string>();
				if (flag)
				{
					list4.Add(SPResource.GetString("DatabaseNotResponding", new object[0]));
				}
				else if (list.Count > 0)
				{
					for (int i = 0; i < list.Count; i++)
					{
						list4.Add(SPResource.GetString("SequenceSchemaVersion", new object[]
						{
							list[i].ToString(),
							(list2[i] == null) ? string.Empty : list2[i].ToString(),
							list3[i].ToString()
						}));
					}
				}
				else
				{
					list4.Add(SPResource.GetString("SequenceNoSchemaVersion", new object[0]));
				}
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				if (list4 != null)
				{
					foreach (string text in list4)
					{
						output.RenderBeginTag(HtmlTextWriterTag.Tr);
						output.RenderBeginTag(HtmlTextWriterTag.Td);
						output.Write(text);
						output.RenderEndTag();
						output.RenderEndTag();
					}
				}
				output.RenderEndTag();
			}
		}

		// Token: 0x0400E6A2 RID: 59042
		private SPDatabase m_database;
	}
}
