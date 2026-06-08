using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPIssueList : SPList
{
	public enum ReportType
	{
		ByCategory,
		ByOwner,
		CreationTimeline,
		StatusTimeline
	}

	public bool EnableAssignedToEmail
	{
		get
		{
			return (base.Flags & 0x40) != 0;
		}
		set
		{
			if (value)
			{
				base.Flags |= 64uL;
				m_ListAttributesDict["EnableAssignToEmail"] = 1;
			}
			else
			{
				base.Flags &= 4294967231uL;
				m_ListAttributesDict["EnableAssignToEmail"] = 0;
			}
		}
	}

	internal SPIssueList(SPListCollection lists, object[,] arrListProps, uint iRow)
		: base(lists, arrListProps, iRow)
	{
	}

	public bool CreateIssueReport(string Category, string Status, uint AssignedToUserId, uint CreatedByUserId, string StartDate, string EndDate, ReportType type, out uint rowsCount, out uint colsCount, out object reportdata)
	{
		return CreateIssueReport(Category, Status, AssignedToUserId, CreatedByUserId, StartDate, EndDate, type, bUseIntlDate: true, out rowsCount, out colsCount, out reportdata);
	}

	[Obsolete("CreateIssueReport is no longer supported; It always returns true, 0 rowsCount, 0 colsCount, null reportdata.", false)]
	public bool CreateIssueReport(string Category, string Status, uint AssignedToUserId, uint CreatedByUserId, string StartDate, string EndDate, ReportType type, bool bUseIntlDate, out uint rowsCount, out uint colsCount, out object reportdata)
	{
		rowsCount = 0u;
		colsCount = 0u;
		reportdata = null;
		return true;
	}

	protected internal override void SetAttributesForPropertiesXML(XmlTextWriter w)
	{
		base.SetAttributesForPropertiesXML(w);
		w.WriteAttributeString("EnableAssignedToEmail", EnableAssignedToEmail.ToString());
	}
}
