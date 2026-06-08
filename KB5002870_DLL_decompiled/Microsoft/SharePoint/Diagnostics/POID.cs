namespace Microsoft.SharePoint.Diagnostics;

internal sealed class POID : POIDBase
{
	private static POID _MssGathererInstance_Obj;

	private static POID _MssGathererDBInstance_Obj;

	private static POID _MssContentPIInstance_Obj;

	private static POID _MssAzurePIInstance_Obj;

	private static POID _MssQueryProcessor_Obj;

	private static POID _MssGathererDatabaseComponent_Obj;

	private static POID _WSSInstance_Obj;

	private static POID _AuditingEvents;

	private static POID _WSSUserCodeProcessPoolInstance_Obj;

	private static POID _SPDistributedCache_Obj;

	private static POID _SPAuth_Obj;

	private static POID _RequestManagement_Obj;

	private static POID _ULSTrace_Counters_Obj;

	private static POID _SiteMap_Obj;

	private static POID _BdcOnline_Obj;

	public static POID MssGathererInstance_Obj
	{
		get
		{
			if (_MssGathererInstance_Obj == null)
			{
				_MssGathererInstance_Obj = new POID(282890973u);
			}
			return _MssGathererInstance_Obj;
		}
	}

	public static POID MssGathererDBInstance_Obj
	{
		get
		{
			if (_MssGathererDBInstance_Obj == null)
			{
				_MssGathererDBInstance_Obj = new POID(1261262259u);
			}
			return _MssGathererDBInstance_Obj;
		}
	}

	public static POID MssContentPIInstance_Obj
	{
		get
		{
			if (_MssContentPIInstance_Obj == null)
			{
				_MssContentPIInstance_Obj = new POID(1951326328u);
			}
			return _MssContentPIInstance_Obj;
		}
	}

	public static POID MssAzurePIInstance_Obj
	{
		get
		{
			if (_MssAzurePIInstance_Obj == null)
			{
				_MssAzurePIInstance_Obj = new POID(308315505u);
			}
			return _MssAzurePIInstance_Obj;
		}
	}

	public static POID MssQueryProcessor_Obj
	{
		get
		{
			if (_MssQueryProcessor_Obj == null)
			{
				_MssQueryProcessor_Obj = new POID(1327511247u);
			}
			return _MssQueryProcessor_Obj;
		}
	}

	public static POID MssGathererDatabaseComponent_Obj
	{
		get
		{
			if (_MssGathererDatabaseComponent_Obj == null)
			{
				_MssGathererDatabaseComponent_Obj = new POID(961158242u);
			}
			return _MssGathererDatabaseComponent_Obj;
		}
	}

	public static POID WSSInstance_Obj
	{
		get
		{
			if (_WSSInstance_Obj == null)
			{
				_WSSInstance_Obj = new POID(1657890463u);
			}
			return _WSSInstance_Obj;
		}
	}

	public static POID AuditingEvents
	{
		get
		{
			if (_AuditingEvents == null)
			{
				_AuditingEvents = new POID(971691855u);
			}
			return _AuditingEvents;
		}
	}

	public static POID WSSUserCodeProcessPoolInstance_Obj
	{
		get
		{
			if (_WSSUserCodeProcessPoolInstance_Obj == null)
			{
				_WSSUserCodeProcessPoolInstance_Obj = new POID(649219978u);
			}
			return _WSSUserCodeProcessPoolInstance_Obj;
		}
	}

	public static POID SPDistributedCache_Obj
	{
		get
		{
			if (_SPDistributedCache_Obj == null)
			{
				_SPDistributedCache_Obj = new POID(1794410180u);
			}
			return _SPDistributedCache_Obj;
		}
	}

	public static POID SPAuth_Obj
	{
		get
		{
			if (_SPAuth_Obj == null)
			{
				_SPAuth_Obj = new POID(155176505u);
			}
			return _SPAuth_Obj;
		}
	}

	public static POID RequestManagement_Obj
	{
		get
		{
			if (_RequestManagement_Obj == null)
			{
				_RequestManagement_Obj = new POID(748799120u);
			}
			return _RequestManagement_Obj;
		}
	}

	public static POID ULSTrace_Counters_Obj
	{
		get
		{
			if (_ULSTrace_Counters_Obj == null)
			{
				_ULSTrace_Counters_Obj = new POID(1905771613u);
			}
			return _ULSTrace_Counters_Obj;
		}
	}

	public static POID SiteMap_Obj
	{
		get
		{
			if (_SiteMap_Obj == null)
			{
				_SiteMap_Obj = new POID(1378772738u);
			}
			return _SiteMap_Obj;
		}
	}

	public static POID BdcOnline_Obj
	{
		get
		{
			if (_BdcOnline_Obj == null)
			{
				_BdcOnline_Obj = new POID(2036165220u);
			}
			return _BdcOnline_Obj;
		}
	}

	private POID(uint value)
		: base(value)
	{
	}
}
