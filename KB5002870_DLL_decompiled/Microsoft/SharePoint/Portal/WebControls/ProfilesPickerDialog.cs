using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.ClaimProviders;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfilesPickerDialog : PickerDialog
{
	public ProfilesPickerDialog()
		: base((PickerQueryControlBase)(object)new ProfilesQueryControl(), (PickerResultControlBase)new HierarchyResultControl(), (EntityEditorWithPicker)(object)new ProfilesEditor(), true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		(((PickerDialog)this).QueryControl as ProfilesQueryControl).ProfileSearchFlags = (((PickerDialog)this).EditorControl as ProfilesEditor).ProfileSearchFlags;
		PickerResultControlBase resultControl = ((PickerDialog)this).ResultControl;
		((HierarchyResultControl)((resultControl is HierarchyResultControl) ? resultControl : null)).PickerInitialData = GetInitialData();
	}

	private static SPProviderSchema GetProfileSchema(ProfileSearchFlags searchFlags)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		SPProviderSchema val = new SPProviderSchema();
		val.SupportsHierarchy = true;
		val.AddSchemaElement(new SPSchemaElement(EntityDataKeys.Picture, StringResourceManager.GetString((LocStringId)7940), (SPSchemaElementType)2));
		if ((searchFlags & ProfileSearchFlags.Organization) != 0)
		{
			val.AddSchemaElement(new SPSchemaElement(EntityDataKeys.Leaders, StringResourceManager.GetString((LocStringId)7937), (SPSchemaElementType)3));
			val.AddSchemaElement(new SPSchemaElement(EntityDataKeys.MemberCount, StringResourceManager.GetString((LocStringId)7939), (SPSchemaElementType)3));
		}
		if ((searchFlags & ProfileSearchFlags.User) != 0)
		{
			val.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Email, StringResourceManager.GetString((LocStringId)7935), (SPSchemaElementType)1));
			val.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.JobTitle, StringResourceManager.GetString((LocStringId)7936), (SPSchemaElementType)3));
			val.AddSchemaElement(new SPSchemaElement(EntityDataKeys.Location, StringResourceManager.GetString((LocStringId)7938), (SPSchemaElementType)3));
			val.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.SIPAddress, StringResourceManager.GetString((LocStringId)7941), (SPSchemaElementType)2));
			val.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.WorkPhone, StringResourceManager.GetString((LocStringId)7942), (SPSchemaElementType)1));
		}
		return val;
	}

	private SPProviderInitialData GetInitialData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPProviderInitialData val = new SPProviderInitialData();
		val.Description = SPResource.GetString("PikcerEmptyResultText", new object[0]);
		val.DefaultImageUrl = "Images/PICKERDEFAULT.GIF";
		val.DefaultSipUrl = "images/STSICON.GIF";
		val.PickerEnabled = true;
		Uri uri = null;
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		uri = new Uri(contextWeb.Url);
		val.ContextUrl = ((null == uri) ? string.Empty : uri.ToString());
		val.HierarchialDisplayEnabled = true;
		val.DetailedViewEnabled = true;
		val.ResultTypeIsJson = true;
		val.ContextUrl = SPControl.GetContextWeb(HttpContext.Current).Url;
		val.ResultDisplay = (SPDefaultResultDisplayType)1;
		SPProviderSchema profileSchema = GetProfileSchema((((PickerDialog)this).EditorControl as ProfilesEditor).ProfileSearchFlags);
		val.InitialSchema = (SPProviderSchema[])(object)new SPProviderSchema[1] { profileSchema };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SPSchemaElement[] providerSchema = profileSchema.ProviderSchema;
		foreach (SPSchemaElement val2 in providerSchema)
		{
			dictionary.Add(val2.Name, val2.DisplayName);
		}
		val.TableViewColumns = dictionary;
		if (((PickerDialog)this).QueryControl is ProfilesQueryControl { HierarchyProvider: not null } profilesQueryControl)
		{
			SPProviderHierarchyTree hierarchy = profilesQueryControl.HierarchyProvider.GetHierarchy(new Uri(val.ContextUrl), (string)null, 2);
			if (hierarchy != null)
			{
				val.InitialHierarchy = (SPProviderHierarchyTree[])(object)new SPProviderHierarchyTree[1] { hierarchy };
			}
		}
		val.ResultTypes = new string[3]
		{
			ClaimProvider.UserClaimType,
			ClaimProvider.OrganizationClaimType,
			ClaimProvider.DistributionListClaimType
		};
		return val;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		if (((PickerDialog)this).CustomProperty != null)
		{
			((ProfilesEditor)(object)((PickerDialog)this).EditorControl).ApplicationID = ((PickerDialog)this).CustomProperty;
		}
	}
}
