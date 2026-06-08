using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("7296DA5C-9027-4BCC-98DF-5E2C68544547")]
internal class SPComplianceSyncDefaultTagWIJD : SPWorkItemJobDefinition
{
	public static string DefaultName = "job-sync-ListDefaultcompliancetags";

	public override string DisplayName => "SyncDefaultComplianceTags";

	internal static Guid SyncDefaultComplianceTagsWIType => new Guid("5B759C74-E8FD-4043-8319-9985EB8FF13E");

	public override string Description => "Sync List's DefaultComplianceTag to its items";

	public SPComplianceSyncDefaultTagWIJD()
	{
	}

	public SPComplianceSyncDefaultTagWIJD(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return SyncDefaultComplianceTagsWIType;
	}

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
		int result = 0;
		if (string.IsNullOrEmpty(text) || !int.TryParse(text, out result))
		{
			result = 0;
			text = result.ToString(CultureInfo.InvariantCulture);
		}
		string text2 = null;
		string name = contentDatabase.Name;
		uint rowLimit = 1000u;
		int num = 200;
		using (SPSite sPSite = new SPSite(siteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			SPList listById = sPWeb.Lists.GetListById(parentId, bThrowException: false);
			uint num2 = 0u;
			string complianceTag = null;
			if (listById == null)
			{
				flag = true;
			}
			else if (listById.Fields.ContainsField("_ComplianceFlags") && listById.Fields.ContainsField("_ComplianceTag"))
			{
				num2 = (uint)listById.DefaultComplianceFlags;
				complianceTag = listById.DefaultComplianceTag;
			}
			else
			{
				ULS.SendTraceTag(18646860u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The List has no compliance setting fields  Site {0} , Web {1}, List {2}.", siteId.ToString(), webId.ToString(), parentId.ToString());
			}
			int num3 = 0;
			ULS.SendTraceTag(18646861u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to sync default ComplianceTag for  DB {0}, Site {1} , Web {2}, List {3}, StartItemId {4} ", name, siteId.ToString(), webId.ToString(), parentId.ToString(), text);
			while (!flag && num3 < num)
			{
				text = result.ToString(CultureInfo.InvariantCulture);
				num3++;
				try
				{
					string text3 = "";
					if (result > 0)
					{
						text3 = "<Where><Lt><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + text + "</Value></Lt></Where>";
					}
					SPQuery sPQuery = new SPQuery();
					sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"_ComplianceTag\"/><FieldRef Name=\"_ComplianceFlags\"/>";
					sPQuery.RowLimit = rowLimit;
					sPQuery.ViewAttributes = "Scope=\"Recursive\"";
					text3 += "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
					sPQuery.Query = text3;
					SPListItemCollection items = listById.GetItems(sPQuery);
					if (items.Count > 0)
					{
						foreach (SPListItem item in items)
						{
							result = item.ID;
							_ = (string)item["_ComplianceTag"];
							uint result2 = 0u;
							uint num4 = 0u;
							uint num5 = 2u;
							if (item["_ComplianceFlags"] == null || !uint.TryParse((string)item["_ComplianceFlags"], out result2))
							{
								result2 = 0u;
							}
							if ((result2 & 2) == 0 && (result2 & 0x40) == 0)
							{
								if ((num2 & 1) == 1)
								{
									num4 = 1u;
								}
								else
								{
									num5 |= 1;
								}
								if ((num2 & 4) == 4)
								{
									num4 |= 4;
								}
								else
								{
									num5 |= 4;
								}
								try
								{
									item.SetListItemComplianceTagInternal(complianceTag, (int)num4, userId, DateTime.MinValue, (int)num5);
								}
								catch (Exception ex)
								{
									text2 = "Failed sync default tag for List " + parentId.ToString() + " Item " + result.ToString(CultureInfo.InvariantCulture) + " Error " + ex.ToString();
									ULS.SendTraceTag(18646862u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
								}
							}
						}
					}
					else
					{
						flag = true;
					}
				}
				catch (SPException ex2)
				{
					text2 = "Failed sync default tag for List " + parentId.ToString() + " Error " + ex2.ToString();
					ULS.SendTraceTag(18646863u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
					break;
				}
			}
		}
		ULS.SendTraceTag(18646864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finish sync default ComplianceTag for  DB {0}, Site {1} , Web {2}, List {3} ", name, siteId.ToString(), webId.ToString(), parentId.ToString());
		if (flag)
		{
			workItem.Delete();
		}
		else
		{
			text = result.ToString(CultureInfo.InvariantCulture);
			workItem.TextPayload = text;
			workItem.Update();
		}
		return true;
	}
}
