using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoryPicker : Control, INamingContainer
{
	private const int EncodeType_Script = 1;

	private const int EncodeType_None = 2;

	public bool ParseUrlForID = true;

	public bool OverrideIsPostBackValue;

	public bool AllowEmpty;

	public bool PurposeMoveCat;

	private string m_strLinkCSSClass;

	private string m_strAnchorID;

	private Guid[] m_GuidIDs;

	private Guid[] m_rgGuidSelectedCategories;

	private string[] m_rgstrSelectedCategoryPathes;

	private bool m_fMultiSelect;

	private bool m_fAutoPostBack;

	private bool m_fSupportClientSideCallback;

	private LocStringId m_lsidText;

	private LocStringId m_lsidAccessKey;

	private string m_strButtonID;

	private string m_strCallBackMethodName;

	private string m_strMode = "";

	public string LinkCSSClass
	{
		get
		{
			return m_strLinkCSSClass;
		}
		set
		{
			m_strLinkCSSClass = value;
		}
	}

	public string AnchorID
	{
		get
		{
			return m_strAnchorID;
		}
		set
		{
			m_strAnchorID = value;
		}
	}

	public bool Enabled
	{
		get
		{
			if (ViewState["Enabled"] == null)
			{
				ViewState["Enabled"] = true;
				return true;
			}
			return (bool)ViewState["Enabled"];
		}
		set
		{
			ViewState["Enabled"] = value;
		}
	}

	public string InitialSelectedID
	{
		get
		{
			if (m_GuidIDs != null && m_GuidIDs.Length > 0)
			{
				return m_GuidIDs[0].ToString();
			}
			return string.Empty;
		}
		set
		{
			m_GuidIDs = new Guid[1];
			ref Guid reference = ref m_GuidIDs[0];
			reference = new Guid(value);
		}
	}

	internal Guid[] InitialSelectedIDs
	{
		get
		{
			if (!MultiSelect)
			{
				throw new Exception("Invalued call to Single value category\tpicker");
			}
			return m_GuidIDs;
		}
		set
		{
			if (!MultiSelect)
			{
				throw new Exception("Single\tvalue category picker can not have multi values");
			}
			m_GuidIDs = value;
		}
	}

	public Guid[] SelectedCategories => m_rgGuidSelectedCategories;

	public string[] SelectedCategoryPathes => m_rgstrSelectedCategoryPathes;

	public bool MultiSelect
	{
		get
		{
			return m_fMultiSelect;
		}
		set
		{
			m_fMultiSelect = value;
		}
	}

	public bool AutoPostBack
	{
		get
		{
			return m_fAutoPostBack;
		}
		set
		{
			m_fAutoPostBack = value;
		}
	}

	public bool SupportClientSideCallback
	{
		get
		{
			return m_fSupportClientSideCallback;
		}
		set
		{
			m_fSupportClientSideCallback = value;
		}
	}

	public LocStringId TextLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidText;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lsidText = value;
		}
	}

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidAccessKey;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lsidAccessKey = value;
		}
	}

	public string ButtonID
	{
		get
		{
			return m_strButtonID;
		}
		set
		{
			m_strButtonID = HttpEncodingUtility.HtmlAttributeEncode(SPStringUtility.RemoveNonAlphaNumericChars(value));
		}
	}

	public string CallBackMethodName
	{
		get
		{
			return m_strCallBackMethodName;
		}
		set
		{
			m_strCallBackMethodName = value;
		}
	}

	public string Mode
	{
		get
		{
			return m_strMode;
		}
		set
		{
			m_strMode = value;
		}
	}

	protected override void Render(HtmlTextWriter HtwWriter)
	{
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7184), (TextWriter)HtwWriter);
	}
}
