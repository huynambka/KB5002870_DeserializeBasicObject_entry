using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CreatePageLayoutPage : BasePublishingPage
{
	protected GroupedDropDownList selector;

	protected HyperLink linkCreateContentType;

	protected GroupedItemPicker layoutVarLabelsPicker;

	protected TextBox nameTextBox;

	protected TextBox titleTextBox;

	protected TextBox descriptionTextBox;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)131111;

	private PageLayoutCollection pageLayoutCollection;

	private SPFolder folder;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	private string PageLayoutName => nameTextBox.Text.Trim();

	private string FolderString => ((Page)(object)this).Request.QueryString["RootFolder"];

	public SPFolder CurrentFolder
	{
		get
		{
			if (folder == null)
			{
				if (string.IsNullOrEmpty(FolderString))
				{
					folder = ((SPList)PageLayoutCollection.LayoutsDocumentLibrary).RootFolder;
				}
				else
				{
					folder = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb.GetFolder(FolderString);
				}
			}
			return folder;
		}
	}

	public PageLayoutCollection PageLayoutCollection
	{
		get
		{
			if (pageLayoutCollection == null)
			{
				pageLayoutCollection = new PublishingSite(((UnsecuredLayoutsPageBase)this).Web.Site).PageLayouts;
			}
			return pageLayoutCollection;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ToggleNewContentTypeLinkVisibility();
			LoadContentTypes();
			LoadLabels();
		}
	}

	private void ToggleNewContentTypeLinkVisibility()
	{
		linkCreateContentType.Visible = !((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite();
	}

	protected void ButtonRefresh_Click(object sender, EventArgs e)
	{
		LoadContentTypes();
	}

	protected void ButtonCreatePageLayout_Click(object sender, EventArgs e)
	{
		//IL_0142: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(913273955u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CreatePageLayout: Start creating new layout master page...");
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(913273956u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreatePageLayout: Page.IsValid is false");
			return;
		}
		string pageLayoutName = PageLayoutName;
		string value = selector.Value;
		SPContentTypeId associatedContentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref associatedContentTypeId))._002Ector(value);
		StringBuilder stringBuilder = new StringBuilder(255);
		foreach (string selectedId in layoutVarLabelsPicker.SelectedIds)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(selectedId);
		}
		string associatedVariations = stringBuilder.ToString();
		try
		{
			PageLayout pageLayout = PageLayoutCollection.Add(pageLayoutName, associatedContentTypeId, null, associatedVariations, CurrentFolder);
			string text = titleTextBox.Text.Trim();
			string text2 = descriptionTextBox.Text.Trim();
			bool flag = false;
			if (text.Length > 0)
			{
				pageLayout.Title = text;
				flag = true;
			}
			if (text2.Length > 0)
			{
				pageLayout.Description = text2;
				flag = true;
			}
			if (flag)
			{
				pageLayout.Update();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(946304886u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CreatePageLayout: exception during creation. Exception = {0}.", ((object)ex2).ToString());
			throw;
		}
		if (FinishUrl == null)
		{
			FinishUrl = CurrentFolder.ServerRelativeUrl;
		}
		ULS.SendTraceTag(913273958u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CreatePageLayout: End creating new layout master page...");
		SPUtility.Redirect(FinishUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}

	private void LoadContentTypes()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb rootWeb = ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb;
		SPContentTypeCollection availableContentTypes = rootWeb.AvailableContentTypes;
		selector.Clear();
		int num = 0;
		foreach (SPContentType item in (SPBaseCollection)availableContentTypes)
		{
			SPContentType val = item;
			if (!((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
			{
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page))
				{
					goto IL_00a6;
				}
			}
			if (!((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
			{
				continue;
			}
			if (!((object)val.Id/*cast due to .constrained prefix*/).Equals((object)ContentTypeId.Page))
			{
				SPContentTypeId id2 = val.Id;
				if (!((SPContentTypeId)(ref id2)).IsChildOf(SmallBusinessWebsiteContentTypeId.Page))
				{
					continue;
				}
			}
			goto IL_00a6;
			IL_00a6:
			selector.AddChoice(((object)val.Id/*cast due to .constrained prefix*/).ToString(), val.Name, val.Description, val.Group);
			num = checked(num + 1);
		}
		if (num == 0)
		{
			throw new SPException(Resources.GetString("ErrorNoContentTypeToSelect"));
		}
	}

	private void LoadLabels()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Guid siteID = ((UnsecuredLayoutsPageBase)this).Site.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
				ReadOnlyCollection<VariationLabel> labels = variationSettings.Labels;
				if (labels != null)
				{
					SortedList sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
					foreach (VariationLabel item in labels)
					{
						sortedList.Add(item.Title, item);
					}
					{
						foreach (VariationLabel value in sortedList.Values)
						{
							layoutVarLabelsPicker.AddChoice(value.Title, value.Title, value.Title, Resources.GetString("GroupItemPickerGroupAll"));
						}
						return;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}
}
