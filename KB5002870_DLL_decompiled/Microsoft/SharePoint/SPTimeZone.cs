using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TimeZone", ServerTypeId = "5519d02c-ce37-4b91-b61d-a1cefe0fc85e", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", SampleUrl = "{apiroot}/web/RegionalSettings/TimeZones({timzoneid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPTimeZone
{
	private ushort m_wID;

	private string m_keyName;

	private string m_strDisplay;

	private SPTimeZoneInformation m_tzi;

	private bool m_bInit;

	[ClientCallableProperty]
	internal int Id => ID;

	internal string CanonicalId => SPObjectFactory.GetTimeZoneCanonicalId(this);

	public ushort ID
	{
		get
		{
			return m_wID;
		}
		set
		{
			m_wID = value;
			m_strDisplay = null;
			m_bInit = false;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!m_bInit && m_strDisplay == null)
			{
				EnsureTZData();
			}
			return m_strDisplay;
		}
	}

	internal string KeyName
	{
		get
		{
			EnsureTZData();
			return m_keyName;
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
	public SPTimeZoneInformation Information
	{
		get
		{
			EnsureTZData();
			return m_tzi;
		}
	}

	private SPTimeZone()
	{
	}

	internal SPTimeZone(ushort wID, string strDisplay)
	{
		m_wID = wID;
		m_strDisplay = strDisplay;
	}

	internal SPTimeZone(ushort wID)
		: this(wID, null)
	{
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public DateTime LocalTimeToUTC(DateTime date)
	{
		return ConvertToUTC(date, m_wID);
	}

	internal static DateTime ConvertToUTC(DateTime date, ushort tzid)
	{
		long pdate = date.Ticks;
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		sPRequestAny.Request.TZConvertDate(ref pdate, bToLocalTime: false, tzid);
		DateTime value = new DateTime(pdate);
		return DateTime.SpecifyKind(value, DateTimeKind.Utc);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public DateTime UTCToLocalTime(DateTime date)
	{
		long pdate = date.Ticks;
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		sPRequestAny.Request.TZConvertDate(ref pdate, bToLocalTime: true, m_wID);
		DateTime value = new DateTime(pdate);
		return DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
	}

	protected internal void EnsureTZData()
	{
		if (m_bInit)
		{
			return;
		}
		object pvarBias = null;
		object pvarStandardDate = null;
		object pvarDaylightDate = null;
		string pbstrDescription = null;
		string pbstrKeyName = string.Empty;
		if (m_wID == ushort.MaxValue)
		{
			m_bInit = true;
			return;
		}
		ushort pwTimeZoneID = m_wID;
		using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
		{
			sPRequestAny.Request.GetTimeZoneInfo(CultureInfo.CurrentUICulture.LCID, ref pwTimeZoneID, ref pvarBias, ref pvarStandardDate, ref pvarDaylightDate, out pbstrDescription, out pbstrKeyName);
		}
		int[] array = (int[])pvarBias;
		ushort[] array2 = (ushort[])pvarStandardDate;
		ushort[] array3 = (ushort[])pvarDaylightDate;
		m_tzi = new SPTimeZoneInformation(array[0], new SPSystemTime(array2[0], array2[1], array2[2], array2[3], array2[4], array2[5], array2[6], array2[7]), array[1], new SPSystemTime(array3[0], array3[1], array3[2], array3[3], array3[4], array3[5], array3[6], array3[7]), array[2]);
		m_wID = pwTimeZoneID;
		m_strDisplay = pbstrDescription;
		m_keyName = pbstrKeyName;
		m_bInit = true;
	}

	internal static bool IsNullOrEmpty(SPTimeZone timeZone)
	{
		if (timeZone != null)
		{
			return string.IsNullOrEmpty(timeZone.Description);
		}
		return true;
	}
}
