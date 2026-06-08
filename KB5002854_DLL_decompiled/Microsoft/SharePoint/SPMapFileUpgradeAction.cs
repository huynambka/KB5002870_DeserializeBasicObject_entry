using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPMapFileUpgradeAction : SPFeatureUpgradeAction
{
	internal const string m_tagMapFile = "MapFile";

	internal const string m_attrFromPath = "FromPath";

	internal const string m_attrToPath = "ToPath";

	private string m_fromPath;

	private string m_toPath;

	private string m_toFileName;

	internal static string RootTag => "MapFile";

	internal string FromPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_fromPath))
			{
				m_fromPath = SPUtility.XmlGetAttrVal(base.XmlDefinition, "FromPath");
				m_fromPath = CanonicalizePath(m_fromPath);
			}
			return m_fromPath;
		}
	}

	internal string ToPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_toPath))
			{
				m_toPath = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ToPath");
				m_toPath = CanonicalizePath(m_toPath);
			}
			return m_toPath;
		}
	}

	internal string ToFileName
	{
		get
		{
			if (m_toFileName == null)
			{
				m_toFileName = Path.GetFileName(ToPath);
			}
			if (string.IsNullOrEmpty(m_toFileName))
			{
				throw new SPException(SPResource.GetString("InvalidFileName", m_toFileName));
			}
			return m_toFileName;
		}
	}

	private string CanonicalizePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new SPException(SPResource.GetString("InvalidPath", path));
		}
		path = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		path = path.TrimStart(Path.DirectorySeparatorChar);
		if (string.IsNullOrEmpty(path))
		{
			throw new SPException(SPResource.GetString("InvalidPath", path));
		}
		return path;
	}

	internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		if (SPFeatureFlags.SiteDeployedSolution == (SPFeatureFlags.SiteDeployedSolution & props.Feature.Flags) || SPFeatureFlags.WebDeployedSolution == (SPFeatureFlags.WebDeployedSolution & props.Feature.Flags))
		{
			return;
		}
		SPWeb sPWeb = null;
		SPSecurity.SPOperationCode code;
		if (base.FeatureDefinition.Scope == SPFeatureScope.Web)
		{
			site = web.Site;
			sPWeb = web;
			code = SPSecurity.SPOperationCode.ManageWebFeature;
		}
		else
		{
			sPWeb = site.RootWeb;
			code = SPSecurity.SPOperationCode.ManageFeature;
		}
		using (new SPSecurityOnOperationScope(code, sPWeb))
		{
			Guid value = web?.ID ?? site.RootWeb.ID;
			SqlSession sqlSession = site.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MapFile(site.ID, value, FromPath, ToPath);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(963014456u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: MapPath did not update the content database for {0} {1} because the Site '{2}'{3} or FromPath '{4}' could not be found.", base.FeatureDefinition.NameAndIdString, props.Feature.ScopeAndLocationString, site.Url, (web == null) ? string.Empty : (", Web '" + web.Url + "'"), FromPath));
			}
		}
	}

	internal override void Validate()
	{
		base.Validate();
		m_fromPath = FromPath;
		m_toPath = ToPath;
		m_toFileName = ToFileName;
	}
}
