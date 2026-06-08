using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalUrl : TopologyObjectBase
{
	internal SPAlternateUrlCollection AlternateUrlCollection => (SPAlternateUrlCollection)PersistedObject;

	public string Name
	{
		get
		{
			return ((SPPersistedObject)AlternateUrlCollection).Name;
		}
		set
		{
			((SPPersistedObject)AlternateUrlCollection).Name = value;
			IsDirty = true;
		}
	}

	public Uri this[PortalZone zone]
	{
		get
		{
			SPAlternateUrl responseUrl = AlternateUrlCollection.GetResponseUrl((SPUrlZone)zone, false);
			if (responseUrl == null)
			{
				return null;
			}
			return responseUrl.Uri;
		}
		set
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			if (zone == PortalZone.NoZone && null == value)
			{
				throw new ArgumentNullException("value");
			}
			if (null != value)
			{
				if (value.Segments.Length > 1)
				{
					throw new UriFormatException("Uri has too many segments.");
				}
				string leftPart = value.GetLeftPart(UriPartial.Authority);
				if (leftPart != null && leftPart.Length > 256)
				{
					throw new UriFormatException("Uri length should not exceed 256");
				}
				SPAlternateUrl responseUrl = new SPAlternateUrl(value, (SPUrlZone)zone);
				AlternateUrlCollection.SetResponseUrl(responseUrl);
			}
			else
			{
				AlternateUrlCollection.UnsetResponseUrl((SPUrlZone)zone);
			}
			IsDirty = true;
		}
	}

	public PortalUrl(string name, Uri defaultUrl)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (defaultUrl == null)
		{
			throw new ArgumentNullException("defaultUrl");
		}
		if (defaultUrl.Segments.Length > 1)
		{
			throw new UriFormatException("Uri has too many segments.");
		}
		string leftPart = defaultUrl.GetLeftPart(UriPartial.Authority);
		if (leftPart != null && leftPart.Length > 256)
		{
			throw new UriFormatException("Uri length should not exceed 256");
		}
		SPAlternateUrl responseUrl = new SPAlternateUrl(defaultUrl, (SPUrlZone)0);
		SPAlternateUrlCollection val = new SPAlternateUrlCollection(name, SPFarm.Local);
		try
		{
			val.SetResponseUrl(responseUrl);
		}
		catch (InvalidOperationException innerException)
		{
			throw new DuplicatePortalUrlException(PortalZone.NoZone, defaultUrl, innerException);
		}
		Initialize((SPPersistedObject)(object)val);
	}

	protected internal PortalUrl(Guid portalUrlId, string name, Uri defaultUrl)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (portalUrlId == Guid.Empty)
		{
			throw new ArgumentNullException("portalUrlId");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (defaultUrl == null)
		{
			throw new ArgumentNullException("defaultUrl");
		}
		SPAlternateUrl responseUrl = new SPAlternateUrl(defaultUrl, (SPUrlZone)0);
		SPAlternateUrlCollection val = new SPAlternateUrlCollection(name, SPFarm.Local);
		((SPPersistedObject)val).Id = portalUrlId;
		val.SetResponseUrl(responseUrl);
		Initialize((SPPersistedObject)(object)val);
	}

	internal PortalUrl(TopologyManager tm, SPAlternateUrlCollection alternateUrlCollection)
		: base(tm)
	{
		Initialize((SPPersistedObject)(object)alternateUrlCollection);
	}
}
