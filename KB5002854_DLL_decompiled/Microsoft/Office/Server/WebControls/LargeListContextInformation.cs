using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

public class LargeListContextInformation : Panel
{
	private Literal messageText = new Literal();

	private bool showOperationWarning = true;

	private bool useInformationBar;

	private int percentageOfMaxItemsForSizeWarning;

	public bool ShowOperationWarning
	{
		get
		{
			return showOperationWarning;
		}
		set
		{
			showOperationWarning = value;
		}
	}

	public bool UseInformationBar
	{
		get
		{
			return useInformationBar;
		}
		set
		{
			useInformationBar = value;
		}
	}

	public int PercentageOfMaxItemsForSizeWarning
	{
		get
		{
			return percentageOfMaxItemsForSizeWarning;
		}
		set
		{
			percentageOfMaxItemsForSizeWarning = value;
		}
	}

	public static SPList ContextList => MetadataNavigationContext.Current.List ?? SPContext.Current.List;

	public static SPWebApplication ContextWebApplication => SPContext.Current.Site.WebApplication;

	public static bool CanPerformLargeListOperation
	{
		get
		{
			if (ContextList.IsThrottled)
			{
				return ContextWebApplication.CurrentUserIgnoreThrottle();
			}
			return true;
		}
	}

	internal bool IsListAboveWarnPercentage
	{
		get
		{
			if (PercentageOfMaxItemsForSizeWarning == 0)
			{
				return false;
			}
			int num = (int)(ContextWebApplication.MaxItemsPerThrottledOperation * PercentageOfMaxItemsForSizeWarning / 100);
			return ContextList.ItemCount > num;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		messageText.Text = SPHttpUtility.NoEncode(GenerateMessageText());
		CssClass = "ms-status-msg ms-status-yellow";
		if (UseInformationBar)
		{
			GenericInformationBar val = new GenericInformationBar();
			Controls.Add((Control)(object)val);
			((Control)(object)val).Controls.Add(messageText);
		}
		else
		{
			Controls.Add(messageText);
		}
		base.OnPreRender(e);
	}

	public string GenerateMessageText()
	{
		string text = string.Empty;
		Visible = false;
		if (ShowOperationWarning)
		{
			if (!CanPerformLargeListOperation)
			{
				text = SPHttpUtility.HtmlEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.LargeListContextOperationInfoPanel_CannotPerformOperation, CultureInfo.CurrentUICulture));
				Visible = true;
			}
			else if (CanPerformLargeListOperation && ContextList.IsThrottled)
			{
				text = SPHttpUtility.HtmlEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.LargeListContextOperationInfoPanel_LargeListOperationWarning, CultureInfo.CurrentUICulture));
				Visible = true;
			}
		}
		if (IsListAboveWarnPercentage)
		{
			text += SPHttpUtility.HtmlEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.LargeListContextOperationInfoPanel_listedit_largelist, CultureInfo.CurrentUICulture));
			Visible = true;
		}
		return text;
	}
}
