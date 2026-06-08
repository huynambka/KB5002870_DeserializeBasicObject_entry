using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001541 RID: 5441
	internal sealed class SPMapFileUpgradeAction : SPFeatureUpgradeAction
	{
		// Token: 0x1700445B RID: 17499
		// (get) Token: 0x0600DECE RID: 57038 RVA: 0x0057DFDC File Offset: 0x0057C1DC
		internal static string RootTag
		{
			get
			{
				return "MapFile";
			}
		}

		// Token: 0x1700445C RID: 17500
		// (get) Token: 0x0600DECF RID: 57039 RVA: 0x0057DFE3 File Offset: 0x0057C1E3
		internal string FromPath
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_fromPath))
				{
					this.m_fromPath = SPUtility.XmlGetAttrVal(base.XmlDefinition, "FromPath");
					this.m_fromPath = this.CanonicalizePath(this.m_fromPath);
				}
				return this.m_fromPath;
			}
		}

		// Token: 0x1700445D RID: 17501
		// (get) Token: 0x0600DED0 RID: 57040 RVA: 0x0057E020 File Offset: 0x0057C220
		internal string ToPath
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_toPath))
				{
					this.m_toPath = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ToPath");
					this.m_toPath = this.CanonicalizePath(this.m_toPath);
				}
				return this.m_toPath;
			}
		}

		// Token: 0x0600DED1 RID: 57041 RVA: 0x0057E060 File Offset: 0x0057C260
		private string CanonicalizePath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new SPException(SPResource.GetString("InvalidPath", new object[] { path }));
			}
			path = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			path = path.TrimStart(new char[] { Path.DirectorySeparatorChar });
			if (string.IsNullOrEmpty(path))
			{
				throw new SPException(SPResource.GetString("InvalidPath", new object[] { path }));
			}
			return path;
		}

		// Token: 0x1700445E RID: 17502
		// (get) Token: 0x0600DED2 RID: 57042 RVA: 0x0057E0E0 File Offset: 0x0057C2E0
		internal string ToFileName
		{
			get
			{
				if (this.m_toFileName == null)
				{
					this.m_toFileName = Path.GetFileName(this.ToPath);
				}
				if (string.IsNullOrEmpty(this.m_toFileName))
				{
					throw new SPException(SPResource.GetString("InvalidFileName", new object[] { this.m_toFileName }));
				}
				return this.m_toFileName;
			}
		}

		// Token: 0x0600DED3 RID: 57043 RVA: 0x0057E13C File Offset: 0x0057C33C
		internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & props.Feature.Flags))
			{
				return;
			}
			if (SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & props.Feature.Flags))
			{
				return;
			}
			SPWeb spweb;
			SPSecurity.SPOperationCode spoperationCode;
			if (base.FeatureDefinition.Scope == SPFeatureScope.Web)
			{
				site = web.Site;
				spweb = web;
				spoperationCode = SPSecurity.SPOperationCode.ManageWebFeature;
			}
			else
			{
				spweb = site.RootWeb;
				spoperationCode = SPSecurity.SPOperationCode.ManageFeature;
			}
			using (new SPSecurityOnOperationScope(spoperationCode, spweb))
			{
				Guid guid = ((web == null) ? site.RootWeb.ID : web.ID);
				SqlSession sqlSession = site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MapFile(new Guid?(site.ID), new Guid?(guid), this.FromPath, this.ToPath))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(963014456U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: MapPath did not update the content database for {0} {1} because the Site '{2}'{3} or FromPath '{4}' could not be found.", new object[]
						{
							base.FeatureDefinition.NameAndIdString,
							props.Feature.ScopeAndLocationString,
							site.Url,
							(web == null) ? string.Empty : (", Web '" + web.Url + "'"),
							this.FromPath
						}));
					}
				}
			}
		}

		// Token: 0x0600DED4 RID: 57044 RVA: 0x0057E2B4 File Offset: 0x0057C4B4
		internal override void Validate()
		{
			base.Validate();
			this.m_fromPath = this.FromPath;
			this.m_toPath = this.ToPath;
			this.m_toFileName = this.ToFileName;
		}

		// Token: 0x04008C2E RID: 35886
		internal const string m_tagMapFile = "MapFile";

		// Token: 0x04008C2F RID: 35887
		internal const string m_attrFromPath = "FromPath";

		// Token: 0x04008C30 RID: 35888
		internal const string m_attrToPath = "ToPath";

		// Token: 0x04008C31 RID: 35889
		private string m_fromPath;

		// Token: 0x04008C32 RID: 35890
		private string m_toPath;

		// Token: 0x04008C33 RID: 35891
		private string m_toFileName;
	}
}
