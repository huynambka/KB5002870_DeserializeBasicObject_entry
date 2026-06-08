using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldUserValue", ServerTypeId = "c956ab54-16bd-4c18-89d2-996f57282a6f", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldUserValue : SPFieldLookupValue
{
	private static Guid s_guidReturnCorrectPrincipalType = new Guid("58852B2C-3FEB-4D0A-A7A9-530BFFE61AE1");

	private SPWeb m_web;

	private SPUser m_user;

	private string m_sip;

	private string m_title;

	private string m_email;

	private string m_picture;

	private string m_department;

	private string m_jobTitle;

	private string m_name;

	private bool m_fMultiInitialized;

	[ClientCallable]
	public override string LookupValue
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return "***";
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return base.LookupValue;
		}
	}

	public SPUser User
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (m_user == null && base.LookupId != 0)
			{
				m_user = m_web.SiteUsers.GetByIDNoThrow(base.LookupId);
			}
			return m_user;
		}
	}

	public string SipAddress
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_sip;
		}
	}

	public string Title
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_title;
		}
	}

	internal string Email
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			if (m_email != null)
			{
				return m_email;
			}
			try
			{
				SPUser user = User;
				if (user != null)
				{
					m_email = user.Email;
				}
			}
			catch (Exception)
			{
			}
			return m_email;
		}
	}

	[ClientCallable(Name = "Email")]
	internal string Email_Client
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_email;
		}
	}

	internal string Picture
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_picture;
		}
	}

	internal string Department
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_department;
		}
	}

	internal string JobTitle
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_jobTitle;
		}
	}

	public string LoginName
	{
		get
		{
			if (base.IsSecretFieldValue)
			{
				return null;
			}
			if (!m_fMultiInitialized)
			{
				initExpandedUserFieldsFromMultiColumnValue();
			}
			return m_name;
		}
	}

	public SPFieldUserValue()
	{
	}

	public SPFieldUserValue(SPWeb web)
	{
		m_web = web;
	}

	public SPFieldUserValue(SPWeb web, string fieldValue)
		: base(fieldValue)
	{
		m_web = web;
	}

	public SPFieldUserValue(SPWeb web, int lookupId, string lookupValue)
		: base(lookupId, lookupValue)
	{
		m_web = web;
	}

	private void initExpandedUserFieldsFromMultiColumnValue()
	{
		if (m_fMultiInitialized)
		{
			return;
		}
		List<string> subColumnValues = null;
		if (SPFieldMultiColumnValue.TryParseMultiColumnValue(base.LookupValue, SPGlobal.DelimiterType.InternalSub, bIncludeEmpty: false, out subColumnValues) && subColumnValues.Count >= 5)
		{
			base.LookupValue = subColumnValues[0];
			m_name = subColumnValues[1];
			m_email = subColumnValues[2];
			m_sip = subColumnValues[3];
			m_title = subColumnValues[4];
			if (subColumnValues.Count >= 6)
			{
				m_picture = subColumnValues[5];
				if (subColumnValues.Count >= 7)
				{
					m_department = subColumnValues[6];
					if (subColumnValues.Count >= 8)
					{
						m_jobTitle = subColumnValues[7];
					}
				}
			}
		}
		m_fMultiInitialized = true;
	}

	internal PickerEntity ConvertToPickerEntity()
	{
		if (!m_fMultiInitialized)
		{
			initExpandedUserFieldsFromMultiColumnValue();
		}
		SPPrincipalInfo sPPrincipalInfo = null;
		sPPrincipalInfo = (SPKillSwitch.IsActivated(s_guidReturnCorrectPrincipalType, "03/12/2018", "Return the correct user PrincipalType instead of hard coded value") ? new SPPrincipalInfo(MatchType.AccountName, SPPrincipalType.User, m_name, base.LookupId, m_email, m_sip, string.Empty, m_title, m_department, m_jobTitle) : new SPPrincipalInfo(MatchType.AccountName, (User == null) ? SPPrincipalType.User : User.PrincipalType, m_name, base.LookupId, m_email, m_sip, string.Empty, m_title, m_department, m_jobTitle));
		PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo);
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}
}
