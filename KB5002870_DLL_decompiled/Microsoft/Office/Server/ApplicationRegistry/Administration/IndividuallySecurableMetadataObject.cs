using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Auditing;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class IndividuallySecurableMetadataObject : AccessControlledMetadataObject
{
	private const string SpCopyAccessControlEntriesForMetadataObjectId = "proc_ar_CopyAccessControlEntriesForMetadataObjectId";

	protected IndividuallySecurableMetadataObject(uint id, string name, bool isCached, int version)
		: base(id, name, isCached, version)
	{
	}

	public override IAccessControlList GetAccessControlList()
	{
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		return GetAccessControlListInternal(sqlSession);
	}

	public virtual void SetAccessControlList(IAccessControlList acl)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (GetAccessControlList().AccessCheck(BdcRights.SetPermissions))
		{
			SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
			SetAccessControlListInternal(acl, sqlSession);
			return;
		}
		if (this is ApplicationRegistry)
		{
			if (SPFarm.Local.CurrentUserIsAdministrator())
			{
				Audit.LogEvent(SqlSessionProvider.Instance().GetSqlSession(), Source.BusinessDataCatalog, base.Id, Operation.EscalatePrivilege, Result.None);
				SqlSession sqlSession2 = SqlSessionProvider.Instance().GetSqlSession();
				SetAccessControlListInternal(acl, sqlSession2);
				Audit.LogEvent(SqlSessionProvider.Instance().GetSqlSession(), Source.BusinessDataCatalog, base.Id, Operation.EscalatePrivilege, Result.Success);
				return;
			}
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
		throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
	}

	public virtual void CopyAclAcrossChildren()
	{
		FormDigestWrapper.ValidateFormDigest();
		if (GetAccessControlList().AccessCheck(BdcRights.SetPermissions))
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(946483820u, ULSCat.msoulscat_SPS_BusinessData, "IndividuallySecurableMetadataObject with Id " + base.Id + " copying ACL across all children");
			}
			SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
			CopyAclAcrossChildrenInternal(sqlSession);
			return;
		}
		throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
	}

	private void CopyAclAcrossChildrenInternal(SqlSession sharedSqlSession)
	{
		FormDigestWrapper.ValidateFormDigest();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@SourceMetadataObjectId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@DestinationMetadataObjectId";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		foreach (IndividuallySecurableMetadataObject individuallySecurableMetadataObjectChild in GetIndividuallySecurableMetadataObjectChildren())
		{
			sqlCommand.Parameters["@DestinationMetadataObjectId"].Value = individuallySecurableMetadataObjectChild.Id;
			sharedSqlSession.ExecuteNonQuery(sqlCommand);
			individuallySecurableMetadataObjectChild.CopyAclAcrossChildrenInternal(sharedSqlSession);
		}
	}

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return this;
	}

	protected abstract IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren();

	private void SetAccessControlListInternal(IAccessControlList acl, SqlSession sqlSession)
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925986168u, ULSCat.msoulscat_SPS_BusinessData, "IndividuallySecurableMetadataObject with Id " + base.Id + " SetAcl() is writing ACL:");
			foreach (IAccessControlEntry item in acl)
			{
				PortalLog.LogStringTag(925986169u, ULSCat.msoulscat_SPS_BusinessData, item.IdentityName + " has " + item.Rights);
			}
		}
		((BdcAccessControlList)acl).SaveAs(base.Id, sqlSession);
		AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.AccessControlledMetadataObject), objectCache: true);
	}

	private IAccessControlList GetAccessControlListInternal(SqlSession sqlSession)
	{
		IAccessControlList accessControlList = new BdcAccessControlList(base.Id, sqlSession);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925986170u, ULSCat.msoulscat_SPS_BusinessData, "IndividuallySecurableMetadataObject with Id " + base.Id + " GetAcl() is returning ACL:");
			foreach (IAccessControlEntry item in accessControlList)
			{
				PortalLog.LogStringTag(925986352u, ULSCat.msoulscat_SPS_BusinessData, item.IdentityName + " has " + item.Rights);
			}
		}
		return accessControlList;
	}

	internal virtual void ReadXmlSecurity(XmlReader xmlReader, ParseContext context, bool commit)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("AccessControlList"))
		{
			xmlReader.Read();
		}
		else
		{
			if (!xmlReader.Name.Equals("AccessControlList"))
			{
				return;
			}
			IAccessControlList accessControlList = GetAccessControlList();
			accessControlList.Clear();
			if (xmlReader.ReadToDescendant("AccessControlEntry"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Principal");
					BdcRights bdcRights = BdcRights.None;
					if (xmlReader.Name.Equals("AccessControlEntry"))
					{
						xmlReader.ReadToDescendant("Right");
						do
						{
							string attribute2 = xmlReader.GetAttribute("BdcRight");
							BdcRights bdcRights2 = (BdcRights)Enum.Parse(typeof(BdcRights), attribute2);
							bdcRights |= bdcRights2;
							xmlReader.Read();
							if (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.EndElement)
							{
								xmlReader.Read();
							}
						}
						while (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.Element);
						if (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.EndElement)
						{
							xmlReader.Read();
						}
					}
					IAccessControlEntry ace = new IndividualAccessControlEntry(attribute, bdcRights);
					accessControlList.Add(ace);
				}
				while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
			}
			xmlReader.Read();
			if (commit)
			{
				try
				{
					SetAccessControlList(accessControlList);
				}
				catch (AccessDeniedException ex)
				{
					MetadataObject.ResolveInvalidElement("AccessControlList", ex.Message, xmlReader, context);
				}
			}
		}
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		base.WriteXml(xmlWriter, packageContents);
		if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions)
		{
			WriteXmlSecurity(xmlWriter);
		}
	}

	public virtual void WriteXmlSecurity(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		bool flag = false;
		foreach (IAccessControlEntry accessControl in GetAccessControlList())
		{
			if (!flag)
			{
				xmlWriter.WriteStartElement("AccessControlList");
				flag = true;
			}
			xmlWriter.WriteStartElement("AccessControlEntry");
			xmlWriter.WriteAttributeString("Principal", accessControl.IdentityName);
			bool flag2 = false;
			if ((BdcRights.Edit & accessControl.Rights) == BdcRights.Edit)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.Edit.ToString());
				xmlWriter.WriteEndElement();
				flag2 = true;
			}
			if ((BdcRights.Execute & accessControl.Rights) == BdcRights.Execute)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.Execute.ToString());
				xmlWriter.WriteEndElement();
				flag2 = true;
			}
			if ((BdcRights.SetPermissions & accessControl.Rights) == BdcRights.SetPermissions)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.SetPermissions.ToString());
				xmlWriter.WriteEndElement();
				flag2 = true;
			}
			if ((BdcRights.SelectableInClients & accessControl.Rights) == BdcRights.SelectableInClients)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", "SelectableInClients");
				xmlWriter.WriteEndElement();
				flag2 = true;
			}
			if (!flag2)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.None.ToString());
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		if (flag)
		{
			xmlWriter.WriteEndElement();
		}
	}
}
