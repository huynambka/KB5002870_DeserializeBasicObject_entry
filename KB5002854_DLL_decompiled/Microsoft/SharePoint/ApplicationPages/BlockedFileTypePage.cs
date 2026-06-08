using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BlockedFileTypePage : DialogAdminPageBase
{
	protected Label LabelErrorMessage;

	protected TextBox TxtBlockedFileType;

	protected Button BtnSubmit;

	protected WebApplicationSelector Selector;

	private SPWebApplication CurrentWebApplication => ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;

	protected override void OnLoadComplete(EventArgs e)
	{
		base.OnLoadComplete(e);
		if (!Page.IsPostBack && (SPPersistedObject)null == (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem)
		{
			InitializeValues();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)Selector).Visible = !base.IsPopUI;
	}

	protected void InitializeValues()
	{
		SPWebApplication currentWebApplication = CurrentWebApplication;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentWebApplication)
		{
			Collection<string> blockedFileExtensions = currentWebApplication.BlockedFileExtensions;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in blockedFileExtensions)
			{
				stringBuilder.Append(item);
				stringBuilder.Append('\n');
			}
			TxtBlockedFileType.Text = SPHttpUtility.NoEncode((object)stringBuilder);
		}
		else
		{
			TxtBlockedFileType.Text = string.Empty;
		}
		TxtBlockedFileType.Enabled = (SPPersistedObject)null != (SPPersistedObject)(object)currentWebApplication;
		BtnSubmit.Enabled = (SPPersistedObject)null != (SPPersistedObject)(object)currentWebApplication;
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		InitializeValues();
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPWebApplication currentWebApplication = CurrentWebApplication;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentWebApplication)
		{
			SPFileExtensionsCollection val = new SPFileExtensionsCollection();
			string[] array = Regex.Split(TxtBlockedFileType.Text, "\\s+", RegexOptions.Compiled);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					((Collection<string>)(object)val).Add(text);
				}
			}
			currentWebApplication.InternalBlockedFileExtensions = val;
			((SPPersistedObject)currentWebApplication).Update();
		}
		EndOperation(0);
	}
}
