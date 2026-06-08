using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class PrivacyItem
{
	protected internal bool m_bIsNewLink;

	protected internal UserProfile m_objOwnerProfile;

	protected internal string m_strGroup;

	protected internal string m_strTitle;

	protected string m_strUrl;

	public string Group
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal object GroupTypeInternal
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public long ID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual bool IsEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual bool IsPrivacyLevelEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual bool IsTitleEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal virtual bool IsTitleRequired
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual bool IsUrlEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal virtual bool IsUrlRequired
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfile ItemOwner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract PrivacyPolicyItem Policy { get; }

	public Privacy PrivacyLevel
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Title
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Url
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected internal abstract Type ValidGroupEnumType { get; }

	internal PrivacyItem()
	{
	}

	internal PrivacyItem(UserProfile ownerProfile)
	{
	}

	protected internal void InitializeNewPrivacyItem(string strTitle, string strUrl, object groupType, string strGroup, Privacy privacyLevel)
	{
	}

	internal PrivacyItem(UserProfile ownerProfile, SqlDataReader dataReader)
	{
	}

	protected virtual void SetPropertyValues(SqlDataReader dataReader)
	{
	}

	internal void SetPropertyValues(long linkId, Microsoft.Office.Server.UserProfiles.PrivacyItemGroupType groupType, string strGroup, Privacy privacyLevel)
	{
	}

	public virtual void Delete()
	{
	}

	protected internal virtual void AddCustomCommitFields(SqlCommand cmd)
	{
	}

	public virtual void Commit()
	{
	}

	internal virtual void CopyToTag()
	{
	}

	internal void ValidatedGroupType(object value)
	{
	}

	internal static string ValidatedString(string strInput, int iMaxLen, bool bIsRequired)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ValidatedUrl(string strInput, PrivacyItem objLink)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsItemFilteredOutDueToPrivacy(int viewerRights, int requestedPrivacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsItemFilteredOutDueToPrivacy(int viewerRights, int requestedPrivacyLevel, PrivacyPolicyItem policyItem, Privacy privacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal PrivacyPolicyItem GetPrivacyPolicy(Guid policyId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PrivacyPolicyItem GetPrivacyPolicy(Guid policyId, UserProfile ownerProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetLocalizedGroupNameFromGroupType(Microsoft.Office.Server.UserProfiles.PrivacyItemGroupType groupType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
