using System;
using System.Data;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ProfileSubtypeProperty : PropertyBase, IPrivacyPolicyItem
{
	internal int m_DisplayOrder;

	internal const string xmlATR_DisplayOrder = "DisplayOrder";

	internal const string xmlATR_ProfileSubtypeID = "ProfileSubtypeID";

	public bool AllowPolicyOverride
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public CoreProperty CoreProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Privacy DefaultPrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int DisplayOrder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsAdminEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsAlias
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsImported
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use DefaultPrivacy and UserOverridePrivacy properties to set privacy settings")]
	internal bool IsPrivate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsRequired
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool IsSection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsUserEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public PrivacyPolicy PrivacyPolicy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string ProfileName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal override long PropertyID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileTypeProperty TypeProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal override string URI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool UserOverridePrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ProfileSubtypeProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionId, ProfileTypeProperty typeProperty, int subTypeId)
	{
	}

	internal ProfileSubtypeProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, ProfileTypeProperty typeProperty, int profileSubtypeID, bool isNew)
	{
	}

	internal ProfileSubtypeProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, ProfileTypeProperty typeProperty, IDataRecord record)
	{
	}

	public override void Commit()
	{
	}

	protected override void AddToCollection()
	{
	}

	internal override void ActionValidate(DBAction action)
	{
	}

	internal override void TypeValidate(DBAction action)
	{
	}

	protected override void LoadPropertyDefinition()
	{
	}

	protected override void LoadPropertyDefinition(IDataRecord record)
	{
	}

	protected override void WriteRemovePropertyAttributesXML(XmlTextWriter xmlDoc)
	{
	}

	protected override void WriteUpdatePropertyAttributesXML(XmlTextWriter xmlDoc, DBAction action)
	{
	}

	public void WriteDisplayOrderUpdatePropertyAttributesXML(XmlWriter xmlDoc)
	{
	}
}
