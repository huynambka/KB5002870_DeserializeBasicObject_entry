using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.Office.Server.Search.Connector.BDC.SPBDC;

internal class SPBdcUri : ILobUri
{
	internal const string SCHEME = "bdc3";

	private static Dictionary<string, IMetadataCatalog> catalogList = new Dictionary<string, IMetadataCatalog>();

	private static object syncRoot = 1;

	private string applicationProxyGroupName;

	private Guid partitionId = Guid.Empty;

	private bool doOverrideBDCThrottlingLimits = true;

	private IMetadataCatalog catalog;

	private ILobSystem lobSystem;

	private ILobSystemInstance lobSystemInstance;

	private IEntity entity;

	private Identity identity;

	private Uri sourceUri;

	public string ApplicationProxyGroupName => applicationProxyGroupName;

	public Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		internal set
		{
			partitionId = value;
		}
	}

	internal bool DoOverrideBDCThrottlingLimits
	{
		set
		{
			doOverrideBDCThrottlingLimits = value;
		}
	}

	public IMetadataCatalog Catalog => catalog;

	public ILobSystem LobSystem
	{
		get
		{
			return lobSystem;
		}
		internal set
		{
			Util.EnsureNotNull("value", value);
			lobSystem = value;
		}
	}

	public ILobSystemInstance LobSystemInstance
	{
		get
		{
			return lobSystemInstance;
		}
		internal set
		{
			Util.EnsureNotNull("value", value);
			lobSystemInstance = value;
			lobSystem = lobSystemInstance.GetLobSystem();
		}
	}

	public IEntity Entity
	{
		get
		{
			return entity;
		}
		internal set
		{
			Util.EnsureNotNull("value", value);
			entity = value;
			LobSystem = ((IDataClass)entity).GetLobSystem();
		}
	}

	public Identity Identity
	{
		get
		{
			return identity;
		}
		internal set
		{
			Util.EnsureNotNull("value", value);
			identity = value;
		}
	}

	public Uri SourceUri
	{
		get
		{
			return sourceUri;
		}
		set
		{
			sourceUri = value;
		}
	}

	internal Uri ToUri()
	{
		return ToUri(useLobSystemName: false);
	}

	internal Uri ToUri(bool useLobSystemName)
	{
		UriParser uriParser = new UriParser();
		uriParser.Scheme = "bdc3";
		uriParser.Authority = "Local";
		uriParser.Segments.Add(applicationProxyGroupName);
		uriParser.Segments.Add(partitionId.ToString());
		if (lobSystem != null)
		{
			uriParser.Authority = escapeHostName(((IMetadataStruct)lobSystem).Name);
			if (useLobSystemName)
			{
				uriParser.Segments.Add(((IMetadataStruct)lobSystem).Name);
			}
			else
			{
				uriParser.Segments.Add(((IMetadataStruct)lobSystem).Id.ToString());
			}
			if (lobSystemInstance != null)
			{
				uriParser.Segments.Add(((IMetadataStruct)lobSystemInstance).Name);
				uriParser.Authority = uriParser.Authority + "_" + escapeHostName(((IMetadataStruct)lobSystemInstance).Name);
				if (entity != null)
				{
					uriParser.Segments.Add(((IMetadataStruct)entity).Id.ToString());
					if (identity != null)
					{
						uriParser.QueryStringParameters.Add("s_id", identity.Serialize());
					}
					if (useLobSystemName)
					{
						uriParser.QueryStringParameters.Add("s_idtype", "name");
					}
				}
			}
		}
		return uriParser.ToUri(encodeCase: true);
	}

	private static string escapeHostName(string uri)
	{
		StringBuilder stringBuilder = new StringBuilder(uri);
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			char c = uri[i];
			if (c < '0' || (c > '9' && c < 'A') || (c > 'Z' && c < 'a') || c > 'z')
			{
				stringBuilder = stringBuilder.Replace(c, '_');
			}
		}
		return stringBuilder.ToString();
	}

	public SPBdcUri()
	{
	}

	internal SPBdcUri(string applicationProxyGroupName)
	{
		Util.EnsureNotNullOrEmpty("applicationName", applicationProxyGroupName);
		this.applicationProxyGroupName = applicationProxyGroupName;
	}

	internal SPBdcUri(Uri startAddress)
	{
		Util.EnsureNotNull("startAddress", startAddress);
		Initialize(startAddress);
	}

	public void Initialize(IConnectionContext context)
	{
		Util.EnsureNotNull("context", context);
		Initialize(context.Path);
	}

	private void Initialize(Uri uri)
	{
		bool flag = false;
		UriParser uriParser = new UriParser(uri);
		string text = uriParser.QueryStringParameters["s_idtype"];
		if (!string.IsNullOrEmpty(text) && string.Compare(text, "name", ignoreCase: true) == 0)
		{
			flag = true;
		}
		if (uriParser.Segments.Count > 1)
		{
			applicationProxyGroupName = uriParser.Segments[0];
			partitionId = new Guid(uriParser.Segments[1]);
			catalog = GetCatalog(applicationProxyGroupName, partitionId, this);
			IMetadataCatalog obj = Catalog;
			DatabaseBackedMetadataCatalog val = (DatabaseBackedMetadataCatalog)(object)((obj is DatabaseBackedMetadataCatalog) ? obj : null);
			if (uriParser.Segments.Count <= 2)
			{
				return;
			}
			if (flag)
			{
				lobSystem = val.GetLobSystem(uriParser.Segments[2]);
			}
			else
			{
				try
				{
					if (uint.TryParse(uriParser.Segments[2], out var result))
					{
						ref ILobSystem reference = ref lobSystem;
						IMetadataObject byId = val.GetById(result, typeof(ILobSystem));
						reference = (ILobSystem)(object)((byId is ILobSystem) ? byId : null);
					}
					else
					{
						lobSystem = val.GetLobSystem(uriParser.Segments[2]);
					}
				}
				catch (ArgumentException)
				{
					throw new BadRequestException(uri);
				}
			}
			if (uriParser.Segments.Count <= 3)
			{
				return;
			}
			lobSystemInstance = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystem.GetLobSystemInstances())[uriParser.Segments[3]];
			if (uriParser.Segments.Count <= 4)
			{
				return;
			}
			if (uriParser.Segments.Count == 5)
			{
				uint result2;
				try
				{
					if (!uint.TryParse(uriParser.Segments[4], out result2))
					{
						throw new BadRequestException(uri);
					}
				}
				catch (ArgumentException)
				{
					throw new BadRequestException(uri);
				}
				ref IEntity reference2 = ref entity;
				IMetadataObject byId2 = val.GetById(result2, typeof(IEntity));
				reference2 = (IEntity)(object)((byId2 is IEntity) ? byId2 : null);
				string text2 = uriParser.QueryStringParameters["s_id"];
				if (!string.IsNullOrEmpty(text2))
				{
					identity = Identity.Deserialize(text2);
				}
				return;
			}
			throw new BadRequestException(uri);
		}
		throw new BadRequestException(uri);
	}

	private static IMetadataCatalog GetCatalog(string applicationProxyGroupName, Guid siteGroupId, SPBdcUri spBdcUri)
	{
		bool flag = false;
		IMetadataCatalog value = null;
		if (catalogList.ContainsKey(applicationProxyGroupName) && catalogList.TryGetValue(applicationProxyGroupName, out value) && value != null)
		{
			return value;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_FarmNotInstalledError, CultureInfo.InvariantCulture));
		}
		BdcService value2 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<BdcService>(string.Empty);
		if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_BDCNotProvisionedError, CultureInfo.InvariantCulture));
		}
		SPServiceApplicationProxyGroup val = null;
		val = ((!string.Equals(applicationProxyGroupName, "Default", StringComparison.OrdinalIgnoreCase)) ? ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(applicationProxyGroupName) : ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(string.Empty));
		SPServiceContext context = SPServiceContext.GetContext(val, SPSiteSubscriptionIdentifier.Default);
		using (SecurityContext.RevertToSelf())
		{
			value = (IMetadataCatalog)(object)value2.GetDatabaseBackedMetadataCatalog(context);
		}
		if (spBdcUri.doOverrideBDCThrottlingLimits)
		{
			Util.OverrideThrottleRuleToMax(value);
		}
		lock (syncRoot)
		{
			if (!catalogList.ContainsKey(applicationProxyGroupName))
			{
				catalogList.Add(applicationProxyGroupName, value);
			}
		}
		return value;
	}
}
