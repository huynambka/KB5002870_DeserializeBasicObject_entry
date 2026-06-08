using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFeatureBatchActivator
{
	private List<SPFeature> m_lstfeat;

	private SPWeb m_Web;

	private SPSite m_Site;

	private SPFeatureScope m_Scope;

	internal SPFeatureBatchActivator(SPSite site, SPWeb web, SPFeatureScope scope)
	{
		m_Site = site;
		m_Web = web;
		m_Scope = scope;
		m_lstfeat = new List<SPFeature>();
	}

	internal void AddForActivation(SPFeature feat)
	{
		if (feat.Definition.Scope == m_Scope)
		{
			m_lstfeat.Add(feat);
		}
	}

	internal void CommitToDatabase(bool fForce)
	{
		if (m_lstfeat.Count == 0)
		{
			return;
		}
		SPWeb sPWeb = null;
		string text = string.Format(CultureInfo.InvariantCulture, "Preparing {0} features for activation", new object[1] { m_lstfeat.Count });
		ULS.SendTraceTag(946614627u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text);
		string text2 = null;
		SPSecurity.SPOperationCode code;
		if (m_Scope == SPFeatureScope.Web)
		{
			sPWeb = m_Web;
			code = SPSecurity.SPOperationCode.ManageWebFeature;
			text2 = m_Web.Url;
		}
		else
		{
			sPWeb = m_Site.RootWeb;
			code = SPSecurity.SPOperationCode.ManageFeature;
			text2 = m_Site.Url;
		}
		using (new SPSecurityOnOperationScope(code, sPWeb))
		{
			Guid guid = ((m_Web != null) ? m_Web.ID : Guid.Empty);
			SqlSession sqlSession = m_Site.SqlSession;
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.Parameters.AddWithValue("@SiteId", m_Site.ID);
			sPSqlCommand.Parameters.AddWithValue("@WebId", guid);
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPFeature item in m_lstfeat)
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
				string text13 = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(item.Properties);
				sPSqlCommand.Parameters.AddWithValue(text3, item.DefinitionId);
				if (Guid.Empty.Equals(item.SolutionId))
				{
					sPSqlCommand.Parameters.AddWithValue(text4, DBNull.Value);
				}
				else
				{
					sPSqlCommand.Parameters.AddWithValue(text4, item.SolutionId);
				}
				Guid? solutionWebId = item.SolutionWebId;
				if (solutionWebId.HasValue)
				{
					sPSqlCommand.Parameters.AddWithValue(text5, solutionWebId);
				}
				else
				{
					sPSqlCommand.Parameters.AddWithValue(text5, DBNull.Value);
				}
				sPSqlCommand.Parameters.AddWithValue(text6, (int)item.SolutionLevel);
				sPSqlCommand.Parameters.AddWithValue(text7, (int)item.Flags);
				sPSqlCommand.Parameters.AddWithValue(text8, item.Version.ToString(4));
				if (text13 == null)
				{
					sPSqlCommand.Parameters.AddWithValue(text9, DBNull.Value);
				}
				else
				{
					sPSqlCommand.Parameters.AddWithValue(text9, text13);
				}
				CultureInfo culture = CultureInfo.InvariantCulture;
				if (sPWeb != null)
				{
					culture = sPWeb.LanguageCulture;
				}
				string title = item.Definition.GetTitle(culture);
				string description = item.Definition.GetDescription(culture);
				if (title == null)
				{
					sPSqlCommand.Parameters.AddWithValue(text10, DBNull.Value);
				}
				else
				{
					sPSqlCommand.Parameters.AddWithValue(text10, title);
				}
				if (description == null)
				{
					sPSqlCommand.Parameters.AddWithValue(text11, DBNull.Value);
				}
				else
				{
					sPSqlCommand.Parameters.AddWithValue(text11, description);
				}
				sPSqlCommand.Parameters.AddWithValue(text12, item.Definition.DisplayName);
				sPSqlCommand.AppendQuery("EXEC @Ret = proc_ActivateFeature @SiteId, @WebId, ");
				sPSqlCommand.AppendQuery(text3);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text4);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text5);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text6);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text7);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text8);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text9);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text10);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text11);
				sPSqlCommand.AppendQuery(",");
				sPSqlCommand.AppendQuery(text12);
				sPSqlCommand.AppendQuery("; IF (@Ret <> 0) BEGIN SET @Processed = ");
				sPSqlCommand.AppendInt(num);
				sPSqlCommand.AppendQuery("; GOTO cleanup; END;");
				stringBuilder.AppendFormat("'{0}' (ID: '{1}'), ", item.Definition.DisplayName, item.DefinitionId);
				num++;
			}
			text = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Batch Activating Features{0} {1}.", new object[2]
			{
				string.IsNullOrEmpty(text2) ? null : (" at URL " + text2),
				stringBuilder.ToString()
			});
			ULS.SendTraceTag(946614628u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text);
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@Processed", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@Ret", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			sPSqlCommand.AppendQuery("cleanup:");
			try
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946614629u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Feature Activation: Failed to execute SQL query to add Features to the Features table. The Features may still appear inactive. Exception: " + ex.ToString());
				if (!fForce)
				{
					throw;
				}
			}
			int num2 = (int)sqlParameter2.Value;
			if (num2 != 0)
			{
				int num3 = (int)sqlParameter.Value;
				SPFeature featError = m_lstfeat[num3];
				SPFeature.HandleActivateError(featError, num2, fForce);
				if (fForce)
				{
					m_lstfeat.RemoveRange(0, num3);
					if (m_lstfeat.Count > 0)
					{
						CommitToDatabase(fForce);
					}
				}
			}
			text = string.Format(CultureInfo.InvariantCulture, "Feature Activation: Batch Activated Features{0} {1}.", new object[2]
			{
				string.IsNullOrEmpty(text2) ? null : (" at URL " + text2),
				stringBuilder.ToString()
			});
			ULS.SendTraceTag(946614630u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", text);
			m_lstfeat.Clear();
		}
		if (m_Scope == SPFeatureScope.Web)
		{
			m_Web.ClearFeatureSessionCache(m_Scope);
		}
		else
		{
			m_Site.ClearFeatureSessionCache();
		}
	}
}
