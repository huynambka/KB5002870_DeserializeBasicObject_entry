using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[Guid("446E8769-69EB-473C-A269-10D1EF13BA0A")]
internal sealed class SPAppScaleProfilePersistedObject : SPPersistedObject
{
	[Persisted]
	private int remoteWebSiteInstanceCount;

	[Persisted]
	private string maxDatabaseSize;

	[Persisted]
	private bool isEnabled;

	private static int defaultRemoteWebHostInstanceCount = 1;

	private static string defaultMaxDatabaseSize = "1 GB";

	private static bool defaultIsEnabled = true;

	internal int RemoteWebHostInstanceCount
	{
		get
		{
			return remoteWebSiteInstanceCount;
		}
		set
		{
			remoteWebSiteInstanceCount = value;
		}
	}

	internal string MaxDatabaseSize
	{
		get
		{
			return maxDatabaseSize;
		}
		set
		{
			maxDatabaseSize = value;
		}
	}

	internal bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
		}
	}

	public SPAppScaleProfilePersistedObject()
	{
	}

	public SPAppScaleProfilePersistedObject(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}

	internal static SPAppScaleProfile GetScaleProfile()
	{
		SPAppScaleProfilePersistedObject orCreate = GetOrCreate();
		ULS.SendTraceTag(1979585u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppScaleProfilePersistedObject: GetScaleProfile: Current scale profile is RemoteWebSiteInstanceCount='{0}', MaxDatabaseSize='{1}', IsEnabled='{2}'.", orCreate.RemoteWebHostInstanceCount, orCreate.MaxDatabaseSize, orCreate.IsEnabled);
		return new SPAppScaleProfile(orCreate.RemoteWebHostInstanceCount, orCreate.MaxDatabaseSize);
	}

	internal static SPAppScaleProfilePersistedObject GetOrCreate()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPAppScaleProfilePersistedObject sPAppScaleProfilePersistedObject = localOrThrow.GetObject(SPAppScaleProfilePersistedObjectConstants.Id) as SPAppScaleProfilePersistedObject;
		if (sPAppScaleProfilePersistedObject == null)
		{
			sPAppScaleProfilePersistedObject = new SPAppScaleProfilePersistedObject(SPAppScaleProfilePersistedObjectConstants.Name, localOrThrow, SPAppScaleProfilePersistedObjectConstants.Id);
			sPAppScaleProfilePersistedObject.RemoteWebHostInstanceCount = defaultRemoteWebHostInstanceCount;
			sPAppScaleProfilePersistedObject.MaxDatabaseSize = defaultMaxDatabaseSize;
			sPAppScaleProfilePersistedObject.IsEnabled = defaultIsEnabled;
			sPAppScaleProfilePersistedObject.Update();
		}
		return sPAppScaleProfilePersistedObject;
	}

	internal static SPAppScaleProfilePersistedObject Get()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		return localOrThrow.GetObject(SPAppScaleProfilePersistedObjectConstants.Id) as SPAppScaleProfilePersistedObject;
	}
}
