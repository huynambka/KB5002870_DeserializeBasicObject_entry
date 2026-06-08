using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class SiteScriptManager : ISiteScriptManager
{
	internal class DeserializationSiteScript
	{
		public List<DeserializationScriptAction> actions;

		public Dictionary<Guid, string> bindata;

		public int version;
	}

	internal class DeserializationScriptAction
	{
		public string verb;

		[JsonExtensionData]
		public IDictionary<string, JToken> additionalData;
	}

	protected IStorageProvider _storageProvider;

	public SiteScriptManager(IStorageProvider storageProvider)
	{
		_storageProvider = storageProvider;
	}

	public virtual SiteDesign LoadSiteDesign(SiteDesignMetadataLoader siteDesignMetadataLoader, ActionRegistry actionRegistry)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.SiteScriptManager.LoadSiteDesign", TaggingUtilities.ReserveTag(22410974u), TaggingUtilities.ReserveTag(22410975u), TaggingUtilities.ReserveTag(22410976u));
		try
		{
			SiteDesignMetadata siteDesignMetadata = siteDesignMetadataLoader.LoadSiteDesignMetadata(_storageProvider);
			if (siteDesignMetadata == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22411009u), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Unable to load SiteDesign");
				return null;
			}
			bool flag = false;
			List<SiteScript> list = new List<SiteScript>();
			ISet<Guid> set = new HashSet<Guid>();
			if (siteDesignMetadata.SiteScriptIds != null && siteDesignMetadata.SiteScriptIds.Length > 0)
			{
				Guid[] siteScriptIds = siteDesignMetadata.SiteScriptIds;
				foreach (Guid guid in siteScriptIds)
				{
					if (guid == Guid.Empty)
					{
						flag = true;
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368080u), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign has empty SiteScript id associated with it");
						ULS.SendTraceTag(22410977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0} has an empty id SiteScript associated with it", siteDesignMetadata.Id);
						continue;
					}
					if (set.Contains(guid))
					{
						ULS.SendTraceTag(22410978u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: has duplicate siteScript {1}", siteDesignMetadata.Id, guid);
						continue;
					}
					set.Add(guid);
					SiteScriptMetadata siteScriptMetadata = null;
					try
					{
						siteScriptMetadata = _storageProvider.GetSiteScriptMetadata(guid);
					}
					catch (FileNotFoundException ex)
					{
						ULS.SendTraceTag(35780228u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: Could not find siteScript {1}. Exception thrown: {2}", siteDesignMetadata.Id, guid, ex.ToString());
					}
					if (siteScriptMetadata == null || siteScriptMetadata.Content == null)
					{
						flag = true;
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368081u), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Failed to load siteScript");
						ULS.SendTraceTag(22410979u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: Failed to load siteScript {1}", siteDesignMetadata.Id, guid);
						continue;
					}
					SiteScript siteScript = ConstructSiteScript(siteScriptMetadata.Content, siteScriptMetadata, actionRegistry);
					if (siteScript != null)
					{
						list.Add(siteScript);
						continue;
					}
					flag = true;
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368082u), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Failed to deserialize SiteScript");
					ULS.SendTraceTag(23368083u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: failed to deserialize SiteScript {1}", siteDesignMetadata.Id, guid);
				}
				if (!flag)
				{
					sPReliabilityMonitor.Success();
				}
				return new SiteDesign(list, siteDesignMetadata);
			}
			ULS.SendTraceTag(22411008u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0} has no SiteScripts associated with it", siteDesignMetadata.Id);
			sPReliabilityMonitor.Success();
			return new SiteDesign(new List<SiteScript>(), siteDesignMetadata);
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22411011u), ex2);
			return null;
		}
	}

	internal static SiteScript ConstructSiteScript(string siteScriptJSON, SiteScriptMetadata metadata, ActionRegistry actionRegistry, bool bThrow = false)
	{
		//IL_00e3: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.SiteScriptManager.ConstructSiteScript", TaggingUtilities.ReserveTag(22111387u), TaggingUtilities.ReserveTag(22111388u), TaggingUtilities.ReserveTag(22111389u));
		try
		{
			JsonSerializer val = new JsonSerializer();
			JsonTextReader val2 = new JsonTextReader((TextReader)new StringReader(siteScriptJSON));
			DeserializationSiteScript deserializationSiteScript = val.Deserialize<DeserializationSiteScript>((JsonReader)(object)val2);
			SiteScript siteScript = new SiteScript();
			siteScript.bindata = deserializationSiteScript.bindata;
			siteScript.version = deserializationSiteScript.version;
			siteScript.metadata = metadata;
			List<ScriptAction> list = new List<ScriptAction>();
			for (int i = 0; i < deserializationSiteScript.actions.Count; i++)
			{
				DeserializationScriptAction deserializedAction = deserializationSiteScript.actions[i];
				try
				{
					list.Add(ConstructAction(deserializedAction, actionRegistry));
				}
				catch (KeyNotFoundException ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368084u), ex);
					if (bThrow)
					{
						throw;
					}
				}
			}
			siteScript.actions = list;
			sPReliabilityMonitor.Success();
			return siteScript;
		}
		catch (JsonException ex2)
		{
			JsonException ex3 = ex2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22111390u), (Exception)(object)ex3);
			if (bThrow)
			{
				throw;
			}
			return null;
		}
	}

	private static ScriptAction ConstructAction(DeserializationScriptAction deserializedAction, ActionRegistry actionRegistry)
	{
		ScriptAction scriptAction = new ScriptAction();
		scriptAction.verb = deserializedAction.verb;
		scriptAction.additionalData = deserializedAction.additionalData;
		scriptAction.actionHandler = actionRegistry.GetActionHandler(scriptAction.verb);
		scriptAction.stages = scriptAction.actionHandler.GetStages(scriptAction);
		return scriptAction;
	}
}
