using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal sealed class ProvisionedDictionaryResource : DictionaryResource
{
	private static readonly string ComponentName = typeof(ProvisionedDictionaryResource).FullName;

	private readonly string name;

	private static readonly DictionaryProvisioner Provisioner = DictionaryProvisioner.Instance;

	private readonly object updateMutex = new object();

	public new DictionaryHandle DictionaryHandle
	{
		get
		{
			lock (updateMutex)
			{
				return base.DictionaryHandle;
			}
		}
		private set
		{
			lock (updateMutex)
			{
				base.DictionaryHandle = value;
			}
		}
	}

	public ProvisionedDictionaryResource(string simpleName, INlpResource resource)
		: base(resource)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		name = simpleName;
		Provisioner.RegisterCallbackForDictionaryAssembly(simpleName, new DictionaryHasArrivedCallback(Update));
	}

	~ProvisionedDictionaryResource()
	{
		Provisioner.UnregisterCallbackForDictionaryAssembly(name);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
		{
			ULS.SendTraceTag(2220050u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "{0}: Unloading dictionary {1}", new object[2] { ComponentName, name });
		}
	}

	internal void Update(string simpleName, INlpResource dictionaryResource)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2220051u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: Trying to reload the dictionary {1}", new object[2] { ComponentName, name });
		}
		DictionaryHandle dictionaryHandle = DictionaryResource.Reload(dictionaryResource);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
		{
			ULS.SendTraceTag(2220052u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "{0}: Updated dictionary {1} from version {2} to version {3}.", new object[4] { ComponentName, name, DictionaryHandle.Version, dictionaryHandle.Version });
		}
		DictionaryHandle = dictionaryHandle;
	}
}
