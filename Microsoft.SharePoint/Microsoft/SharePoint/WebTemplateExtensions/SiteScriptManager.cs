using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x02003901 RID: 14593
	internal class SiteScriptManager : ISiteScriptManager
	{
		// Token: 0x06021C59 RID: 138329 RVA: 0x00BC7771 File Offset: 0x00BC5971
		public SiteScriptManager(IStorageProvider storageProvider)
		{
			this._storageProvider = storageProvider;
		}

		// Token: 0x06021C5A RID: 138330 RVA: 0x00BC7780 File Offset: 0x00BC5980
		public virtual SiteDesign LoadSiteDesign(SiteDesignMetadataLoader siteDesignMetadataLoader, ActionRegistry actionRegistry)
		{
			SiteDesign siteDesign;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.SiteScriptManager.LoadSiteDesign", TaggingUtilities.ReserveTag(22410974U), TaggingUtilities.ReserveTag(22410975U), TaggingUtilities.ReserveTag(22410976U), SPLogType.Engagement, null))
			{
				try
				{
					SiteDesignMetadata siteDesignMetadata = siteDesignMetadataLoader.LoadSiteDesignMetadata(this._storageProvider);
					if (siteDesignMetadata == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22411009U), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Unable to load SiteDesign", null);
						siteDesign = null;
					}
					else
					{
						bool flag = false;
						List<SiteScript> list = new List<SiteScript>();
						ISet<Guid> set = new HashSet<Guid>();
						if (siteDesignMetadata.SiteScriptIds != null && siteDesignMetadata.SiteScriptIds.Length > 0)
						{
							foreach (Guid guid in siteDesignMetadata.SiteScriptIds)
							{
								if (guid == Guid.Empty)
								{
									flag = true;
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368080U), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign has empty SiteScript id associated with it", null);
									ULS.SendTraceTag(22410977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0} has an empty id SiteScript associated with it", new object[] { siteDesignMetadata.Id });
								}
								else if (set.Contains(guid))
								{
									ULS.SendTraceTag(22410978U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: has duplicate siteScript {1}", new object[] { siteDesignMetadata.Id, guid });
								}
								else
								{
									set.Add(guid);
									SiteScriptMetadata siteScriptMetadata = null;
									try
									{
										siteScriptMetadata = this._storageProvider.GetSiteScriptMetadata(guid);
									}
									catch (FileNotFoundException ex)
									{
										ULS.SendTraceTag(35780228U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: Could not find siteScript {1}. Exception thrown: {2}", new object[]
										{
											siteDesignMetadata.Id,
											guid,
											ex.ToString()
										});
									}
									if (siteScriptMetadata == null || siteScriptMetadata.Content == null)
									{
										flag = true;
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368081U), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Failed to load siteScript", null);
										ULS.SendTraceTag(22410979U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: Failed to load siteScript {1}", new object[] { siteDesignMetadata.Id, guid });
									}
									else
									{
										SiteScript siteScript = SiteScriptManager.ConstructSiteScript(siteScriptMetadata.Content, siteScriptMetadata, actionRegistry, false);
										if (siteScript != null)
										{
											list.Add(siteScript);
										}
										else
										{
											flag = true;
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23368082U), "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: Failed to deserialize SiteScript", null);
											ULS.SendTraceTag(23368083U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0}: failed to deserialize SiteScript {1}", new object[] { siteDesignMetadata.Id, guid });
										}
									}
								}
							}
							if (!flag)
							{
								spreliabilityMonitor.Success(null);
							}
							siteDesign = new SiteDesign(list, siteDesignMetadata);
						}
						else
						{
							ULS.SendTraceTag(22411008U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.SiteScriptManager.LoadSiteDesign: SiteDesign {0} has no SiteScripts associated with it", new object[] { siteDesignMetadata.Id });
							spreliabilityMonitor.Success(null);
							siteDesign = new SiteDesign(new List<SiteScript>(), siteDesignMetadata);
						}
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22411011U), ex2, null);
					siteDesign = null;
				}
			}
			return siteDesign;
		}

		// Token: 0x06021C5B RID: 138331 RVA: 0x00BC7AEC File Offset: 0x00BC5CEC
		internal static SiteScript ConstructSiteScript(string siteScriptJSON, SiteScriptMetadata metadata, ActionRegistry actionRegistry, bool bThrow = false)
		{
			SiteScript siteScript2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.SiteScriptManager.ConstructSiteScript", TaggingUtilities.ReserveTag(22111387U), TaggingUtilities.ReserveTag(22111388U), TaggingUtilities.ReserveTag(22111389U), SPLogType.Engagement, null))
			{
				try
				{
					JsonSerializer jsonSerializer = new JsonSerializer();
					JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(siteScriptJSON));
					SiteScriptManager.DeserializationSiteScript deserializationSiteScript = jsonSerializer.Deserialize<SiteScriptManager.DeserializationSiteScript>(jsonTextReader);
					SiteScript siteScript = new SiteScript();
					siteScript.bindata = deserializationSiteScript.bindata;
					siteScript.version = deserializationSiteScript.version;
					siteScript.metadata = metadata;
					List<ScriptAction> list = new List<ScriptAction>();
					for (int i = 0; i < deserializationSiteScript.actions.Count; i++)
					{
						SiteScriptManager.DeserializationScriptAction deserializationScriptAction = deserializationSiteScript.actions[i];
						try
						{
							list.Add(SiteScriptManager.ConstructAction(deserializationScriptAction, actionRegistry));
						}
						catch (KeyNotFoundException ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368084U), ex, null);
							if (bThrow)
							{
								throw;
							}
						}
					}
					siteScript.actions = list;
					spreliabilityMonitor.Success(null);
					siteScript2 = siteScript;
				}
				catch (JsonException ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22111390U), ex2, null);
					if (bThrow)
					{
						throw;
					}
					siteScript2 = null;
				}
			}
			return siteScript2;
		}

		// Token: 0x06021C5C RID: 138332 RVA: 0x00BC7C30 File Offset: 0x00BC5E30
		private static ScriptAction ConstructAction(SiteScriptManager.DeserializationScriptAction deserializedAction, ActionRegistry actionRegistry)
		{
			ScriptAction scriptAction = new ScriptAction();
			scriptAction.verb = deserializedAction.verb;
			scriptAction.additionalData = deserializedAction.additionalData;
			scriptAction.actionHandler = actionRegistry.GetActionHandler(scriptAction.verb);
			scriptAction.stages = scriptAction.actionHandler.GetStages(scriptAction);
			return scriptAction;
		}

		// Token: 0x0401B276 RID: 111222
		protected IStorageProvider _storageProvider;

		// Token: 0x02003902 RID: 14594
		internal class DeserializationSiteScript
		{
			// Token: 0x0401B277 RID: 111223
			public List<SiteScriptManager.DeserializationScriptAction> actions;

			// Token: 0x0401B278 RID: 111224
			public Dictionary<Guid, string> bindata;

			// Token: 0x0401B279 RID: 111225
			public int version;
		}

		// Token: 0x02003903 RID: 14595
		internal class DeserializationScriptAction
		{
			// Token: 0x0401B27A RID: 111226
			public string verb;

			// Token: 0x0401B27B RID: 111227
			[JsonExtensionData]
			public IDictionary<string, JToken> additionalData;
		}
	}
}
