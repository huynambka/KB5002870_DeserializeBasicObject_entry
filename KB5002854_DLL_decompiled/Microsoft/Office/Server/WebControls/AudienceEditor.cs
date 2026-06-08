using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceEditor : EntityEditorWithPicker, IToolPaneControl
{
	internal struct AudienceInfo
	{
		public const string ID = "ID";

		public const string Type = "Type";

		public const string DisplayName = "DisplayName";

		public const string MailNickname = "MailNickname";

		public const string Description = "Description";

		public const string TotalMembers = "TotalMembers";
	}

	[Flags]
	public enum AudienceType
	{
		DL = 2,
		GlobalAudience = 1,
		SharePointGroup = 4
	}

	internal const char CustomPropertySeparator = ';';

	protected int DefaultMaxResolvedEntities;

	internal string ApplicationID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy CurrentUserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MaxResolvedEntities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Text
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public AudienceType Types
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override PickerEntity ValidateEntity(PickerEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void OnInit(EventArgs e)
	{
	}

	internal object[] GetSelectedAudienceIDs(AudienceType targetTypes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string[] GetSelectedAudienceIDsStringArray(AudienceType targetTypes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PickerEntity GetEntityFromSPGroup(SPGroup group, string description)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PickerEntity GetEntityFromDataReader(IDataReader reader)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetSortedIndexText(PickerEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SearchAudienceAndDL(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, string searchText, AudienceType types, int pageIndex, int pageSize, SortedList sortedResult, out int total)
	{
	}

	internal static void SearchSharePointGroup(string searchText, bool exactMatchOnly, int pageIndex, int pageSize, SortedList sortedResult, out int total)
	{
	}

	internal static string EncodeSearchTextWithinValue(string searchText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
