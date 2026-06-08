using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A0 RID: 1952
	[Guid("7296DA5C-9027-4BCC-98DF-5E2C68544547")]
	internal class SPComplianceSyncDefaultTagWIJD : SPWorkItemJobDefinition
	{
		// Token: 0x06004BDA RID: 19418 RVA: 0x0024D581 File Offset: 0x0024B781
		public SPComplianceSyncDefaultTagWIJD()
		{
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x0024D589 File Offset: 0x0024B789
		public SPComplianceSyncDefaultTagWIJD(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06004BDC RID: 19420 RVA: 0x0024D593 File Offset: 0x0024B793
		public override string DisplayName
		{
			get
			{
				return "SyncDefaultComplianceTags";
			}
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06004BDD RID: 19421 RVA: 0x0024D59A File Offset: 0x0024B79A
		internal static Guid SyncDefaultComplianceTagsWIType
		{
			get
			{
				return new Guid("5B759C74-E8FD-4043-8319-9985EB8FF13E");
			}
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x0024D5A6 File Offset: 0x0024B7A6
		public override Guid WorkItemType()
		{
			return SPComplianceSyncDefaultTagWIJD.SyncDefaultComplianceTagsWIType;
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06004BDF RID: 19423 RVA: 0x0024D5AD File Offset: 0x0024B7AD
		public override string Description
		{
			get
			{
				return "Sync List's DefaultComplianceTag to its items";
			}
		}

		// Token: 0x06004BE0 RID: 19424 RVA: 0x0024D5B4 File Offset: 0x0024B7B4
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			bool flag = false;
			if (jobState.ShouldStop)
			{
				return flag;
			}
			Guid siteId = workItem.SiteId;
			Guid webId = workItem.WebId;
			Guid parentId = workItem.ParentId;
			int userId = workItem.UserId;
			string text = workItem.TextPayload;
			int num = 0;
			if (string.IsNullOrEmpty(text) || !int.TryParse(text, out num))
			{
				num = 0;
				text = num.ToString(CultureInfo.InvariantCulture);
			}
			string name = contentDatabase.Name;
			uint num2 = 1000U;
			int num3 = 200;
			using (SPSite spsite = new SPSite(siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					SPList listById = spweb.Lists.GetListById(parentId, false);
					uint num4 = 0U;
					string text2 = null;
					if (listById == null)
					{
						flag = true;
					}
					else if (listById.Fields.ContainsField("_ComplianceFlags") && listById.Fields.ContainsField("_ComplianceTag"))
					{
						num4 = (uint)listById.DefaultComplianceFlags;
						text2 = listById.DefaultComplianceTag;
					}
					else
					{
						ULS.SendTraceTag(18646860U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The List has no compliance setting fields  Site {0} , Web {1}, List {2}.", new object[]
						{
							siteId.ToString(),
							webId.ToString(),
							parentId.ToString()
						});
					}
					int num5 = 0;
					ULS.SendTraceTag(18646861U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to sync default ComplianceTag for  DB {0}, Site {1} , Web {2}, List {3}, StartItemId {4} ", new object[]
					{
						name,
						siteId.ToString(),
						webId.ToString(),
						parentId.ToString(),
						text
					});
					while (!flag && num5 < num3)
					{
						text = num.ToString(CultureInfo.InvariantCulture);
						num5++;
						try
						{
							string text3 = "";
							if (num > 0)
							{
								text3 = "<Where><Lt><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + text + "</Value></Lt></Where>";
							}
							SPQuery spquery = new SPQuery();
							spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"_ComplianceTag\"/><FieldRef Name=\"_ComplianceFlags\"/>";
							spquery.RowLimit = num2;
							spquery.ViewAttributes = "Scope=\"Recursive\"";
							text3 += "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
							spquery.Query = text3;
							SPListItemCollection items = listById.GetItems(spquery);
							if (items.Count > 0)
							{
								using (IEnumerator enumerator = items.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										SPListItem splistItem = (SPListItem)obj;
										num = splistItem.ID;
										string text4 = (string)splistItem["_ComplianceTag"];
										uint num6 = 0U;
										uint num7 = 0U;
										uint num8 = 2U;
										if (splistItem["_ComplianceFlags"] == null || !uint.TryParse((string)splistItem["_ComplianceFlags"], out num6))
										{
											num6 = 0U;
										}
										if ((num6 & 2U) == 0U && (num6 & 64U) == 0U)
										{
											if ((num4 & 1U) == 1U)
											{
												num7 = 1U;
											}
											else
											{
												num8 |= 1U;
											}
											if ((num4 & 4U) == 4U)
											{
												num7 |= 4U;
											}
											else
											{
												num8 |= 4U;
											}
											try
											{
												splistItem.SetListItemComplianceTagInternal(text2, (int)num7, userId, DateTime.MinValue, (int)num8, false, false);
											}
											catch (Exception ex)
											{
												string text5 = string.Concat(new string[]
												{
													"Failed sync default tag for List ",
													parentId.ToString(),
													" Item ",
													num.ToString(CultureInfo.InvariantCulture),
													" Error ",
													ex.ToString()
												});
												ULS.SendTraceTag(18646862U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text5);
											}
										}
									}
									continue;
								}
							}
							flag = true;
						}
						catch (SPException ex2)
						{
							string text5 = "Failed sync default tag for List " + parentId.ToString() + " Error " + ex2.ToString();
							ULS.SendTraceTag(18646863U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text5);
							break;
						}
					}
				}
			}
			ULS.SendTraceTag(18646864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finish sync default ComplianceTag for  DB {0}, Site {1} , Web {2}, List {3} ", new object[]
			{
				name,
				siteId.ToString(),
				webId.ToString(),
				parentId.ToString()
			});
			if (flag)
			{
				workItem.Delete();
			}
			else
			{
				text = num.ToString(CultureInfo.InvariantCulture);
				workItem.TextPayload = text;
				workItem.Update();
			}
			return true;
		}

		// Token: 0x04002EE0 RID: 12000
		public static string DefaultName = "job-sync-ListDefaultcompliancetags";
	}
}
