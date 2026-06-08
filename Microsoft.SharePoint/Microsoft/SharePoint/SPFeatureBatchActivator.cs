using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C8 RID: 5064
	internal class SPFeatureBatchActivator
	{
		// Token: 0x0600CA64 RID: 51812 RVA: 0x00510149 File Offset: 0x0050E349
		internal SPFeatureBatchActivator(SPSite site, SPWeb web, SPFeatureScope scope)
		{
			this.m_Site = site;
			this.m_Web = web;
			this.m_Scope = scope;
			this.m_lstfeat = new List<SPFeature>();
		}

		// Token: 0x0600CA65 RID: 51813 RVA: 0x00510171 File Offset: 0x0050E371
		internal void AddForActivation(SPFeature feat)
		{
			if (feat.Definition.Scope == this.m_Scope)
			{
				this.m_lstfeat.Add(feat);
			}
		}

		// Token: 0x0600CA66 RID: 51814 RVA: 0x00510194 File Offset: 0x0050E394
		internal void CommitToDatabase(bool fForce)
		{
			if (this.m_lstfeat.Count == 0)
			{
				return;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Preparing {0} features for activation", new object[] { this.m_lstfeat.Count });
			ULS.SendTraceTag(946614627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { text });
			string text2 = null;
			SPWeb spweb;
			SPSecurity.SPOperationCode spoperationCode;
			if (this.m_Scope == SPFeatureScope.Web)
			{
				spweb = this.m_Web;
				spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
				text2 = this.m_Web.Url;
			}
			else
			{
				spweb = this.m_Site.RootWeb;
				spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
				text2 = this.m_Site.Url;
			}
			using (new SPSecurityOnOperationScope(spoperationCode, spweb))
			{
				Guid guid = ((this.m_Web != null) ? this.m_Web.ID : Guid.Empty);
				SqlSession sqlSession = this.m_Site.SqlSession;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.Parameters.AddWithValue("@SiteId", this.m_Site.ID);
					spsqlCommand.Parameters.AddWithValue("@WebId", guid);
					int num = 0;
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPFeature spfeature in this.m_lstfeat)
					{
						string text3 = "@FeatId" + num.ToString(CultureInfo.InvariantCulture);
						string text4 = "@SolutionId" + num.ToString(CultureInfo.InvariantCulture);
						string text5 = "@SolutionWebId" + num.ToString(CultureInfo.InvariantCulture);
						string text6 = "@SolutionLevel" + num.ToString(CultureInfo.InvariantCulture);
						string text7 = "@Flags" + num.ToString(CultureInfo.InvariantCulture);
						string text8 = "@Version" + num.ToString(CultureInfo.InvariantCulture);
						string text9 = "@Props" + num.ToString(CultureInfo.InvariantCulture);
						string text10 = "@FeatureTitle" + num.ToString(CultureInfo.InvariantCulture);
						string text11 = "@FeatureDesc" + num.ToString(CultureInfo.InvariantCulture);
						string text12 = "@FeatureFolder" + num.ToString(CultureInfo.InvariantCulture);
						string text13 = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(spfeature.Properties);
						spsqlCommand.Parameters.AddWithValue(text3, spfeature.DefinitionId);
						if (Guid.Empty.Equals(spfeature.SolutionId))
						{
							spsqlCommand.Parameters.AddWithValue(text4, DBNull.Value);
						}
						else
						{
							spsqlCommand.Parameters.AddWithValue(text4, spfeature.SolutionId);
						}
						Guid? solutionWebId = spfeature.SolutionWebId;
						if (solutionWebId != null)
						{
							spsqlCommand.Parameters.AddWithValue(text5, solutionWebId);
						}
						else
						{
							spsqlCommand.Parameters.AddWithValue(text5, DBNull.Value);
						}
						spsqlCommand.Parameters.AddWithValue(text6, (int)spfeature.SolutionLevel);
						spsqlCommand.Parameters.AddWithValue(text7, (int)spfeature.Flags);
						spsqlCommand.Parameters.AddWithValue(text8, spfeature.Version.ToString(4));
						if (text13 == null)
						{
							spsqlCommand.Parameters.AddWithValue(text9, DBNull.Value);
						}
						else
						{
							spsqlCommand.Parameters.AddWithValue(text9, text13);
						}
						CultureInfo cultureInfo = CultureInfo.InvariantCulture;
						if (spweb != null)
						{
							cultureInfo = spweb.LanguageCulture;
						}
						string title = spfeature.Definition.GetTitle(cultureInfo);
						string description = spfeature.Definition.GetDescription(cultureInfo);
						if (title == null)
						{
							spsqlCommand.Parameters.AddWithValue(text10, DBNull.Value);
						}
						else
						{
							spsqlCommand.Parameters.AddWithValue(text10, title);
						}
						if (description == null)
						{
							spsqlCommand.Parameters.AddWithValue(text11, DBNull.Value);
						}
						else
						{
							spsqlCommand.Parameters.AddWithValue(text11, description);
						}
						spsqlCommand.Parameters.AddWithValue(text12, spfeature.Definition.DisplayName);
						spsqlCommand.AppendQuery("EXEC @Ret = proc_ActivateFeature @SiteId, @WebId, ");
						spsqlCommand.AppendQuery(text3);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text4);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text5);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text6);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text7);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text8);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text9);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text10);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text11);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text12);
						spsqlCommand.AppendQuery("; IF (@Ret <> 0) BEGIN SET @Processed = ");
						spsqlCommand.AppendInt(num);
						spsqlCommand.AppendQuery("; GOTO cleanup; END;");
						stringBuilder.AppendFormat("'{0}' (ID: '{1}'), ", spfeature.Definition.DisplayName, spfeature.DefinitionId);
						num++;
					}
					text = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Batch Activating Features{0} {1}.", new object[]
					{
						string.IsNullOrEmpty(text2) ? null : (" at URL " + text2),
						stringBuilder.ToString()
					});
					ULS.SendTraceTag(946614628U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { text });
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@Processed", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter2 = spsqlCommand.Parameters.Add("@Ret", SqlDbType.Int);
					sqlParameter2.Direction = ParameterDirection.Output;
					spsqlCommand.AppendQuery("cleanup:");
					try
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(946614629U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Feature Activation: Failed to execute SQL query to add Features to the Features table. The Features may still appear inactive. Exception: " + ex.ToString() });
						if (!fForce)
						{
							throw;
						}
					}
					int num2 = (int)sqlParameter2.Value;
					if (num2 != 0)
					{
						int num3 = (int)sqlParameter.Value;
						SPFeature spfeature2 = this.m_lstfeat[num3];
						SPFeature.HandleActivateError(spfeature2, num2, fForce);
						if (fForce)
						{
							this.m_lstfeat.RemoveRange(0, num3);
							if (this.m_lstfeat.Count > 0)
							{
								this.CommitToDatabase(fForce);
							}
						}
					}
					text = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Batch Activated Features{0} {1}.", new object[]
					{
						string.IsNullOrEmpty(text2) ? null : (" at URL " + text2),
						stringBuilder.ToString()
					});
					ULS.SendTraceTag(946614630U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { text });
					this.m_lstfeat.Clear();
				}
			}
			if (this.m_Scope == SPFeatureScope.Web)
			{
				this.m_Web.ClearFeatureSessionCache(this.m_Scope);
				return;
			}
			this.m_Site.ClearFeatureSessionCache();
		}

		// Token: 0x0400828C RID: 33420
		private List<SPFeature> m_lstfeat;

		// Token: 0x0400828D RID: 33421
		private SPWeb m_Web;

		// Token: 0x0400828E RID: 33422
		private SPSite m_Site;

		// Token: 0x0400828F RID: 33423
		private SPFeatureScope m_Scope;
	}
}
