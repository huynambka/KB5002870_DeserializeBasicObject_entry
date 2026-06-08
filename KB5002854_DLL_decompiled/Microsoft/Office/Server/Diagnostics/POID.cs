namespace Microsoft.Office.Server.Diagnostics;

internal sealed class POID : POIDBase
{
	private static POID _MssGathererInstance_Obj;

	private static POID _MssGathererDBInstance_Obj;

	private static POID _MssContentPIInstance_Obj;

	private static POID _MssAzurePIInstance_Obj;

	private static POID _MssQueryProcessor_Obj;

	private static POID _MssGathererDatabaseComponent_Obj;

	private static POID _SspInstance_Obj;

	private static POID _MOSSCacheInstance;

	private static POID _PersonalSiteInstance;

	private static POID _CMSInstance_Obj;

	private static POID _CMSBlobCache_Obj;

	private static POID _CmsMigration_Obj;

	private static POID _DLCInstance_Obj;

	private static POID _UPSyncInstance_Obj;

	private static POID _Microsoft_Office_Education_DataAccessLayer;

	private static POID _Microsoft_Office_Education_DataAccessApplicationLayer;

	private static POID _Microsoft_Office_Education_Sites;

	private static POID _Microsoft_Office_Education_Entities;

	private static POID _Microsoft_Office_Education_TimerJob;

	private static POID _Microsoft_Office_Education_DataAccessApplicationLayer_Copy;

	private static POID _IpfsInstance_Obj;

	private static POID _TransSrvAppInstance_Obj;

	private static POID _TransSrvOmInstance_Obj;

	private static POID _BdcSssCredentials_Obj;

	private static POID _WdSrvAppInstance_Obj;

	private static POID _WdSrvOmInstance_Obj;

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

	public static POID SspInstance_Obj
	{
		get
		{
			if (_SspInstance_Obj == null)
			{
				_SspInstance_Obj = new POID(1242852644u);
			}
			return _SspInstance_Obj;
		}
	}

	public static POID MOSSCacheInstance
	{
		get
		{
			if (_MOSSCacheInstance == null)
			{
				_MOSSCacheInstance = new POID(286208396u);
			}
			return _MOSSCacheInstance;
		}
	}

	public static POID PersonalSiteInstance
	{
		get
		{
			if (_PersonalSiteInstance == null)
			{
				_PersonalSiteInstance = new POID(1090109101u);
			}
			return _PersonalSiteInstance;
		}
	}

	public static POID CMSInstance_Obj
	{
		get
		{
			if (_CMSInstance_Obj == null)
			{
				_CMSInstance_Obj = new POID(1042198126u);
			}
			return _CMSInstance_Obj;
		}
	}

	public static POID CMSBlobCache_Obj
	{
		get
		{
			if (_CMSBlobCache_Obj == null)
			{
				_CMSBlobCache_Obj = new POID(1731801654u);
			}
			return _CMSBlobCache_Obj;
		}
	}

	public static POID CmsMigration_Obj
	{
		get
		{
			if (_CmsMigration_Obj == null)
			{
				_CmsMigration_Obj = new POID(1000808735u);
			}
			return _CmsMigration_Obj;
		}
	}

	public static POID DLCInstance_Obj
	{
		get
		{
			if (_DLCInstance_Obj == null)
			{
				_DLCInstance_Obj = new POID(544877278u);
			}
			return _DLCInstance_Obj;
		}
	}

	public static POID UPSyncInstance_Obj
	{
		get
		{
			if (_UPSyncInstance_Obj == null)
			{
				_UPSyncInstance_Obj = new POID(1058581056u);
			}
			return _UPSyncInstance_Obj;
		}
	}

	public static POID Microsoft_Office_Education_DataAccessLayer
	{
		get
		{
			if (_Microsoft_Office_Education_DataAccessLayer == null)
			{
				_Microsoft_Office_Education_DataAccessLayer = new POID(861452104u);
			}
			return _Microsoft_Office_Education_DataAccessLayer;
		}
	}

	public static POID Microsoft_Office_Education_DataAccessApplicationLayer
	{
		get
		{
			if (_Microsoft_Office_Education_DataAccessApplicationLayer == null)
			{
				_Microsoft_Office_Education_DataAccessApplicationLayer = new POID(1774639297u);
			}
			return _Microsoft_Office_Education_DataAccessApplicationLayer;
		}
	}

	public static POID Microsoft_Office_Education_Sites
	{
		get
		{
			if (_Microsoft_Office_Education_Sites == null)
			{
				_Microsoft_Office_Education_Sites = new POID(1736768166u);
			}
			return _Microsoft_Office_Education_Sites;
		}
	}

	public static POID Microsoft_Office_Education_Entities
	{
		get
		{
			if (_Microsoft_Office_Education_Entities == null)
			{
				_Microsoft_Office_Education_Entities = new POID(895411518u);
			}
			return _Microsoft_Office_Education_Entities;
		}
	}

	public static POID Microsoft_Office_Education_TimerJob
	{
		get
		{
			if (_Microsoft_Office_Education_TimerJob == null)
			{
				_Microsoft_Office_Education_TimerJob = new POID(1958466578u);
			}
			return _Microsoft_Office_Education_TimerJob;
		}
	}

	public static POID Microsoft_Office_Education_DataAccessApplicationLayer_Copy
	{
		get
		{
			if (_Microsoft_Office_Education_DataAccessApplicationLayer_Copy == null)
			{
				_Microsoft_Office_Education_DataAccessApplicationLayer_Copy = new POID(1083983818u);
			}
			return _Microsoft_Office_Education_DataAccessApplicationLayer_Copy;
		}
	}

	public static POID IpfsInstance_Obj
	{
		get
		{
			if (_IpfsInstance_Obj == null)
			{
				_IpfsInstance_Obj = new POID(157974183u);
			}
			return _IpfsInstance_Obj;
		}
	}

	public static POID TransSrvAppInstance_Obj
	{
		get
		{
			if (_TransSrvAppInstance_Obj == null)
			{
				_TransSrvAppInstance_Obj = new POID(1418565809u);
			}
			return _TransSrvAppInstance_Obj;
		}
	}

	public static POID TransSrvOmInstance_Obj
	{
		get
		{
			if (_TransSrvOmInstance_Obj == null)
			{
				_TransSrvOmInstance_Obj = new POID(330396148u);
			}
			return _TransSrvOmInstance_Obj;
		}
	}

	public static POID BdcSssCredentials_Obj
	{
		get
		{
			if (_BdcSssCredentials_Obj == null)
			{
				_BdcSssCredentials_Obj = new POID(1301875881u);
			}
			return _BdcSssCredentials_Obj;
		}
	}

	public static POID WdSrvAppInstance_Obj
	{
		get
		{
			if (_WdSrvAppInstance_Obj == null)
			{
				_WdSrvAppInstance_Obj = new POID(1162506240u);
			}
			return _WdSrvAppInstance_Obj;
		}
	}

	public static POID WdSrvOmInstance_Obj
	{
		get
		{
			if (_WdSrvOmInstance_Obj == null)
			{
				_WdSrvOmInstance_Obj = new POID(225765238u);
			}
			return _WdSrvOmInstance_Obj;
		}
	}

	private POID(uint value)
		: base(value)
	{
	}
}
