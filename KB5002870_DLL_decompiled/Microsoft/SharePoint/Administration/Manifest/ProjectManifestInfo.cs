using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Administration.Manifest;

[DataContract]
public class ProjectManifestInfo
{
	private enum ManifestSource
	{
		Dogfood,
		NewProduction,
		OldProduction
	}

	private ManifestInfo dogfood;

	private ManifestInfo newProductionManifest;

	private ManifestInfo oldProductionManifest;

	[DataMember]
	public ManifestInfo Dogfood
	{
		get
		{
			return dogfood;
		}
		set
		{
			dogfood = value;
			DogfoodManifestDeserialized = null;
		}
	}

	[DataMember]
	public ManifestInfo NewProductionManifest
	{
		get
		{
			return newProductionManifest;
		}
		set
		{
			newProductionManifest = value;
			NewProductionManifestDeserialized = null;
		}
	}

	[DataMember]
	public ManifestInfo OldProductionManifest
	{
		get
		{
			return oldProductionManifest;
		}
		set
		{
			oldProductionManifest = value;
			OldProductionManifestDeserialized = null;
		}
	}

	private object DogfoodManifestDeserialized { get; set; }

	private object NewProductionManifestDeserialized { get; set; }

	private object OldProductionManifestDeserialized { get; set; }

	public ProjectManifestInfo()
	{
	}

	public ProjectManifestInfo(ManifestInfo dogfood, ManifestInfo oldProductionManifest, ManifestInfo newProductionManifest)
	{
		Dogfood = dogfood;
		NewProductionManifest = newProductionManifest;
		OldProductionManifest = oldProductionManifest;
	}

	public virtual bool HasChangedFrom(ProjectManifestInfo oldProjectManifestInfo)
	{
		ManifestInfo dogfoodManifest = null;
		ManifestInfo prodOldManifests = null;
		ManifestInfo prodNewManifests = null;
		if (oldProjectManifestInfo != null)
		{
			dogfoodManifest = oldProjectManifestInfo.Dogfood;
			prodOldManifests = oldProjectManifestInfo.OldProductionManifest;
			prodNewManifests = oldProjectManifestInfo.NewProductionManifest;
		}
		return ManifestsHaveChanged(dogfoodManifest, prodOldManifests, prodNewManifests);
	}

	public virtual ManifestInfo DetermineManifest(bool allowDogfood, int hashValue)
	{
		ManifestSource source;
		return DetermineManifest(allowDogfood, hashValue, out source);
	}

	public virtual ManifestInfo DetermineManifest(string manifestType, bool allowDogfood, int hashValue)
	{
		ManifestSource source;
		return DetermineManifest(manifestType, allowDogfood, hashValue, out source);
	}

	internal T DetermineManifestAndGetDeserializedObject<T>(bool allowDogfood, int hashValue, out ManifestInfo manifestInfo) where T : class
	{
		T result = null;
		manifestInfo = DetermineManifest(allowDogfood, hashValue, out var source);
		if (manifestInfo != null)
		{
			switch (source)
			{
			case ManifestSource.Dogfood:
				if (DogfoodManifestDeserialized == null)
				{
					DogfoodManifestDeserialized = DeserializeManifestInfo<T>(manifestInfo);
				}
				return DogfoodManifestDeserialized as T;
			case ManifestSource.NewProduction:
				if (NewProductionManifestDeserialized == null)
				{
					NewProductionManifestDeserialized = DeserializeManifestInfo<T>(manifestInfo);
				}
				return NewProductionManifestDeserialized as T;
			case ManifestSource.OldProduction:
				if (OldProductionManifestDeserialized == null)
				{
					OldProductionManifestDeserialized = DeserializeManifestInfo<T>(manifestInfo);
				}
				return OldProductionManifestDeserialized as T;
			}
		}
		return result;
	}

