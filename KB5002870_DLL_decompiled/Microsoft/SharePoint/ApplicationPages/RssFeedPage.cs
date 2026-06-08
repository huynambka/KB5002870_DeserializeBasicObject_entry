using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Syndication;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class RssFeedPage : LayoutsPageBase
{
	private const string s_propertyPrefix = "vti_rss_";

	protected SPList m_spList;

	protected int m_meetingInstanceId = -3;

	private SPFolder m_ListRootFolder;

	protected virtual SPList List => m_spList;

	protected int DefaultLimitDescriptionLength => RssDefault.LimitDescriptionLength;

	protected string DefaultListChannelTitle => RssDefault.ListChannelTitle(((UnsecuredLayoutsPageBase)this).Web, List);

	protected string DefaultListChannelDescription => RssDefault.ListChannelDescription(((UnsecuredLayoutsPageBase)this).Web, List);

	protected string DefaultImageUrl => RssDefault.ImageUrl(((UnsecuredLayoutsPageBase)this).Web);

	protected int DefaultMaxItems => (int)RssDefault.ItemLimit;

	protected string StrDefaultMaxItems => DefaultMaxItems.ToString(CultureInfo.InvariantCulture);

	protected int DefaultMaxDays => (int)RssDefault.DayLimit;

	protected string StrDefaultMaxDays => DefaultMaxDays.ToString(CultureInfo.InvariantCulture);

	protected uint MaxItemLimit => ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet;

	protected object GetWebProperty(string key)
	{
		return ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_rss_" + key];
	}

	protected object GetWebPropertyOrDefault(string key)
	{
		object webProperty = GetWebProperty(key);
		if (webProperty == null)
		{
			return SPRssUtility.GetWebDefault(((UnsecuredLayoutsPageBase)this).Web, key);
		}
		return webProperty;
	}

	protected void SetWebProperty(string key, object value)
	{
		((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_rss_" + key] = value;
	}

	protected void UpdateWebProperties()
	{
		((UnsecuredLayoutsPageBase)this).Web.Update();
	}

	protected object GetListProperty(SPList list, string key)
	{
		return list.RootFolder.Properties["vti_rss_" + key];
	}

	protected void UpdateListProperties()
	{
		if (m_ListRootFolder != null)
		{
			m_ListRootFolder.Update();
		}
	}

	protected object GetListProperty(string key)
	{
		if (m_ListRootFolder == null)
		{
			m_ListRootFolder = List.RootFolder;
		}
		return m_ListRootFolder.Properties["vti_rss_" + key];
	}

	protected int GetIntListProperty(string key)
	{
		object listProperty = GetListProperty(key);
		if (listProperty is int)
		{
			return (int)listProperty;
		}
		return -1;
	}

	protected void SetListProperty(string key, object value)
	{
		if (m_ListRootFolder == null)
		{
			m_ListRootFolder = List.RootFolder;
		}
		m_ListRootFolder.Properties["vti_rss_" + key] = value;
	}

	protected void InitializeListRssSettings(SPList spList)
	{
		((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = true;
		spList.EnsureRssView();
		m_ListRootFolder = null;
		((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = false;
	}

	protected string GetLayoutsUrl()
	{
		return SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
	}

	protected static bool IsAutomaticallyMapped(SPField spField)
	{
		switch (spField.InternalName)
		{
		case "Title":
		case "Editor":
		case "Modified":
			return true;
		default:
			return false;
		}
	}

	protected static bool IsSpecialIncludedField(SPField spField)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		SPListTemplateType baseTemplate = spField.ParentList.BaseTemplate;
		if ((int)baseTemplate == 106)
		{
			if (!(spField.InternalName == "Title") && !(spField.InternalName == "EventDate") && !(spField.InternalName == "EndDate") && !(spField.InternalName == "Description"))
			{
				return spField.InternalName == "Location";
			}
			return true;
		}
		return spField.InternalName == "Title";
	}

	protected static bool CanIncludeInDescription(SPField spField)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected I4, but got Unknown
		if ((spField.Hidden || spField.ShowInDisplayForm == false) && !IsSpecialIncludedField(spField))
		{
			return false;
		}
		SPFieldType val = ((!(spField is SPFieldCalculated)) ? spField.Type : ((SPFieldCalculated)((spField is SPFieldCalculated) ? spField : null)).OutputType);
		SPFieldType val2 = val;
		switch ((int)val2)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 14:
		case 15:
		case 16:
		case 20:
		case 28:
		case 31:
			return true;
		default:
			return false;
		}
	}
}
