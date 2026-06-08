using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ProfileValueCollectionBase : CollectionBase, IEnumerable
{
	protected internal bool IsDirty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public object this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Privacy Privacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected internal ProfileBase Profile
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal ProfileManagerBase ProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSubtypeProperty ProfileSubtypeProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use ProfileSubtypeProperty instead.")]
	public Property Property
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public object Value
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnRemove(int index, object value)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnClear()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInsert(int index, object value)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public Term[] GetTaxonomyTerms()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public int AddTaxonomyTerm(Term term)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public void RemoveTaxonomyTerm(Term term)
	{
	}

	internal void SetPrivacy(Privacy privacy)
	{
	}

	internal ProfileValueCollectionBase(ProfileBase profile, ProfileManagerBase manager, ProfileSubtypeProperty property)
	{
	}

	internal ProfileValueCollectionBase(ProfileBase profile, ProfileSubtypeProperty property)
	{
	}

	public int Add(object o)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal int AddUnvalidatedValue(object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal int AddUnvalidatedValue(object value, bool setDirty)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected internal void _SetUnvalidatedValues(ICollection value)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected internal void _SetUnvalidatedValues(ICollection value, bool setDirty)
	{
	}

	protected internal void SetUnvalidatedValue(object value)
	{
	}

	protected internal void SetUnvalidatedValue(object value, bool setDirty)
	{
	}

	protected internal void SetUnvalidatedValues(object[] values)
	{
	}

	protected internal void SetUnvalidatedValues(object[] values, bool setDirty)
	{
	}

	protected internal void ClearUnvalidated()
	{
	}

	internal bool PrivacyCheck()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool PrivacyCheck(Privacy requestedPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool PrivacyCheck(Privacy propertyPrivacy, Privacy requestedPrivacy, PrivacyPolicy privacyPolicy, int viewRights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Guid?> GetTaxonomyTermIds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetTaxonomyTermIds(List<Guid> termIds)
	{
	}

	protected abstract void CheckUpdatePermissions();
}