	private ManifestInfo DetermineManifest(bool allowDogfood, int hashValue, out ManifestSource source)
	{
		ManifestInfo manifestInfo = null;
		string empty = string.Empty;
		if (allowDogfood)
		{
			if (Dogfood != null)
			{
				source = ManifestSource.Dogfood;
				manifestInfo = Dogfood;
				empty = "AllowDogfood: Dogfood is not null";
			}
			else if (NewProductionManifest != null)
			{
				source = ManifestSource.NewProduction;
				manifestInfo = NewProductionManifest;
				empty = "AllowDogfood: New manifest is not null";
			}
			else
			{
				source = ManifestSource.OldProduction;
				manifestInfo = OldProductionManifest;
				empty = "AllowDogfood: New manifest is null";
			}
		}
		else if (NewProductionManifest != null && OldProductionManifest != null)
		{
			if (InNewProductionFlight(hashValue))
			{
				source = ManifestSource.NewProduction;
				manifestInfo = NewProductionManifest;
				empty = "Old and new: Farm is in new flight";
			}
			else
			{
				source = ManifestSource.OldProduction;
				manifestInfo = OldProductionManifest;
				empty = "Old and new: Farm is NOT in new flight";
			}
		}
		else if (NewProductionManifest != null)
		{
			source = ManifestSource.NewProduction;
			manifestInfo = NewProductionManifest;
			empty = "New manifest is NOT null";
		}
		else
		{
			source = ManifestSource.OldProduction;
			manifestInfo = OldProductionManifest;
			empty = "New manifest is null";
		}
		if (!string.IsNullOrEmpty(empty))
		{
			ULS.SendTraceTag(25428501u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "DetermineManifest: {0}.", empty);
		}
		return manifestInfo;
	}

	private ManifestInfo DetermineManifest(string manifestType, bool allowDogfood, int hashValue, out ManifestSource source)
	{
		ManifestInfo manifestInfo = null;
		string empty = string.Empty;
		if (allowDogfood)
		{
			if (Dogfood != null)
			{
				source = ManifestSource.Dogfood;
				manifestInfo = Dogfood;
				empty = "AllowDogfood: Dogfood is not null";
			}
			else if (NewProductionManifest != null)
			{
				source = ManifestSource.NewProduction;
				manifestInfo = NewProductionManifest;
				empty = "AllowDogfood: New manifest is not null";
			}
			else
			{
				source = ManifestSource.OldProduction;
				manifestInfo = OldProductionManifest;
				empty = "AllowDogfood: New manifest is null";
			}
		}
		else if (NewProductionManifest != null && OldProductionManifest != null)
		{
			if (InNewProductionFlight(hashValue))
			{
				source = ManifestSource.NewProduction;
				manifestInfo = NewProductionManifest;
				empty = "Old and new: Farm is in new flight";
			}
			else
			{
				source = ManifestSource.OldProduction;
				manifestInfo = OldProductionManifest;
				empty = "Old and new: Farm is NOT in new flight";
			}
		}
		else if (NewProductionManifest != null)
		{
			source = ManifestSource.NewProduction;
			manifestInfo = NewProductionManifest;
			empty = "New manifest is NOT null";
		}
		else
		{
			source = ManifestSource.OldProduction;
			manifestInfo = OldProductionManifest;
			empty = "New manifest is null";
		}
		if (!string.IsNullOrEmpty(empty))
		{
			ULS.SendTraceTag(34939997u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "DetermineManifest: {0} - {1}.", manifestType, empty);
		}
		return manifestInfo;
	}

	private T DeserializeManifestInfo<T>(ManifestInfo manifestInfo) where T : class
	{
		try
		{
			return JsonConvert.DeserializeObject<T>(manifestInfo.Data);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21292003u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception occured while deserializing manifest. Exception : {0}", ex);
			return null;
		}
	}

	public virtual bool ManifestsHaveChanged(ManifestInfo dogfoodManifest, ManifestInfo prodOldManifests, ManifestInfo prodNewManifests)
	{
		bool result = false;
		string text = string.Empty;
		if (!ManifestInfo.AreNullOrSameCreateDate(dogfoodManifest, Dogfood))
		{
			result = true;
			text = "Dogfood manifests are both NOT NULL, or have different CreateDate";
		}
		else if (!ManifestInfo.AreNullOrSameCreateDate(prodOldManifests, OldProductionManifest))
		{
			result = true;
			text = "ProdOld manifests are both NOT NULL, or have different CreateDate";
		}
		else if (!ManifestInfo.AreNullOrSameCreateDate(prodNewManifests, NewProductionManifest))
		{
			result = true;
			text = "ProdNew manifests are both NOT NULL, or have different CreateDate";
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20754756u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ManifestsHaveChanged: reason=[{0}].", text);
		}
		return result;
	}

	public virtual bool InNewProductionFlight(int value)
	{
		if (NewProductionManifest.DeploymentPercentage >= 100)
		{
			return true;
		}
		if (NewProductionManifest.DeploymentPercentage <= 0)
		{
			return false;
		}
		return value < NewProductionManifest.DeploymentPercentage;
	}
}
