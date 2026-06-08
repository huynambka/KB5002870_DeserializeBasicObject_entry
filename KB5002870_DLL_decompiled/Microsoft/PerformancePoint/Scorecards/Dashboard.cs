using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Dashboard : FirstClassElement, ICloneable, IDiffable, IEquatable<Dashboard>
{
	private DashboardElementCollection pages = new DashboardElementCollection();

	private List<DashboardItem> dashboardItems;

	public static readonly string DefaultTemplateType = "Header2Columns";

	private string templateType;

	private string deploymentPath;

	private string sitePath;

	private string masterPagePath;

	private string masterPageDisplayName;

	private string pageList;

	[XmlArray]
	public DashboardElementCollection Pages
	{
		get
		{
			return pages;
		}
		set
		{
			pages = value;
		}
	}

	[XmlAttribute]
	public string TemplateType
	{
		get
		{
			return templateType;
		}
		set
		{
			templateType = value;
		}
	}

	[XmlAttribute]
	public string DeploymentPath
	{
		get
		{
			return deploymentPath;
		}
		set
		{
			deploymentPath = value;
		}
	}

	[XmlAttribute]
	public string SitePath
	{
		get
		{
			return sitePath;
		}
		set
		{
			sitePath = value;
		}
	}

	[XmlAttribute]
	public string MasterPagePath
	{
		get
		{
			return masterPagePath;
		}
		set
		{
			masterPagePath = value;
		}
	}

	[XmlAttribute]
	public string MasterPageDisplayName
	{
		get
		{
			return masterPageDisplayName;
		}
		set
		{
			masterPageDisplayName = value;
		}
	}

	[XmlAttribute]
	public string PageList
	{
		get
		{
			return pageList;
		}
		set
		{
			bool result = false;
			if (string.IsNullOrEmpty(value) || bool.TryParse(value, out result))
			{
				pageList = value;
				return;
			}
			throw new ArgumentOutOfRangeException("PageList value");
		}
	}

	public Dashboard()
	{
		templateType = DefaultTemplateType;
		base.ContentType = FCOContentType.PpsDashboard;
	}

	public static Dashboard CreateNew()
	{
		return new Dashboard();
	}

	public override object Clone()
	{
		Dashboard dashboard = new Dashboard();
		dashboard.CopyFrom(this);
		return dashboard;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Dashboard dashboard)
		{
			TemplateType = dashboard.TemplateType;
			pages = dashboard.pages.Clone();
			DeploymentPath = dashboard.DeploymentPath;
			MasterPageDisplayName = dashboard.MasterPageDisplayName;
			MasterPagePath = dashboard.MasterPagePath;
			PageList = dashboard.PageList;
			SitePath = dashboard.SitePath;
		}
	}

	public void ClearItemCache()
	{
		dashboardItems = null;
	}

	private List<DashboardItem> GetDashboardItems()
	{
		if (dashboardItems == null)
		{
			List<DashboardItem> list = new List<DashboardItem>();
			foreach (DashboardElementContainer page in pages)
			{
				list.AddRange(page.GetDashboardItems());
			}
			dashboardItems = list;
		}
		return dashboardItems;
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (DashboardItem dashboardItem in GetDashboardItems())
		{
			if ((dashboardItem.UnderlyingElementType == typeof(Filter) || dashboardItem.UnderlyingElementType == typeof(Scorecard) || dashboardItem.UnderlyingElementType == typeof(ReportView)) && !list.Contains(dashboardItem.UnderlyingElementLocation))
			{
				list.Add(dashboardItem.UnderlyingElementLocation);
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetScorecardLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (DashboardItem dashboardItem in GetDashboardItems())
		{
			if (dashboardItem.UnderlyingElementType == typeof(Scorecard))
			{
				list.Add(dashboardItem.UnderlyingElementLocation);
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetFilterLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (DashboardItem dashboardItem in GetDashboardItems())
		{
			if (dashboardItem.UnderlyingElementType == typeof(Filter))
			{
				list.Add(dashboardItem.UnderlyingElementLocation);
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetReportViewLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (DashboardItem dashboardItem in GetDashboardItems())
		{
			if (dashboardItem.UnderlyingElementType == typeof(ReportView))
			{
				list.Add(dashboardItem.UnderlyingElementLocation);
			}
		}
		return list;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Dashboard dashboard))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		DiffPages(diffCollection, oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_TemplateType_Name", Helper.GetCurrentUICulture()), TemplateType, dashboard.TemplateType);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_SitePath_Name", Helper.GetCurrentUICulture()), SitePath, dashboard.SitePath);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_DeploymentPath_Name", Helper.GetCurrentUICulture()), DeploymentPath, dashboard.DeploymentPath);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_MasterPageDisplayName_Name", Helper.GetCurrentUICulture()), MasterPageDisplayName, dashboard.MasterPageDisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_MasterPagePath_Name", Helper.GetCurrentUICulture()), MasterPagePath, dashboard.MasterPagePath);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashBoard_PageList_Name", Helper.GetCurrentUICulture()), PageList, dashboard.PageList);
		return diffCollection;
	}

	private void DiffPages(DiffCollection diffs, object oldValue)
	{
		Hashtable hashtable = new Hashtable();
		foreach (DashboardElementContainer page in pages)
		{
			int num = ((Dashboard)oldValue).pages.IndexOfGuid(page.Guid);
			if (num != -1)
			{
				DashboardElementContainer oldValue2 = ((Dashboard)oldValue).pages[num] as DashboardElementContainer;
				DiffCollection diffCollection = page.Diff(oldValue2);
				if (diffCollection.Count > 0)
				{
					diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("DashboardPageCollection_FieldChangedFormat", Helper.GetCurrentUICulture()), new object[1] { page.Name.Text }), Helper.GetString("DashboardPageCollection_FieldChangedValue", Helper.GetCurrentUICulture()), Helper.GetString("DashboardPageCollection_FieldChangedValue", Helper.GetCurrentUICulture())));
				}
			}
			else
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("DashboardPageCollection_FieldChangedFormat", Helper.GetCurrentUICulture()), new object[1] { page.Name.Text }), Helper.GetString("OldValueMissing", Helper.GetCurrentUICulture()), Helper.GetString("DashboardPageCollection_FieldChangedValue", Helper.GetCurrentUICulture())));
			}
			hashtable.Add(page.Guid, page.Guid);
		}
		foreach (DashboardElementContainer page2 in ((Dashboard)oldValue).pages)
		{
			object obj = hashtable[page2.Guid];
			if (obj == null)
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, Helper.GetString("DashboardPageCollection_FieldChangedFormat", Helper.GetCurrentUICulture()), new object[1] { page2.Name.Text }), Helper.GetString("DashboardPageCollection_FieldChangedValue", Helper.GetCurrentUICulture()), Helper.GetString("NewValueMissing", Helper.GetCurrentUICulture())));
			}
		}
	}

	private void ValidateCommon()
	{
		base.Validate();
		foreach (DashboardElementContainer page in pages)
		{
			page.Validate();
		}
	}

	public override void Validate()
	{
		ValidateCommon();
	}

	public void CrossValidate()
	{
		ValidateCommon();
	}

	public DashboardItem FindDashboardItem(Guid dashboardItemId)
	{
		List<DashboardItem> list = GetDashboardItems();
		foreach (DashboardItem item in list)
		{
			if (dashboardItemId == item.Guid)
			{
				return item;
			}
		}
		return null;
	}

	public DashboardItem FindDashboardItemByInboundParameter(Guid parameterMappingId)
	{
		List<DashboardItem> list = GetDashboardItems();
		foreach (DashboardItem item in list)
		{
			foreach (ParameterMapping inboundParameter in item.InboundParameters)
			{
				if (inboundParameter != null && parameterMappingId == inboundParameter.Id)
				{
					return item;
				}
			}
		}
		return null;
	}

	public ParameterMapping GetParameterMapping(Guid parameterMappingId)
	{
		List<DashboardItem> list = GetDashboardItems();
		foreach (DashboardItem item in list)
		{
			foreach (ParameterMapping inboundParameter in item.InboundParameters)
			{
				if (inboundParameter != null && parameterMappingId == inboundParameter.Id)
				{
					return inboundParameter;
				}
			}
		}
		return null;
	}

	public bool Equals(Dashboard other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}
}
