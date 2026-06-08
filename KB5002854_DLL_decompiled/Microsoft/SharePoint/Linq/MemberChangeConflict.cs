using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MemberChangeConflict
{
	private PropertyMap pm;

	private ObjectChangeConflict occ;

	public object CurrentValue { get; private set; }

	public object DatabaseValue { get; private set; }

	public object OriginalValue { get; private set; }

	public bool IsModified { get; private set; }

	public bool IsResolved { get; private set; }

	public MemberInfo Member => pm.Member;

	internal MemberChangeConflict(PropertyMap pm, ObjectChangeConflict occ, object curVal, object origVal, object dbVal, bool isModified)
	{
		this.pm = pm;
		this.occ = occ;
		CurrentValue = curVal;
		OriginalValue = origVal;
		DatabaseValue = dbVal;
		IsModified = isModified;
	}

	public void Resolve(object value)
	{
		Resolve(value, RefreshMode.KeepCurrentValues, isUserSpecifiedValue: true);
	}

	public void Resolve(RefreshMode refreshMode)
	{
		Resolve(CurrentValue, refreshMode, isUserSpecifiedValue: false);
	}

	private void Resolve(object userValue, RefreshMode refreshMode, bool isUserSpecifiedValue)
	{
		if (IsResolved)
		{
			return;
		}
		bool flag = RefreshMode.OverwriteCurrentValues == refreshMode || (refreshMode == RefreshMode.KeepChanges && !IsModified);
		object obj = (flag ? DatabaseValue : userValue);
		if (PropertyMapType.Association == pm.PropertyMapType)
		{
			if (AssociationType.Single == pm.AssociationType)
			{
				if (isUserSpecifiedValue)
				{
					((IBaseEntityRef)CurrentValue).SetUntypedEntity(obj, fireEvents: false);
				}
				else
				{
					((IBaseEntityRef)CurrentValue).SetUntypedEntity(((IBaseEntityRef)obj).GetUntypedEntity(), fireEvents: false);
				}
			}
			else
			{
				if (AssociationType.Multi != pm.AssociationType)
				{
					ULS.SendTraceTag(6875298u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid association type '{0}'", new object[1] { pm.AssociationType });
					throw new NotImplementedException(Resources.GetString("InvalidAssociationType", pm.AssociationType));
				}
				if (isUserSpecifiedValue)
				{
					((IBaseEntitySet)CurrentValue).SetUntypedEntities((IEnumerable<object>)obj, fireEvents: false);
				}
				else
				{
					((IBaseEntitySet)CurrentValue).SetUntypedEntities(((IBaseEntitySet)obj).GetUntypedEntities(), fireEvents: false);
				}
			}
		}
		else if (PropertyMapType.LookupList == pm.PropertyMapType)
		{
			if (isUserSpecifiedValue)
			{
				((IBaseLookupList)CurrentValue).SetUntypedItems((IEnumerable<object>)obj, fireEvents: false);
			}
			else
			{
				((IBaseLookupList)CurrentValue).SetUntypedItems(((IBaseLookupList)obj).GetUntypedItems(), fireEvents: false);
			}
		}
		else
		{
			if (PropertyMapType.DataServiceChoice == pm.PropertyMapType)
			{
				ULS.SendTraceTag(6875299u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported propertyMapType '{0}', property internalName '{1}'", new object[2] { pm.PropertyMapType, pm.InternalName });
				throw new InvalidOperationException();
			}
			if (PropertyMapType.DataFile == pm.PropertyMapType)
			{
				ULS.SendTraceTag(6875328u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported propertyMapType '{0}', property internalName '{1}'", new object[2] { pm.PropertyMapType, pm.InternalName });
				throw new InvalidOperationException();
			}
			if (PropertyMapType.Attachments == pm.PropertyMapType)
			{
				ULS.SendTraceTag(6875329u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported propertyMapType '{0}', property internalName '{1}'", new object[2] { pm.PropertyMapType, pm.InternalName });
				throw new InvalidOperationException();
			}
			pm.SetToEntity(occ.EntityRef.Entity, obj);
		}
		if (IsModified && flag)
		{
			occ.EntityRef.DataContext.EntityTracker.RemovePropertyChange(occ.EntityRef, pm.MemberName);
		}
		else if (!IsModified && !flag)
		{
			occ.EntityRef.DataContext.EntityTracker.AddPropertyChange(occ.EntityRef, pm.MemberName, CurrentValue);
		}
		IsResolved = true;
		occ.Update(refreshMode);
	}
}
